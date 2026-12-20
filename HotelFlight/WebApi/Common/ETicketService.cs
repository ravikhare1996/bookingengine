using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using System;
using System.IO;
using System.Reflection;
namespace WebApi.Common
{
    public class ETicketService
    {
        private XPen? brush;
        private XBrush? pen;
        private double x;
        private double y;

        public byte[] GenerateETicketPdf()
        {
         
           using (MemoryStream stream = new MemoryStream())
                {
                    // Create a new PDF document
                    using (PdfDocument document = new PdfDocument())
                    {
                        document.Info.Title = "E-Toket";

                        // Create a page
                        PdfPage page = document.AddPage();
                        XGraphics gfx = XGraphics.FromPdfPage(page);
                        CustomFontResolver.Apply(); // APPLY FIRST!
                        var font = new XFont("Arial", 12);  // THEN use XFont
                        CustomFontResolver.Apply();
                        // Set fonts
                        XFont smallFont = new XFont("Arial", 8, XFontStyleEx.Regular);
                        XFont normalFont = new XFont("Arial", 10, XFontStyleEx.Regular);
                        XFont headerFont = new XFont("Arial", 14, XFontStyleEx.Bold);
                        XFont titleFont = new XFont("Arial", 16, XFontStyleEx.Bold);
                    XFont VerysmallFont = new XFont("Arial", 6, XFontStyleEx.Regular);

                    XFont boldFont = new XFont("Arial", 10, XFontStyleEx.Regular);

                    // Define margins and starting position
                    double marginLeft = 40;
                        double marginRight = 40;
                        double yPosition = 20;
                    XPen pen = new XPen(XColors.LightGray, 8);       
                    XBrush brush = XBrushes.LightGray;            

                    // Position and size
                    double x = 30;    
                    double y = 30;
                    double width = 550;
                    double height = 800;
                    gfx.DrawString("01/01/25, 5:50 PM", smallFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                    gfx.DrawString("E-Tiket", normalFont, XBrushes.Black, new XPoint(page.Width / 2, yPosition), XStringFormats.Center);
                    // Fix for the reported errors
                    gfx.DrawRectangle(pen, brush, x, y, width, height);
                    // Header: Date and Time
                        yPosition += 17;
                        // Placeholder for Logo (erese)
                        //gfx.DrawString("[Logo: erese]", smallFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        // E-Toket Title
                        gfx.DrawString("E-Tiket", titleFont, XBrushes.Black, new XPoint(page.Width / 2, yPosition), XStringFormats.Center);
                        // Status: Confirmed
                        gfx.DrawRectangle(XBrushes.DarkGreen, page.Width - marginRight - 60, yPosition - 15, 60, 20);
                        gfx.DrawString("Confirmed", smallFont, XBrushes.White, new XPoint(page.Width - marginRight - 50, yPosition + 2));
                        yPosition += 20;
                        // Agency Details
                        gfx.DrawString("Logo", normalFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        yPosition += 15;
                        gfx.DrawString("Space Knights For Tours And Traveles(HYD) ", headerFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        yPosition += 12;
                        gfx.DrawString("Shop no 144 Babu Khan Estate Hyderabad", VerysmallFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        yPosition += 12;
                        gfx.DrawString("Hyderabad", VerysmallFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        yPosition += 12;
                        gfx.DrawString("Contact No: 8355874480", VerysmallFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        // PNR and Issued Date
                        gfx.DrawString("PNR: AI-CGZ424", normalFont, XBrushes.Blue, new XPoint(page.Width - marginRight - 150, yPosition - 45));
                        gfx.DrawString("Issued Date: Fri, 06-Jun-2025 16:13", smallFont, XBrushes.Black, new XPoint(page.Width - marginRight - 150, yPosition - 30));
                        yPosition += 20;

                    // Table settings
                    // Table settings
                    double tableX = marginLeft;
                    double tableY = yPosition;
                    double[] columnWidths = { 80, 80, 100, 100, 100, 80 };
                    double rowHeight = 20;

                    // Column Headers
                    string[] headers = { "First Name", "Last Name", "Passenger Type", "E-Ticket Number", "Frequent Flyer No.", "GST No." };

                    // Define colors
                    XBrush headerBrush = new XSolidBrush(XColor.FromArgb(173, 216, 230)); // Light Blue (RGB: 173, 216, 230)
                    XBrush rowBrush = XBrushes.White; // White rows
                    XPen borderPen = new XPen(XColors.Black, 0.5);

                    // Draw Header Background
                    gfx.DrawRectangle(headerBrush, tableX, tableY, columnWidths.Sum(), rowHeight);

                    // Draw Header Text with borders
                    double currentX = tableX;
                    for (int i = 0; i < headers.Length; i++)
                    {
                        gfx.DrawRectangle(borderPen, currentX, tableY, columnWidths[i], rowHeight); // Border
                        gfx.DrawString(headers[i], boldFont, XBrushes.Black, new XRect(currentX, tableY, columnWidths[i], rowHeight), XStringFormats.Center);
                        currentX += columnWidths[i];
                    }

                    // Move to next row
                    tableY += rowHeight;

                    // Example Passenger Row
                    string[] passengerData = { "Mohammad", "Ansari", "Adult", "0982565646629", "-", "-" };
                    currentX = tableX;
                    for (int i = 0; i < passengerData.Length; i++)
                    {
                        gfx.DrawRectangle(borderPen, currentX, tableY, columnWidths[i], rowHeight); // Border
                        gfx.DrawRectangle(rowBrush, currentX, tableY, columnWidths[i], rowHeight);   // Fill (white)
                        gfx.DrawString(passengerData[i], normalFont, XBrushes.Black, new XRect(currentX, tableY, columnWidths[i], rowHeight), XStringFormats.Center);
                        currentX += columnWidths[i];
                    }

                    // Update yPosition for further drawing
                    yPosition = tableY + rowHeight;

                    yPosition += 15;

                        //// Draw table row
                        //gfx.DrawString("Mr Mohammed Noorsaid", normalFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        //gfx.DrawString("Ansari", normalFont, XBrushes.Black, new XPoint(marginLeft + 100, yPosition));
                        //gfx.DrawString("Adult", normalFont, XBrushes.Black, new XPoint(marginLeft + 200, yPosition));
                        //gfx.DrawString("098256546629", normalFont, XBrushes.Black, new XPoint(marginLeft + 300, yPosition));
                        //gfx.DrawString("-", normalFont, XBrushes.Black, new XPoint(marginLeft + 400, yPosition));
                        //gfx.DrawString("-", normalFont, XBrushes.Black, new XPoint(marginLeft + 500, yPosition));
                        //yPosition += 20;

                        //// Flight Details Section (Blue Background)
                        //double flightSectionHeight = 80;
                        //gfx.DrawRectangle(XBrushes.LightBlue, marginLeft, yPosition, page.Width - marginLeft - marginRight, flightSectionHeight);
                        //yPosition += 15;

                        //// Departure and Arrival
                        //gfx.DrawString("Wogod Bohitio", headerFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        //yPosition += 20;

                        //// Departure
                        //gfx.DrawString("POPERETE FLIGHT:", normalFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        //gfx.DrawString("PR INDOLE AF 58006", normalFont, XBrushes.Red, new XPoint(marginLeft + 100, yPosition));
                        //gfx.DrawString("BOM", normalFont, XBrushes.Black, new XPoint(marginLeft, yPosition + 15));
                        //gfx.DrawString("Mumbai", smallFont, XBrushes.Black, new XPoint(marginLeft, yPosition + 30));
                        //gfx.DrawString("Sat, 07-Jun-2025 20:15 SR 26", normalFont, XBrushes.Black, new XPoint(marginLeft, yPosition + 45));
                        //gfx.DrawString("Airline One DI", smallFont, XBrushes.Black, new XPoint(marginLeft + 100, yPosition + 15));
                        //gfx.DrawString("Aline MR - VN1U7", smallFont, XBrushes.Black, new XPoint(marginLeft + 100, yPosition + 30));

                        //// Arrival
                        //gfx.DrawString("HYD", normalFont, XBrushes.Black, new XPoint(page.Width - marginRight - 200, yPosition));
                        //gfx.DrawString("Hyderabad", smallFont, XBrushes.Black, new XPoint(page.Width - marginRight - 200, yPosition + 15));
                        //gfx.DrawString("Sun, 07-Jun-2025 20:15 DE 30", normalFont, XBrushes.Black, new XPoint(page.Width - marginRight - 200, yPosition + 30));

                        //// Airplane Icon Placeholder
                        //gfx.DrawString("[Airplane Icon]", smallFont, XBrushes.Black, new XPoint(page.Width / 2, yPosition + 15));
                        //yPosition += flightSectionHeight;

                        //// Ancillary Details
                        //double ancillarySectionHeight = 100;
                        //gfx.DrawRectangle(XBrushes.LightGray, marginLeft, yPosition, page.Width - marginLeft - marginRight, ancillarySectionHeight);
                        //yPosition += 15;

                        //gfx.DrawString("Ancillary Details", headerFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        //yPosition += 20;

                        //gfx.DrawString("Departure FLIGHT:", normalFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        //gfx.DrawString("DOM - EHD", normalFont, XBrushes.Black, new XPoint(marginLeft + 100, yPosition));
                        //gfx.DrawString("AI 5800", normalFont, XBrushes.Black, new XPoint(marginLeft + 200, yPosition));
                        //yPosition += 15;

                        //gfx.DrawString("Mr Mohammed Noorsaid Ansari", normalFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        //yPosition += 15;

                        //// Baggage and Icons
                        //gfx.DrawString("Baggage", normalFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        //gfx.DrawString("[Baggage Icon]", smallFont, XBrushes.Black, new XPoint(marginLeft + 100, yPosition));
                        //gfx.DrawString("[Seat Icon]", smallFont, XBrushes.Black, new XPoint(marginLeft + 150, yPosition));
                        //gfx.DrawString("[Meal Icon]", smallFont, XBrushes.Black, new XPoint(marginLeft + 200, yPosition));
                        //gfx.DrawString("[Special Service Icon]", smallFont, XBrushes.Black, new XPoint(marginLeft + 250, yPosition));
                        //yPosition += 15;

                        //gfx.DrawString("Cabin Included", normalFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        //yPosition += 15;
                        //gfx.DrawString("Check-In: 15KG (1 piece)", normalFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        //yPosition += 15;
                        //gfx.DrawString("Excess: -", normalFont, XBrushes.Black, new XPoint(marginLeft, yPosition));

                        //// Barcode Placeholder
                        //gfx.DrawString("[Barcode]", normalFont, XBrushes.Black, new XPoint(page.Width - marginRight - 100, yPosition - 60));
                        //yPosition += 20;

                        //// Footer: Important Note and Payment Details
                        //gfx.DrawString("Important: This is an Electronic Ticket. Passengers must cary a void photo ID for Check-in at the Airport.", smallFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        //yPosition += 15;
                        //gfx.DrawString("Cootiongo and witen porices procidod by the contior are subjoct to conditones of cootigo within horitly hotommined as offerent. Elose noedididid to thay be the offictont; but the botter adoloor. Iotto polieopon S toching hoto byo offering clatintine at toop a poontly office at thod cootigo S dilotones and Wloope cotocontod may be dogficont and the ocorotco poocong; unit a hoed conger. Floute toe the botify in cootoro.", smallFont, XBrushes.Black, new XPoint(marginLeft, yPosition), XStringFormats.TopLeft);
                        //yPosition += 60;

                        //gfx.DrawString("Nolo: Ylo mecooacod porotiching a hootel hormanco tho yod the Pleoco cootory by throo hootel oritiloot to porotich hootel hocoopo.", smallFont, XBrushes.Black, new XPoint(marginLeft, yPosition));
                        //yPosition += 15;

                        //// Payment Details
                        //gfx.DrawString("Feygrecor Cootitc", headerFont, XBrushes.Black, new XPoint(page.Width - marginRight - 150, yPosition - 105));
                        //gfx.DrawString("Fare:", normalFont, XBrushes.Black, new XPoint(page.Width - marginRight - 150, yPosition - 90));
                        //gfx.DrawString("₹ 1,295.00", normalFont, XBrushes.Black, new XPoint(page.Width - marginRight - 80, yPosition - 90));
                        //gfx.DrawString("K3/GST:", normalFont, XBrushes.Black, new XPoint(page.Width - marginRight - 150, yPosition - 75));
                        //gfx.DrawString("₹ 1,146.00", normalFont, XBrushes.Black, new XPoint(page.Width - marginRight - 80, yPosition - 75));
                        //gfx.DrawString("Fee & Surcharge:", normalFont, XBrushes.Black, new XPoint(page.Width - marginRight - 150, yPosition - 60));
                        //gfx.DrawString("₹ 319.00", normalFont, XBrushes.Black, new XPoint(page.Width - marginRight - 80, yPosition - 60));
                        //gfx.DrawString("Total Amount:", normalFont, XBrushes.Black, new XPoint(page.Width - marginRight - 150, yPosition - 45));
                        //gfx.DrawString("₹ 1,528.00", normalFont, XBrushes.Black, new XPoint(page.Width - marginRight - 80, yPosition - 45));

                        // Save the document to the memory stream
                        document.Save(stream, false);
                    }

                    return stream.ToArray();
             }
            
        }
    }
}
 