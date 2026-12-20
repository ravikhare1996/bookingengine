
//using PdfSharp.Drawing;
//using PdfSharp.Drawing.Layout;
//using PdfSharp.Pdf;
//using System.IO;
//using WebApi.Models;

//namespace WebApi.Services
//{
//    public class TicketPdfService : ITicketPdfService
//    {
//        private const double PageWidth = 595; // A4
//        private const double PageHeight = 842;
//        private const double Margin = 30;

//        public byte[] GenerateTicketPdf(InvoiceData data)
//        {
//            using (var document = new PdfDocument())
//            {
//                var page = document.AddPage();
//                page.Size = PdfSharp.PageSize.A4;
//                var gfx = XGraphics.FromPdfPage(page);

//                double currentY = Margin;

//                // 1. Top Header (Logo, Agency, PNR)
//                DrawHeader(gfx, data, ref currentY);

//                // 2. Passenger List
//                currentY += 10;
//               // DrawPassengerTable(gfx, data.Passengers, ref currentY);

//                // 3. Flight Details
//                currentY += 15;
//               // DrawFlightDetails(gfx, data.Passengers, ref currentY);

//                // 4. Ancillary Details (Baggage, Meal, Seat)
//                currentY += 15;
//                //DrawAncillaryDetails(gfx, data.Passengers, ref currentY);

//                // 5. Footer (Important Notes, Payment)
//                currentY += 15;
//                DrawFooter(gfx, data, ref currentY);

//                using (var stream = new MemoryStream())
//                {
//                    document.Save(stream);
//                    return stream.ToArray();
//                }
//            }
//        }

//        private void DrawPassengerTable(XGraphics gfx, object passengers, ref double currentY)
//        {
//            throw new NotImplementedException();
//        }

//        private void DrawHeader(XGraphics gfx, InvoiceData data, ref double y)
//        {
//            // Logo Placeholder
//            var logoRect = new XRect(Margin, y, 40, 40);
//            gfx.DrawRectangle(XPens.LightGray, logoRect);
//            gfx.DrawString("logo", new XFont("Arial", 8), XBrushes.Black, logoRect, XStringFormats.Center);

//            double textX = Margin + 50;
//            var agencyFont = new XFont("Arial", 9, XFontStyleEx.Bold);
//            var smallFont = new XFont("Arial", 7, XFontStyleEx.Regular);

//            // Agency Details
//            //gfx.DrawString(data.BilledBy.CompanyName, agencyFont, XBrushes.Black, textX, y + 10);
//            //gfx.DrawString(data.BilledBy.Address, smallFont, XBrushes.Black, textX, y + 20);
//           // gfx.DrawString($"Contact No: {data.BilledBy.Phone}", smallFont, XBrushes.Black, textX, y + 30);

//            // Center "E-Ticket"
//            var titleFont = new XFont("Arial", 18, XFontStyleEx.Bold);
//            gfx.DrawString("E-Ticket", titleFont, XBrushes.Black, new XRect(0, y, PageWidth, 40), XStringFormats.Center);

//            // Right Side
//            double rightX = PageWidth - Margin - 120;

//            // "Confirmed" Badge
//            var badgeRect = new XRect(PageWidth - Margin - 80, y, 80, 20);
//            gfx.DrawRoundedRectangle(new XPen(XColors.Green, 1), new XSolidBrush(XColors.White), badgeRect, new XSize(5, 5));
//            gfx.DrawString("Confirmed", new XFont("Arial", 9, XFontStyleEx.Bold), XBrushes.Green, badgeRect, XStringFormats.Center);

//            // PNR Info
//            y += 25;
//            var pnrFont = new XFont("Arial", 10, XFontStyleEx.Bold);
//            //gfx.DrawString($"PNR: {data.PNR}", pnrFont, XBrushes.Blue, PageWidth - Margin, y, XStringFormats.TopRight);

//            y += 12;
//           // gfx.DrawString($"Issued Date: {data.InvoiceDate}", smallFont, XBrushes.Gray, PageWidth - Margin, y, XStringFormats.TopRight);

