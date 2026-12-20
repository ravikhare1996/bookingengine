using Newtonsoft.Json;
using PdfSharp.Fonts;
using WebApi.Models.FlightAPI;
using WebApi.Services;

var root=Path.GetFullPath(args[0]);
var target=Path.GetFullPath(args[1]);
if(!target.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new Exception("Output must remain in the workspace.");
var raw=await Console.In.ReadToEndAsync();
var snapshot=JsonConvert.DeserializeObject<BookingDetailsResponseRoot>(raw)!;
var booking=snapshot.Response!.ToBookingResult();
GlobalFontSettings.FontResolver=new CustomFontResolver();
Directory.CreateDirectory(Path.GetDirectoryName(target)!);
File.WriteAllBytes(target,FlightIssuedTicketPdf.Generate(booking,isTest:true));
if(args.Length>2 && args[2]=="stress")
{
    var passenger=booking.FlightItinerary!.Passenger[0];
    passenger.FirstName="Alexandria Catherine Alexandra";passenger.LastName="Fernandez Montgomery Richardson";
    passenger.Email=new string('a',85)+"@example.com";
    var original=booking.FlightItinerary.Segments.ToArray();
    booking.FlightItinerary.Segments=Enumerable.Range(0,6).Select(i=>original[i%original.Length]).ToList();
    booking.FlightItinerary.Passenger.Add(JsonConvert.DeserializeObject<Passenger>(JsonConvert.SerializeObject(passenger))!);
    File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(target)!,"ticket-layout-stress.pdf"),FlightIssuedTicketPdf.Generate(booking,isTest:true));
}
Console.WriteLine("Generated verified booking PDF preview.");
