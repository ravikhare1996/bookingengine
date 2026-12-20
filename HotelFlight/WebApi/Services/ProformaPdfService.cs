using PdfSharp.Drawing;
using PdfSharp.Pdf;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using WebApi.Models;

namespace WebApi.Services
{
    public class ProformaPdfService : IProformaPdfService
    {
        private const double PageWidth = 595; // A4 Width
        private const double PageHeight = 842; // A4 Height
        private const double Margin = 30;

        public byte[] GenerateProformaPdf(InvoiceDatacls data)
        {
            // 0. Safety Checks
            if (data == null) data = GetDummyData();
            if (data.Passengers == null) data.Passengers = new List<PassengerDetails>();
            if (data.BilledBy == null) data.BilledBy = new BilledByDetails();
            if (data.BilledTo == null) data.BilledTo = new BilledToDetails();
            if (data.GstDetails == null) data.GstDetails = new List<GstDetail>();
            if (data.PassengerGstDetails == null) data.PassengerGstDetails = new List<PassengerGstDetail>();
            // Terms null ho to empty list initialize karein (Logic DrawTerms me handle hoga)
            if (data.TermsAndConditions == null) data.TermsAndConditions = new List<string>();

            using (var document = new PdfDocument())
            {
                var page = document.AddPage();
                page.Size = PdfSharp.PageSize.A4;
                var gfx = XGraphics.FromPdfPage(page);

                double currentY = Margin + 10;

                // 1. Header
                DrawHeader(gfx, data, ref currentY);

                // 2. Invoice Meta Bar
                DrawInvoiceMetaBar(gfx, data, ref currentY);

                currentY += 15; // Gap

                // 3. Company & Client Info
                DrawCompanyAndClientDetails(gfx, data, ref currentY);

                // 4. Flight Table
                currentY += 10;
                DrawFlightTable(gfx, data.Passengers, ref currentY);

                // 5. Notes & Totals
                currentY += 10;
                DrawNotesAndTotals(gfx, data, ref currentY);

                // 6. GST Details Table
                currentY += 15;
                DrawGstTable(gfx, data.GstDetails, ref currentY);

                // 7. Passenger GST Details
                currentY += 15;
                DrawPassengerGstTable(gfx, data.PassengerGstDetails, ref currentY);

                // 8. Terms & Conditions (Updated with Full Content)
                currentY += 15;
                DrawTerms(gfx, data.TermsAndConditions, ref currentY);

                using (var stream = new MemoryStream())
                {
                    document.Save(stream);
                    return stream.ToArray();
                }
            }
        }

        // --- 1. HEADER ---
        private void DrawHeader(XGraphics gfx, InvoiceDatacls data, ref double y)
        {
            try
            {
                string logoPath = @"C:\Users\flyal\OneDrive\Desktop\HotelFlight\WebApi\Icons\logo.png";
                if (File.Exists(logoPath))
                {
                    XImage logo = XImage.FromFile(logoPath);
                    gfx.DrawImage(logo, Margin, y, 60, 50);
                }
            }
            catch { }

            var titleFont = new XFont("Arial", 16, XFontStyleEx.Bold);
            gfx.DrawString("PERFORMA INVOICE", titleFont, XBrushes.Black, new XRect(0, y + 10, PageWidth, 20), XStringFormats.TopCenter);

            try
            {
                XImage qrImage = GenerateQrCode($"PNR:{data.PNR}");
                gfx.DrawImage(qrImage, PageWidth - Margin - 50, y, 50, 50);
            }
            catch { }

            var dateFont = new XFont("Arial", 9, XFontStyleEx.Regular);
            gfx.DrawString($"Invoice Date: {data.InvoiceDate}", dateFont, XBrushes.Black, new XRect(0, y + 35, PageWidth, 20), XStringFormats.TopCenter);

            y += 70;
            gfx.DrawLine(XPens.LightGray, Margin, y, PageWidth - Margin, y);
            y += 10;
        }

        // --- 2. META BAR ---
        private void DrawInvoiceMetaBar(XGraphics gfx, InvoiceDatacls data, ref double y)
        {
            gfx.DrawLine(XPens.LightGray, Margin, y, PageWidth - Margin, y);
            gfx.DrawLine(XPens.LightGray, Margin, y + 20, PageWidth - Margin, y + 20);

            var font = new XFont("Arial", 9, XFontStyleEx.Bold);

            gfx.DrawString($"Invoice No- {data.InvoiceNo}", font, XBrushes.Black, Margin, y + 14);
            gfx.DrawString($"Invoice Date : {data.InvoiceDate}", font, XBrushes.Black, new XRect(0, y, PageWidth, 20), XStringFormats.Center);
            gfx.DrawString($"PNR: {data.PNR}", font, XBrushes.Black, new XRect(0, y, PageWidth - Margin, 20), XStringFormats.CenterRight);

            y += 20;
        }

