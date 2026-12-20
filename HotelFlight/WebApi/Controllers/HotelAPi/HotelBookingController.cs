using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WebApi.Models.HotelAPi;
using WebApi.Services;

namespace WebApi.Controllers.HotelAPi;

[ApiController]
[Route("api/hotel")]
public class HotelBookingController : ControllerBase
{
    private readonly HotelBookingService _service;
    private readonly ILogger<HotelBookingController> _logger;

    public HotelBookingController(HotelBookingService service, ILogger<HotelBookingController> logger)
    { _service = service; _logger = logger; }

    [HttpPost("book")]
    [HttpPost("/api/hotels/book")]
    public async Task<IActionResult> Book([FromBody] HotelBookRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _service.BookHotelAsync(request, cancellationToken);
            if (response.Status == BookingStatus.BookFailed)
                return UnprocessableEntity(new { Message = "The supplier verified that this booking failed.",
                    State = "BookFailed", Retryable = false, Action = "FreshSearch", response.BookingId, response.TraceId });
            if (response.Status == BookingStatus.VerifyPrice || response.IsPriceChanged || response.IsCancellationPolicyChanged)
                return Conflict(new
                {
                    Message = "Price or cancellation policy changed. Verify the updated offer before booking.",
                    response.TotalFare,
                    response.TotalTax,
                    response.Currency,
                    response.CancelPolicies,
                    response.LastCancellationDate,
                    response.LastCancellationDeadline,
                    response.LastVoucherDate,
                    // Keep the existing property for clients that already read it.
                    NewNetAmount = response.NetAmount,
                    response.IsPriceChanged,
                    response.IsCancellationPolicyChanged
                });
            return Ok(response);
        }
        catch (HotelDuplicateBookingException ex)
        { return Conflict(new { Message = ex.Message, Retryable = false, Action = ex.BookingId > 0 || !string.IsNullOrWhiteSpace(ex.TraceId) ? "RetrieveExistingAttempt" : "ContactSupport",
            ex.AttemptId, ex.BookingId, ex.TraceId, StatusUrl = "/api/hotel/booking-detail" }); }
        catch (HotelPendingOperationException ex)
        {
            Response.Headers.RetryAfter = "120";
            return Accepted(new { Message = ex.Message, State = "PendingVerification", Retryable = false,
                Action = ex.Lookup.BookingId > 0 || !string.IsNullOrWhiteSpace(ex.Lookup.TraceId) ? "CheckBookingStatus" : "ContactSupport",
                EscalationEmail = "ops@tbo.com", ex.AttemptId, ex.Lookup.BookingId, ex.Lookup.TraceId,
                StatusUrl = "/api/hotel/booking-detail", RetryAfterSeconds = 120, Booking = ex.Booking });
        }
        catch (ValidationException ex)
        { return BadRequest(new { Message = "Invalid hotel booking request.", Detail = ex.Message }); }
        catch (HotelPriceChangedException ex)
        { return Conflict(new { Message = ex.Message, NewNetAmount = ex.VerifiedAmount, Currency = ex.Currency, IsPriceChanged = true }); }
        catch (HotelPreBookException ex)
        {
            var traceId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            _logger.LogWarning("Hotel booking stopped at PreBook: {ErrorCode}; supplier {Status}; HTTP {HttpStatus}; description {Description}; trace {TraceId}",
                ex.ErrorCode, ex.SupplierStatus, ex.SupplierHttpStatus, ex.SupplierDescription, traceId);
            var problem = new ProblemDetails { Status = 502, Title = "Hotel offer could not be verified", Detail = ex.Message };
            problem.Extensions["errorCode"] = ex.ErrorCode;
            problem.Extensions["stage"] = "PreBook";
            problem.Extensions["supplierStatus"] = ex.SupplierStatus;
            problem.Extensions["supplierHttpStatus"] = ex.SupplierHttpStatus;
            problem.Extensions["traceId"] = traceId;
            return new ObjectResult(problem) { StatusCode = problem.Status };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (OperationCanceledException)
        { return Problem(statusCode: 504, title: "Hotel booking timed out", detail: "Check booking status before retrying."); }
        catch (Exception ex) when (ex is HotelPreBookException or HotelSupplierException or HttpRequestException or Newtonsoft.Json.JsonException)
        {
            _logger.LogWarning("Hotel booking failed: {Type}; supplier status {Status}", ex.GetType().Name,
                (ex as HotelSupplierException)?.SupplierStatus ?? (ex as HotelPreBookException)?.SupplierStatus);
            return Problem(statusCode: 502, title: "Hotel booking could not be completed",
                detail: "Verify the offer or check booking status before retrying.");
        }
    }
}
