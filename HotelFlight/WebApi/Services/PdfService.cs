
//using PdfSharp.Drawing;
//using PdfSharp.Pdf;
//using System.IO;
//using WebApi.Models;

//namespace WebApi.Services
//{
//    public class PdfService : IPdfService
//    {
//        private const double PageWidth = 595;
//        private const double PageHeight = 842;
//        private const double Margin = 20;

//        public byte[] GenerateInvoicePdf(InvoiceData data)
//        {
//            using (var document = new PdfDocument())
//            {
//                var page = document.AddPage();
//                page.Size = PdfSharp.PageSize.A4;
//                var gfx = XGraphics.FromPdfPage(page);

//                double currentY = Margin;

//                // Title Section
//                DrawTitleSection(gfx, ref currentY);

//                // Invoice Meta Line (Blue strip)
//                DrawInvoiceMetaStrip(gfx, data, ref currentY);

//                // Addresses
//                DrawAddresses(gfx, data, ref currentY);

//                currentY += 10; // Spacer

//                // Passenger Table
//               // DrawPassengerTable(gfx, data.Passengers, ref currentY);

//                currentY += 10;

//                // Notes and Totals
//                DrawNotesAndTotals(gfx, data, ref currentY);

//                currentY += 10;

//                // GST Details
//               // DrawGstTable(gfx, data.GstDetails, ref currentY);

//                currentY += 10;

//                // Passenger GST Details
//               // DrawPassengerGstTable(gfx, data.PassengerGstDetails, ref currentY);

//                currentY += 10;

//                // Terms
//              //  DrawTerms(gfx, data.TermsAndConditions, ref currentY);

//                using (var stream = new MemoryStream())
//                {
//                    document.Save(stream);
//                    return stream.ToArray();
//                }
//            }
//        }

//        private void DrawTitleSection(XGraphics gfx, ref double y)
//        {
//            var logoFont = new XFont("Arial", 20, XFontStyleEx.Bold);
//            gfx.DrawString("AM", logoFont, XBrushes.Black, new XRect(Margin, y, 60, 40), XStringFormats.Center); // Placeholder logo
//            gfx.DrawEllipse(XPens.Black, new XRect(Margin, y, 60, 40));

//            var titleFont = new XFont("Arial", 16, XFontStyleEx.Bold);
//            gfx.DrawString("PERFORMA INVOICE", titleFont, XBrushes.DarkBlue, new XRect(0, y, PageWidth, 40), XStringFormats.Center);

//            // QR Code Placeholder
//            var qrRect = new XRect(PageWidth - Margin - 40, y, 40, 40);
//            gfx.DrawRectangle(XPens.Black, qrRect);
//            gfx.DrawString("QR", new XFont("Arial", 8), XBrushes.Black, qrRect, XStringFormats.Center);

//            y += 50;
//        }

//        private void DrawInvoiceMetaStrip(XGraphics gfx, InvoiceData data, ref double y)
//        {
//            var rect = new XRect(Margin, y, PageWidth - 2 * Margin, 20);
//            gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.AliceBlue)), rect); // Light blue bg could be nicer

//            var font = new XFont("Arial", 9, XFontStyleEx.Bold);
//            double colWidth = rect.Width / 3;

//            gfx.DrawString($"Invoice No- {data.InvoiceNo}", font, XBrushes.Black,
//                new XRect(Margin + 5, y, colWidth, 20), XStringFormats.CenterLeft);

//           // gfx.DrawString($"Invoice Date : {data.InvoiceDate}", font, XBrushes.Black,
//               // new XRect(Margin + colWidth, y, colWidth, 20), XStringFormats.Center);

//            //gfx.DrawString($"PNR:{data.PNR}", font, XBrushes.Black,
//                //new XRect(Margin + 2 * colWidth, y, colWidth - 5, 20), XStringFormats.CenterRight);

//            y += 25;
//        }

//        private void DrawAddresses(XGraphics gfx, InvoiceData data, ref double y)
//        {
//            double colWidth = (PageWidth - 2 * Margin) / 2;
//            var headerFont = new XFont("Arial", 10, XFontStyleEx.Bold);
//            var contentFont = new XFont("Arial", 8, XFontStyleEx.Regular);

