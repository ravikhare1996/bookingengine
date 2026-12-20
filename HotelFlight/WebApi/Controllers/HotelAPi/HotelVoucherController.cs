using Microsoft.AspNetCore.Mvc;
using WebApi.Models.HotelAPi;
using WebApi.Services;

namespace WebApi.Controllers.HotelAPi;

[ApiController]
[Route("api/hotel")]
public class HotelVoucherController : ControllerBase
{
    private readonly HotelVoucherService _service;
    public HotelVoucherController(HotelVoucherService service) => _service = service;

    [HttpPost("generate-voucher")]
    [HttpPost("/api/hotels/generate-voucher")]
    public async Task<IActionResult> GenerateVoucher([FromBody] GenerateVoucherRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _service.GenerateVoucherAsync(request, cancellationToken);
            if (string.Equals(response.HotelBookingStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                return Accepted(new { Message = "Booking is pending. Check booking detail before requesting the voucher again.", response.TraceId, response.BookingId });
            return Ok(response);
        }
        catch (System.ComponentModel.DataAnnotations.ValidationException ex)
        { return BadRequest(new { Message = ex.Message }); }
        catch (HotelPendingOperationException ex)
        {
            Response.Headers.RetryAfter = "120";
            return Accepted(new { Message = ex.Message, State = "PendingVerification", Retryable = false,
                Action = "CheckBookingStatus", ex.Lookup.BookingId, StatusUrl = "/api/hotel/booking-detail", RetryAfterSeconds = 120 });
        }
        catch (HotelVoucherRejectedException ex)
        {
            var problem = new ProblemDetails { Status = 422, Title = "TBO did not issue the voucher", Detail = ex.Message };
            problem.Extensions["responseStatus"] = ex.ResponseStatus;
            return new ObjectResult(problem) { StatusCode = 422 };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (OperationCanceledException) { return Problem(statusCode: 504, title: "Hotel voucher request timed out"); }
        catch (Exception ex) when (ex is HotelSupplierException or HttpRequestException or Newtonsoft.Json.JsonException)
        { return Problem(statusCode: 502, title: "Hotel voucher could not be generated"); }
    }
}
