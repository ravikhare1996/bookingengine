using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelInvoiceController(IHotelInvoicePdfService pdfService, ILogger<HotelInvoiceController> logger) : ControllerBase
{
    [HttpPost("generate")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [RequestSizeLimit(1_048_576)]
    public IActionResult GenerateHotelInvoice([FromBody] HotelInvoiceData data)
    {
        HotelInvoiceNormalizer.Normalize(data);
        if (data.RoomBreakup?.Any(room => room is null) == true)
            ModelState.AddModelError("roomBreakup", "Room entries cannot be null.");
        if (string.IsNullOrWhiteSpace(data.Hotel?.Name))
            ModelState.AddModelError("hotel.name", "Hotel name is required.");
        if (string.IsNullOrWhiteSpace(data.PrimaryGuest?.Name))
            ModelState.AddModelError("primaryGuest.name", "Guest name is required.");
        if (data.BookingDetails is not null && (data.BookingDetails.Nights is null or < 1))
            ModelState.AddModelError("bookingDetails.nights", "Provide positive nights or valid check-in/check-out dates (yyyy-MM-dd). Check-out must be after check-in.");
        if (!ModelState.IsValid) return ValidationProblem(statusCode: StatusCodes.Status400BadRequest, modelStateDictionary: ModelState);

        Response.Headers.CacheControl = "no-store";
        try
        {
            var pdf = pdfService.GenerateHotelInvoicePdf(data);
            var reference = Regex.Replace(data.ReservationNo!, "[^a-zA-Z0-9_-]", "_");
            if (reference.Length > 80) reference = reference[..80];
            return File(pdf, "application/pdf", $"Hotel_Invoice_{reference}.pdf");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Hotel invoice PDF generation failed.");
            return Problem(statusCode: 500, title: "Unable to generate hotel invoice PDF.",
                detail: "Please try again. If the problem persists, contact support.");
        }
    }
}

