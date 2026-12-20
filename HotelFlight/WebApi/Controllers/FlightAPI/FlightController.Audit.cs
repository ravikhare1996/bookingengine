using System.Diagnostics;
using CommonTbo;
using FlightObject;
using FlightWeberviceTbo;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TBOFlight;
using WebApi.Models.FlightAPI;
using WebApi.Services;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
    private sealed class FlightStageOutcome
    {
        public string Status { get; init; } = "Success";
        public int? ErrorCode { get; init; }
        public string? Message { get; init; }
        public string? Pnr { get; init; }
        public int? BookingId { get; init; }
        public string? FailureType { get; init; }
        public string? FailureReason { get; init; }
        public string? SupplierMessage { get; init; }
        public string? ResponseSummaryJson { get; init; }
    }

    private async Task<T> ExecuteFlightStageAsync<T>(
        string stage,
        string? tokenId,
        string? traceId,
        string? resultIndex,
        bool? isLcc,
        bool? isRoundTrip,
        Func<Task<T>> action,
        Func<T, FlightStageOutcome> outcomeFactory,
        string? operation = null,
        string? leg = null,
        string? requestJson = null)
    {
        var stopwatch = Stopwatch.StartNew();
        long? attemptId = null;
        if (stage is "Book" or "Ticket")
        {
            var cached = await _workflow.CachedAttemptAsync(_runtime, stage, traceId, resultIndex, requestJson);
            if (cached != null)
            {
                await _workflow.EventAsync(_runtime, HttpContext.TraceIdentifier, stage, "Replayed", JsonConvert.SerializeObject(new { traceId, resultIndex, leg }));
                return (T)(object)cached;
            }
            if (!string.IsNullOrWhiteSpace(resultIndex))
            {
                var rules = await ExecuteFlightStageAsync("FareRule", tokenId, traceId, resultIndex, isLcc, isRoundTrip,
                    () => _tbo.GetFareRuleAsync(new FareRuleRequest { TokenId = tokenId, TraceId = traceId, ResultIndex = resultIndex, EndUserIp = _runtime.Options.EndUserIp }),
                    SummarizeFareRule, operation: "VerifyBookingFareRules", leg: leg);
                if (rules?.Response == null || rules.Response.ResponseStatus != 1 || rules.Response.TraceId != traceId ||
                    rules.Response.Error?.ErrorCode is > 0 || rules.TimedOut || rules.TransportError != null)
                    throw new FlightWorkflowException(409, "Fare rules could not be verified. Booking was not attempted.");
                _runtime.VerifiedFareRules = JsonConvert.SerializeObject(rules);
            }
            // Persist before contacting the supplier, even when the caller disconnects later.
            attemptId = await _workflow.BeginAttemptAsync(_runtime, stage, traceId, resultIndex, leg, requestJson);
            await _workflow.EventAsync(_runtime, HttpContext.TraceIdentifier, stage, "Started",
                JsonConvert.SerializeObject(new { traceId, resultIndex, leg }), attemptId);
        }

        try
        {
            var result = await action();
            if (result is CommonTbo.generaltbo.FareQuoteResponse quote && FareQuoteFailure(quote) == null &&
                quote.Results?.Segments != null && resultIndex != null)
            {
                _runtime.QuotedItineraries[resultIndex] = FlightItineraryIdentity.FromQuote(quote);
                if (!string.IsNullOrWhiteSpace(quote.Results.ResultIndex) && quote.TraceId == traceId &&
                    (quote.Error?.ErrorCode ?? quote.ErrorCode ?? 0) == 0)
                {
                    _runtime.QuotedItineraries[quote.Results.ResultIndex] = _runtime.QuotedItineraries[resultIndex];
                    await _workflow.RegisterQuotedResultAsync(_runtime, traceId!, quote.Results.ResultIndex);
                }
            }
            var outcome = outcomeFactory(result);
            if (outcome.ErrorCode == 6) await _tokens.InvalidateAsync(_runtime);
            if (attemptId.HasValue)
            {
                var booking = result as generaltbo.ReturnMessageDataset;
                // An error/timeout is not proof that no PNR was created. Only explicit
                // fare/time rejection without booking identity is safe for resubmission.
                var state = booking != null && (booking.IsPriceChanged || booking.IsTimeChanged) &&
                    string.IsNullOrWhiteSpace(booking.PNR) && booking.BookingId <= 0 ? "Rejected"
                    : outcome.Status == "Success" ? stage == "Book" ? "Held" : "PendingVerification" : "Unknown";
                await _workflow.CompleteAttemptAsync(attemptId.Value, state, outcome.Pnr, outcome.BookingId,
                    booking?.RawResponseJson ?? JsonConvert.SerializeObject(result), JsonConvert.SerializeObject(result));
            }
            await _workflow.EventAsync(_runtime, HttpContext.TraceIdentifier, stage, outcome.Status,
                outcome.ResponseSummaryJson, attemptId);
            RecordFlightStage(
                stage,
                outcome.Status,
                tokenId,
                traceId,
                resultIndex,
                isLcc,
                isRoundTrip,
                stopwatch.ElapsedMilliseconds,
                outcome.ErrorCode,
                outcome.Message,
                outcome.Pnr,
                outcome.BookingId,
                operation,
                leg,
                failureType: outcome.FailureType,
                failureReason: outcome.FailureReason,
                supplierMessage: outcome.SupplierMessage,
                responseSummaryJson: outcome.ResponseSummaryJson,
                requestJson: requestJson);
            return result;
        }
        catch (OperationCanceledException ex)
        {
            if (attemptId.HasValue) await _workflow.CompleteAttemptAsync(attemptId.Value, "Unknown", null, null, null);
            RecordFlightStage(
                stage,
                "Timeout",
                tokenId,
                traceId,
                resultIndex,
                isLcc,
                isRoundTrip,
                stopwatch.ElapsedMilliseconds,
                null,
                ex.Message,
                null,
                null,
                operation,
                leg,
                failureType: "Timeout",
                failureReason: "Supplier request timed out.",
                requestJson: requestJson,
                exception: ex);
            throw;
        }
        catch (Exception ex)
        {
            if (attemptId.HasValue) await _workflow.CompleteAttemptAsync(attemptId.Value, "Unknown", null, null, null);
            RecordFlightStage(
                stage,
                "Failed",
                tokenId,
                traceId,
                resultIndex,
                isLcc,
                isRoundTrip,
                stopwatch.ElapsedMilliseconds,
                null,
                ex.Message,
                null,
                null,
                operation,
                leg,
                failureType: "Exception",
                failureReason: "Unexpected exception while calling supplier.",
                requestJson: requestJson,
                exception: ex);
            throw;
        }
    }

    private void RecordFlightStage(
        string stage,
        string status,
        string? tokenId,
        string? traceId,
        string? resultIndex,
        bool? isLcc,
        bool? isRoundTrip,
        long durationMs,
        int? errorCode = null,
        string? message = null,
        string? pnr = null,
        int? bookingId = null,
        string? operation = null,
        string? leg = null,
        string? failureType = null,
        string? failureReason = null,
        string? supplierMessage = null,
        string? validationErrorsJson = null,
        string? responseSummaryJson = null,
        string? requestJson = null,
        Exception? exception = null)
    {
        var details = string.IsNullOrWhiteSpace(leg) ? null : $"{{\"Leg\":\"{leg}\"}}";
        _flightAudit.Record(new FlightBookingStageLog
        {
            CorrelationId = HttpContext.TraceIdentifier,
            Stage = stage,
            Status = status,
            Operation = operation,
            TraceId = traceId,
            TokenId = tokenId,
            ResultIndex = resultIndex,
            Pnr = pnr,
            SupplierBookingId = bookingId,
            ErrorCode = errorCode,
            IsLcc = isLcc,
            IsRoundTrip = isRoundTrip,
            DurationMs = durationMs,
            Message = message,
            DetailsJson = details,
            RequestJson = requestJson,
            FailureType = failureType,
            FailureReason = failureReason,
            SupplierMessage = supplierMessage,
            ValidationErrorsJson = validationErrorsJson,
            ResponseSummaryJson = responseSummaryJson,
            ExceptionType = exception?.GetType().FullName,
            ExceptionMessage = exception?.Message,
            ExceptionStackTrace = exception?.StackTrace
        });
    }

    private static FlightStageOutcome SummarizeBookingResult(generaltbo.ReturnMessageDataset? result)
    {
        if (result == null)
            return new FlightStageOutcome
            {
                Status = "Failed",
                Message = "Null supplier response.",
                FailureType = "NullResponse",
                FailureReason = "Supplier returned no response.",
                ResponseSummaryJson = "{\"Response\":null}"
            };

        var success = result.StatusCode == 1 && result.ErrorCode == 0 && !string.IsNullOrWhiteSpace(result.PNR);
        return new FlightStageOutcome
        {
            Status = result.StatusCode == 504
                ? "Timeout"
                : result.IsPriceChanged
                    ? "PriceChanged"
                    : result.IsTimeChanged
                        ? "TimeChanged"
                        : success ? "Success" : "Failed",
            ErrorCode = result.ErrorCode,
            Message = result.ErrorMessage ?? result.Message,
            Pnr = result.PNR,
            BookingId = result.BookingId > 0 ? result.BookingId : null,
            FailureType = result.StatusCode == 504
                ? "Timeout"
                : result.IsPriceChanged
                    ? "PriceChanged"
                    : result.IsTimeChanged
                        ? "TimeChanged"
                        : success ? null : "SupplierError",
            FailureReason = result.StatusCode == 504
                ? "Supplier booking request timed out."
                : result.IsPriceChanged
                    ? "Supplier returned a price change."
                    : result.IsTimeChanged
                        ? "Supplier returned a flight timing/detail change."
                        : success ? null : "Supplier rejected the booking or ticket request.",
            SupplierMessage = result.ErrorMessage ?? result.Message,
            ResponseSummaryJson = JsonConvert.SerializeObject(new
            {
                result.StatusCode,
                result.ErrorCode,
                result.PNR,
                result.BookingId,
                result.IsPriceChanged,
                result.IsTimeChanged,
                result.FlightDetailChangeInfo
            })
        };
    }

    private void RecordFlightValidationFailure(
        string? tokenId,
        string? traceId,
        string? resultIndex,
        bool? isLcc,
        bool? isRoundTrip,
        string message,
        IEnumerable<string>? validationErrors = null,
        string? leg = null,
        string? requestJson = null)
    {
        RecordFlightStage(
            "Validation",
            "Failed",
            tokenId,
            traceId,
            resultIndex,
            isLcc,
            isRoundTrip,
            0,
            null,
            message,
            leg: leg,
            failureType: "Validation",
            failureReason: message,
            validationErrorsJson: validationErrors == null
                ? null
                : JsonConvert.SerializeObject(validationErrors),
            requestJson: requestJson);
    }

    private static string? SerializeRequestJson(object? request)
    {
        return request == null ? null : FlightSupplierJson.Serialize(request);
    }

    private static FlightStageOutcome SummarizeFareQuote(CommonTbo.generaltbo.FareQuoteResponse? result)
    {
        if (result == null)
            return new FlightStageOutcome
            {
                Status = "Failed",
                Message = "Null supplier response.",
                FailureType = "NullResponse",
                FailureReason = "Supplier returned no FareQuote response.",
                ResponseSummaryJson = "{\"Response\":null}"
            };

        var errorCode = result.Error?.ErrorCode ?? result.ErrorCode;
        var quoteFailure = FareQuoteFailure(result);
        return new FlightStageOutcome
        {
            Status = quoteFailure == null ? "Success" : result.TimedOut ? "Timeout" : "Failed",
            ErrorCode = errorCode,
            Message = result.TransportError ?? result.Error?.ErrorMessage,
            FailureType = quoteFailure == null ? null : result.TimedOut ? "Timeout" : result.TransportError != null ? "TransportError" : "SupplierError",
            FailureReason = quoteFailure == null ? null : "FareQuote could not be verified; no mutation should follow.",
            SupplierMessage = result.Error?.ErrorMessage,
            ResponseSummaryJson = JsonConvert.SerializeObject(new
            {
                result.ResponseStatus,
                result.TraceId,
                ErrorCode = errorCode,
                result.IsPriceChanged,
                result.TimedOut,
                result.TransportError,
                result.HttpStatusCode,
                ResultIndex = result.Results?.ResultIndex
            })
        };
    }

    private static FlightStageOutcome SummarizeBookingDetails(BookingDetailsResponseRoot? result)
    {
        if (result?.TimedOut == true || !string.IsNullOrWhiteSpace(result?.TransportError))
            return new FlightStageOutcome { Status = result.TimedOut ? "Timeout" : "Failed",
                Message = result.TransportError, FailureType = result.TimedOut ? "Timeout" : "TransportError",
                FailureReason = "Booking details could not be verified; repeat only the status lookup." };
        if (result?.Response == null)
            return new FlightStageOutcome { Status = "Failed", Message = "Null booking details response." };

        var error = result.Response.Error;
        var booking = result.Response.ToBookingResult();
        return new FlightStageOutcome
        {
            Status = result.Response.ResponseStatus == 1 ? "Success" : "Failed",
            ErrorCode = error?.ErrorCode,
            Message = error?.ErrorMessage,
            Pnr = booking?.PNR,
            BookingId = booking?.BookingId > 0 ? booking.BookingId : null
        };
    }

    private static FlightStageOutcome SummarizeSearch(FlightResponse? result)
    {
        if (result?.Response == null)
            return new FlightStageOutcome { Status = "Failed", Message = "Null search response." };

        var errorCode = result.Response.Error?.ErrorCode ?? 0;
        return new FlightStageOutcome
        {
            Status = errorCode == 0 ? "Success" : "Failed",
            ErrorCode = errorCode,
            Message = result.Response.Error?.ErrorMessage
        };
    }

    private static FlightStageOutcome SummarizeFareRule(FareRuleRoot? result)
    {
        if (result?.Response == null)
            return new FlightStageOutcome { Status = "Failed", Message = "Null fare rule response." };

        return new FlightStageOutcome
        {
            Status = result.Response.Error?.ErrorCode == 0 ? "Success" : "Failed",
            ErrorCode = result.Response.Error?.ErrorCode,
            Message = result.Response.Error?.ErrorMessage
        };
    }

    private static FlightStageOutcome SummarizeSsr(string? result)
    {
        if (string.IsNullOrWhiteSpace(result))
            return new FlightStageOutcome { Status = "Failed", Message = "Null SSR response." };

        try
        {
            var root = JObject.Parse(result);
            var error = root["Response"]?["Error"] ?? root["Error"];
            var errorCode = error?["ErrorCode"]?.Value<int>() ?? 0;
            return new FlightStageOutcome
            {
                Status = errorCode == 0 ? "Success" : "Failed",
                ErrorCode = errorCode,
                Message = error?["ErrorMessage"]?.Value<string>()
            };
        }
        catch (Exception ex)
        {
            return new FlightStageOutcome { Status = "Failed", Message = ex.Message };
        }
    }
}
