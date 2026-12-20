using PdfSharp.Drawing;
using PdfSharp.Pdf;
using QRCoder;
using System.Globalization;
using WebApi.Models;

namespace WebApi.Services;

public class HotelInvoicePdfService : IHotelInvoicePdfService
{
    public byte[] GenerateHotelInvoicePdf(HotelInvoiceData data)
    {
        using var layout = new InvoiceLayout(data);
        return layout.Render();
    }

    // Each request owns its document and graphics; no shared mutable rendering state.
    private sealed class InvoiceLayout(HotelInvoiceData data) : IDisposable
    {
        private const double Left = 36, Width = 523, Bottom = 784;
        private readonly PdfDocument document = new();
        private readonly XFont body = new("Arial", 9);
        private readonly XFont small = new("Arial", 8);
        private readonly XFont bold = new("Arial", 10, XFontStyleEx.Bold);
        private readonly XFont title = new("Arial", 23, XFontStyleEx.Bold);
        private readonly XSolidBrush ink = Brush("182D43"), muted = Brush("617185"), teal = Brush("087F8C"), pale = Brush("F2F6F9");
        private XGraphics gfx = null!;
        private double y;
        private static XSolidBrush Brush(string hex) => new(XColor.FromArgb(Convert.ToInt32(hex[..2], 16), Convert.ToInt32(hex[2..4], 16), Convert.ToInt32(hex[4..], 16)));
        private static string Money(decimal? value) => value?.ToString("N2", CultureInfo.InvariantCulture) ?? "Not provided";
        private static string Join(params string?[] values) => string.Join("  |  ", values.Where(v => !string.IsNullOrWhiteSpace(v)));