//            // Left: Billed By
//           // gfx.DrawString(data.BilledBy.CompanyName, headerFont, XBrushes.Black, Margin, y);
//            double leftY = y + 15;
//            //DrawMultiLineString(gfx, $"Regd Office: {data.BilledBy.Address}\nEmail: {data.BilledBy.Email}\nWeb: {data.BilledBy.Website}\nPhone: {data.BilledBy.Phone}\nState: {data.BilledBy.State}\nGSTIN: {data.BilledBy.GSTIN}\nCI Number: {data.BilledBy.CINumber}\nPAN: {data.BilledBy.PAN}", contentFont, Margin, ref leftY);

//            // Right: Billed To
//            gfx.DrawString("Invoice", headerFont, XBrushes.Black, Margin + colWidth, y);
//            // Assuming Invoice text alignment center of right column maybe? Reference shows "Invoice" centered there.
//            // Actually Reference shows "Invoice" then details right aligned.

//            double rightY = y + 15;
//            // Draw Right aligned text. 
//            // Simplified for this task: Left aligned in the right column
//            //string clientText = $"{data.BilledTo.CompanyName}\nOwner's Name : {data.BilledTo.OwnerName}\n{data.BilledTo.Address}\nPhone : {data.BilledTo.Phone}\nState : {data.BilledTo.State}\nPAN : {data.BilledTo.PAN}";

//           // var lines = clientText.Split('\n');
//            //foreach (var line in lines)
//            //{
//            //    var size = gfx.MeasureString(line, contentFont);
//            //    gfx.DrawString(line, contentFont, XBrushes.Black, PageWidth - Margin - size.Width, rightY);
//            //    rightY += 10;
//            //}

//            y = Math.Max(leftY, rightY) + 10;
//        }

//        private void DrawMultiLineString(XGraphics gfx, string text, XFont font, double x, ref double y)
//        {
//            foreach (var line in text.Split('\n'))
//            {
//                gfx.DrawString(line, font, XBrushes.Black, x, y);
//                y += 10;
//            }
//        }

//        private void DrawPassengerTable(XGraphics gfx, List<PassengerDetails> passengers, ref double y)
//        {
//            double[] colWidths = new double[] { 20, 40, 40, 40, 100, 30, 30, 40, 35, 35, 35, 35, 35, 35, 35, 45, 40 }; // Adjusted roughly
//            string[] headers = new string[] { "S\nNo.", "Ticket\nNo", "Sectors", "Flight", "PAX Name", "Type", "Class", "Fare", "OT\nTax", "K3/GST", "YQ\nTax", "YR\nTax", "Bag.Ch.", "Meal\nCh.", "Seat\nCh.", "Service\nCharges", "Global\nPr.\nCh." };

//            var headerFont = new XFont("Arial", 7, XFontStyleEx.Bold);
//            var rowFont = new XFont("Arial", 7, XFontStyleEx.Regular);

//            double tableWidth = PageWidth - 2 * Margin;
//            // Recalculate exact col widths to fit
//            double totalFixed = 0;
//            for (int i = 0; i < colWidths.Length; i++) totalFixed += colWidths[i];
//            double factor = tableWidth / totalFixed;
//            for (int i = 0; i < colWidths.Length; i++) colWidths[i] *= factor;

//            // Draw Header
//            double x = Margin;
//            double headerHeight = 25;

//            // Background for header
//            gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.Lavender)), Margin, y, tableWidth, headerHeight);

//            for (int i = 0; i < headers.Length; i++)
//            {
//                var rect = new XRect(x, y, colWidths[i], headerHeight);
//                gfx.DrawRectangle(XPens.LightGray, rect);
//                gfx.DrawString(headers[i], headerFont, XBrushes.Black, rect, XStringFormats.Center);
//                x += colWidths[i];
//            }
//            y += headerHeight;

//            // Draw Rows
//            foreach (var pax in passengers)
//            {
//                x = Margin;
//                double rowHeight = 25;
//                string[] values = new string[]
//                {
//                    pax.SNo.ToString(), pax.TicketNo, pax.Sectors, pax.Flight, pax.PaxName, pax.Type, pax.Class,
//                    pax.Fare.ToString("F2"), pax.OTTax.ToString("F2"), pax.K3GST.ToString("F2"), pax.YQTax.ToString("F2"), pax.YRTax.ToString("F2"),
//                    pax.BagCh.ToString("F2"), pax.MealCh.ToString("F2"), pax.SeatCh.ToString("F2"), pax.ServiceCharges.ToString("F2"), pax.GlobalPrCh.ToString("F2")
//                };

