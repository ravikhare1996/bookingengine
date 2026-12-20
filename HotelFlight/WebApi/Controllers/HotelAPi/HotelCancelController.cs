using Microsoft.AspNetCore.Mvc;
using WebApi.Models.HotelAPi;
using WebApi.Services;

namespace WebApi.Controllers.HotelAPi;

[ApiController]
[Route("api/hotel")]
public class HotelCancelController : ControllerBase
{
    private readonly HotelCancelService _service;
    public HotelCancelController(HotelCancelService service) => _service = service;

    [HttpPost("cancel")]
    [HttpPost("/api/hotels/cancel")]
    public async Task<IActionResult> CancelHotel([FromBody] SendChangeRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _service.CancelHotelAsync(request, cancellationToken);
            if (response.ReconciledBooking != null)
                return Ok(new { State = "Cancelled", Booking = response.ReconciledBooking, Reconciled = true });
            var result = response.HotelChangeRequestResult;
            if (result == null || result.ResponseStatus != 1)
                return BadRequest(new { Message = result?.Error?.ErrorMessage ?? "Cancellation request was rejected." });
            return Accepted(new { result.ChangeRequestId, result.ChangeRequestStatus, result.TraceId });
        }
        catch (System.ComponentModel.DataAnnotations.ValidationException ex)
        { return BadRequest(new { Message = ex.Message }); }
        catch (HotelPendingOperationException ex)
        {
            Response.Headers.RetryAfter = "120";
            return Accepted(new { Message = ex.Message, State = "PendingVerification", Retryable = false,
                Action = "CheckBookingStatus", ex.Lookup.BookingId, StatusUrl = "/api/hotel/booking-detail",
                RetryAfterSeconds = 120, Booking = ex.Booking, EscalationEmail = "ops@tbo.com" });
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (OperationCanceledException) { return Problem(statusCode: 504, title: "Hotel cancellation timed out"); }
        catch (Exception ex) when (ex is HotelSupplierException or HttpRequestException or Newtonsoft.Json.JsonException)
        { return Problem(statusCode: 502, title: "Hotel cancellation could not be submitted"); }
    }

    [HttpPost("cancel/status")]
    [HttpPost("/api/hotels/cancel/status")]
    public async Task<IActionResult> GetCancelStatus([FromBody] GetChangeRequestStatusRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await _service.GetChangeRequestStatusAsync(request, cancellationToken)); }
        catch (System.ComponentModel.DataAnnotations.ValidationException ex)
        { return BadRequest(new { Message = ex.Message }); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (OperationCanceledException) { return Problem(statusCode: 504, title: "Hotel cancellation-status request timed out"); }
        catch (Exception ex) when (ex is HotelSupplierException or HttpRequestException or Newtonsoft.Json.JsonException)
        { return Problem(statusCode: 502, title: "Hotel cancellation status could not be retrieved"); }
    }
}
