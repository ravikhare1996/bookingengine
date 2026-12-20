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
        [HttpPost("BookFlight")]
        [HttpPost("BookFlightMultiCity")]
        public async Task<IActionResult> BookFlight([FromBody] FlightBookRequest request)
        {
            if (request == null) return BadRequest(new { Message = "Request body is missing" });
            if (string.IsNullOrEmpty(request.TokenId)) return BadRequest(new { Message = "TokenId is missing" });
            if (string.IsNullOrEmpty(request.TraceId)) return BadRequest(new { Message = "TraceId is missing" });
            if (string.IsNullOrWhiteSpace(request.ResultIndex)) return BadRequest(new { Message = "ResultIndex is missing" });

            var requestJson = SerializeRequestJson(request);
            try
            {
                // =========================================================
                // STEP 1: GET LATEST FARE QUOTE
                // =========================================================
                var quoteRes = await ExecuteFlightStageAsync(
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

                    operation: "GetFareQuote",
                    requestJson: requestJson);

                if (FareQuoteFailure(quoteRes) is { } quoteFailure) return quoteFailure;
                if (quoteRes.Error?.ErrorCode == 6 || quoteRes.ErrorCode == 6)
                    return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = quoteRes.Error?.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = GetSupplierResponse(quoteRes) });

                if (quoteRes.Error != null && quoteRes.Error.ErrorCode != 0)
                {
                    return BadRequest(new
                    {
                        Status = "Failed",
                        ErrorCode = quoteRes.Error.ErrorCode,
                        Message = quoteRes.Error.ErrorMessage,
                        SupplierResponse = GetSupplierResponse(quoteRes)
                    });
                }

                var quoteResults = quoteRes.Results;
                if (quoteResults == null || quoteResults.FareBreakdown == null)
                {
                    return BadRequest(new { Message = "Fare Quote Failed. Price or flight status may have changed.", SupplierResponse = GetSupplierResponse(quoteRes) });
                }

                var identityErrors = ValidateFareQuoteIdentity(
                    quoteRes,
                    request.TraceId,
                    request.ResultIndex);
                if (identityErrors.Any())
                {
                    RecordFlightValidationFailure(
                        request.TokenId,
                        request.TraceId,
                        request.ResultIndex,
                        request.IsLCC,
                        false,
                        "FareQuote identity validation failed.",
                        validationErrors: identityErrors,
                        requestJson: requestJson);
                    return BadRequest(new
                    {
                        Status = "ValidationFailed",
                        Message = "FareQuote response identity does not match the booking session.",
                        Errors = identityErrors,
                        SupplierResponse = GetSupplierResponse(quoteRes)
                    });
                }

                var fareBreakdown = quoteResults.FareBreakdown;
                var quoteCurrency = quoteResults.Fare?.Currency ?? "INR";

                ApplyFareQuoteContext(request, quoteRes);

                // Handling Price Change Flag
                bool isPriceChanged = HasFareQuoteFlag(quoteRes, "IsPriceChanged");
                if (isPriceChanged && !FlightChangeAcceptance.Price(request))
                {
                    RecordFlightValidationFailure(request.TokenId, request.TraceId, request.ResultIndex, request.IsLCC, false, "Fare changed in FareQuote.", requestJson: requestJson);
                    return BadRequest(new
                    {
                        IsPriceChanged = true,
                        Message = "Flight price has changed. Please accept the updated fare to proceed.",
                        UpdatedFare = quoteResults.Fare,
                        SupplierResponse = GetSupplierResponse(quoteRes)
                    });
                }

                bool isTimeChanged = HasFareQuoteFlag(quoteRes, "IsTimeChanged") ||
                    !string.IsNullOrWhiteSpace(ReadFareQuoteText(quoteRes, "FlightDetailChangeInfo"));
                if (isTimeChanged && !FlightChangeAcceptance.Schedule(request))
                {
                    RecordFlightValidationFailure(request.TokenId, request.TraceId, request.ResultIndex, request.IsLCC, false, "Flight timing or details changed in FareQuote.", requestJson: requestJson);
                    return BadRequest(new
                    {
                        IsTimeChanged = true,
                        FlightDetailChangeInfo = ReadFareQuoteText(quoteRes, "FlightDetailChangeInfo"),
                        Message = "Flight timing/details changed. Refresh the fare quote and resubmit with updated flight details.",
                        SupplierResponse = GetSupplierResponse(quoteRes)
                    });
                }

                // =========================================================
                // STEP 3: SERVER-SIDE VALIDATION CHECK
                // =========================================================
                var validationErrors = FlightBookingValidator.ValidateRequest(
                    request,
                    quoteRes,
                    request.IsLCC ? FlightBookingValidator.ValidationStage.Ticket : FlightBookingValidator.ValidationStage.Book);
                if (validationErrors.Any())
                {
                    RecordFlightValidationFailure(request.TokenId, request.TraceId, request.ResultIndex, request.IsLCC, false, "Passenger or booking validation failed.", validationErrors: validationErrors, requestJson: requestJson);
                    return BadRequest(new
                    {
                        Status = "ValidationFailed",
                        Message = "Booking request failed validation checks.",
                        Errors = validationErrors
                    });
                }
                if (!request.IsLCC)
                {
                    var duplicatePnr = await _bookingRepository.FindDuplicateBookingAsync(
                        BuildDuplicateCriteria(quoteRes, request.Passengers),
                        HttpContext.RequestAborted);
                    if (!string.IsNullOrWhiteSpace(duplicatePnr) &&
                        await _workflow.CachedAttemptAsync(_runtime, "Book", request.TraceId, request.ResultIndex, requestJson) == null)
                    {
                        RecordFlightValidationFailure(request.TokenId, request.TraceId, request.ResultIndex, request.IsLCC, false, "Duplicate booking detected.", requestJson: requestJson);
                        return Conflict(new
                        {
                            Status = "DuplicateBooking",
                            Message = "Booking is already done for the same criteria within the last five days.",
                            PNR = duplicatePnr
                        });
                    }
                }

                // =========================================================
                // STEP 4: DIVIDE FARE PER PAX TYPE & MAP TO PASSENGERS
                // (Fixed: was flat-averaging total fare across all passengers
                //  regardless of PaxType; now divides per FareBreakdown entry
                //  as per TBO docs â€” Adult/Child/Infant fares differ.)
                // =========================================================
                if (!fareBreakdown.Any())
                {
                    return BadRequest(new { Message = "FareBreakdown missing from FareQuote response; cannot compute per-passenger fare." });
                }

                var mappedFareBreakdown = MapFareBreakdown(fareBreakdown);

                List<FlightObject.Passenger> updatedPassengers;
                try
                {
                    updatedPassengers = GetUpdatedPaxList(request.Passengers, mappedFareBreakdown, quoteCurrency, quoteResults.Fare);
                }
                catch (InvalidOperationException ex)
                {
                    // Thrown when a passenger's PaxType has no matching FareBreakdown entry
                    return BadRequest(new { Status = "Failed", Message = ex.Message, SupplierResponse = GetSupplierResponse(quoteRes) });
                }

                request.Passengers = updatedPassengers;
                ApplyQuotedPanPolicy(request.Passengers, quoteRes);
                ApplyGstToLeadPassenger(request.Passengers, request.GST);
                await PrepareSsrAsync(request.Passengers, quoteRes, request.TokenId!, request.TraceId!, quoteResults.ResultIndex ?? request.ResultIndex!);

                // =========================================================
                // STEP 5: EXECUTE TBO BOOKING / TICKET CALL
                // =========================================================
                var tboBookingPayload = new FlightBookingPayload
                {
                    ResultIndex = quoteResults.ResultIndex ?? request.ResultIndex,
                    Passengers = request.Passengers,
                    TokenId = request.TokenId,
                    TraceId = request.TraceId,
                    EndUserIp = request.EndUserIp,
                    IsPriceChangedAccepted = FlightChangeAcceptance.Price(request),
                    GST = request.GST
                };

                generaltbo.ReturnMessageDataset? result;
                var bookingStage = request.IsLCC ? "Ticket" : "Book";
                result = await ExecuteFlightStageAsync(
                    bookingStage,
                    request.TokenId,
                    request.TraceId,
                    tboBookingPayload.ResultIndex,
                    request.IsLCC,
                    false,
                    () => request.IsLCC
                        ? _tbo.TicketAsync(tboBookingPayload)
                        : _tbo.BookAsync(tboBookingPayload),
                    SummarizeBookingResult,
                    operation: request.IsLCC ? "Ticket" : "Book",
                    requestJson: requestJson);

                if (result == null)
                    return StatusCode(502, new
                    {
                        Status = "Failed",
                        Message = "No response received from TBO supplier service.",
                        TraceId = request.TraceId,
                        Action = "Call GetBookingDetails before retrying if the supplier request may have reached TBO."
                    });

                if (result.StatusCode == 504)
                    return StatusCode(504, new { Status = "Timeout", Message = result.Message, TraceId = result.TraceId ?? request.TraceId, SupplierResponse = ParseSupplierResponse(result.RawResponseJson), Action = "Call GetBookingDetails before retrying." });

                if (result.IsPriceChanged && !FlightChangeAcceptance.Price(request))
                {
                    return BadRequest(new
                    {
                        IsPriceChanged = true,
                        Message = "Price changed during Book. Compare the updated fare and resubmit the same booking request; do not create a new booking.",
                        UpdatedFare = result.Response,
                        SupplierResponse = ParseSupplierResponse(result.RawResponseJson)
                    });
                }

                if (result.IsTimeChanged && !FlightChangeAcceptance.Schedule(request))
                {
                    return BadRequest(new
                    {
                        IsTimeChanged = true,
                        FlightDetailChangeInfo = result.FlightDetailChangeInfo,
                        Message = "Flight timing/details changed during Book. Refresh and resubmit the updated itinerary.",
                        SupplierResponse = ParseSupplierResponse(result.RawResponseJson)
                    });
                }

                bool isSuccess = result.StatusCode == 1 && !string.IsNullOrEmpty(result.PNR);
                if (!isSuccess)
                {
                    var supplierResponse = ParseSupplierResponse(result.RawResponseJson);
                    bool hasParsedSupplierResponse = supplierResponse != null;
                    string failureMessage = !string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? result.ErrorMessage
                        : result.Message ?? "TBO booking request failed.";

                    if (result.ErrorCode == 6)
                        return Unauthorized(new
                        {
                            Status = "Failed",
                            ErrorCode = 6,
                            Message = failureMessage,
                            TraceId = result.TraceId ?? request.TraceId,
                            SupplierResponse = supplierResponse
                        });

                    var supplierStatus = hasParsedSupplierResponse || result.ErrorCode > 0 ? 400 : 502;
                    return StatusCode(supplierStatus, new
                    {
                        Status = "Failed",
                        Category = result.ErrorCode == 2 ? "SupplierTechnicalError" : "SupplierBookingFailure",
                        SupplierOperation = bookingStage,
                        Message = failureMessage,
                        ErrorCode = result.ErrorCode,
                        TraceId = result.TraceId ?? request.TraceId,
                        BookingState = "Unknown",
                        Retryable = false,
                        Action = "Check booking status before retrying. If unresolved, contact the supplier with TraceId and SupplierOperation.",
                        SupplierResponse = supplierResponse
                    });
                }

                // =========================================================
                // STEP 6: SAVE TO DATABASE
                // =========================================================
                try
                {
                    WebApi.Models.TboBookingDetail? bookingDetail = null;

                    if (result.Response is JObject jObj)
                        bookingDetail = jObj.ToObject<WebApi.Models.TboBookingDetail>();
                    else if (result.Response is WebApi.Models.TboBookingDetail directObj)
                        bookingDetail = directObj;
                    else if (result.Response != null)
                    {
                        string tempJson = JsonConvert.SerializeObject(result.Response);
                        bookingDetail = JsonConvert.DeserializeObject<WebApi.Models.TboBookingDetail>(tempJson);
                    }

                    if (bookingDetail != null && bookingDetail.FlightItinerary != null)
                    {
                        var rootToSave = new WebApi.Models.TboRootObject
                        {
                            Response = new WebApi.Models.TboMainResponse
                            {
                                Response = bookingDetail,
                                ResponseStatus = result.StatusCode
                            }
                        };

                        string rawJsonToSave = JsonConvert.SerializeObject(bookingDetail);
                        await _bookingRepository.SaveBookingAsync(
                            rootToSave,
                            rawJsonToSave,
                            CancellationToken.None);

                        RecordFlightStage(
                            "DatabaseSave",
                            "Success",
                            request.TokenId,
                            request.TraceId,
                            tboBookingPayload.ResultIndex,
                            request.IsLCC,
                            false,
                            0,
                            null,
                            "Booking details saved.",
                            result.PNR,
                            result.BookingId,
                            "SaveBooking",
                            requestJson: requestJson);
                    }
                }
                catch (Exception ex)
                {
                    RecordFlightStage(
                        "DatabaseSave",
                        "Failed",
                        request.TokenId,
                        request.TraceId,
                        tboBookingPayload.ResultIndex,
                        request.IsLCC,
                        false,
                        0,
                        null,
                        ex.Message,
                        result.PNR,
                        result.BookingId,
                        "SaveBooking",
                        requestJson: requestJson);
                    Console.WriteLine("DB Save Warning: " + ex.Message);
                }

                return Ok(new
                {
                    Success = true,
                    BookingState = request.IsLCC ? "PendingVerification" : "Held",
                    PNR = result.PNR,
                    StatusCode = result.StatusCode,
                    BookingId = result.BookingId,
                    TraceId = result.TraceId ?? request.TraceId,
                    IsLCC = request.IsLCC,
                    ResultIndex = tboBookingPayload.ResultIndex,
                    TicketFlow = request.IsLCC ? "LCC" : "NON_LCC",
                    NextAction = request.IsLCC ? "SyncBooking" : "ConfirmTicket",
                    Message = request.IsLCC
                        ? "LCC ticket request processed. Final ticket issuance is being verified."
                        : "Non-LCC booking successfully held. Call ConfirmTicket to issue the ticket.",
                    SupplierResponse = ParseSupplierResponse(result.RawResponseJson)
                });
            }
            catch (WebApi.Services.FlightWorkflowException ex)
            {
                return StatusCode(ex.StatusCode, ex.ToResponse(request.TraceId));
            }
            catch (Exception ex)
            {
                RecordFlightStage(
                    "BookingPipeline",
                    "Failed",
                    request?.TokenId,
                    request?.TraceId,
                    request?.ResultIndex,
                    request?.IsLCC,
                    false,
                    0,
                    null,
                    ex.Message,
                    operation: "BookFlight",
                    failureType: "ApplicationException",
                    failureReason: "Booking pipeline failed before a final supplier response was returned.",
                    requestJson: requestJson,
                    exception: ex);

                Console.WriteLine($"Flight booking failed: {ex}");
                return StatusCode(500, new
                {
                    Status = "Failed",
                    Message = "Booking processing failed before a final supplier response was returned.",
                    Details = ex.Message,
                    CorrelationId = HttpContext.TraceIdentifier
                });
            }
        }


        
        // ðŸ”¹ COUNTRY LIST
        
        // âœ… CITY LIST BY COUNTRY
}
