//using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;
//using WebApi.Services;
//using System.Collections.Generic;

//namespace WebApi.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class InvoiceController : ControllerBase
//    {
//        private readonly IPdfService _pdfService;

//        public InvoiceController(IPdfService pdfService)
//        {
//            _pdfService = pdfService;
//        }

//        [HttpGet("download")]
//        public IActionResult DownloadInvoice()
//        {
//            var data = new InvoiceData
//            {
//                InvoiceNo = "IW/2526/3240213",
//                InvoiceDate = "21-Dec-2025",
//                PNR = "P5YF6M",
//                BilledBy = new CompanyDetails
//                {
//                    CompanyName = "TBO Tek Limited",
//                    Address = "E-78, South Extn Part- I, New Delhi 110049\nCorp Off: Plot No 728, Udyog Vihar Phase-V, Gurgaon 122016",
//                    Email = "info@travelboutiqueonline.com",
//                    Website = "www.travelboutiqueonline.com",
//                    Phone = "0124-4998999",
//                    State = "Haryana",
//                    GSTIN = "06AACCT6259K1ZZ",
//                    CINumber = "L74999DL2006PLC155233",
//                    PAN = "AACCT6259K"
//                },
//                BilledTo = new ClientDetails
//                {
//                    CompanyName = "Space Knights For Tours And Travels(HYD)",
//                    OwnerName = "Mohammad Noorsaid Ansari",
//                    Address = "Shop no 144 Babu Khan Estate Hyderabad 500029",
//                    Phone = "8355874480",
//                    State = "Telangana",
//                    PAN = "BMXPA6006N"
//                },
//                Passengers = new List<PassengerDetails>
//                {
//                    new PassengerDetails
//                    {
//                        SNo = 1,
//                        TicketNo = "787\nP5YF6M",
//                        Sectors = "DEL -\nBOM",
//                        Flight = "IX1235",
//                        PaxName = "Mr\nMOHAMMAD\nNOORSAID\nANSARI",
//                        Type = "ADT",
//                        Class = "GM",
//                        Fare = 5161.00m,
//                        OTTax = 577.00m,
//                        K3GST = 266.00m,
//                        YQTax = 0.00m,
//                        YRTax = 75.00m,
//                        BagCh = 0.00m,
//                        MealCh = 0.00m,
//                        SeatCh = 0.00m,
//                        ServiceCharges = 0.00m,
//                        GlobalPrCh = 0.00m
//                    }
//                },
//                FareDetails = new FareBreakdown
//                {
//                    Gross = 6079.00m,
//                    CommissionEarned = 42.32m,
//                    TraFee = 0.00m,
//                    TdsDeducted = 0.85m,
//                    Cgst = 0.00m,
//                    Sgst = 0.00m,
//                    Igst = 0.00m, // Wait image says "IGST @18% 0.00". But Net Amount matches logic?
//                    // Gross 6079. Less Comm 42.32 + TDS 0.85? 
//                    // 6079 - 42.32 + 0.85 = 6037.53 ?
//                    // Image: Net Amount 6,038.00.
//                    // 6079 - 42.32 + 0.85 = 6037.53. Rounding? Or maybe some other hidden field.
//                    // Let's just use the values from image.
//                    NetAmount = 6038.00m,
//                    NetReceivable = 6038.00m,
//                    AmountInWords = "Six Thousand Thirty Eight Only"
//                },
//                GstDetails = new List<GstDetail>
//                {
//                    new GstDetail
//                    {
//                        ServiceDescription = "Transaction Fees",
//                        SAC = "9985",
//                        TaxableValue = 0.00m,
//                        CgstRate = 0,
//                        SgstRate = 0,
//                        IgstRate = 0,
//                        Total = 0.00m
//                    }
//                },
//                PassengerGstDetails = new List<PassengerGstDetail>
//                {
//                    new PassengerGstDetail
//                    {
//                        LeadPaxName = "Mr MOHAMMAD NOORSAID ANSARI",
//                        GstNumber = "-",
//                        ContactNumber = "-",
//                        Address = "-",
//                        Email = "-",
//                        CompanyName = "-"
//                    }
//                },
//                TermsAndConditions = new List<string>
//                {
//                    "IMP: This is computer generated invoice signature not required",
//                    "IMP: All Cases & Disputes are subject to New Delhi Jurisdiction.",
//                    "IMP: Refunds & Cancellations are subject to Airlines approval.",
//                    "IMP: Service charges as included above are to be collected from the customers on our behalf.",
//                    "CHEQUE: Must be drawn in favour of 'TRAVEL BOUTIQUE ONLINE'.",
//                    "LATE PAYMENT: Interest @ 24% per annum will be charged on all outstanding bills after due date.",
//                    "VERY IMP: Kindly check all details carefully to avoid un-necessary complications."
//                }
//            };

//            var pdfBytes = _pdfService.GenerateInvoicePdf(data);
//            return File(pdfBytes, "application/pdf", $"Invoice_{data.InvoiceNo.Replace("/", "_")}.pdf");
//        }
//    }
//}