//            y = Math.Max(y, Margin + 40) + 20;
//        }

//        //private void DrawPassengerTable(XGraphics gfx, List<PassengerDetails> passengers, ref double y)
//        //{
//        //    // Headers: First Name, Last Name, Passenger Type, GST No.
//        //    // Using a simple blue strip header
//        //    double[] widths = { 150, 150, 100, 135 }; // Fit to width
//        //    // Normalize
//        //    double totalFixed = 0; foreach (var w in widths) totalFixed += w;
//        //    double scale = (PageWidth - 2 * Margin) / totalFixed;
//        //    for (int k = 0; k < widths.Length; k++) widths[k] *= scale;

//        //    string[] headers = { "First Name", "Last Name", "Passenger Type", "GST No." };

//        //    // Header Row
//        //    var headerRect = new XRect(Margin, y, PageWidth - 2 * Margin, 20);
//        //    gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.Lavender)), headerRect); // Light Blue

//        //    double x = Margin;
//        //    var hFont = new XFont("Arial", 8, XFontStyleEx.Bold);
//        //    for (int i = 0; i < headers.Length; i++)
//        //    {
//        //        var r = new XRect(x, y, widths[i], 20);
//        //        gfx.DrawString(headers[i], hFont, XBrushes.Black, new XRect(x + 5, y, widths[i], 20), XStringFormats.CenterLeft);
//        //        x += widths[i];
//        //    }
//        //    // Line below header
//        //    // gfx.DrawLine(XPens.LightGray, Margin, y + 20, PageWidth - Margin, y + 20);
//        //    y += 20;

//        //    // Rows
//        //    var rFont = new XFont("Arial", 8, XFontStyleEx.Bold); // Names appear bold in image
//        //    foreach (var p in passengers)
//        //    {
//        //        // Simple splitting logic for First/Last if provided as full name in PaxName
//        //        var parts = p.PaxName.Split(' ');
//        //        string first = parts.Length > 0 ? parts[0] + (parts.Length > 2 ? " " + parts[1] : "") : "";
//        //        string last = parts.Length > 1 ? parts[parts.Length - 1] : "";
//        //        if (parts.Length == 1) { first = parts[0]; last = ""; }

//        //        string[] vals = { "Mr " + p.PaxName, last, p.Type ?? "Adult", "--" }; // Using full name in first col as per image usually showing full name 
//        //        // Actually image shows "First Name" column has "Mr MOHAMMAD NOORSAID", "Last Name" has "ANSARI".
//        //        // Our model has PaxName full. Let's just put full name in First Name col for now or keep logic.
//        //        // Re-reading image: "Mr MOHAMMAD NOORSAID" under First Name, "ANSARI" under Last Name.
//        //        if (p.PaxName.Contains(" "))
//        //        {
//        //            int lastSpace = p.PaxName.LastIndexOf(' ');
//        //            first = "Mr " + p.PaxName.Substring(0, lastSpace);
//        //            last = p.PaxName.Substring(lastSpace + 1);
//        //        }
//        //        else
//        //        {
//        //            first = "Mr " + p.PaxName;
//        //            last = "";
//        //        }

//        //        vals = new string[] { first, last, p.Type ?? "Adult", "--" };

//        //        x = Margin;
//        //        for (int i = 0; i < vals.Length; i++)
//        //        {
//        //            gfx.DrawString(vals[i], rFont, XBrushes.Gray, new XRect(x + 5, y, widths[i], 30), XStringFormats.CenterLeft);
//        //            x += widths[i];
//        //        }

//        //        // Separator line
//        //        gfx.DrawLine(XPens.LightGray, Margin, y + 30, PageWidth - Margin, y + 30);
//        //        y += 30;
//        //    }
//        //}

//        private void DrawFlightDetails(XGraphics gfx, List<PassengerDetails> passengers, ref double y)
//        {
//            // Header Bar
//            var headerRect = new XRect(Margin, y, PageWidth - 2 * Margin, 20);
//            gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.Lavender)), headerRect);