//                for (int i = 0; i < values.Length; i++)
//                {
//                    var rect = new XRect(x, y, colWidths[i], rowHeight);
//                    gfx.DrawRectangle(XPens.LightGray, rect);
//                    gfx.DrawString(values[i], rowFont, XBrushes.Black, rect, XStringFormats.Center);
//                    x += colWidths[i];
//                }
//                y += rowHeight;
//            }
//        }

//        private void DrawNotesAndTotals(XGraphics gfx, InvoiceData data, ref double y)
//        {
//            double startY = y;
//            double rightColStart = PageWidth * 0.6;

//            // Left Side: Notes
//            var boldFont = new XFont("Arial", 9, XFontStyleEx.Bold);
//            gfx.DrawString("Note: * Voidation and Refund as per fare rules", boldFont, XBrushes.Black, Margin, y + 10);

//            double billedY = y + 40;
//            gfx.DrawString("Billed by :", boldFont, XBrushes.Black, Margin, billedY);
//            //gfx.DrawString(data.BilledBy.CompanyName, new XFont("Arial", 9), XBrushes.Black, Margin + 80, billedY);

//            billedY += 15;
//            gfx.DrawString("Ticketed By :", boldFont, XBrushes.Black, Margin, billedY);
//            //gfx.DrawString(data.BilledTo.OwnerName, new XFont("Arial", 9), XBrushes.Black, Margin + 80, billedY); // Using Owner name as ticketed by based on logic, or field missing

//            billedY += 15;
//            gfx.DrawString("Invoice Status :", boldFont, XBrushes.Black, Margin, billedY);
//            gfx.DrawString("Paid", new XFont("Arial", 9), XBrushes.Black, Margin + 80, billedY);


//            // Right Side: Totals
//            var labelFont = new XFont("Arial", 9, XFontStyleEx.Regular);
//            var amountFont = new XFont("Arial", 9, XFontStyleEx.Bold);

//            double currentRightY = startY;

//            // Helper for total lines
//            void DrawTotalLine(string label, decimal value, bool isBold = false)
//            {
//                gfx.DrawString(label, isBold ? boldFont : labelFont, XBrushes.Black, rightColStart, currentRightY + 10);
//                gfx.DrawString(value.ToString("N2"), isBold ? boldFont : amountFont, XBrushes.Black, PageWidth - Margin - 5, currentRightY + 10, XStringFormats.TopRight);
//                currentRightY += 15;
//            }

//           // DrawTotalLine("Gross:", data.FareDetails.Gross, true);
//            //DrawTotalLine("Less : Commission Earned", data.FareDetails.CommissionEarned);
//            //DrawTotalLine("Add : Tra Fee", data.FareDetails.TraFee);
//            //DrawTotalLine("Add : TDS Deducted", data.FareDetails.TdsDeducted);
//            //DrawTotalLine("Add : CGST @0%", data.FareDetails.Cgst);
//           // DrawTotalLine("Add : SGST @0%", data.FareDetails.Sgst);
//           // DrawTotalLine("Add : IGST @18%", data.FareDetails.Igst);

//            gfx.DrawLine(XPens.Black, rightColStart, currentRightY + 2, PageWidth - Margin, currentRightY + 2);
//            currentRightY += 5;
//            //DrawTotalLine("Net Amount", data.FareDetails.NetAmount, true);
//            //DrawTotalLine("Net Receivable", data.FareDetails.NetReceivable);

//            currentRightY += 15;
//            gfx.DrawLine(XPens.LightGray, Margin, currentRightY, PageWidth - Margin, currentRightY);
//            currentRightY += 5;
//            gfx.DrawString("Note :", new XFont("Arial", 9, XFontStyleEx.Italic), XBrushes.Gray, rightColStart, currentRightY + 10);
//            //gfx.DrawString($"(Amount in Words: {data.FareDetails.AmountInWords})", new XFont("Arial", 9), XBrushes.Gray, rightColStart + 40, currentRightY + 10);

//            y = Math.Max(billedY + 20, currentRightY + 25);
//        }

//        private void DrawGstTable(XGraphics gfx, List<GstDetail> details, ref double y)
//        {
//            var boldFont = new XFont("Arial", 9, XFontStyleEx.Bold);
//            gfx.DrawString("GST Details :", boldFont, XBrushes.Black, Margin, y);
//            y += 15;

