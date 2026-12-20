using Microsoft.AspNetCore.Mvc;
using WebApi.Common;

namespace WebApi.Controllers.FlightAPI
{
    [Route("api/invoice")]
    [ApiController]
    public class FlightInvoiceController : ControllerBase
    {
        [HttpGet("generate")]
        public IActionResult Generate()
        {
            var generator = new InvoicePdfGenerator();
            var pdf = generator.GenerateInvoice();
            return File(pdf, "application/pdf", "Invoice.pdf");
        }
    }
}
