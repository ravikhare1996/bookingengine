//using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;
//using WebApi.Services;

//using System.Threading.Tasks;

//namespace WebApi.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class InvoiceController : ControllerBase
//    {
//        private readonly IProformaPdfService _pdfService;
//        private readonly FlightInvoiceRepository _repository; // Inject Repository

//        public InvoiceController(IProformaPdfService pdfService, FlightInvoiceRepository repository)
//        {
//            _pdfService = pdfService;
//            _repository = repository;
//        }

//        [HttpGet("download/{pnr}")]
//        public async Task<IActionResult> DownloadInvoice(string pnr)
//        {
//            // 1. Database se data lao
//            var invoiceData = await _repository.GetInvoiceDataByPnrAsync(pnr);

//            if (invoiceData == null)
//                return NotFound($"No booking found for PNR: {pnr}");

//            // 2. PDF Generate karo
//            var pdfBytes = _pdfService.GenerateProformaPdf(invoiceData);

//            // 3. Return File
//            return File(pdfBytes, "application/pdf", $"Invoice_{pnr}.pdf");
//        }
//    }
//}