//            // Headers
//            double[] colWidths = { 150, 40, 80, 60, 60, 60, 60 };
//            // Scale to fit
//            double totalW = 0; foreach (var w in colWidths) totalW += w;
//            double factor = (PageWidth - 2 * Margin) / totalW;
//            for (int k = 0; k < colWidths.Length; k++) colWidths[k] *= factor;

//            string[] headers = { "Service Description", "SAC", "Taxable Value", "CGST @ 0%", "SGST @ 0%", "IGST @ 18%", "Total" };

//            double x = Margin;
//            double h = 20;

//            gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.Lavender)), Margin, y, PageWidth - 2 * Margin, h);
//            var headFont = new XFont("Arial", 8, XFontStyleEx.Bold);
//            for (int i = 0; i < headers.Length; i++)
//            {
//                var r = new XRect(x, y, colWidths[i], h);
//                gfx.DrawRectangle(XPens.LightGray, r);
//                gfx.DrawString(headers[i], headFont, XBrushes.Black, r, XStringFormats.Center);
//                x += colWidths[i];
//            }
//            y += h;

//            // Rows
//            var rowFont = new XFont("Arial", 8);
//            foreach (var d in details)
//            {
//                x = Margin;
//                string[] vals = { d.ServiceDescription, d.SAC, d.TaxableValue.ToString("F2"), d.CgstRate.ToString(), d.SgstRate.ToString(), d.IgstRate.ToString(), d.Total.ToString("F2") };
//                for (int i = 0; i < vals.Length; i++)
//                {
//                    var r = new XRect(x, y, colWidths[i], h);
//                    gfx.DrawRectangle(XPens.LightGray, r);
//                    gfx.DrawString(vals[i], rowFont, XBrushes.Black, r, XStringFormats.Center);
//                    x += colWidths[i];
//                }
//                y += h;
//            }
//        }

//        private void DrawPassengerGstTable(XGraphics gfx, List<PassengerGstDetail> details, ref double y)
//        {
//            var boldFont = new XFont("Arial", 9, XFontStyleEx.Bold);
//            gfx.DrawString("Passenger GST Details:", boldFont, XBrushes.Black, Margin, y);
//            y += 15;

//            double[] colWidths = { 100, 60, 80, 100, 80, 80 };
//            // Scale
//            double totalW = 0; foreach (var w in colWidths) totalW += w;
//            double factor = (PageWidth - 2 * Margin) / totalW;
//            for (int k = 0; k < colWidths.Length; k++) colWidths[k] *= factor;

//            string[] headers = { "Lead Pax Name", "GST\nNumber", "GST Company Contact\nNumber", "GST Company\nAddress", "GST Company\nEmail", "GST Company\nName" };

//            double x = Margin;
//            double h = 30; // Taller header

//            gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.Lavender)), Margin, y, PageWidth - 2 * Margin, h);
//            var headFont = new XFont("Arial", 8, XFontStyleEx.Bold);
//            for (int i = 0; i < headers.Length; i++)
//            {
//                var r = new XRect(x, y, colWidths[i], h);
//                gfx.DrawRectangle(XPens.LightGray, r);
//                gfx.DrawString(headers[i], headFont, XBrushes.Black, r, XStringFormats.Center);
//                x += colWidths[i];
//            }
//            y += h;

//            // Rows
//            var rowFont = new XFont("Arial", 8);
//            foreach (var d in details)
//            {
//                x = Margin;
//                string[] vals = { d.LeadPaxName, d.GstNumber, d.ContactNumber, d.Address, d.Email, d.CompanyName };
//                for (int i = 0; i < vals.Length; i++)
//                {
//                    var r = new XRect(x, y, colWidths[i], 20);
//                    gfx.DrawRectangle(XPens.LightGray, r);
//                    gfx.DrawString(vals[i], rowFont, XBrushes.Black, r, XStringFormats.Center);
//                    x += colWidths[i];
//                }
//                y += 20;
//            }
//        }

//        private void DrawTerms(XGraphics gfx, List<string> terms, ref double y)
//        {
//            var boldFont = new XFont("Arial", 9, XFontStyleEx.Bold, XPdfFontOptions.UnicodeDefault); // Using UnicodeDefault for symbols maybe
//            gfx.DrawString("Terms & Conditions :", boldFont, XBrushes.Red, Margin, y);
//            y += 15;

//            var termFont = new XFont("Arial", 7);
//            foreach (var t in terms)
//            {
//                gfx.DrawString(t, termFont, XBrushes.Black, Margin, y);
//                y += 10;
//            }
//        }
//    }
//}
