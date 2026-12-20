using PdfSharp.Fonts;
using PdfSharp.Pdf.IO;
using WebApi.Models;
using WebApi.Services;
using WebApi.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

GlobalFontSettings.FontResolver = new CustomFontResolver();
void Check(bool ok, string text) { if (!ok) throw new Exception(text); Console.WriteLine("PASS: " + text); }
var data = new HotelInvoiceData {
    ReservationNo = "RES/123", InvoiceNumber = "INV-123", BookingDate = "2026-10-03",
    Hotel = new() { Name = "Sample Hotel", Address = "123 Example Road, New Delhi", Email = "hotel@example.com" },
    PrimaryGuest = new() { Name = "Sample Guest", Email = "guest@example.com" },
    BookingDetails = new() { CheckInDate = "2026-10-10", CheckOutDate = "2026-10-12", Nights = 2, RoomSummary = "Deluxe x 1", PaxSummary = "2 adults" },
    RoomBreakup = [new() { RoomType = "Deluxe", RoomName = "Room 1", RoomRate = 4000, Tax = 720, AmountInclTax = 4720, Payments = 4720 }],
    Totals = new() { TotalRoomPriceExclTax = 4000, TotalTax = 720, TotalAmountInclTax = 4720, TotalPaidAmount = 4720 },
    CancellationPolicy = "Free cancellation until 2026-10-08. Later cancellation charges apply.", FooterText = "Thank you for your booking."
};
Directory.CreateDirectory("tmp/pdfs");
File.WriteAllText("tmp/pdfs/hotel-invoice-request.json", JsonSerializer.Serialize(data, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true }));
var service = new HotelInvoicePdfService();
var pdf = service.GenerateHotelInvoicePdf(data);
File.WriteAllBytes("tmp/pdfs/hotel-invoice.pdf", pdf);
Check(System.Text.Encoding.ASCII.GetString(pdf, 0, 5) == "%PDF-", "valid PDF signature");
using (var doc = PdfReader.Open(new MemoryStream(pdf), PdfDocumentOpenMode.Import)) Check(doc.PageCount == 1, "normal invoice fits one page");
var controller = new HotelInvoiceController(service, NullLogger<HotelInvoiceController>.Instance) { ControllerContext = new() { HttpContext = new DefaultHttpContext() } };
var result = controller.GenerateHotelInvoice(data) as FileContentResult;
Check(result?.ContentType == "application/pdf" && result.FileDownloadName == "Hotel_Invoice_RES_123.pdf", "PDF attachment and safe filename");
Check(controller.Response.Headers.CacheControl == "no-store", "invoice is not cached");
var invalid = new HotelInvoiceData();
Check(!Validator.TryValidateObject(invalid, new ValidationContext(invalid), new List<ValidationResult>(), true), "missing required invoice fields rejected");
data.RoomBreakup = Enumerable.Range(1, 60).Select(i => new RoomPriceDetail { RoomType = "Long room description " + new string('W', 180), RoomName = $"Room {i}", RoomRate = 100 }).ToList();
data.CancellationPolicy = string.Join("\n", Enumerable.Repeat("Cancellation terms " + new string('x', 150), 40));
var large = service.GenerateHotelInvoicePdf(data);
File.WriteAllBytes("tmp/pdfs/hotel-invoice-multipage.pdf", large);
using (var doc = PdfReader.Open(new MemoryStream(large), PdfDocumentOpenMode.Import)) Check(doc.PageCount > 3, "large invoices paginate without layout errors");
data.RoomBreakup = [null!];
Check(controller.GenerateHotelInvoice(data) is ObjectResult { Value: ValidationProblemDetails { Status: 400 } }, "null room rejected");



var partial = JsonSerializer.Deserialize<HotelInvoiceData>("""
{"reservationNo":"PARTIAL-1","hotel":{"name":"Sample Hotel"},"primaryGuest":{"name":"Guest"},"bookingDetails":{"checkInDate":"2026-10-10","checkOutDate":"2026-10-12"},"roomBreakup":[{"roomRate":4000,"tax":720}]}
""", new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
var partialController = new HotelInvoiceController(service, NullLogger<HotelInvoiceController>.Instance) { ControllerContext = new() { HttpContext = new DefaultHttpContext() } };
Check(partialController.GenerateHotelInvoice(partial) is FileContentResult, "partial payload generates PDF without optional fields");
Check(partial.BookingDetails!.Nights == 2 && partial.RoomBreakup![0].AmountInclTax == 4720 && partial.Totals!.TotalAmountInclTax == 4720, "dates and known prices derive nights and totals");
Check(partial.Totals!.TotalPaidAmount is null && partial.Totals.Refund is null && partial.Totals.PayAtHotel is null, "unknown payment information is not fabricated");
partial.RoomBreakup![0].AmountInclTax = 0;
partial.Totals.TotalAmountInclTax = 0;
HotelInvoiceNormalizer.Normalize(partial);
Check(partial.Totals.TotalAmountInclTax == 0 && partial.RoomBreakup[0].AmountInclTax == 0, "explicit zero amounts preserved");
partial.BookingDetails.Nights = null;
partial.BookingDetails.CheckOutDate = "2026-10-09";
Check(partialController.GenerateHotelInvoice(partial) is ObjectResult { Value: ValidationProblemDetails { Status: 400 } }, "reversed stay dates rejected");

foreach (var dates in new[] {
    ("10/20/2026 00:00:00", "10/21/2026 00:00:00", "2026-10-20"),
    ("2026-10-20T00:00:00", "2026-10-21T00:00:00", "2026-10-20"),
    ("10/03/2026 00:00:00", "10/04/2026 00:00:00", "2026-10-03") })
{
    partial.BookingDetails = new() { CheckInDate = dates.Item1, CheckOutDate = dates.Item2 };
    var dateController = new HotelInvoiceController(service, NullLogger<HotelInvoiceController>.Instance) { ControllerContext = new() { HttpContext = new DefaultHttpContext() } };
    var dateResult = dateController.GenerateHotelInvoice(partial);
    Check(dateResult is FileContentResult && partial.BookingDetails.Nights == 1 && partial.BookingDetails.CheckInDate == dates.Item3,
        "booking-detail date format downloads PDF: " + dates.Item1);
}
