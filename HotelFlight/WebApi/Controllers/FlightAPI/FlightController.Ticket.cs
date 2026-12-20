using FlightObject;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
    [HttpPost("ConfirmTicket")]
    public async Task<IActionResult> ConfirmTicket([FromBody] TicketConfirmationRequest request)
    {
        if (request == null)
            return BadRequest(new { Status = "Failed", Message = "Request body is missing." });
        var requestJson = SerializeRequestJson(request);
        if (string.IsNullOrWhiteSpace(request.TokenId))
            return BadRequest(new { Status = "Failed", Message = "TokenId is mandatory." });
        if (string.IsNullOrWhiteSpace(request.TraceId))
            return BadRequest(new { Status = "Failed", Message = "TraceId is mandatory." });
        if (string.IsNullOrWhiteSpace(request.PNR) &&
            string.IsNullOrWhiteSpace(request.BookingId) &&
            string.IsNullOrWhiteSpace(request.ResultIndex))
            return BadRequest(new { Status = "Failed", Message = "Either PNR/BookingId or ResultIndex is mandatory to confirm the ticket." });

        if (!string.IsNullOrWhiteSpace(request.BookingId) &&
            (!int.TryParse(request.BookingId, out var bookingId) || bookingId <= 0))
            return BadRequest(new { Status = "Failed", Message = "BookingId must be a positive integer when supplied." });

        WebApi.Models.FlightAPI.BookingDetailResult? heldBooking = null;
        if (!string.IsNullOrWhiteSpace(request.PNR) || !string.IsNullOrWhiteSpace(request.BookingId))
        {
            var lookup = await ExecuteFlightStageAsync("GetBookingDetails", request.TokenId, request.TraceId, null, false,
                _runtime.Journey == "RoundTrip", () => _tbo.GetBookingDetailsAsync(request.TokenId!, request.BookingId, request.PNR, request.TraceId),
                SummarizeBookingDetails, operation: "VerifyBeforeTicket");
            heldBooking = lookup?.Response?.ToBookingResult();
            if (lookup?.Response?.ResponseStatus != 1 || lookup.Response.Error?.ErrorCode is > 0 || heldBooking?.FlightItinerary == null)
                return StatusCode(409, new { Status = "PendingVerification", Message = "Held booking could not be verified. Ticket was not attempted.", SupplierResponse = GetSupplierResponse(lookup) });
            var bookingState = WebApi.Services.FlightTicketState.Resolve(heldBooking);
            if (bookingState == "Ticketed") return Ok(new { Status = "Success", BookingState = bookingState, Data = heldBooking });
            if (bookingState != "Held" || heldBooking.FlightItinerary.IsLCC)
                return Conflict(new { Status = bookingState, Message = "This booking is not eligible for non-LCC ticket issuance." });
            request.IsLCC = false; request.ResultIndex = null;
            request.PNR = heldBooking.PNR; request.BookingId = heldBooking.BookingId.ToString();
            request.IsInternational = !heldBooking.FlightItinerary.IsDomestic;
            var documentErrors = PrepareHeldTicketDocuments(request, heldBooking);
            if (documentErrors.Any()) return BadRequest(new { Status = "ValidationFailed", Errors = documentErrors });
            requestJson = SerializeRequestJson(request);
        }

        if (request.IsLCC && string.IsNullOrWhiteSpace(request.ResultIndex))
            return BadRequest(new
            {
                Status = "ValidationFailed",
                Message = "LCC Ticket requires the original ResultIndex and Passengers. Do not send only PNR/BookingId.",
                NextAction = "Use the FareQuote ResultIndex with the LCC passenger payload."
            });

        if (request.Passport != null && request.Passport.Any())
        {
            var passportErrors = ValidatePassportArray(request);
            if (passportErrors.Any())
            {
                RecordFlightValidationFailure(request.TokenId, request.TraceId, request.ResultIndex, request.IsLCC, false, "Passport validation failed before Ticket.", validationErrors: passportErrors, requestJson: requestJson);
                return BadRequest(new { Status = "Failed", Message = "Passport validation failed.", Errors = passportErrors });
            }
        }

        if (!string.IsNullOrWhiteSpace(request.ResultIndex))
        {
            if (request.Passengers == null || !request.Passengers.Any())
                return BadRequest(new { Status = "Failed", Message = "Passengers are required when ResultIndex is supplied for Ticket validation." });

            var quoteForTicket = await ExecuteFlightStageAsync(
                "FareQuote",
                request.TokenId,
                request.TraceId,
                request.ResultIndex,
                request.IsLCC,
                false,
                () => _tbo.GetFareQuoteAsync(new FareQuoteRequest
                {
                    TokenId = request.TokenId,
                    TraceId = request.TraceId,
                    ResultIndex = request.ResultIndex,
                    EndUserIp = request.EndUserIp
                }),
                SummarizeFareQuote,
                operation: "GetFareQuoteForTicket",
                requestJson: requestJson);

            if (FareQuoteFailure(quoteForTicket) is { } quoteFailure) return quoteFailure;
            if (quoteForTicket?.Error?.ErrorCode == 6 || quoteForTicket?.ErrorCode == 6)
                return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = quoteForTicket.Error?.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = GetSupplierResponse(quoteForTicket) });
            if (quoteForTicket == null || quoteForTicket.Results == null)
                return StatusCode(502, new { Status = "Failed", Message = "Unable to retrieve FareQuote for Ticket validation.", SupplierResponse = GetSupplierResponse(quoteForTicket) });

            var identityErrors = ValidateFareQuoteIdentity(
                quoteForTicket,
                request.TraceId,
                request.ResultIndex!);
            if (identityErrors.Any())
                return BadRequest(new { Status = "ValidationFailed", Message = "FareQuote response identity does not match the Ticket session.", Errors = identityErrors, SupplierResponse = GetSupplierResponse(quoteForTicket) });

            var ticketContext = new FlightBookRequest
            {
                TokenId = request.TokenId,
                TraceId = request.TraceId,
                Passengers = request.Passengers,
                AirlineCode = request.AirlineCode,
                Source = request.Source,
                DestinationAirportCode = request.DestinationAirportCode,
                IsLCC = request.IsLCC,
                IsInternational = request.IsInternational
            };
            ApplyFareQuoteContext(ticketContext, quoteForTicket);
            request.IsLCC = ticketContext.IsLCC;
            request.IsInternational = ticketContext.IsInternational;
            if (!request.IsLCC)
                return BadRequest(new { Message = "Non-LCC Ticket requires the held PNR and BookingId. Book the selected itinerary first." });
            if (HasFareQuoteFlag(quoteForTicket, "IsPriceChanged") && !FlightChangeAcceptance.Price(request))
                return Conflict(new { Status = "PriceChanged", IsPriceChanged = true, UpdatedFare = quoteForTicket.Results?.Fare,
                    Message = "Accept the updated quote before issuing the ticket." });
            if ((HasFareQuoteFlag(quoteForTicket, "IsTimeChanged") || !string.IsNullOrWhiteSpace(ReadFareQuoteText(quoteForTicket, "FlightDetailChangeInfo"))) &&
                !FlightChangeAcceptance.Schedule(request))
                return Conflict(new { Status = "TimeChanged", IsTimeChanged = true,
                    Message = "Review and accept the updated itinerary before issuing the ticket." });

            if (request.Passport != null && request.Passport.Count > 0)
            {
                var contextPassportErrors = ValidatePassportArray(request);
                if (contextPassportErrors.Any())
                    return BadRequest(new { Status = "Failed", Message = "Passport validation failed.", Errors = contextPassportErrors });
            }

            var ticketValidationErrors = FlightBookingValidator.ValidateRequest(
                ticketContext,
                quoteForTicket,
                FlightBookingValidator.ValidationStage.Ticket);
            if (ticketValidationErrors.Any())
            {
                RecordFlightValidationFailure(request.TokenId, request.TraceId, request.ResultIndex, request.IsLCC, false, "Ticket passenger validation failed.", validationErrors: ticketValidationErrors, requestJson: requestJson);
                return BadRequest(new { Status = "ValidationFailed", Message = "Ticket request failed validation checks.", Errors = ticketValidationErrors });
            }
            if (request.IsLCC)
            {
                if (quoteForTicket.Results?.FareBreakdown == null || quoteForTicket.Results.FareBreakdown.Count == 0)
                    return StatusCode(502, new { Message = "Supplier quote is missing passenger fares. Ticket was not attempted." });
                request.Passengers = GetUpdatedPaxList(request.Passengers!, MapFareBreakdown(quoteForTicket.Results!.FareBreakdown),
                    quoteForTicket.Results.Fare?.Currency ?? "INR", quoteForTicket.Results.Fare);
                ApplyGstToLeadPassenger(request.Passengers, request.GST);
                ApplyQuotedPanPolicy(request.Passengers, quoteForTicket);
                await PrepareSsrAsync(request.Passengers!, quoteForTicket, request.TokenId!, request.TraceId!, request.ResultIndex!);
                request.ResultIndex = quoteForTicket.Results.ResultIndex ?? request.ResultIndex;
                requestJson = SerializeRequestJson(request);
            }

        }

        try
        {
            var result = await ExecuteFlightStageAsync(
                "Ticket",
                request.TokenId,
                request.TraceId,
                request.ResultIndex,
                request.IsLCC,
                false,
                () => _tbo.GenerateTicketForPNRAsync(request),
                SummarizeBookingResult,
                operation: "GenerateTicketForPNR",
                requestJson: requestJson);
            if (result == null)
                return StatusCode(502, new { Status = "Failed", Message = "No response received from TBO supplier service." });
            if (result.StatusCode == 504)
                return StatusCode(504, new { Status = "Timeout", Message = result.Message, TraceId = result.TraceId ?? request.TraceId, SupplierResponse = ParseSupplierResponse(result.RawResponseJson), Action = "Call GetBookingDetails before retrying." });
            if (result.ErrorCode == 6)
                return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = result.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", TraceId = result.TraceId ?? request.TraceId, SupplierResponse = ParseSupplierResponse(result.RawResponseJson) });

            bool isPriceChanged = result.IsPriceChanged;
            bool isTimeChanged = result.IsTimeChanged;
            object? updatedFare = null;
            if (result.Response != null)
            {
                try
                {
                    var responseJson = JObject.Parse(JsonConvert.SerializeObject(result.Response));
                    isPriceChanged |= ReadBooleanToken(responseJson["IsPriceChanged"]);
                    isTimeChanged |= ReadBooleanToken(responseJson["IsTimeChanged"]);
                    updatedFare = responseJson["FlightItinerary"]?["Fare"];
                }
                catch (JsonException)
                {
                    // Supplier response is still handled by the typed result.
                }
            }

            if (isPriceChanged && !FlightChangeAcceptance.Price(request))
                return BadRequest(new { Status = "Failed", IsPriceChanged = true, Message = "Fare changed while confirming the ticket. Resubmit this same request with IsPriceChangeAccepted = true.", UpdatedFare = updatedFare, SupplierResponse = ParseSupplierResponse(result.RawResponseJson) });

            if (isTimeChanged && !FlightChangeAcceptance.Schedule(request))
                return BadRequest(new { Status = "Failed", IsTimeChanged = true, FlightDetailChangeInfo = result.FlightDetailChangeInfo, Message = "Flight timing/details changed. Verify the updated itinerary before retrying Ticket.", SupplierResponse = ParseSupplierResponse(result.RawResponseJson) });

            if (result.StatusCode == 1 && result.Response != null)
            {
                string ticketRawJson = JsonConvert.SerializeObject(result.Response);
                var ticketDetails = JsonConvert.DeserializeObject<WebApi.Models.TboBookingDetail>(ticketRawJson);
                if (ticketDetails == null)
                    return StatusCode(500, new { Status = "Failed", Message = "Error parsing ticket data from TBO response." });
                // A successful Ticket transport response is still verified by the reconciliation worker.
                ticketDetails.TicketStatus = 0;

                try
                {
                    await _bookingRepository.UpdateBookingWithTicketAsync(
                        ticketDetails,
                        ticketRawJson,
                        CancellationToken.None);

                    RecordFlightStage(
                        "DatabaseSave",
                        "Success",
                        request.TokenId,
                        request.TraceId,
                        request.ResultIndex,
                        request.IsLCC,
                        false,
                        0,
                        null,
                        "Ticket details saved.",
                        ticketDetails.PNR,
                        ticketDetails.BookingId,
                        "UpdateBookingWithTicket",
                        requestJson: requestJson);
                }
                catch (Exception dbException)
                {
                    RecordFlightStage(
                        "DatabaseSave",
                        "Failed",
                        request.TokenId,
                        request.TraceId,
                        request.ResultIndex,
                        request.IsLCC,
                        false,
                        0,
                        null,
                        dbException.Message,
                        ticketDetails.PNR,
                        ticketDetails.BookingId,
                        "UpdateBookingWithTicket",
                        requestJson: requestJson);
                    Console.WriteLine("Ticket DB update warning: " + dbException.Message);
                }

                return Accepted(new { Status = "PendingVerification", Message = "Ticket request accepted. Final issuance is being verified.", Data = ticketDetails, SupplierResponse = ParseSupplierResponse(result.RawResponseJson) });
            }

            if (result.Message != null && result.Message.Contains("expired", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { Status = "Failed", ErrorCode = result.ErrorCode, Message = "Your session (TraceId) has expired. Please initiate a fresh search.", TraceId = result.TraceId ?? request.TraceId, SupplierResponse = ParseSupplierResponse(result.RawResponseJson) });

            return BadRequest(new { Status = "Failed", ErrorCode = result.ErrorCode, Message = result.ErrorMessage ?? result.Message ?? "Ticket generation failed at supplier end.", TraceId = result.TraceId ?? request.TraceId, SupplierResponse = ParseSupplierResponse(result.RawResponseJson) });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(504, new { Status = "Timeout", Message = "Request timed out. Call SyncBooking/GetBookingDetails before retrying." });
        }
        catch (WebApi.Services.FlightWorkflowException ex)
        {
            return StatusCode(ex.StatusCode, ex.ToResponse(request.TraceId));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Flight ticket confirmation failed: {ex.Message}");
            return StatusCode(502, new { Status = "Failed", Message = ex.Message, FailureType = "TransportError", Action = "If a PNR may have been generated, call SyncBooking/GetBookingDetails before retrying." });
        }
    }

    private static List<string> PrepareHeldTicketDocuments(TicketConfirmationRequest request,
        WebApi.Models.FlightAPI.BookingDetailResult booking)
    {
        var errors = new List<string>();
        var actualPassengers = booking.FlightItinerary!.Passenger;
        var suppliedDocuments = request.Passport ?? new List<PassportInfo>();
        if (actualPassengers.Count == 0 || actualPassengers.Any(p => p.PaxId <= 0) ||
            actualPassengers.Select(p => p.PaxId).Distinct().Count() != actualPassengers.Count)
            return new() { "Supplier passenger identifiers are missing or ambiguous. Ticket was not attempted." };
        if (suppliedDocuments.Any(p => !actualPassengers.Any(actual => actual.PaxId == p.PaxId)) ||
            suppliedDocuments.Select(p => p.PaxId).Distinct().Count() != suppliedDocuments.Count)
            return new() { "Each Passport PaxId must uniquely match an actual booked passenger." };
        request.Passport = actualPassengers.Select(actual =>
        {
            var document = suppliedDocuments.SingleOrDefault(p => p.PaxId == actual.PaxId);
            var matches = request.Passengers?.Where(p =>
                string.Equals(p.FirstName?.Trim(), actual.FirstName?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.LastName?.Trim(), actual.LastName?.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            if (document == null && matches?.Count > 1)
                errors.Add($"PaxId {actual.PaxId}: Passenger names are ambiguous. Supply documents using the actual PaxId.");
            var supplied = matches?.Count == 1 ? matches[0] : null;
            return new PassportInfo { PaxId = actual.PaxId, PassportNo = document?.PassportNo ?? supplied?.PassportNo ?? actual.PassportNo,
                PassportExpiry = document?.PassportExpiry ?? supplied?.PassportExpiry ?? actual.PassportExpiry,
                PassportIssueDate = document?.PassportIssueDate ?? supplied?.PassportIssueDate ?? actual.PassportIssueDate,
                PassportIssueCountryCode = document?.PassportIssueCountryCode ?? supplied?.PassportIssueCountryCode ?? actual.PassportIssueCountryCode,
                DateOfBirth = document?.DateOfBirth ?? supplied?.DateOfBirth ?? actual.DateOfBirth };
        }).ToList();
        return errors;
    }

    private static List<string> ValidatePassportArray(TicketConfirmationRequest request)
    {
        var errors = new List<string>();
        foreach (var passport in request.Passport ?? new List<PassportInfo>())
        {
            var requiresPassport = request.IsInternational || !string.IsNullOrWhiteSpace(passport.PassportNo) || passport.PassportExpiry.HasValue;
            if (requiresPassport && string.IsNullOrWhiteSpace(passport.PassportNo))
                errors.Add($"PaxId {passport.PaxId}: Passport Number is missing in Passport array.");
            else if (requiresPassport && !System.Text.RegularExpressions.Regex.IsMatch(passport.PassportNo!.Trim(), "^[A-Za-z0-9]{3,20}$"))
                errors.Add($"PaxId {passport.PaxId}: Passport Number contains invalid characters or length.");

            if (requiresPassport && (!passport.PassportExpiry.HasValue || passport.PassportExpiry.Value <= DateTime.Today))
                errors.Add($"PaxId {passport.PaxId}: Valid Passport Expiry Date is required.");
            if (!request.IsLCC && !passport.DateOfBirth.HasValue)
                errors.Add($"PaxId {passport.PaxId}: DateOfBirth is mandatory in the Non-LCC Ticket document array.");
            if (passport.DateOfBirth.HasValue && passport.DateOfBirth.Value.Date > DateTime.Today)
                errors.Add($"PaxId {passport.PaxId}: Date of birth cannot be in the future.");
        }

        return errors;
    }
}
