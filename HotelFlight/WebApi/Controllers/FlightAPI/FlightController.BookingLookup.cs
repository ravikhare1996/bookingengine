using Microsoft.AspNetCore.Mvc;
using WebApi.Models.FlightAPI;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
    [HttpPost("SearchTickets")]
    public async Task<IActionResult> SearchTickets(
        [FromBody] FlightSearchRequestdatabase request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (request == null)
                return BadRequest("Invalid Request");

            var result = await _bookingRepository.SearchTicketsAsync(request, cancellationToken);
            if (result == null || result.Count == 0)
                return Ok(new { Status = "Success", Message = "No records found", Data = new List<object>() });

            return Ok(new { Status = "Success", Data = result });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Flight ticket lookup failed: {ex.Message}");
            return StatusCode(503, new { Status = "Error", Message = "Booking records are temporarily unavailable." });
        }
    }
}
