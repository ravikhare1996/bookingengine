using System.Globalization;
using Newtonsoft.Json;
using WebApi.Models.FlightAPI;

namespace WebApi.Services;

public static class FlightItineraryIdentity
{
    private static string Segment(string? airline, string? flight, string? origin, string? destination, string? departure)
    {
        var time = DateTime.TryParse(departure, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed)
            ? parsed.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture) : departure;
        return $"{airline?.Trim()}|{flight?.Trim()}|{origin?.Trim()}|{destination?.Trim()}|{time}".ToUpperInvariant();
    }

    public static string FromQuote(CommonTbo.generaltbo.FareQuoteResponse quote) => JsonConvert.SerializeObject(
        quote.Results!.Segments.SelectMany(group => group).Select(s => Segment(s.Airline?.AirlineCode,
            s.Airline?.FlightNumber, s.Origin?.Airport?.AirportCode, s.Destination?.Airport?.AirportCode, s.Origin?.DepTime)));

    public static string FromBooking(BookingDetailResult booking) => JsonConvert.SerializeObject(
        booking.FlightItinerary!.Segments.Select(s => Segment(s.Airline?.AirlineCode, s.Airline?.FlightNumber,
            s.Origin?.Airport?.AirportCode, s.Destination?.Airport?.AirportCode, s.Origin?.DepTime?.ToString("O"))));
}
