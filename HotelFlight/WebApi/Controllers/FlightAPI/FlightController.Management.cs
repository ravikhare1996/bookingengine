using FlightObject;
using FlightWeberviceTbo;
using Microsoft.AspNetCore.Mvc;
using TBOFlight;
using WebApi.Models;
using WebApi.Models.FlightAPI;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
        [HttpPost("SyncBooking")]
        public async Task<IActionResult> SyncBooking([FromBody] GetBookingDetailsRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.TokenId))
                return BadRequest("Invalid Request");
            var requestJson = SerializeRequestJson(request);

            if (string.IsNullOrWhiteSpace(request.BookingId) &&
                string.IsNullOrWhiteSpace(request.PNR) &&
                string.IsNullOrWhiteSpace(request.TraceId))
                return BadRequest("BookingId, PNR or TraceId is required");

            if (!string.IsNullOrWhiteSpace(request.BookingId) &&
                (!int.TryParse(request.BookingId, out var parsedBookingId) || parsedBookingId <= 0))
                return BadRequest("BookingId must be a positive integer when supplied.");

            try
            {
                var tokenId = request.TokenId;
                var bookingId = request.BookingId;
                var pnr = request.PNR;
                BookingDetailsResponseRoot? bookingDetails =
                    await ExecuteFlightStageAsync(
                        "GetBookingDetails",
                        tokenId,
                        request.TraceId,
                        null,
                        null,
                        null,
                        () => _tbo.GetBookingDetailsAsync(
                            tokenId,
                            bookingId,
                            pnr,
                            request.TraceId,
                            request.FirstName,
                            request.LastName),
                        SummarizeBookingDetails,
                        operation: "SyncBooking",
                        requestJson: requestJson);

                if (BookingDetailsTransportFailure(bookingDetails) is { } transportFailure)
                    return transportFailure;

                if (bookingDetails?.Response?.Error?.ErrorCode == 6)
                    return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = bookingDetails.Response.Error.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = GetSupplierResponse(bookingDetails) });

                var bookingResponse = bookingDetails?.Response;
                var bookingData = bookingResponse?.ToBookingResult();
                var responseStatus = bookingResponse?.ResponseStatus is > 0
                    ? bookingResponse.ResponseStatus
                    : bookingData?.ResponseStatus ?? 0;

                if (responseStatus == 1 && bookingData != null)
                {
                    var data = bookingData;

                    // SAFETY CHECK: If FlightItinerary is missing, we cannot map details
                    if (data.FlightItinerary == null)
                    {
                        return BadRequest(new { Status = "Failed", Message = "FlightItinerary is null in API response.", SupplierResponse = GetSupplierResponse(bookingDetails) });
                    }

                    // 3. Map to your Repository Model
                    var mappedData = WebApi.Services.FlightBookingProjection.FromSupplier(data);

                    // 4. Update Database
                    string rawJson = Newtonsoft.Json.JsonConvert.SerializeObject(bookingDetails);

                    await _bookingRepository.SaveBookingAsync(new WebApi.Models.TboRootObject
                    {
                        Response = new WebApi.Models.TboMainResponse { ResponseStatus = 1, Response = mappedData }
                    }, rawJson, CancellationToken.None);

                    await _bookingRepository.UpdateBookingWithTicketAsync(
                        mappedData,
                        rawJson,
                        CancellationToken.None);

                    await _workflow.SynchronizeVerifiedBookingAsync(_runtime, data, rawJson);

                    return Ok(new { Status = "Success", BookingState = WebApi.Services.FlightTicketState.Resolve(data), Message = "Booking details synchronized.", Data = data, SupplierResponse = GetSupplierResponse(bookingDetails) });
                }
                else
                {
                    var message = bookingDetails?.Response?.Error?.ErrorMessage
                        ?? "Unknown Error or Null Response";
                    if (message.Contains("under process", StringComparison.OrdinalIgnoreCase))
                    {
                        return StatusCode(202, new
                        {
                            Status = "InProgress",
                            Message = message,
                            RetryAfterSeconds = 10,
                            Action = "Call SyncBooking again with the same TokenId and TraceId/PNR/BookingId."
                        });
                    }

                    return BadRequest(new { Status = "Failed", Message = message, SupplierResponse = GetSupplierResponse(bookingDetails) });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(503, new { Status = "Error", Message = "Booking synchronization is unavailable.", CorrelationId = HttpContext.TraceIdentifier });
            }
        }
        private static IActionResult? BookingDetailsTransportFailure(BookingDetailsResponseRoot? response)
        {
            if (response?.TimedOut == true)
                return new ObjectResult(new { Status = "PendingVerification", BookingState = "PendingVerification",
                    Message = "Supplier booking-details lookup timed out. Ticket issuance is not confirmed by this lookup.",
                    RetryAfterSeconds = 10, Retryable = false,
                    Action = "Repeat SyncBooking with the same PNR/BookingId. Do not repeat Book or Ticket." }) { StatusCode = 202 };
            if (response == null || !string.IsNullOrWhiteSpace(response.TransportError))
                return new ObjectResult(new { Status = "PendingVerification", BookingState = "PendingVerification",
                    Message = "Supplier booking details are temporarily unavailable.", Retryable = false,
                    Action = "Repeat SyncBooking with the same PNR/BookingId. Do not repeat Book or Ticket." }) { StatusCode = 502 };
            return null;
        }

        // FlightController.cs ke andar paste karein

        [HttpPost("CancelHoldBooking")]
        public async Task<IActionResult> CancelHoldBooking([FromBody] ReleasePnrRequest request)
        {
            // 1. Validations
            if (request == null) return BadRequest("Request body is missing");
            if (string.IsNullOrEmpty(request.TokenId)) return BadRequest("TokenId is missing");
            if (request.BookingId <= 0) return BadRequest("BookingId must be a positive integer");
            if (request.BookingId <= 0) return BadRequest("Invalid BookingId");
            if (string.IsNullOrWhiteSpace(request.Source)) return BadRequest("Source is missing");

            try
            {
                // 2. Call TBO API
                var result = await _tbo.ReleasePnrAsync(request.TokenId, request.BookingId, request.Source);

                if (result?.Response?.Error?.ErrorCode == 6)
                    return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = result.Response.Error.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = GetSupplierResponse(result) });

                // 3. Check Response
                if (result != null && result.Response != null)
                {
                    // ResponseStatus 1 means Success
                    if (result.Response.ResponseStatus == 1)
                    {
                        // ✅ Database Update Logic (Cancel Status Update karo)
                        try
                        {
                            // Status 4 maan lete hain 'Cancelled' ke liye
                            await _bookingRepository.UpdateBookingStatusAsync(
                                request.BookingId,
                                4,
                                HttpContext.RequestAborted);
                            Console.WriteLine($"Booking {request.BookingId} Cancelled in DB.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("DB Update Error: " + ex.Message);
                        }

                        return Ok(new
                        {
                            Status = "Success",
                            Message = "Booking Released/Cancelled Successfully",
                            TraceId = result.Response.TraceId,
                            SupplierResponse = GetSupplierResponse(result)
                        });
                    }
                    else
                    {
                        // API Error Handling
                        return BadRequest(new
                        {
                            Status = "Failed",
                            Message = result.Response.Error?.ErrorMessage ?? "Cancellation Failed",
                            ErrorCode = result.Response.Error?.ErrorCode,
                            SupplierResponse = GetSupplierResponse(result)
                        });
                    }
                }
                else
                {
                    return StatusCode(502, "Null Response from TBO API");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Error", Message = ex.Message });
            }
        }
        // FlightController.cs

        [HttpPost("SendChangeRequest")]
        public async Task<IActionResult> SendChangeRequest([FromBody] SendChangeRequest request)
        {
            if (request == null) return BadRequest("Request body is missing");
            if (string.IsNullOrEmpty(request.TokenId)) return BadRequest("TokenId is missing");
            if (request.BookingId <= 0) return BadRequest("BookingId must be a positive integer");
            if (request.RequestType is < 1 or > 3) return BadRequest("RequestType must be 1 (full cancellation), 2 (partial cancellation) or 3 (reissue)");
            if (request.CancellationType is < 1 or > 3) return BadRequest("CancellationType must be 1, 2 or 3");
            if (request.RequestType == 2 && (request.Sectors == null || request.Sectors.Count == 0)) return BadRequest("Sectors are mandatory for partial cancellation");

            try
            {
                // 1. Call API
                var result = await _tbo.SendChangeRequestAsync(request);

                if (result?.Response?.Error?.ErrorCode == 6)
                    return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = result.Response.Error.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = GetSupplierResponse(result) });

                // 2. Check Response
                if (result != null && result.Response != null)
                {
                    if (result.Response.ResponseStatus == 1) // Success
                    {
                        // ✅ Database Update
                        // Status 5 = "Cancellation Requested" (Ye code aap apne hisab se decide kar lena)
                        try
                        {
                            await _bookingRepository.UpdateBookingStatusAsync(
                                request.BookingId,
                                5,
                                HttpContext.RequestAborted);

                            // TODO: Agar aapke paas ChangeRequestId store karne ka column hai, to wo bhi update karein
                            // long crId = result.Response.TicketCRInfo.ChangeRequestId;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("DB Update Error: " + ex.Message);
                        }

                        return Ok(new
                        {
                            Status = "Success",
                            Message = "Change Request Sent Successfully",
                            ChangeRequestId = result.Response.TicketCRInfo.FirstOrDefault()?.ChangeRequestId,
                            CRStatus = result.Response.TicketCRInfo.FirstOrDefault()?.Status,
                            SupplierResponse = GetSupplierResponse(result)
                        });
                    }
                    else
                    {
                        // API Error
                        return BadRequest(new
                        {
                            Status = "Failed",
                            Message = result.Response.Error?.ErrorMessage ?? "Change Request Failed",
                            ErrorCode = result.Response.Error?.ErrorCode,
                            SupplierResponse = GetSupplierResponse(result)
                        });
                    }
                }
                else
                {
                    return StatusCode(502, "Null Response from TBO API");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Error", Message = ex.Message });
            }
        }
        // FlightController.cs

        [HttpPost("CheckCancellationStatus")]
        public async Task<IActionResult> CheckCancellationStatus([FromBody] GetChangeRequestStatusRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.TokenId) || request.ChangeRequestId <= 0)
                return BadRequest("Invalid Request Data");

            try
            {
                // 1. Call API
                var result = await _tbo.GetChangeRequestStatusAsync(request.TokenId, request.ChangeRequestId);

                if (result?.Response?.Error?.ErrorCode == 6)
                    return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = result.Response.Error.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = GetSupplierResponse(result) });

                // 2. Check API Success
                if (result != null && result.Response != null)
                {
                    if (result.Response.ResponseStatus == 1) // API call success
                    {
                        int crStatus = result.Response.ChangeRequestStatus;
                        string statusMessage = "Pending";

                        // --- 3. DB Update Logic based on Status ---
                        try
                        {
                            // Case: Completed (Refund Processed)
                            if (crStatus == 4)
                            {
                                if (request.BookingId is > 0)
                                    await _bookingRepository.UpdateBookingStatusAsync(request.BookingId.Value, 4, HttpContext.RequestAborted);
                                // DB Status: 6 = Refunded/Cancelled (Apne Enum ke hisab se set karo)
                                // TODO: Aap yahan RefundAmount bhi save kar sakte ho agar DB me column hai
                                // _bookingRepository.UpdateRefundDetails(result.Response.RefundedAmount);

                                // Filhal hum Status update kar rahe hain
                                // Note: Hum BookingId pass nahi kar rahe request me, 
                                // isliye DB me ChangeRequestId se Booking dhundni padegi ya Request me BookingId bhi lo.
                                // Assuming frontend sends BookingId separately or you look it up.

                                statusMessage = "Cancellation Completed & Refund Processed";
                                Console.WriteLine($"✅ Refund Approved: {result.Response.RefundedAmount}");
                            }
                            // Case: Rejected
                            else if (crStatus == 5)
                            {
                                if (request.BookingId is > 0)
                                    await _bookingRepository.UpdateBookingStatusAsync(request.BookingId.Value, 2, HttpContext.RequestAborted);
                                // DB Status: 2 = Confirmed (Wapas revert kar do)
                                statusMessage = "Cancellation Rejected by Airline";
                            }
                            // Case: Processing
                            else
                            {
                                statusMessage = "Cancellation Request is still Processing";
                            }
                        }
                        catch (Exception dbEx)
                        {
                            Console.WriteLine("DB Update Error: " + dbEx.Message);
                        }

                        // Return Full Response to Frontend
                        return Ok(new
                        {
                            Status = "Success",
                            Message = statusMessage,
                            Data = result.Response,
                            SupplierResponse = GetSupplierResponse(result)
                        });
                    }
                    else
                    {
                        return BadRequest(new
                        {
                            Status = "Failed",
                            Message = result.Response.Error?.ErrorMessage ?? "Failed to fetch status",
                            ErrorCode = result.Response.Error?.ErrorCode,
                            SupplierResponse = GetSupplierResponse(result)
                        });
                    }
                }
                else
                {
                    return StatusCode(502, "Null Response from TBO API");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Error", Message = ex.Message });
            }
        }

        // FlightController.cs

        [HttpPost("GetCancellationCharges")]
        public async Task<IActionResult> GetCancellationCharges([FromBody] GetCancellationChargesRequest request)
        {
            // 1. Basic Validation
            if (request == null || string.IsNullOrEmpty(request.TokenId) || request.BookingId <= 0)
                return BadRequest("Invalid Request Data");

            try
            {
                // 2. Call API
                // Default RequestType = 1 (Full Cancellation) agar frontend se nahi aaya
                int reqType = request.RequestType > 0 ? request.RequestType : 1;

                var result = await _tbo.GetCancellationChargesAsync(request.TokenId, request.BookingId, reqType);

                if (result?.Response?.Error?.ErrorCode == 6)
                    return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = result.Response.Error.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = GetSupplierResponse(result) });

                // 3. Check Success
                if (result != null && result.Response != null)
                {
                    if (result.Response.ResponseStatus == 1) // Success
                    {
                        return Ok(new
                        {
                            Status = "Success",
                            Message = "Charges Fetched Successfully",
                            Data = new
                            {
                                RefundAmount = result.Response.RefundAmount,
                                CancellationCharge = result.Response.CancellationCharge,
                                ServiceTaxOnRAF = result.Response.ServiceTaxOnRAF,
                                Currency = result.Response.Currency,
                                Remarks = result.Response.Remarks
                            },
                            SupplierResponse = GetSupplierResponse(result)
                        });
                    }
                    else
                    {
                        return BadRequest(new
                        {
                            Status = "Failed",
                            Message = result.Response.Error?.ErrorMessage ?? "Unable to fetch charges",
                            ErrorCode = result.Response.Error?.ErrorCode,
                            SupplierResponse = GetSupplierResponse(result)
                        });
                    }
                }
                else
                {
                    return StatusCode(502, "Null Response from TBO API");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Error", Message = ex.Message });
            }
        }

}
