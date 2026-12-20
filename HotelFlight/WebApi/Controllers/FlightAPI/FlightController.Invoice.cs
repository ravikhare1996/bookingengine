using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
    [HttpGet("download/{pnr}")]
    public async Task<IActionResult> DownloadInvoice(string? pnr)
    {
        if (string.IsNullOrWhiteSpace(pnr))
            return BadRequest("PNR is required.");

        var invoiceData = await _bookingRepository.GetInvoiceDataByPnrAsync(pnr, HttpContext.RequestAborted);
        if (invoiceData == null)
            return NotFound($"No booking found for PNR: {pnr}");

        var pdfBytes = _pdfService.GenerateProformaPdf(invoiceData);
        return File(pdfBytes, "application/pdf", $"Invoice_{pnr}.pdf");
    }
}