//            var hFont = new XFont("Arial", 8, XFontStyleEx.Bold);
//            gfx.DrawString("Flight Details", hFont, XBrushes.Black, new XRect(Margin + 10, y, 200, 20), XStringFormats.CenterLeft);
//            gfx.DrawString("Departure", hFont, XBrushes.Black, new XRect(Margin + 200, y, 150, 20), XStringFormats.CenterLeft);
//            gfx.DrawString("Arrival", hFont, XBrushes.Black, new XRect(Margin + 400, y, 100, 20), XStringFormats.CenterLeft);
//            y += 20;

//            // Sub Header "Departure Flight"
//            var subHeaderRect = new XRect(Margin, y, PageWidth - 2 * Margin, 20);
//            gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.AliceBlue)), subHeaderRect);
//            gfx.DrawString("Departure Flight", new XFont("Arial", 8, XFontStyleEx.Bold), XBrushes.Black, new XRect(Margin + 10, y, 200, 20), XStringFormats.CenterLeft);
//            y += 20;

//            // For simplicity, showing 1st passenger's flight info as the "Departure Flight" info for the ticket
//            // In reality this might iterate sectors.
//            var p = passengers.FirstOrDefault();
//            if (p != null)
//            {
//                double rowHeight = 80;
//                double x = Margin;

//                // Airline Info
//                // Logo placeholder
//                var iconRect = new XRect(x + 10, y + 10, 20, 20);
//                gfx.DrawRoundedRectangle(XPens.Orange, new XSolidBrush(XColors.Orange), iconRect, new XSize(2, 2)); // Fake airline logo
//                gfx.DrawString("X", new XFont("Arial", 10, XFontStyleEx.Bold), XBrushes.White, iconRect, XStringFormats.Center);

//                var bold = new XFont("Arial", 9, XFontStyleEx.Bold);
//                var reg = new XFont("Arial", 8, XFontStyleEx.Regular);
//                var sm = new XFont("Arial", 7, XFontStyleEx.Regular);

//                // Flight Name/No
//                gfx.DrawString(p.AirlineName ?? "Airline", bold, XBrushes.Black, x + 40, y + 15);
//                gfx.DrawString(p.Flight, bold, XBrushes.Black, x + 40, y + 25);
//                gfx.DrawString($"Economy, Class {p.Class}", reg, XBrushes.Gray, x + 40, y + 38);
//                gfx.DrawString($"Aircraft {p.Aircraft ?? "Unk"}", sm, XBrushes.Gray, x + 40, y + 50);

//                // Departure
//                double depX = Margin + 200;
//                var sectors = p.Sectors?.Split('-') ?? new string[] { "DEL", "BOM" };
//                string fromCode = sectors.Length > 0 ? sectors[0] : "DEL";
//                string toCode = sectors.Length > 1 ? sectors[1] : "BOM";

//                gfx.DrawString(fromCode, bold, XBrushes.Black, depX, y + 15);
//                gfx.DrawString(p.FromAirportName ?? "(Airport Name)", reg, XBrushes.Gray, depX, y + 30);
//                gfx.DrawString(p.FromTerminal ?? "Terminal 1", reg, XBrushes.Gray, depX, y + 42);
//                gfx.DrawString(p.DepDate + " " + p.DepTime, bold, XBrushes.Black, depX, y + 55);

//                // Icon (Plane)
//                // Draw a simple line with plane symbol
//                double midX = Margin + 350;
//                gfx.DrawLine(new XPen(XColors.LightGray, 1) { DashStyle = XDashStyle.Dot }, midX, y + 30, midX + 40, y + 30);
//                // Plane icon placeholder
//                gfx.DrawString("✈", new XFont("Arial", 12), XBrushes.Orange, midX + 15, y + 33, XStringFormats.Center);

//                // Arrival
//                double arrX = Margin + 400;
//                gfx.DrawString(toCode, bold, XBrushes.Black, arrX, y + 15);
//                gfx.DrawString(p.ToAirportName ?? "(Airport Name)", reg, XBrushes.Gray, arrX, y + 30);
//                gfx.DrawString(p.ToTerminal ?? "Terminal 2", reg, XBrushes.Gray, arrX, y + 42);
//                gfx.DrawString(p.ArrDate + " " + p.ArrTime, bold, XBrushes.Black, arrX, y + 55);

