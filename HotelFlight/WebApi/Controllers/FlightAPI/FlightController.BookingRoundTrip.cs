using CommonTbo;
using FlightObject;
using FlightWeberviceTbo;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TBOFlight;
using WebApi.Models;
using WebApi.Models.FlightAPI;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
        [HttpPost("BookFlightRoundTrip")]
        public async Task<IActionResult> BookFlightRoundTrip([FromBody] FlightBookRequest request)
        {
            if (request == null)
                return BadRequest("Request body is missing");

            var requestJson = SerializeRequestJson(request);

            if (string.IsNullOrWhiteSpace(request.TokenId))
                return BadRequest("TokenId is missing");

            if (string.IsNullOrWhiteSpace(request.TraceId))
                return BadRequest("TraceId is missing");

            request.IsSpecialReturn = _runtime.Journey == "SpecialReturn";

            if (!string.IsNullOrWhiteSpace(request.ResultIndex) &&
                request.ResultIndex.IndexOf(',') < 0 &&
                string.IsNullOrWhiteSpace(request.OnwardResultIndex) && string.IsNullOrWhiteSpace(request.ReturnResultIndex))
                return await BookFlight(request);

            if (request.IsSpecialReturn || request.ResultIndex?.IndexOf(',') >= 0)
                return await BookSpecialReturnAsync(request);

            if (string.IsNullOrWhiteSpace(request.OnwardResultIndex))
                return BadRequest(new { Status = "Failed", Message = "OnwardResultIndex is mandatory for round trip." });

            if (string.IsNullOrWhiteSpace(request.ReturnResultIndex))
                return BadRequest(new { Status = "Failed", Message = "ReturnResultIndex is mandatory for round trip." });
            if (request.OnwardResultIndex == request.ReturnResultIndex)
                return BadRequest(new { Status = "ValidationFailed", Message = "Onward and return selections must be different supplier results." });

            if (request.Passengers == null || !request.Passengers.Any())
                return BadRequest(new { Status = "Failed", Message = "At least one passenger is required." });

            if (request.Passengers.Count > 9)
                return BadRequest(new { Status = "Failed", Message = "Total passenger count cannot exceed 9." });

            var responseList = new List<object>();

            try
            {
                // TBO expects normal return sectors in onward-then-return order.
                var quoteOnward = await ExecuteFlightStageAsync(
                    "FareQuote",
                    request.TokenId,
                    request.TraceId,
                    request.OnwardResultIndex,
                    null,
                    true,
                    () => _tbo.GetFareQuoteAsync(new FareQuoteRequest
                    {
                        TokenId = request.TokenId,
                        TraceId = request.TraceId,
                        ResultIndex = request.OnwardResultIndex,
                        EndUserIp = request.EndUserIp
                    }),
                    SummarizeFareQuote,
                    operation: "GetFareQuote",
                    leg: "Onward",
                    requestJson: requestJson);

                if (FareQuoteFailure(quoteOnward) is { } onwardQuoteFailure) return onwardQuoteFailure;
                if (quoteOnward == null)
                    return StatusCode(502, new { Message = "No response received for onward FareQuote." });

                if (quoteOnward.Error?.ErrorCode == 6 || quoteOnward.ErrorCode == 6)
                    return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = quoteOnward.Error?.ErrorMessage ?? "Invalid Token. Please re-generate token.", SupplierResponse = GetSupplierResponse(quoteOnward) });

                if (quoteOnward.Error != null && quoteOnward.Error.ErrorCode != 0)
                    return BadRequest(new { Status = "Failed", Message = "Onward Fare Quote Failed", Detail = quoteOnward.Error.ErrorMessage, ErrorCode = quoteOnward.Error.ErrorCode, SupplierResponse = GetSupplierResponse(quoteOnward) });

                var quoteReturn = await ExecuteFlightStageAsync(
                    "FareQuote",
                    request.TokenId,
                    request.TraceId,
                    request.ReturnResultIndex,
                    null,
                    true,
                    () => _tbo.GetFareQuoteAsync(new FareQuoteRequest
                    {
                        TokenId = request.TokenId,
                        TraceId = request.TraceId,
                        ResultIndex = request.ReturnResultIndex,
                        EndUserIp = request.EndUserIp
                    }),
                    SummarizeFareQuote,
                    operation: "GetFareQuote",
                    leg: "Return",
                    requestJson: requestJson);

                var onwardIdentityErrors = ValidateFareQuoteIdentity(
                    quoteOnward,
                    request.TraceId!,
                    request.OnwardResultIndex!);
                if (onwardIdentityErrors.Any())
                    return BadRequest(new { Status = "ValidationFailed", Message = "Onward FareQuote identity validation failed.", Errors = onwardIdentityErrors, SupplierResponse = GetSupplierResponse(quoteOnward) });

                var onwardResults = quoteOnward.Results;
                if (onwardResults == null || onwardResults.FareBreakdown == null)
                    return BadRequest(new { Message = "Onward Fare Quote Missing or price unavailable." });

                var onwardFareBreakdown = onwardResults.FareBreakdown;
                var onwardCurrency = onwardResults.Fare?.Currency ?? "INR";
                var onwardIsLcc = onwardResults.IsLCC;

                ApplyFareQuoteContext(request, quoteOnward);

                if (HasFareQuoteFlag(quoteOnward, "IsPriceChanged") && !FlightChangeAcceptance.Price(request, "Onward"))
                    return BadRequest(new
                    {
                        Leg = "Onward",
                        IsPriceChanged = true,
                        Message = "Onward flight price has changed. Please accept updated fare to proceed.",
                        UpdatedFare = onwardResults.Fare
                    });

                if (FareQuoteFailure(quoteReturn) is { } returnQuoteFailure) return returnQuoteFailure;
                if (quoteReturn == null)
                    return StatusCode(502, new { Message = "No response received for return FareQuote." });

                if (quoteReturn.Error?.ErrorCode == 6 || quoteReturn.ErrorCode == 6)
                    return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = quoteReturn.Error?.ErrorMessage ?? "Invalid Token. Please re-generate token.", SupplierResponse = GetSupplierResponse(quoteReturn) });

                if (quoteReturn.Error != null && quoteReturn.Error.ErrorCode != 0)
                    return BadRequest(new { Status = "Failed", Message = "Return Fare Quote Failed", Detail = quoteReturn.Error.ErrorMessage, ErrorCode = quoteReturn.Error.ErrorCode, SupplierResponse = GetSupplierResponse(quoteReturn) });

                var returnIdentityErrors = ValidateFareQuoteIdentity(
                    quoteReturn,
                    request.TraceId!,
                    request.ReturnResultIndex!);
                if (returnIdentityErrors.Any())
                    return BadRequest(new { Status = "ValidationFailed", Message = "Return FareQuote identity validation failed.", Errors = returnIdentityErrors, SupplierResponse = GetSupplierResponse(quoteReturn) });

                var returnResults = quoteReturn.Results;
                if (returnResults == null || returnResults.FareBreakdown == null)
                    return BadRequest(new { Message = "Return Fare Quote Missing or price unavailable." });

                var returnFareBreakdown = returnResults.FareBreakdown;
                var returnCurrency = returnResults.Fare?.Currency ?? "INR";
                var returnIsLcc = returnResults.IsLCC;

                ApplyFareQuoteContext(request, quoteReturn);

                if (HasFareQuoteFlag(quoteReturn, "IsPriceChanged") && !FlightChangeAcceptance.Price(request, "Return"))
                    return BadRequest(new
                    {
                        Leg = "Return",
                        IsPriceChanged = true,
                        Message = "Return flight price has changed. Please accept updated fare to proceed.",
                        UpdatedFare = returnResults.Fare
                    });

                var onwardTimeChanged = HasFareQuoteFlag(quoteOnward, "IsTimeChanged") ||
                    !string.IsNullOrWhiteSpace(ReadFareQuoteText(quoteOnward, "FlightDetailChangeInfo"));
                var returnTimeChanged = HasFareQuoteFlag(quoteReturn, "IsTimeChanged") ||
                    !string.IsNullOrWhiteSpace(ReadFareQuoteText(quoteReturn, "FlightDetailChangeInfo"));
                if (onwardTimeChanged && !FlightChangeAcceptance.Schedule(request, "Onward") ||
                    returnTimeChanged && !FlightChangeAcceptance.Schedule(request, "Return"))
                {
                    var changedLeg = onwardTimeChanged && !FlightChangeAcceptance.Schedule(request, "Onward") ? "Onward" : "Return";
                    return BadRequest(new
                    {
                        Leg = changedLeg,
                        IsTimeChanged = true,
                        FlightDetailChangeInfo = changedLeg == "Onward"
                            ? ReadFareQuoteText(quoteOnward, "FlightDetailChangeInfo")
                            : ReadFareQuoteText(quoteReturn, "FlightDetailChangeInfo"),
                        Message = $"{changedLeg} flight timing/details changed. Review the updated itinerary before proceeding."
                    });
                }

                // =========================================================
                // âœ… FIX: Validate against BOTH legs, since PAN/Passport/GST
                // requirements can differ per sector/airline. Merge & dedupe.
                // =========================================================
                ApplyFareQuoteContext(request, quoteOnward);
                var onwardValidationErrors = FlightBookingValidator.ValidateRequest(
                    request,
                    quoteOnward,
                    onwardIsLcc ? FlightBookingValidator.ValidationStage.Ticket : FlightBookingValidator.ValidationStage.Book);

                ApplyFareQuoteContext(request, quoteReturn);
                var returnValidationErrors = FlightBookingValidator.ValidateRequest(
                    request,
                    quoteReturn,
                    returnIsLcc ? FlightBookingValidator.ValidationStage.Ticket : FlightBookingValidator.ValidationStage.Book);

                var validationErrors = onwardValidationErrors
                    .Concat(returnValidationErrors)
                    .Distinct()
                    .ToList();

                if (validationErrors.Any())
                {
                    RecordFlightValidationFailure(
                        request.TokenId,
                        request.TraceId,
                        request.OnwardResultIndex,
                        request.IsLCC,
                        true,
                        "Round-trip passenger or booking validation failed.",
                        requestJson: requestJson);
                    return BadRequest(new
                    {
                        Status = "ValidationFailed",
                        Message = "Booking request failed validation checks.",
                        Errors = validationErrors
                    });
                }

                if (!onwardIsLcc || !returnIsLcc)
                {
                    var duplicateOnwardTask = _bookingRepository.FindDuplicateBookingAsync(
                        BuildDuplicateCriteria(quoteOnward, request.Passengers),
                        HttpContext.RequestAborted);
                    var duplicateReturnTask = _bookingRepository.FindDuplicateBookingAsync(
                        BuildDuplicateCriteria(quoteReturn, request.Passengers),
                        HttpContext.RequestAborted);
                    await Task.WhenAll(duplicateOnwardTask, duplicateReturnTask);

                    var duplicateOnwardPnr = await duplicateOnwardTask;
                    if (!string.IsNullOrWhiteSpace(duplicateOnwardPnr) &&
                        await _workflow.CachedAttemptAsync(_runtime, onwardIsLcc ? "Ticket" : "Book", request.TraceId, request.OnwardResultIndex, requestJson) == null)
                        return Conflict(new { Status = "DuplicateBooking", Message = "Onward booking already exists for the same criteria within the last five days.", PNR = duplicateOnwardPnr });

                    var duplicateReturnPnr = await duplicateReturnTask;
                    if (!string.IsNullOrWhiteSpace(duplicateReturnPnr) &&
                        await _workflow.CachedAttemptAsync(_runtime, returnIsLcc ? "Ticket" : "Book", request.TraceId, request.ReturnResultIndex, requestJson) == null)
                        return Conflict(new { Status = "DuplicateBooking", Message = "Return booking already exists for the same criteria within the last five days.", PNR = duplicateReturnPnr });
                }

                // =========================================================
                // STEP 3: ONWARD BOOKING
                // =========================================================
                var mappedOnwardFare = MapFareBreakdown(onwardFareBreakdown);

                List<FlightObject.Passenger> onwardPassengers;
                try
                {
                    // âœ… FIX: pass actual currency instead of relying on hardcoded default
                    onwardPassengers = GetUpdatedPaxList(request.Passengers, mappedOnwardFare, onwardCurrency, onwardResults.Fare);
                    ApplyQuotedPanPolicy(onwardPassengers, quoteOnward);
                    ApplyGstToLeadPassenger(onwardPassengers, request.GST);
                }
                catch (InvalidOperationException ex)
                {
                    // âœ… FIX: clear 400 instead of falling through to generic 500
                    return BadRequest(new { Status = "Failed", Message = $"Onward fare mapping failed: {ex.Message}" });
                }

                var onwardPayload = new FlightBookingPayload
                {
                    ResultIndex = onwardResults.ResultIndex ?? request.OnwardResultIndex!,
                    Passengers = onwardPassengers,
                    TokenId = request.TokenId,
                    TraceId = request.TraceId,
                    EndUserIp = request.EndUserIp,
                    IsPriceChangedAccepted = FlightChangeAcceptance.Price(request, "Onward"),
                    GST = request.GST
                };

                await PrepareSsrAsync(onwardPassengers, quoteOnward, request.TokenId!, request.TraceId!, onwardPayload.ResultIndex);

                var mappedReturnFare = MapFareBreakdown(returnFareBreakdown);

                List<FlightObject.Passenger> returnPassengers;
                try
                {
                    returnPassengers = GetUpdatedPaxList(request.Passengers, mappedReturnFare, returnCurrency, returnResults.Fare);
                    ApplyQuotedPanPolicy(returnPassengers, quoteReturn);
                    ApplyGstToLeadPassenger(returnPassengers, request.GST);
                }
                catch (InvalidOperationException ex)
                {
                    return BadRequest(new { Status = "ValidationFailed", Message = "Return fare mapping failed before either leg was submitted.", Detail = ex.Message });
                }
                var returnPayload = new FlightBookingPayload
                {
                    ResultIndex = returnResults.ResultIndex ?? request.ReturnResultIndex!,
                    Passengers = returnPassengers,
                    TokenId = request.TokenId,
                    TraceId = request.TraceId,
                    EndUserIp = request.EndUserIp,
                    IsPriceChangedAccepted = FlightChangeAcceptance.Price(request, "Return"),
                    GST = request.GST
                };

                await PrepareSsrAsync(returnPassengers, quoteReturn, request.TokenId!, request.TraceId!, returnPayload.ResultIndex);


                generaltbo.ReturnMessageDataset? onwardResult = await ExecuteFlightStageAsync(
                    onwardIsLcc ? "Ticket" : "Book",
                    request.TokenId,
                    request.TraceId,
                    onwardPayload.ResultIndex,
                    onwardIsLcc,
                    true,
                    () => onwardIsLcc
                        ? _tbo.TicketAsync(onwardPayload)
                        : _tbo.BookAsync(onwardPayload),
                    SummarizeBookingResult,
                    operation: onwardIsLcc ? "Ticket" : "Book",
                    leg: "Onward",
                    requestJson: requestJson);

                if (onwardResult == null || onwardResult.StatusCode is 504 or 502 or 5)
                    return StatusCode(onwardResult?.StatusCode == 504 ? 504 : onwardResult?.StatusCode == 5 ? 202 : 502, new
                    {
                        Status = "PendingVerification", TraceId = request.TraceId,
                        Message = "Onward supplier outcome is uncertain. Return was not submitted; retrieve attempt status before any retry.",
                        SupplierResponse = ParseSupplierResponse(onwardResult?.RawResponseJson)
                    });
                if (onwardResult?.ErrorCode == 6)
                    return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = onwardResult.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = ParseSupplierResponse(onwardResult.RawResponseJson) });
                if (onwardResult?.IsPriceChanged == true && !FlightChangeAcceptance.Price(request, "Onward"))
                    return BadRequest(new { Leg = "Onward", IsPriceChanged = true, UpdatedFare = onwardResult.Response, Message = "Onward fare changed during booking. Compare the updated fare and retry the same booking." });
                if (onwardResult?.IsTimeChanged == true && !FlightChangeAcceptance.Schedule(request, "Onward"))
                    return BadRequest(new { Leg = "Onward", IsTimeChanged = true, FlightDetailChangeInfo = onwardResult.FlightDetailChangeInfo, Message = "Onward flight details changed during booking." });

                var normOnward = NormalizeTboResponse(onwardResult);

                if (normOnward.Success == false)
                    return BadRequest(new
                    {
                        Status = "Failed",
                        ErrorCode = normOnward.ErrorCode,
                        Message = normOnward.Message,
                        Data = normOnward,
                        SupplierResponse = ParseSupplierResponse(onwardResult?.RawResponseJson)
                    });

                // âœ… FIX: persist onward booking immediately â€” it's a real, paid booking
                // regardless of what happens with the return leg below.
                try
                {
                    await SaveToDbSafeAsync(
                        onwardResult,
                        request.TokenId,
                        request.TraceId,
                        onwardPayload.ResultIndex,
                        onwardIsLcc,
                        true,
                        "Onward",
                        requestJson: requestJson);
                }
                catch (Exception dbEx)
                {
                    Console.WriteLine("âš ï¸ Onward DB Save Warning: " + dbEx.Message);
                }

                responseList.Add(new { Type = "Onward", Data = normOnward });

                // =========================================================
                // STEP 4: RETURN BOOKING
                // =========================================================
                generaltbo.ReturnMessageDataset? returnResult = await ExecuteFlightStageAsync(
                    returnIsLcc ? "Ticket" : "Book",
                    request.TokenId,
                    request.TraceId,
                    returnPayload.ResultIndex,
                    returnIsLcc,
                    true,
                    () => returnIsLcc
                        ? _tbo.TicketAsync(returnPayload)
                        : _tbo.BookAsync(returnPayload),
                    SummarizeBookingResult,
                    operation: returnIsLcc ? "Ticket" : "Book",
                    leg: "Return",
                    requestJson: requestJson);

                if (returnResult?.ErrorCode == 6)
                    return StatusCode(207, new { Status = "PartialSuccess", ErrorCode = 6, Message = "Onward succeeded; return authentication failed. Retrieve attempt status before retrying.", OnwardBooking = normOnward, SupplierResponse = ParseSupplierResponse(returnResult.RawResponseJson) });
                if (returnResult?.IsPriceChanged == true && !FlightChangeAcceptance.Price(request, "Return"))
                    // The workflow store replays an already successful onward attempt on a retry;
                    // the rejected return attempt alone is eligible for another supplier mutation.
                    return StatusCode(207, new { Status = "PartialSuccess", Leg = "Return", IsPriceChanged = true, Message = "Onward booking succeeded; review the changed return fare. Retry only after accepting it; the saved onward attempt will be reused.", OnwardBooking = normOnward, UpdatedFare = returnResult.Response });
                if (returnResult?.IsTimeChanged == true && !FlightChangeAcceptance.Schedule(request, "Return"))
                    return StatusCode(207, new { Status = "PartialSuccess", Leg = "Return", IsTimeChanged = true, Message = "Onward booking succeeded; review the changed return schedule. Retry only after accepting it; the saved onward attempt will be reused.", OnwardBooking = normOnward, FlightDetailChangeInfo = returnResult.FlightDetailChangeInfo });

                var normReturn = NormalizeTboResponse(returnResult);

                if (normReturn.Success == false)
                {
                    // âœ… FIX: onward succeeded and is saved â€” return this as a partial
                    // success (HTTP 207), not a plain BadRequest, so the client and any
                    // ops process can see there IS a confirmed onward PNR needing attention.
                    return StatusCode(207, new
                    {
                        Status = "PartialSuccess",
                        Message = "Onward booking succeeded, but Return Booking Failed. Onward PNR is live and saved â€” do not retry the full booking. Contact ops if the return leg needs manual handling.",
                        OnwardBooking = normOnward,
                        ReturnBooking = normReturn,
                        SupplierResponse = ParseSupplierResponse(returnResult?.RawResponseJson)
                    });
                }

                // âœ… FIX: persist return booking too
                try
                {
                    await SaveToDbSafeAsync(
                        returnResult,
                        request.TokenId,
                        request.TraceId,
                        returnPayload.ResultIndex,
                        returnIsLcc,
                        true,
                        "Return",
                        requestJson: requestJson);
                }
                catch (Exception dbEx)
                {
                    Console.WriteLine("âš ï¸ Return DB Save Warning: " + dbEx.Message);
                }

                responseList.Add(new { Type = "Return", Data = normReturn });

                // =========================================================
                // FINAL SUCCESS
                // =========================================================
                return Ok(new
                {
                    Message = "Round-trip supplier operations completed. Non-LCC PNRs remain held until ConfirmTicket succeeds.",
                    Data = responseList
                });
            }
            catch (WebApi.Services.FlightWorkflowException ex)
            {
                return StatusCode(responseList.Count > 0 ? 207 : ex.StatusCode, new { Status = responseList.Count > 0 ? "PartialSuccess" : "Blocked", Message = ex.Message, CompletedLegs = responseList, TraceId = request.TraceId, ex.ExistingAttempt, Retryable = false, Action = "RetrieveExistingAttempt" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Round-trip flight booking failed: {ex.Message}");
                return StatusCode(responseList.Count > 0 ? 207 : 502, new { Status = responseList.Count > 0 ? "PartialSuccess" : "Unknown", CompletedLegs = responseList, TraceId = request.TraceId, Message = "Retrieve durable attempt status. Automatic reconciliation will verify uncertain supplier outcomes." });
            }
        }

        private async Task<IActionResult> BookSpecialReturnAsync(FlightBookRequest request)
        {
            var requestJson = SerializeRequestJson(request);
            var combinedResultIndex = FlightChangeAcceptance.SpecialReturnIndex(request);

            // TBO domestic special returns use OB,IB; international returns use one
            // combined ResultIndex for both segments. Preserve either supplier form.
            if (string.IsNullOrWhiteSpace(combinedResultIndex))
            {
                return BadRequest(new
                {
                    Status = "Failed",
                    Message = "SpecialReturn requires the original supplier ResultIndex."
                });
            }

            if (request.Passengers == null || request.Passengers.Count == 0)
                return BadRequest(new { Status = "Failed", Message = "At least one passenger is required." });
            if (request.Passengers.Count > 9)
                return BadRequest(new { Status = "Failed", Message = "Total passenger count cannot exceed 9." });

            try
            {
                var quote = await ExecuteFlightStageAsync(
                    "FareQuote",
                    request.TokenId,
                    request.TraceId,
                    combinedResultIndex,
                    null,
                    true,
                    () => _tbo.GetFareQuoteAsync(new FareQuoteRequest
                    {
                        TokenId = request.TokenId!,
                        TraceId = request.TraceId!,
                        ResultIndex = combinedResultIndex,
                        EndUserIp = request.EndUserIp
                    }),
                    SummarizeFareQuote,
                    operation: "GetFareQuote",
                    leg: "SpecialReturn",
                    requestJson: requestJson);

                if (FareQuoteFailure(quote) is { } quoteFailure) return quoteFailure;
                if (quote == null)
                    return StatusCode(502, new { Status = "Failed", Message = "No response received for SpecialReturn FareQuote." });
                if (quote.Error?.ErrorCode == 6 || quote.ErrorCode == 6)
                    return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = quote.Error?.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = GetSupplierResponse(quote) });
                if (quote.Error != null && quote.Error.ErrorCode != 0)
                    return BadRequest(new { Status = "Failed", ErrorCode = quote.Error.ErrorCode, Message = quote.Error.ErrorMessage, SupplierResponse = GetSupplierResponse(quote) });
                if (quote.Results?.FareBreakdown == null)
                    return BadRequest(new { Status = "Failed", Message = "SpecialReturn FareQuote did not contain FareBreakdown." });

                var identityErrors = ValidateFareQuoteIdentity(
                    quote,
                    request.TraceId!,
                    combinedResultIndex);
                if (identityErrors.Any())
                    return BadRequest(new { Status = "ValidationFailed", Message = "SpecialReturn FareQuote identity validation failed.", Errors = identityErrors, SupplierResponse = GetSupplierResponse(quote) });

                var results = quote.Results!;
                ApplyFareQuoteContext(request, quote);

                if (HasFareQuoteFlag(quote, "IsPriceChanged") && !FlightChangeAcceptance.Price(request))
                    return BadRequest(new { IsPriceChanged = true, UpdatedFare = results.Fare, Message = "SpecialReturn fare changed. Accept the updated fare before booking." });

                if ((HasFareQuoteFlag(quote, "IsTimeChanged") ||
                     !string.IsNullOrWhiteSpace(ReadFareQuoteText(quote, "FlightDetailChangeInfo"))) &&
                    !FlightChangeAcceptance.Schedule(request))
                {
                    return BadRequest(new
                    {
                        IsTimeChanged = true,
                        FlightDetailChangeInfo = ReadFareQuoteText(quote, "FlightDetailChangeInfo"),
                        Message = "SpecialReturn flight details changed. Confirm the updated itinerary before booking."
                    });
                }

                var validationErrors = FlightBookingValidator.ValidateRequest(
                    request,
                    quote,
                    results.IsLCC ? FlightBookingValidator.ValidationStage.Ticket : FlightBookingValidator.ValidationStage.Book);
                if (validationErrors.Any())
                {
                    RecordFlightValidationFailure(
                        request.TokenId,
                        request.TraceId,
                        combinedResultIndex,
                        results.IsLCC,
                        true,
                        "SpecialReturn passenger or booking validation failed.",
                        leg: "SpecialReturn",
                        validationErrors: validationErrors,
                        requestJson: requestJson);
                    return BadRequest(new { Status = "ValidationFailed", Message = "SpecialReturn booking request failed validation checks.", Errors = validationErrors });
                }

                if (!results.IsLCC)
                {
                    var duplicatePnr = await _bookingRepository.FindDuplicateBookingAsync(
                        BuildDuplicateCriteria(quote, request.Passengers),
                        HttpContext.RequestAborted);
                    if (!string.IsNullOrWhiteSpace(duplicatePnr) &&
                        await _workflow.CachedAttemptAsync(_runtime, "Book", request.TraceId, results.ResultIndex, requestJson) == null)
                        return Conflict(new { Status = "DuplicateBooking", Message = "Booking is already done for the same criteria within the last five days.", PNR = duplicatePnr });
                }

                List<FlightObject.Passenger> updatedPassengers;
                try
                {
                    updatedPassengers = GetUpdatedPaxList(
                        request.Passengers,
                        MapFareBreakdown(results.FareBreakdown),
                        results.Fare?.Currency ?? "INR",
                        results.Fare);
                    ApplyGstToLeadPassenger(updatedPassengers, request.GST);
                    ApplyQuotedPanPolicy(updatedPassengers, quote);
                }
                catch (InvalidOperationException ex)
                {
                    return BadRequest(new { Status = "Failed", Message = $"SpecialReturn fare mapping failed: {ex.Message}" });
                }

                var payload = new FlightBookingPayload
                {
                    ResultIndex = results.ResultIndex!,
                    Passengers = updatedPassengers,
                    TokenId = request.TokenId!,
                    TraceId = request.TraceId!,
                    EndUserIp = request.EndUserIp,
                    IsPriceChangedAccepted = FlightChangeAcceptance.Price(request),
                    GST = request.GST
                };

                await PrepareSsrAsync(updatedPassengers, quote, request.TokenId!, request.TraceId!, payload.ResultIndex);

                var bookingResult = await ExecuteFlightStageAsync(
                    results.IsLCC ? "Ticket" : "Book",
                    request.TokenId,
                    request.TraceId,
                    payload.ResultIndex,
                    results.IsLCC,
                    true,
                    () => results.IsLCC
                        ? _tbo.TicketAsync(payload)
                        : _tbo.BookAsync(payload),
                    SummarizeBookingResult,
                    operation: results.IsLCC ? "Ticket" : "Book",
                    leg: "SpecialReturn",
                    requestJson: requestJson);

                if (bookingResult == null)
                    return StatusCode(502, new { Status = "Failed", Message = "No response received from TBO SpecialReturn booking service." });
                if (bookingResult.StatusCode == 504)
                    return StatusCode(504, new { Status = "Timeout", Message = bookingResult.Message, Action = "Call GetBookingDetails before retrying." });
                if (bookingResult.ErrorCode == 6)
                    return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = bookingResult.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = ParseSupplierResponse(bookingResult.RawResponseJson) });
                if (bookingResult.IsPriceChanged && !FlightChangeAcceptance.Price(request))
                    return BadRequest(new { IsPriceChanged = true, Message = "SpecialReturn price changed during booking. Compare the updated fare and retry the same booking." });
                if (bookingResult.IsTimeChanged && !FlightChangeAcceptance.Schedule(request))
                    return BadRequest(new { IsTimeChanged = true, FlightDetailChangeInfo = bookingResult.FlightDetailChangeInfo, Message = "SpecialReturn flight details changed during booking." });

                var normalized = NormalizeTboResponse(bookingResult);
                if (!normalized.Success)
                    return BadRequest(new { Status = "Failed", Message = "SpecialReturn booking failed.", Data = normalized, SupplierResponse = ParseSupplierResponse(bookingResult.RawResponseJson) });

                await SaveToDbSafeAsync(
                    bookingResult,
                    request.TokenId,
                    request.TraceId,
                    payload.ResultIndex,
                    results.IsLCC,
                    true,
                    "SpecialReturn",
                    requestJson: requestJson);

                return Ok(new
                {
                    Status = "Success",
                    Message = "SpecialReturn booking successful",
                    PNR = normalized.PNR,
                    BookingId = normalized.BookingId,
                    ResultIndex = results.ResultIndex,
                    Data = normalized
                });
            }
            catch (WebApi.Services.FlightWorkflowException ex)
            {
                return StatusCode(ex.StatusCode, ex.ToResponse(request.TraceId));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SpecialReturn flight booking failed: {ex.Message}");
                return StatusCode(502, new { Status = "Failed", Message = ex.Message, FailureType = "TransportError", Action = "If a booking may have reached TBO, call SyncBooking/GetBookingDetails before retrying." });
            }
        }

}
