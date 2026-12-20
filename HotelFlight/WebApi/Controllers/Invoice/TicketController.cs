//using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;
//using WebApi.Services;

//namespace WebApi.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class TicketController : ControllerBase
//    {
//        private readonly ITicketPdfService _pdfService;

//        public TicketController(ITicketPdfService pdfService)
//        {
//            _pdfService = pdfService;
//        }

//        [HttpPost("generate")]
//        public IActionResult GenerateTicket([FromBody] InvoiceData data)
//        {
//            if (data == null)
//                return BadRequest("Invalid data");

//            // Optional: Populate dummy E-Ticket data if missing from payload for demo purposes
//            foreach (var p in data.Passengers)
//            {
//                if (string.IsNullOrEmpty(p.DepTime))
//                {
//                    p.AirlineName = "Air India Express";
//                    p.Aircraft = "7M8";
//                    p.DepTime = "20:10";
//                    p.ArrTime = "22:35";
//                    p.DepDate = "Mon, 22-Dec-2025";
//                    p.ArrDate = "Mon, 22-Dec-2025";
//                    p.FromTerminal = "Terminal: 1";
//                    p.ToTerminal = "Terminal: 2";
//                    p.FromAirportName = "Indira Gandhi Airport, Delhi";
//                    p.ToAirportName = "Chhatrapati Shivaji International Airport, Mumbai";
//                    p.CabinBaggage = "7Kg";
//                    p.CheckInBaggage = "15Kg (1 piece)";
//                    p.Seat = "--";
//                    p.Meal = "--";
//                }
//            }

//            var pdfBytes = _pdfService.GenerateTicketPdf(data);
//            return File(pdfBytes, "application/pdf", $"Ticket_{data.PNR}.pdf");
//        }
//    }
//}