//                // Box border
//                gfx.DrawRectangle(XPens.LightGray, Margin, y, PageWidth - 2 * Margin, rowHeight);
//                y += rowHeight;
//            }
//        }

//        private void DrawAncillaryDetails(XGraphics gfx, List<PassengerDetails> passengers, ref double y)
//        {
//            // Header
//            var headerRect = new XRect(Margin, y, (PageWidth - 2 * Margin) * 0.7, 20); // 70% width
//            gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.Lavender)), headerRect);
//            gfx.DrawString("Ancillary Details", new XFont("Arial", 8, XFontStyleEx.Bold), XBrushes.Black, new XRect(Margin + 10, y, 100, 20), XStringFormats.CenterLeft);

//            // Barcode header
//            var bcHeaderRect = new XRect(Margin + headerRect.Width, y, PageWidth - 2 * Margin - headerRect.Width, 20);
//            gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.AliceBlue)), bcHeaderRect);
//            gfx.DrawString("Barcode", new XFont("Arial", 8, XFontStyleEx.Bold), XBrushes.Black, bcHeaderRect, XStringFormats.Center);

//            y += 20;

//            // Sub Header (Departure Flight)
//            var subHeaderRect = new XRect(Margin, y, PageWidth - 2 * Margin, 20);
//            // gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.WhiteSmoke)), subHeaderRect);
//            gfx.DrawString("Departure Flight", new XFont("Arial", 8, XFontStyleEx.Bold), XBrushes.Black, new XRect(Margin + 10, y, 200, 20), XStringFormats.CenterLeft);
//            y += 20;

//            double ancillaryWidth = (PageWidth - 2 * Margin) * 0.7;
//            double barcodeWidth = (PageWidth - 2 * Margin) * 0.3;

//            // Only draw for first passenger or loop? Image shows "Mr MOHAMMAD..."
//            foreach (var p in passengers)
//            {
//                double rowStartY = y;
//                // Passenger Name
//                gfx.DrawString("Mr " + p.PaxName, new XFont("Arial", 9, XFontStyleEx.Bold), XBrushes.Gray, Margin + 10, y + 10);
//                y += 20;

//                // Columns: Baggage (Cabin, Checkin, Excess), Seat, Meal, Special
//                // Using icons + text
//                double colW = ancillaryWidth / 4;
//                double x = Margin;

//                var bold = new XFont("Arial", 8, XFontStyleEx.Bold);
//                var reg = new XFont("Arial", 7, XFontStyleEx.Regular);

//                // Baggage
//                gfx.DrawString("CHECK-IN", new XFont("Arial", 6, XFontStyleEx.Bold), XBrushes.Orange, x + 20, y);
//                gfx.DrawString(p.CheckInBaggage ?? "15Kg", bold, XBrushes.Black, x + 20, y + 10);
//                gfx.DrawString("CABIN", new XFont("Arial", 6, XFontStyleEx.Bold), XBrushes.Orange, x + 20, y + 20);
//                gfx.DrawString(p.CabinBaggage ?? "7Kg", bold, XBrushes.Black, x + 20, y + 30);

//                x += colW;
//                // Seat
//                gfx.DrawString("SEAT", new XFont("Arial", 6, XFontStyleEx.Bold), XBrushes.Orange, x, y);
//                gfx.DrawString(p.Seat ?? "--", bold, XBrushes.Black, x, y + 10);

//                x += colW;
//                // Meal
//                gfx.DrawString("MEAL", new XFont("Arial", 6, XFontStyleEx.Bold), XBrushes.Orange, x, y);
//                gfx.DrawString(p.Meal ?? "--", bold, XBrushes.Black, x, y + 10);

//                x += colW;
//                // Special
//                gfx.DrawString("SPECIAL SERVICE", new XFont("Arial", 6, XFontStyleEx.Bold), XBrushes.Orange, x, y);
//                gfx.DrawString("--", bold, XBrushes.Black, x, y + 10);

