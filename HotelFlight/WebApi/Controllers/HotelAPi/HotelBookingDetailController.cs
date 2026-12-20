using Microsoft.AspNetCore.Mvc;
using WebApi.Models.HotelAPi;
using WebApi.Services;

namespace WebApi.Controllers.HotelAPi;

[ApiController]
[Route("api/hotel")]
public class HotelBookingDetailController : ControllerBase
{
    private readonly HotelBookingDetailService _service;
    public HotelBookingDetailController(HotelBookingDetailService service) => _service = service;

    [HttpPost("booking-detail")]
    [HttpPost("/api/hotels/booking-detail")]
    public async Task<IActionResult> GetDetail([FromBody] GetBookingDetailRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await _service.GetBookingDetailAsync(request, cancellationToken)); }
        catch (System.ComponentModel.DataAnnotations.ValidationException ex)
        { return BadRequest(new { Message = ex.Message }); }
        catch (HotelSupplierException ex)
        {
            var problem = new ProblemDetails { Status = 502, Title = "Hotel booking status could not be retrieved", Detail = ex.Message };
            problem.Extensions["supplierStatus"] = ex.SupplierStatus;
            problem.Extensions["errorCode"] = ex.SupplierStatus is 4 or 5 ? "HOTEL_SUPPLIER_AUTH_FAILED" : "HOTEL_BOOKING_DETAIL_FAILED";
            return new ObjectResult(problem) { StatusCode = 502 };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (OperationCanceledException) { return Problem(statusCode: 504, title: "Hotel booking-status request timed out"); }
        catch (Exception ex) when (ex is HotelSupplierException or HttpRequestException or Newtonsoft.Json.JsonException)
        { return Problem(statusCode: 502, title: "Hotel booking status could not be retrieved", detail: "Retry shortly before making another booking request."); }
    }
}