        // --- 3. COMPANY & CLIENT ---
        private void DrawCompanyAndClientDetails(XGraphics gfx, InvoiceDatacls data, ref double y)
        {
            double startY = y;
            double rightColX = (PageWidth / 2) + 20;

            var titleFont = new XFont("Arial", 10, XFontStyleEx.Bold);
            var boldFont = new XFont("Arial", 9, XFontStyleEx.Bold);
            var regularFont = new XFont("Arial", 8, XFontStyleEx.Regular);

            // --- LEFT COLUMN ---
            double leftY = y;
            if (!string.IsNullOrWhiteSpace(data.BilledBy.CompanyName))
            {
                gfx.DrawString(data.BilledBy.CompanyName, titleFont, XBrushes.Black, Margin, leftY);
                leftY += 15;
            }

            void DrawL(string lbl, string val)
            {
                if (!string.IsNullOrWhiteSpace(val))
                {
                    gfx.DrawString(lbl, boldFont, XBrushes.Black, Margin, leftY);
                    var size = gfx.MeasureString(lbl, boldFont);
                    gfx.DrawString(val, regularFont, XBrushes.Black, Margin + size.Width + 2, leftY);
                    leftY += 12;
                }
            }

            DrawL("Regd Office: ", data.BilledBy.Address);
            DrawL("Email: ", data.BilledBy.Email);
            DrawL("Web: ", data.BilledBy.Website);
            DrawL("Phone: ", data.BilledBy.Phone);
            DrawL("State: ", data.BilledBy.State);
            DrawL("GSTIN: ", data.BilledBy.GSTIN);
            DrawL("CI Number: ", data.BilledBy.CINumber);
            DrawL("PAN: ", data.BilledBy.PAN);

            // --- RIGHT COLUMN ---
            double rightY = y;
            gfx.DrawString("INVOICE TO:", titleFont, XBrushes.Black, rightColX, rightY);
            rightY += 15;

            if (!string.IsNullOrWhiteSpace(data.BilledTo.CompanyName))
            {
                gfx.DrawString(data.BilledTo.CompanyName, boldFont, XBrushes.Black, rightColX, rightY);
                rightY += 15;
            }

            void DrawR(string lbl, string val)
            {
                string disp = string.IsNullOrWhiteSpace(val) ? "-" : val;
                gfx.DrawString($"{lbl} : {disp}", regularFont, XBrushes.Black, rightColX, rightY);
                rightY += 12;
            }

            DrawR("Owner's Name", data.BilledTo.OwnerName);
            if (!string.IsNullOrWhiteSpace(data.BilledTo.Address))
            {
                DrawMultilineText(gfx, data.BilledTo.Address, regularFont, XBrushes.Black, rightColX, ref rightY, 12);
            }
            DrawR("Phone", data.BilledTo.Phone);
            DrawR("State", data.BilledTo.State);
            DrawR("PAN", data.BilledTo.PAN);

            y = Math.Max(leftY, rightY) + 10;
        }

        // --- 4. FLIGHT TABLE ---
        private void DrawFlightTable(XGraphics gfx, List<PassengerDetails> passengers, ref double y)
        {
            string[] headers = { "SNo", "Ticket No", "Sector", "Flight", "Pax Name", "Type", "Class", "Fare", "Taxes", "Total" };
            double[] widths = { 25, 70, 65, 45, 85, 30, 30, 50, 50, 55 };

            DrawGenericTable(gfx, headers, widths, passengers, ref y, (p) => {
                decimal totalTax = p.OTTax + p.K3GST + p.YQTax + p.YRTax + p.BagCh + p.MealCh + p.SeatCh;
                decimal totalRow = p.Fare + totalTax;
                return new string[] {
                    p.SNo.ToString(), p.TicketNo ?? "-", p.Sector ?? "-", p.Flight ?? "-", p.PaxName ?? "-",
                    p.Type ?? "ADT", p.Class ?? "E", p.Fare.ToString("N2"), totalTax.ToString("N2"), totalRow.ToString("N2")
                };
            });
        }