//                // Barcode Area
//                var bcRect = new XRect(Margin + ancillaryWidth + 10, rowStartY + 5, barcodeWidth - 20, 40);
//                gfx.DrawRectangle(XPens.Black, bcRect); // Placeholder
//                // Simulating barcode bars
//                var r = new Random();
//                for (int k = 0; k < bcRect.Width; k += 2)
//                {
//                    if (r.Next(0, 2) == 0)
//                        gfx.DrawLine(XPens.Black, bcRect.Left + k, bcRect.Top, bcRect.Left + k, bcRect.Bottom);
//                }

//                y += 50;
//                // Frame
//                gfx.DrawRectangle(XPens.LightGray, Margin, rowStartY, PageWidth - 2 * Margin, y - rowStartY);
//            }
//        }

//        private void DrawFooter(XGraphics gfx, InvoiceData data, ref double y)
//        {
//            double h = 120;
//            // Split 60% Left, 40% Right
//            double leftW = (PageWidth - 2 * Margin) * 0.65;
//            double rightW = (PageWidth - 2 * Margin) - leftW;

//            // Left: Important
//            var impRect = new XRect(Margin, y, leftW, h);
//            // gfx.DrawRectangle(XPens.LightGray, impRect);

//            var bRed = new XFont("Arial", 8, XFontStyleEx.Bold);
//            var reg = new XFont("Arial", 7, XFontStyleEx.Regular);

//            double ly = y + 10;
//            gfx.DrawString("Important: This is an Electronic Ticket. Passengers must carry a valid photo ID.", bRed, XBrushes.Red, new XRect(Margin, ly, leftW, 20), XStringFormats.TopLeft);
//            ly += 20;

//            string dummyTerms = "Carriage and other services provided by the carrier are subject to conditions of carriage which hereby incorporated by reference... \n\nNote: We recommend purchasing travel insurance...";
//            var tf = new XTextFormatter(gfx);
//            tf.DrawString(dummyTerms, reg, XBrushes.Black, new XRect(Margin, ly, leftW - 10, h - 30));

//            // Right: Payment
//            double rx = Margin + leftW;
//            var headRect = new XRect(rx, y, rightW, 20);
//            gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.Lavender)), headRect);
//            gfx.DrawString("Payment Details", new XFont("Arial", 8, XFontStyleEx.Bold), XBrushes.Black, new XRect(rx + 5, y, rightW, 20), XStringFormats.CenterLeft);

//            double ry = y + 20;
//            double tableH = h - 20;
//            // Draw box
//            gfx.DrawRectangle(XPens.LightGray, rx, ry, rightW, tableH);

//            double rowH = 20;
//            void DrawPair(string k, string v, bool total = false)
//            {
//                if (total)
//                {
//                    gfx.DrawRectangle(new XSolidBrush(XColor.FromKnownColor(XKnownColor.WhiteSmoke)), rx, ry, rightW, rowH);
//                }
//                gfx.DrawString(k, new XFont("Arial", 8, total ? XFontStyleEx.Bold : XFontStyleEx.Regular), XBrushes.Black, rx + 5, ry + 12);
//                gfx.DrawString(v, new XFont("Arial", 8, total ? XFontStyleEx.Bold : XFontStyleEx.Regular), XBrushes.Black, rx + rightW - 5, ry + 12, XStringFormats.TopRight);
//                ry += rowH;
//            }

//          //  DrawPair("Fare:", "₹ " + data.FareDetails.Gross.ToString("N2"));
//           // DrawPair("K3/GST:", "₹ " + (data.FareDetails.Cgst + data.FareDetails.Sgst + data.FareDetails.Igst).ToString("N2"));
//          //  DrawPair("Fee & Surcharge:", "₹ " + data.FareDetails.YQTax.ToString("N2")); // using one of the taxes

//            ry = y + h - 25; // stick total to bottom
//          //  DrawPair("Total Amount:", "₹ " + data.FareDetails.NetAmount.ToString("N2"), true);
//        }

//        private void DrawPair(string v, object value)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}
