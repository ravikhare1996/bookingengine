using Microsoft.AspNetCore.Mvc;
using WebApi.Models.HotelAPi;
using WebApi.Services;
namespace WebApi.Controllers.HotelAPi;

[ApiController]
[Route("api/hotel")]
public class HotelPreBookController : ControllerBase
{
    private readonly HotelPreBookService _service;
    private readonly ILogger<HotelPreBookController> _logger;
    public HotelPreBookController(HotelPreBookService service, ILogger<HotelPreBookController> logger)
    { _service = service; _logger = logger; }

    [HttpPost("prebook")]
    [HttpPost("/api/hotels/prebook")]
    public async Task<IActionResult> PreBook([FromBody] PreBookRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await _service.PreBookAsync(request, cancellationToken)); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (OperationCanceledException)
        { return Problem(statusCode: 504, title: "Hotel price verification timed out", detail: "Retry before continuing."); }
        catch (Exception ex) when (ex is HotelPreBookException or HttpRequestException or Newtonsoft.Json.JsonException)
        {
            // Never log booking codes, authentication headers, or supplier payloads.
            var failure = ex as HotelPreBookException;
            var errorCode = failure?.ErrorCode ?? (ex is Newtonsoft.Json.JsonException
                ? "HOTEL_PREBOOK_INVALID_RESPONSE" : "HOTEL_PREBOOK_NETWORK_ERROR");
            _logger.LogWarning("Hotel PreBook failed: {ErrorCode}; supplier status {Status}; HTTP {HttpStatus}; reason {Reason}; supplier description {Description}; trace {TraceId}",
                errorCode, failure?.SupplierStatus, failure?.SupplierHttpStatus,
                failure?.Message ?? "Supplier response could not be read or reached.", failure?.SupplierDescription,
                System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier);
            var problem = new ProblemDetails
            {
                Status = 502, Title = "Hotel offer could not be verified",
                Detail = failure?.Message ?? (ex is Newtonsoft.Json.JsonException
                    ? "Supplier returned an unexpected PreBook response format. Check the backend integration."
                    : "Could not reach the hotel supplier. Retry price verification before booking.")
            };
            problem.Extensions["errorCode"] = errorCode;
            problem.Extensions["stage"] = "PreBook";
            problem.Extensions["supplierStatus"] = failure?.SupplierStatus;
            problem.Extensions["supplierHttpStatus"] = failure?.SupplierHttpStatus;
            problem.Extensions["traceId"] = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return new ObjectResult(problem) { StatusCode = problem.Status };
        }
    }
}