        // --- 5. NOTES & TOTALS ---
        private void DrawNotesAndTotals(XGraphics gfx, InvoiceDatacls data, ref double y)
        {
            double startY = y;
            double rightStart = PageWidth * 0.60;
            var bold = new XFont("Arial", 9, XFontStyleEx.Bold);
            var normal = new XFont("Arial", 9, XFontStyleEx.Regular);

            gfx.DrawString("Note: Voidation and Refund as per fare rules", bold, XBrushes.Black, Margin, y + 10);

            double leftY = y + 35;
            gfx.DrawString("Billed by :", bold, XBrushes.Black, Margin, leftY);
            gfx.DrawString(data.BilledBy?.CompanyName ?? "-", normal, XBrushes.Black, Margin + 100, leftY);
            leftY += 15;

            gfx.DrawString("Ticketed By :", bold, XBrushes.Black, Margin, leftY);
            gfx.DrawString(data.BilledTo?.OwnerName ?? "-", normal, XBrushes.Black, Margin + 100, leftY);
            leftY += 15;

            gfx.DrawString("Invoice Status :", bold, XBrushes.Black, Margin, leftY);
            gfx.DrawString("Paid", normal, XBrushes.Black, Margin + 100, leftY);
            leftY += 15;

            double rightY = startY;
            var numFont = new XFont("Arial", 9, XFontStyleEx.Bold);

            void DrawTotal(string lbl, decimal val, bool isBold = false)
            {
                gfx.DrawString(lbl, isBold ? bold : normal, XBrushes.Black, rightStart, rightY + 10);
                gfx.DrawString(val.ToString("N2"), isBold ? bold : numFont, XBrushes.Black, PageWidth - Margin, rightY + 10, XStringFormats.TopRight);
                rightY += 15;
            }

            if (data.FareDetails != null)
            {
                DrawTotal("Gross:", data.FareDetails.Gross, true);
                DrawTotal("Less: Commission", data.FareDetails.CommissionEarned);
                DrawTotal("Add: Tra Fee", data.FareDetails.TraFee);
                DrawTotal("Add: TDS Deducted", data.FareDetails.TdsDeducted);
                DrawTotal("Add: Taxes", data.FareDetails.Cgst + data.FareDetails.Sgst + data.FareDetails.Igst);

                gfx.DrawLine(XPens.Black, rightStart, rightY + 5, PageWidth - Margin, rightY + 5);
                rightY += 8;

                DrawTotal("Net Amount", data.FareDetails.NetAmount, true);
                DrawTotal("Net Receivable", data.FareDetails.NetReceivable);
            }

            rightY += 10;
            gfx.DrawLine(XPens.LightGray, Margin, rightY, PageWidth - Margin, rightY);
            rightY += 5;

            string amtWords = data.FareDetails?.AmountInWords ?? "";
            gfx.DrawString($"Amount in Words: {amtWords}", new XFont("Arial", 9, XFontStyleEx.Italic), XBrushes.Gray, Margin, rightY + 10);

            y = Math.Max(leftY, rightY + 25);
        }

        // --- 6. GST TABLE ---
        private void DrawGstTable(XGraphics gfx, List<GstDetail> details, ref double y)
        {
            var titleFont = new XFont("Arial", 9, XFontStyleEx.Bold);
            gfx.DrawString("GST Details :", titleFont, XBrushes.Black, Margin, y);
            y += 15;
            string[] headers = { "Service Description", "SAC", "Taxable Value", "CGST", "SGST", "IGST", "Total" };
            double[] widths = { 150, 40, 80, 60, 60, 60, 60 };

            DrawGenericTable(gfx, headers, widths, details, ref y, (d) => new string[] {
                d.ServiceDescription??"-", d.SAC??"-", d.TaxableValue.ToString("F2"), d.CgstRate.ToString("F2"), d.SgstRate.ToString("F2"), d.IgstRate.ToString("F2"), d.Total.ToString("F2")
            });
        }

        // --- 7. PASSENGER GST TABLE ---
        private void DrawPassengerGstTable(XGraphics gfx, List<PassengerGstDetail> details, ref double y)
        {
            var titleFont = new XFont("Arial", 11, XFontStyleEx.Bold);
            gfx.DrawString("Passenger GST Details", titleFont, XBrushes.Black, new XRect(0, y, PageWidth, 20), XStringFormats.Center);
            y += 25;
            string[] headers = { "Lead Pax", "GST No", "Contact", "Address", "Email", "Co. Name" };
            double[] widths = { 80, 80, 80, 100, 90, 90 };

            DrawGenericTable(gfx, headers, widths, details, ref y, (d) => new string[] {
                d.LeadPaxName??"-", d.GstNumber??"-", d.ContactNumber??"-", d.Address??"-", d.Email??"-", d.CompanyName??"-"
            });
        }

