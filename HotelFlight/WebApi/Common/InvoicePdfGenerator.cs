using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using System;
using System.IO;
using System.Reflection;
namespace WebApi.Common
{
    public class InvoicePdfGenerator
    {
        public byte[] GetFont(string faceName)
        {
            // Adjust the resource name and font file as needed
            var assembly = Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream("YourNamespace.Fonts.Arial.ttf");
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }
        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            // Map all Arial requests to the embedded font
            if (familyName.Equals("Arial", StringComparison.OrdinalIgnoreCase))
                return new FontResolverInfo("Arial#");
            return null;
        }
        public byte[] GenerateInvoice()
        {
            // Create a new PDF document  
            PdfDocument document = new PdfDocument();
            PdfPage page = document.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);
            // CustomFontResolver.Apply();
            CustomFontResolver.Apply();
            var font = new XFont("Arial", 12, XFontStyleEx.Regular);
           // GlobalFontSettings.FontResolver = new CustomFontResolver();
            XFont fontRegular = new XFont("Arial", 10, XFontStyleEx.Bold);
            XFont fontBold = new XFont("Arial", 10, XFontStyleEx.Bold);
            XFont fontHeader = new XFont("Arial", 12, XFontStyleEx.Bold);
            // Define colors (approximated based on typical invoice style)  
            XBrush blackBrush = XBrushes.Black;
            XBrush blueBrush = XBrushes.DarkBlue; // For headers or emphasis  
            XPen borderPen = new XPen(XColors.Black, 0.5);
            // Page margins and starting position  
            double x = 50, y = 50;
            double lineHeight = 15;
            double tableStartY = 150;
            // Header: Company Name and Details  
            gfx.DrawString("travelboutiqueonline", fontHeader, blackBrush, x, y);
            y += 20;
            gfx.DrawString("Invoice No: IW/2425/2697141", fontRegular, blackBrush, x, y);
            gfx.DrawString("Invoice Date: 29-Sep-2024", fontRegular, blackBrush, x + 300, y);
            y += lineHeight;
            gfx.DrawString("PNR: QY8MNF", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("TBO Tek Limited", fontBold, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Regd Office: E-78, South Extn Part- I, New Delhi 110049", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Corp Off: Plot No 728, Udyog Vihar Phase-V, Gurgaon 122016", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Email: info@travelboutiqueonline.com  Web: www.travelboutiqueonline.com", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Phone: 0124-4998999  State: Haryana", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("GSTIN: 06AACCT6259K1ZZ  C1 Number: L74999DL2006PLC155233  PAN: AACCT6259K", fontRegular, blackBrush, x, y);
            // Client Details  
            y += 20;
            gfx.DrawString("Space Knights For Tours And Travels(HYD)", fontBold, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Owner's Name: Mohammad Noorsaid Ansari", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Shop no 144 Babu Khan Estate Hyderabad Hyderabad Hyderabad 500029", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Phone: 8355874480  State: Telangana  PAN: BMXPA6006N", fontRegular, blackBrush, x, y);
            // Table Header  
            y = tableStartY;
            double[] colWidths = { 30, 60, 60, 60, 80, 30, 30, 50, 50, 50, 50, 50, 50, 50, 50, 50, 50, 50 };

            string[] headers = { "S No.", "Ticket No", "Sectors", "Flight", "PAX Name", "Type", "Class", "Fare", "OT Tax", "K3/GST", "YQ Tax", "YR Tax", "Bag.Ch.", "Meal Ch.", "Seat Ch.", "Sp Service Ch.", "Service Charges", "Global Pr. Ch." };
            // Draw table header background  
            gfx.DrawRectangle(XBrushes.LightGray, x, y, 580, 20);
            for (int i = 0; i < headers.Length; i++)
            {
                gfx.DrawString(headers[i], fontBold, blackBrush, x, y + 12);
                x += colWidths[i];
            }
            x = 50;
            y += 20;
            // Fix for CS0847: Ensure all rows in the tableData array have the same number of elements (17 in this case).  
            string[,] tableData = {
               { "1", "020 QY8MNF", "IXB - BOM", "SG168", "MR Sarfraz Akhter", "ADT", "WP", "4,818.00", "1,073.00", "0.00", "0.00", "0.00", "0.00", "0.00", "0.00", "0.00", "0.00" },
               { "2", "020 QY8MNF", "IXB - BOM", "SG168", "MRS Shahnaz Perween", "ADT", "WP", "4,818.00", "1,073.00", "0.00", "0.00", "0.00", "0.00", "0.00", "0.00", "0.00", "0.00" },
               { "3", "020 QY8MNF", "IXB - BOM", "SG168", "MR shad fraz", "INF", "WP", "1,750.00", "0.00", "0.00", "0.00", "0.00", "0.00", "0.00", "0.00", "0.00", "0.00" }
            };
            for (int row = 0; row < tableData.GetLength(0); row++)
            {
                for (int col = 0; col < tableData.GetLength(1); col++)
                {
                    gfx.DrawString(tableData[row, col], fontRegular, blackBrush, x, y + 12);
                    x += colWidths[col];
                }
                x = 50;
                y += 20;
                // Draw row border  
                gfx.DrawRectangle(borderPen, x, y - 20, 580, 20);
            }
            // Billing Summary  
            y += 20;
            gfx.DrawString("Gross: 13,632.00", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Less: 150.12", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Add: 7.50", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Net Receivable: 13,489.00 (₹ 13,489.00)", fontBold, blackBrush, x, y);
            // Service Description Table  
            y += 20;
            gfx.DrawRectangle(XBrushes.LightGray, x, y, 300, 20);
            gfx.DrawString("Service Description", fontBold, blackBrush, x, y + 12);
            gfx.DrawString("SAC", fontBold, blackBrush, x + 100, y + 12);
            gfx.DrawString("Taxable Value", fontBold, blackBrush, x + 150, y + 12);
            gfx.DrawString("IGST @ 18%", fontBold, blackBrush, x + 220, y + 12);
            y += 20;
            gfx.DrawString("Transaction Fees", fontRegular, blackBrush, x, y + 12);
            gfx.DrawString("9985", fontRegular, blackBrush, x + 100, y + 12);
            gfx.DrawString("0.00", fontRegular, blackBrush, x + 150, y + 12);
            gfx.DrawString("0.00", fontRegular, blackBrush, x + 220, y + 12);
            gfx.DrawRectangle(borderPen, x, y, 300, 20);
            // Passenger GST Details  
            y += 30;
            gfx.DrawString("Passenger GST Details:", fontBold, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawRectangle(XBrushes.LightGray, x, y, 300, 20);
            gfx.DrawString("Lead Pax Name", fontBold, blackBrush, x, y + 12);
            gfx.DrawString("GST Number", fontBold, blackBrush, x + 100, y + 12);
            gfx.DrawString("GST Company Email", fontBold, blackBrush, x + 200, y + 12);
            y += 20;
            gfx.DrawString("MR Sarfraz Akhter", fontRegular, blackBrush, x, y + 12);
            gfx.DrawString("-", fontRegular, blackBrush, x + 100, y + 12);
            gfx.DrawString("-", fontRegular, blackBrush, x + 200, y + 12);
            gfx.DrawRectangle(borderPen, x, y, 300, 20);
            // Terms & Conditions  
            y += 30;
            gfx.DrawString("Terms & Conditions:", fontBold, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("This is computer generated invoice signature not required", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("All Cases & Disputes are subject to New Delhi Jurisdiction.", fontRegular, blackBrush, x, y);
            // Second Page (if needed)  
            PdfPage page2 = document.AddPage();
            gfx = XGraphics.FromPdfPage(page2);
            y = 50;
            gfx.DrawString("IMP:", fontBold, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Refunds & Cancelations are subject to Airlines approval.", fontRegular, blackBrush, x, y);
            y += 20;
            gfx.DrawString("CHECK:", fontBold, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Surface charges as included above are to be collected from the customers on our behalf.", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("LATE PAYMENT: Interest @ 24% per annum will be charged on all outstanding bills after due date.", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("VERY IMP.: Kindly check all details carefully to avoid un-necessary complications.", fontRegular, blackBrush, x, y);
            y += 20;
            gfx.DrawString("Democracy", fontBold, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Experience Australia's Brightest Festival Vivid Sydney", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Light | Music | Ideas | Food", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Save the dates: 25th May - 14th June 2025", fontRegular, blackBrush, x, y);
            y += lineHeight;
            gfx.DrawString("Book Now", fontRegular, blackBrush, x, y);
            // Save the document to a MemoryStream and return as byte array  
            using (var stream = new MemoryStream())
            {
                document.Save(stream, false);
                document.Close();
                return stream.ToArray();
            }
        }
    }
}
