using Microsoft.AspNetCore.Mvc;
using WebApi.Common;

namespace WebApi.Controllers.FlightAPI
{
    // Controller
    [Route("api/[controller]")]
    [ApiController]
    public class ETicketController(WebApi.Services.FlightRuntime runtime, WebApi.Services.FlightWorkflowStore store,
        Microsoft.Extensions.Options.IOptions<WebApi.Services.FlightTicketPdfOptions> branding) : ControllerBase
    {
        [HttpGet("eticket")]
        public async Task<IActionResult> GetETicket([FromQuery] long attemptId)
        {
            if (attemptId <= 0) return BadRequest(new { Message = "A verified booking attemptId is required." });
            await using var connection = await store.OpenAsync(HttpContext.RequestAborted);
            await using var command = WebApi.Services.FlightWorkflowStore.Command(connection,
                "SELECT ResponseProtected FROM dbo.FlightSupplierAttempts WHERE Id=@id AND (OwnerId=@owner OR @owner='' OR @isAdmin=1) AND State IN (N'Ticketed', N'Confirmed')",
                ("@id", attemptId), ("@owner", runtime.Owner ?? ""), ("@isAdmin", runtime.IsAdmin ? 1 : 0));
            if (await command.ExecuteScalarAsync(HttpContext.RequestAborted) is not string protectedResponse)
                return NotFound(new { Message = "Verified issued ticket not found for this booking." });

            string rawJson;
            try
            {
                var trimmed = protectedResponse.TrimStart();
                rawJson = trimmed.StartsWith("{") || trimmed.StartsWith("[")
                    ? protectedResponse
                    : store.Unprotect(protectedResponse);
            }
            catch
            {
                rawJson = protectedResponse;
            }

            var snapshot = Newtonsoft.Json.JsonConvert.DeserializeObject<WebApi.Models.FlightAPI.BookingDetailsResponseRoot>(rawJson);
            var booking = snapshot?.Response?.ToBookingResult();
            if (booking == null)
            {
                try { booking = Newtonsoft.Json.JsonConvert.DeserializeObject<WebApi.Models.FlightAPI.BookingDetailResult>(rawJson); } catch { }
            }

            if (booking == null)
                return Conflict(new { Message = "Booking details could not be parsed." });

            var resolvedState = WebApi.Services.FlightTicketState.Resolve(booking);
            if (resolvedState != "Ticketed")
                return Conflict(new { Message = "Final ticket details require supplier verification." });

            var pdfBytes = WebApi.Services.FlightIssuedTicketPdf.Generate(booking, branding.Value, runtime.Environment == "Test");
            var pnr = booking.PNR ?? booking.FlightItinerary?.PNR ?? attemptId.ToString();
            return File(pdfBytes, "application/pdf", $"Ticket_{pnr}.pdf");
        }
    }
}