        // --- 8. TERMS (FIXED: Uses Default Terms if list is empty) ---
        private void DrawTerms(XGraphics gfx, List<string> terms, ref double y)
        {
            // Default Terms from your Image
            List<string> defaultTerms = new List<string> {
                "IMP: This is computer generated invoice signature not required",
                "IMP: All Cases & Disputes are subject to New Delhi Jurisdiction.",
                "IMP: Refunds & Cancellations are subject to Airlines approval.",
                "IMP: Service charges as included above are to be collected from the customers on our behalf.",
                "CHEQUE: Must be drawn in favour of 'TRAVEL BOUTIQUE ONLINE'.",
                "LATE PAYMENT: Interest @ 24% per annum will be charged on all outstanding bills after due date.",
                "VERY IMP.: Kindly check all details carefully to avoid un-necessary complications."
            };

            // Use provided terms, otherwise fall back to default
            var termsToPrint = (terms != null && terms.Count > 0) ? terms : defaultTerms;

            var bFont = new XFont("Arial", 9, XFontStyleEx.Bold);
            gfx.DrawString("Terms & Conditions :", bFont, XBrushes.Red, Margin, y);
            y += 15;

            var nFont = new XFont("Arial", 7, XFontStyleEx.Regular);
            foreach (var t in termsToPrint)
            {
                gfx.DrawString(t, nFont, XBrushes.Black, Margin, y);
                y += 10;
            }
        }

        // --- HELPERS ---
        private void DrawGenericTable<T>(XGraphics gfx, string[] headers, double[] widths, List<T> data, ref double y, Func<T, string[]> selector)
        {
            double totalFixed = 0; foreach (var w in widths) totalFixed += w;
            double scale = (PageWidth - 2 * Margin) / totalFixed;
            for (int k = 0; k < widths.Length; k++) widths[k] *= scale;

            double x = Margin;
            double h = 20;
            var hFont = new XFont("Arial", 8, XFontStyleEx.Bold);
            var rFont = new XFont("Arial", 8, XFontStyleEx.Regular);

            gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.Lavender)), Margin, y, PageWidth - 2 * Margin, h);
            for (int i = 0; i < headers.Length; i++)
            {
                var rect = new XRect(x, y, widths[i], h);
                gfx.DrawRectangle(XPens.LightGray, rect);
                gfx.DrawString(headers[i], hFont, XBrushes.Black, rect, XStringFormats.Center);
                x += widths[i];
            }
            y += h;

            if (data != null)
            {
                foreach (var item in data)
                {
                    x = Margin;
                    string[] vals = selector(item);
                    for (int i = 0; i < vals.Length; i++)
                    {
                        var rect = new XRect(x, y, widths[i], 20);
                        gfx.DrawRectangle(XPens.LightGray, rect);
                        gfx.DrawString(vals[i], rFont, XBrushes.Black, rect, XStringFormats.Center);
                        x += widths[i];
                    }
                    y += 20;
                }
            }
            y += 10;
        }

        private void DrawMultilineText(XGraphics gfx, string text, XFont font, XBrush brush, double x, ref double y, double lineHeight)
        {
            if (string.IsNullOrEmpty(text)) return;
            using (var reader = new StringReader(text))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    gfx.DrawString(line, font, brush, x, y);
                    y += lineHeight;
                }
            }
        }

        public XImage GenerateQrCode(string qrText)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
            using (QRCode qrCode = new QRCode(qrCodeData))
            using (Bitmap qrBitmap = qrCode.GetGraphic(20))
            using (MemoryStream ms = new MemoryStream())
            {
                qrBitmap.Save(ms, ImageFormat.Png);
                ms.Position = 0;
                return XImage.FromStream(ms);
            }
        }

        private InvoiceDatacls GetDummyData()
        {
            return new InvoiceDatacls
            {
                InvoiceNo = "INV-001",
                InvoiceDate = DateTime.Now.ToString("dd-MMM-yyyy"),
                PNR = "TEST12",
                BilledBy = new BilledByDetails { CompanyName = "TBO Tek", Address = "Gurgaon", Phone = "1234567890", GSTIN = "06AAA...", PAN = "ABCDE..." },
                BilledTo = new BilledToDetails { CompanyName = "Client Co", OwnerName = "Mr Guest", Phone = "-", State = "-", PAN = "-" },
                Passengers = new List<PassengerDetails> { new PassengerDetails { SNo = 1, PaxName = "Test Pax", Fare = 5000 } },
                FareDetails = new FareDetailscls { Gross = 5000, NetAmount = 5000, AmountInWords = "Five Thousand Only" },
                GstDetails = new List<GstDetail> { new GstDetail { ServiceDescription = "Fee", Total = 100 } },
                PassengerGstDetails = new List<PassengerGstDetail> { new PassengerGstDetail { LeadPaxName = "Pax 1" } }
            };
        }
    }
}