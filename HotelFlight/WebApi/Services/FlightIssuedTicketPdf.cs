using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using WebApi.Models.FlightAPI;

namespace WebApi.Services;

public sealed class FlightTicketPdfOptions
{
    public string AgencyName { get; set; } = "ALNASA";
    public string? SupportEmail { get; set; }
    public string? SupportPhone { get; set; }
}

public static class FlightIssuedTicketPdf
{
    public static byte[] Generate(BookingDetailResult booking, FlightTicketPdfOptions? options = null, bool isTest = false)
    {
        var resolved = FlightTicketState.Resolve(booking);
        if (resolved != "Ticketed")
            throw new FlightWorkflowException(409, "Issued ticket evidence is not available for every passenger.");
        using var layout = new TicketLayout(booking, options ?? new(), isTest);
        return layout.Render();
    }

    private sealed class TicketLayout(BookingDetailResult booking, FlightTicketPdfOptions brand, bool isTest) : IDisposable
    {
        private const double Left = 34, Width = 527, Bottom = 782;
        private readonly PdfDocument document = new();
        private readonly XFont small = new("Arial", 7.5), body = new("Arial", 9), bold = new("Arial", 10, XFontStyleEx.Bold), title = new("Arial", 22, XFontStyleEx.Bold), time = new("Arial", 19, XFontStyleEx.Bold);
        private readonly XSolidBrush ink = Brush("203540"), muted = Brush("697982"), teal = Brush("147B89"), aqua = Brush("D8F0F4"), pale = Brush("F5F9FA"), coral = Brush("DB827C");
        private readonly XPen border = new(XColor.FromArgb(221, 232, 236), .7);
        private XGraphics gfx = null!;
        private double y;
        private int passengerIndex;
        private string Ref => Value(booking.PNR ?? booking.FlightItinerary?.PNR);
        private static XSolidBrush Brush(string hex) => new(XColor.FromArgb(Convert.ToInt32(hex[..2],16), Convert.ToInt32(hex[2..4],16), Convert.ToInt32(hex[4..],16)));
        private static string Value(string? text, string fallback = "Not provided") => string.IsNullOrWhiteSpace(text) ? fallback : Regex.Replace(text.Trim(), @"\s+", " ");
        private static string Join(params string?[] values) => string.Join(" ", values.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v!.Trim()));
        private void Text(string value, XFont font, XBrush color, double x, double top) => gfx.DrawString(value, font, color, new XRect(x, top, Width, 40), XStringFormats.TopLeft);
        private List<string> Wrap(string? value, XFont font, double width)
        {
            var rest = Value(value); var lines = new List<string>();
            while (rest.Length > 0)
            {
                var count = rest.Length;
                while (count > 1 && gfx.MeasureString(rest[..count], font).Width > width) count--;
                if(count < rest.Length) { var split = rest.LastIndexOf(' ', count - 1, count); if(split > 0) count = split; }
                lines.Add(rest[..count]); rest = rest[count..].TrimStart();
            }
            return lines;
        }
        private void Paragraph(string value, XFont font, XBrush color, double x, double top, double width, double spacing = 12)
        { foreach(var line in Wrap(value,font,width)) { Text(line,font,color,x,top); top += spacing; } }
        private void Ensure(double height) { if(y + height > Bottom) NewPage(true); }
        private void NewPage(bool continued = false)
        {
            gfx?.Dispose(); var page = document.AddPage(); page.Size = PdfSharp.PageSize.A4; gfx = XGraphics.FromPdfPage(page);
            gfx.DrawRectangle(teal, 0, 0, page.Width.Point, 5);
            Text(Value(brand.AgencyName, "Travel itinerary"), title, teal, Left, 23);
            Text(continued ? "E-TICKET / CONTINUED" : "E-TICKET / TRAVEL ITINERARY", small, muted, Left, 51);
            var airline = booking.FlightItinerary!.Segments.FirstOrDefault()?.Airline;
            var code = airline?.AirlineCode;
            var assembly = typeof(FlightIssuedTicketPdf).Assembly;
            var resource = $"WebApi.FlightLogo.{code?.ToUpperInvariant()}-ticket.png";
            if(!assembly.GetManifestResourceNames().Contains(resource)) resource = $"WebApi.FlightLogo.{code?.ToUpperInvariant()}.gif";
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource);
            if(stream != null)
            {
                try
                {
                    using var image = XImage.FromStream(stream); var ratio = Math.Min(116d / image.PixelWidth, 37d / image.PixelHeight);
                    gfx.DrawImage(image, Left + Width - image.PixelWidth * ratio, 24, image.PixelWidth * ratio, image.PixelHeight * ratio);
                }
                catch(InvalidOperationException) { Paragraph(Value(airline?.AirlineName,Value(code)),bold,ink,Left+Width-155,28,155); }
                catch(NotSupportedException) { Paragraph(Value(airline?.AirlineName,Value(code)),bold,ink,Left+Width-155,28,155); }
            }
            else Paragraph(Value(airline?.AirlineName, Value(code, "Flight itinerary")), bold, ink, Left + Width - 155, 28, 155);
            y = 76;
            if(continued) { Text($"PNR {Ref}  |  Passenger {passengerIndex + 1}", bold, ink, Left, y); y += 25; }
        }
        private void Section(string label)
        {
            Ensure(40); gfx.DrawRectangle(coral, Left, y + 2, 3, 11); Text(label.ToUpperInvariant(), bold, ink, Left + 10, y); y += 24;
        }
        private void Fields(string label, IEnumerable<(string Label, string Value)> source)
        {
            var values = source.ToList(); if(values.Count == 0) return;
            Ensure(52 + values.Take(2).Max(v => Wrap(v.Value,body,(Width-12)/2-20).Count)*12);
            Section(label);
            for(var i = 0; i < values.Count; i += 2)
            {
                var row = values.Skip(i).Take(2).ToList(); var w = (Width - 12) / 2;
                var h = 22 + row.Max(v => Wrap(v.Value,body,w-20).Count) * 12;
                Ensure(h + 6);
                for(var c = 0;c < row.Count;c++)
                {
                    var x = Left + c * (w+12); gfx.DrawRectangle(pale,x,y,w,h);
                    Text(row[c].Label.ToUpperInvariant(),small,muted,x+10,y+7);
                    Paragraph(row[c].Value,body,ink,x+10,y+20,w-20);
                }
                y += h + 6;
            }
            y += 8;
        }
        private void SegmentCard(Segment segment, int number)
        {
            var a = segment.Origin; var b = segment.Destination;
            var dep = a?.DepTime; var arr = b?.ArrTime;
            var origin = a?.Airport; var destination = b?.Airport;
            var airlineLine = Join(segment.Airline?.AirlineName, segment.Airline?.AirlineCode, segment.Airline?.FlightNumber);
            var originInfo = Value(origin?.AirportName) + (string.IsNullOrWhiteSpace(origin?.Terminal) ? "" : " | Terminal " + origin.Terminal);
            var destInfo = Value(destination?.AirportName) + (string.IsNullOrWhiteSpace(destination?.Terminal) ? "" : " | Terminal " + destination.Terminal);
            var airportsHeight = Math.Max(Wrap(originInfo,small,210).Count,Wrap(destInfo,small,210).Count)*10;
            var cityHeight = Math.Max(15,Math.Max(Wrap(Join(origin?.AirportCode,origin?.CityName),bold,220).Count,Wrap(Join(destination?.AirportCode,destination?.CityName),bold,218).Count)*12);
            var baggageText = "CHECKED  "+Value(segment.Baggage,"Not provided");
            var cabinText = "CABIN  "+Value(segment.CabinBaggage,"Not provided");
            var pnrText = "AIRLINE PNR  "+Value(segment.AirlinePNR,"Not provided");
            var allowanceHeight = 14 + new[]{Wrap(baggageText,small,165).Count,Wrap(cabinText,small,145).Count,Wrap(pnrText,small,160).Count}.Max()*10;
            var headingHeight = Math.Max(27, Wrap(airlineLine,bold,Width-95).Count*12+14);
            var height = headingHeight + 63 + cityHeight + airportsHeight + allowanceHeight;
            Ensure(height + 9);
            gfx.DrawRectangle(border, XBrushes.White, Left,y,Width,height);
            gfx.DrawRectangle(aqua,Left,y,Width,headingHeight);
            Paragraph(airlineLine,bold,ink,Left+12,y+8,Width-95);
            Text("LEG "+number,small,teal,Left+Width-45,y+10);
            var top = y+headingHeight+10;
            Text(dep?.ToString("HH:mm") ?? "--:--",time,ink,Left+12,top);
            Text(arr?.ToString("HH:mm") ?? "--:--",time,ink,Left+Width-100,top);
            var duration = segment.Duration > 0 ? TimeSpan.FromMinutes(segment.Duration.Value) : dep.HasValue && arr.HasValue ? arr.Value-dep.Value : TimeSpan.Zero;
            if(duration > TimeSpan.Zero) Text($"{(int)duration.TotalHours}h {duration.Minutes:00}m",body,muted,Left+Width/2-20,top+3);
            if(dep.HasValue && arr.HasValue && arr.Value.Date > dep.Value.Date) Text("+"+(arr.Value.Date-dep.Value.Date).Days+" day",small,coral,Left+Width-44,top+5);
            top += 26;
            Text(dep?.ToString("ddd, dd MMM yyyy",CultureInfo.InvariantCulture) ?? "Date not provided",small,muted,Left+12,top);
            Text(arr?.ToString("ddd, dd MMM yyyy",CultureInfo.InvariantCulture) ?? "Date not provided",small,muted,Left+Width-140,top);
            top += 15;
            Paragraph(Join(origin?.AirportCode,origin?.CityName),bold,ink,Left+12,top,220);
            Paragraph(Join(destination?.AirportCode,destination?.CityName),bold,ink,Left+Width-230,top,218);
            top += cityHeight;
            Paragraph(originInfo,small,muted,Left+12,top,210,10);
            Paragraph(destInfo,small,muted,Left+Width-230,top,218,10);
            top = y + height - allowanceHeight + 5;
            gfx.DrawLine(border,Left+12,top-5,Left+Width-12,top-5);
            Paragraph(baggageText,small,muted,Left+12,top,165,10);
            Paragraph(cabinText,small,muted,Left+190,top,145,10);
            Paragraph(pnrText,small,muted,Left+350,top,160,10);
            y += height + 10;
        }
        private void AddOns(Models.FlightAPI.Passenger p)
        {
            var rows = new List<(string Label,string Value)>();
            foreach(var (kind, raw) in new[] { ("Seat",p.SeatDynamic ?? p.Seat), ("Meal",p.MealDynamic ?? p.Meal), ("Extra baggage",p.Baggage) })
            {
                if(raw == null) continue;
                JToken token;
                try { token = raw is System.Text.Json.JsonElement json ? JToken.Parse(json.GetRawText()) : raw is JToken j ? j : JToken.FromObject(raw); } catch { continue; }
                var objects = token is JObject o ? new[]{o}.Concat(o.Descendants().OfType<JObject>()) : (token as JContainer)?.Descendants().OfType<JObject>() ?? Enumerable.Empty<JObject>();
                foreach(var item in objects.Where(o => o["Code"] != null))
                {
                    var code = item.Value<string>("Code");
                    if(string.IsNullOrWhiteSpace(code) || code.StartsWith("No",StringComparison.OrdinalIgnoreCase)) continue;
                    var route = Join(item.Value<string>("Origin"),"-",item.Value<string>("Destination"));
                    var detail = kind == "Meal" ? Value(item.Value<string>("AirlineDescription"),code) : kind == "Extra baggage" ? Value(item.Value<string>("AirlineDescription"),code) + (item["Weight"] == null ? "" : " | Weight: "+item["Weight"]) : code;
                    rows.Add(($"{kind} / {route}", detail));
                }
            }
            Fields("Seats & add-ons",rows);
        }
        public byte[] Render()
        {
            document.Info.Title=$"Flight e-ticket {Ref}"; document.Info.Author=brand.AgencyName;
            var itinerary = booking.FlightItinerary!;
            for(passengerIndex=0;passengerIndex<itinerary.Passenger.Count;passengerIndex++)
            {
                var p=itinerary.Passenger[passengerIndex]; NewPage();
                gfx.DrawRectangle(aqua,Left,y,Width,58);
                Text("BOOKING REFERENCE / PNR",small,teal,Left+12,y+8); Text(Ref,title,ink,Left+12,y+22);
                Text(isTest ? "TEST BOOKING / TICKETED" : "TICKETED",bold,teal,Left+Width-185,y+12);
                Text("Booking ID  "+booking.BookingId,small,muted,Left+Width-185,y+32);y+=74;
                var name=Join(p.Title,p.FirstName,p.Middlename,p.LastName);
                var info = new List<(string,string)> { ("Passenger",Value(name)),("Ticket number",Value(p.Ticket?.TicketNumber)),
                    ("Passenger type",p.PaxType switch {"1"=>"Adult","2"=>"Child","3"=>"Infant",_=>Value(p.PaxType)}),
                    ("Date of birth",p.DateOfBirth?.ToString("dd MMM yyyy",CultureInfo.InvariantCulture) ?? "Not provided") };
                if(!string.IsNullOrWhiteSpace(p.Gender))info.Add(("Gender",p.Gender switch {"1"=>"Male","2"=>"Female",_=>p.Gender}));
                if(!string.IsNullOrWhiteSpace(p.Nationality))info.Add(("Nationality",p.Nationality));
                if(p.Ticket?.IssueDate!=null) info.Add(("Ticket issued",p.Ticket.IssueDate.Value.ToString("dd MMM yyyy, HH:mm",CultureInfo.InvariantCulture)));
                if(!string.IsNullOrWhiteSpace(p.Ticket?.ValidatingAirline))info.Add(("Validating airline",p.Ticket.ValidatingAirline));
                Fields("Passenger details",info);
                Section("Flight itinerary");
                for(var i=0;i<itinerary.Segments.Count;i++)
                {
                    if(i>0)
                    {
                        var prev=itinerary.Segments[i-1];var next=itinerary.Segments[i];
                        if(prev.Destination?.Airport?.AirportCode==next.Origin?.Airport?.AirportCode && prev.Destination?.ArrTime is {} arrival && next.Origin?.DepTime is {} departure && departure>arrival && departure-arrival<TimeSpan.FromHours(24))
                        { var gap=departure-arrival;Ensure(26);Text($"Connection at {Value(next.Origin?.Airport?.CityName,next.Origin?.Airport?.AirportCode ?? "airport")}  |  {(int)gap.TotalHours}h {gap.Minutes:00}m",body,coral,Left+12,y);y+=25; }
                    }
                    SegmentCard(itinerary.Segments[i],i+1);
                }
                AddOns(p);
                var fare=p.Fare;
                if(fare != null && (fare.BaseFare>0 || fare.PublishedFare>0))
                {
                    string Money(decimal v)=>Value(fare.Currency,"INR")+" "+v.ToString("N2",CultureInfo.InvariantCulture);
                    Fields("Passenger fare / supplier reported",new[]{("Base fare",Money(fare.BaseFare)),("Taxes (includes YQ)",Money(fare.Tax)),("Published fare",Money(fare.PublishedFare))});
                }
                var lead=itinerary.Passenger.FirstOrDefault(x=>x.IsLeadPax)??p;
                var contact=new List<(string,string)>();
                if(!string.IsNullOrWhiteSpace(lead.ContactNo))contact.Add(("Contact number",lead.ContactNo));
                if(!string.IsNullOrWhiteSpace(lead.Email))contact.Add(("Email",lead.Email));
                Fields("Booking contact",contact);
                Ensure(48);Paragraph("Travel itinerary receipt. This is not a boarding pass or tax invoice. Times and baggage are shown as supplied by the airline. Check airline check-in and travel-document requirements before departure.",small,muted,Left,y,Width,10);y+=40;
            }
            gfx.Dispose();
            for(var i=0;i<document.PageCount;i++)
            {
                using var footer=XGraphics.FromPdfPage(document.Pages[i],XGraphicsPdfPageOptions.Append);
                footer.DrawLine(border,Left,800,Left+Width,800);
                footer.DrawString(Join(brand.AgencyName,brand.SupportPhone,brand.SupportEmail),small,muted,new XRect(Left,808,Width-75,20),XStringFormats.TopLeft);
                footer.DrawString($"{i+1} / {document.PageCount}",small,muted,new XRect(Left+Width-45,808,45,20),XStringFormats.TopRight);
            }
            using var output=new MemoryStream();document.Save(output,false);return output.ToArray();
        }
        public void Dispose(){gfx?.Dispose();document.Dispose();}
    }
}