        private void NewPage()
        {
            gfx?.Dispose();
            var page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            gfx = XGraphics.FromPdfPage(page);
            gfx.DrawRectangle(teal, 0, 0, page.Width.Point, 5);
            y = 35;
            if (document.PageCount > 1)
            {
                Text("HOTEL INVOICE / CONTINUED", bold, ink, Left, y);
                y += 20;
            }
        }
        private void Ensure(double height) { if (y + height > Bottom) NewPage(); }
        private void Text(string text, XFont font, XBrush brush, double x, double top)
            => gfx.DrawString(text, font, brush, new XRect(x, top, Width, 30), XStringFormats.TopLeft);
        private List<string> Wrap(string? text, XFont font, double width)
        {
            var lines = new List<string>();
            if (string.IsNullOrWhiteSpace(text)) return lines;
            foreach (var paragraph in text.Replace("\r", "").Split('\n'))
            {
                var rest = paragraph;
                do
                {
                    var count = rest.Length;
                    while (count > 1 && gfx.MeasureString(rest[..count], font).Width > width) count--;
                    if (count < rest.Length)
                    {
                        var space = rest.LastIndexOf(' ', count - 1, count);
                        if (space > 0) count = space;
                    }
                    lines.Add(rest[..count]);
                    rest = rest[count..].TrimStart();
                } while (rest.Length > 0);
            }
            return lines;
        }
        private void Paragraph(string? text, XFont? font = null, XBrush? brush = null)
        {
            foreach (var line in Wrap(text, font ?? body, Width))
            {
                Ensure(14);
                Text(line, font ?? body, brush ?? ink, Left, y);
                y += 14;
            }
        }
        private void Section(string label)
        {
            Ensure(40);
            y += 12;
            Text(label.ToUpperInvariant(), bold, teal, Left, y);
            y += 21;
        }
        private void Columns(string[][] values, string[] labels, bool background = false)
        {
            var columnWidth = Width / values.Length;
            var lines = values.Select(v => v.SelectMany(s => Wrap(s, body, columnWidth - 28)).ToList()).ToArray();
            int count = lines.Max(v => v.Count), offset = 0;
            do
            {
                Ensure(55);
                int take = Math.Min(Math.Max(1, count - offset), (int)((Bottom - y - 32) / 14));
                var height = 32 + take * 14;
                if (background) gfx.DrawRectangle(pale, Left, y, Width, height);
                for (var i = 0; i < values.Length; i++)
                {
                    double x = Left + i * columnWidth + (background ? 12 : 0);
                    Text(labels[i], small, teal, x, y + 7);
                    for (var j = 0; j < take && offset + j < lines[i].Count; j++)
                        Text(lines[i][offset + j], body, ink, x, y + 25 + j * 14);
                }
                y += height;
                offset += take;
                if (offset < count) NewPage();
            } while (offset < count);
            y += 6;
        }
        private void Room(RoomPriceDetail room, int index)
        {
            var heading = Join(room.RoomType, room.RoomName);
            Ensure(Math.Min(700, Wrap($"{index:00}   {heading}", bold, Width).Count * 14 + 113));
            Paragraph($"{index:00}   {heading}", bold);
            y += 5;
            Columns(
                [[Money(room.RoomRate)], [Money(room.ExtraAdult)], [Money(room.ExtraChild)], [Money(room.ExtraCharges)], [Money(room.Discount)]],
                ["ROOM RATE", "EXTRA ADULT", "EXTRA CHILD", "EXTRA CHARGES", "DISCOUNT"], true);
            Columns(
                [[Money(room.Tax)], [Money(room.Payments)], [Money(room.Refund)], [Money(room.AmountInclTax)]],
                ["TAX", "PAYMENTS", "REFUND", "AMOUNT INCL. TAX"], true);
            y += 4;
        }
        private void Summary()
        {
            var t = data.Totals!;
            Ensure(190);
            y += 10;
            Text("PAYMENT SUMMARY", bold, teal, Left, y);
            Text("All amounts in INR", small, muted, Left, y + 20);
            double x = 285, w = 274;
            void Row(string label, decimal? value)
            {
                Text(label, body, muted, x + 12, y);
                var amount = Money(value);
                Text(amount, body, ink, x + w - 12 - gfx.MeasureString(amount, body).Width, y);
                y += 18;
            }
            Row("Room price excl. tax", t.TotalRoomPriceExclTax);
            Row("Extra charges", t.TotalExtraCharges);
            Row("Discount", t.TotalDiscount);
            Row("Tax", t.TotalTax);
            gfx.DrawRectangle(ink, x, y, w, 33);
            Text("TOTAL", bold, XBrushes.White, x + 12, y + 10);
            var total = "INR " + Money(t.TotalAmountInclTax);
            Text(total, bold, XBrushes.White, x + w - 12 - gfx.MeasureString(total, bold).Width, y + 10);
            y += 42;
            Row("Paid amount", t.TotalPaidAmount);
            Row("Refund", t.Refund);
            Row("Pay at hotel", t.PayAtHotel);
            y += 8;
        }
        public byte[] Render()
        {
            document.Info.Title = $"Hotel Invoice {data.ReservationNo}";
            NewPage();
            var heading = string.IsNullOrWhiteSpace(data.InvoiceTitle) ? "PROFORMA INVOICE" : data.InvoiceTitle;
            foreach (var line in Wrap(heading, title, Width - 100))
            {
                Ensure(30); Text(line, title, ink, Left, y); y += 29;
            }
            Text("HOTEL RESERVATION", small, teal, Left, y + 4);
            using (var generator = new QRCodeGenerator())
            using (var code = generator.CreateQrCode(string.IsNullOrWhiteSpace(data.InvoiceNumber) ? data.ReservationNo! : data.InvoiceNumber, QRCodeGenerator.ECCLevel.Q))
            {
                var matrix = code.ModuleMatrix;
                double size = 64d / matrix.Count;
                for (int row = 0; row < matrix.Count; row++)
                    for (int col = 0; col < matrix.Count; col++)
                        if (matrix[row][col]) gfx.DrawRectangle(ink, 495 + col * size, 30 + row * size, size, size);
            }
            y = Math.Max(105, y + 27);
            Columns([[data.InvoiceNumber], [data.ReservationNo!], [data.BookingDate ?? "-"]], ["INVOICE NUMBER", "RESERVATION", "BOOKED ON"], true);
            y += 5;
            var hotel = data.Hotel!; var guest = data.PrimaryGuest!;
            Columns([
                [hotel.Name!, hotel.Address ?? "", Join(hotel.Phone, hotel.Email), hotel.Website ?? ""],
                [guest.Name!, guest.Address ?? "", Join(guest.Phone, guest.Email), guest.CompanyName ?? "", string.IsNullOrWhiteSpace(guest.GSTIN) ? "" : $"GSTIN: {guest.GSTIN}"]
            ], ["PROPERTY", "PRIMARY GUEST"]);
            var stay = data.BookingDetails!;
            y += 6;
            Columns([[Join(stay.CheckInDate, stay.CheckInTime)], [Join(stay.CheckOutDate, stay.CheckOutTime)], [$"{stay.Nights} night{(stay.Nights == 1 ? "" : "s")}", stay.RoomSummary ?? "", stay.PaxSummary ?? ""]], ["CHECK-IN", "CHECK-OUT", "YOUR STAY"], true);
            Section("Price details / INR");
            var index = 0;
            foreach (var room in data.RoomBreakup!) Room(room, ++index);
            Summary();
            if (!string.IsNullOrWhiteSpace(guest.GuestNote)) { Section("Guest note"); Paragraph(guest.GuestNote); }
            if (!string.IsNullOrWhiteSpace(data.CancellationPolicy)) { Section("Cancellation policy"); Paragraph(data.CancellationPolicy, small, muted); }
            if (!string.IsNullOrWhiteSpace(data.FooterText)) { y += 14; Paragraph(data.FooterText, body, teal); }
            gfx.Dispose(); gfx = null!;
            for (int i = 0; i < document.PageCount; i++)
            {
                using var footer = XGraphics.FromPdfPage(document.Pages[i]);
                footer.DrawLine(new XPen(XColor.FromArgb(221, 228, 235)), Left, 804, Left + Width, 804);
                footer.DrawString("HOTEL INVOICE", small, muted, Left, 822);
                footer.DrawString($"{i + 1} / {document.PageCount}", small, muted, new XRect(Left, 811, Width, 15), XStringFormats.TopRight);
            }
            using var output = new MemoryStream(); document.Save(output); return output.ToArray();
        }
        public void Dispose() { gfx?.Dispose(); document.Dispose(); }
    }
}


