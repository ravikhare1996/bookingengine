using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using WebApi.Models.HotelAPi;

namespace WebApi.Services;

public static class HotelBookingIdentity
{
    public static string Key(HotelBookRequest request, string hotelCode, DateTime[]? stay)
    {
        if (string.IsNullOrWhiteSpace(hotelCode) || stay is not { Length: 2 } || stay[1] <= stay[0])
            throw new ValidationException("Original hotel stay context is missing. Start a fresh Search.");
        static string Name(string value) => string.Concat(value.Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();
        // Tokens, price, contact data, title and room ordering cannot create a new reservation.
        var rooms = request.HotelRoomsDetails.Select(r => string.Join(";", r.HotelPassenger
            .Select(p => JsonConvert.SerializeObject(new { p.PaxType, First = Name(p.FirstName), Last = Name(p.LastName) }))
            .Order(StringComparer.Ordinal))).Order(StringComparer.Ordinal).ToArray();
        var json = JsonConvert.SerializeObject(new { Hotel = hotelCode.Trim(), CheckIn = stay[0].Date,
            CheckOut = stay[1].Date, Rooms = rooms });
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)));
    }

    public static string? TraceFromBookingCode(string bookingCode)
    {
        var parts = bookingCode.Split("!TB!", StringSplitOptions.None);
        return parts.Length >= 4 && Guid.TryParse(parts[2], out var trace) ? trace.ToString() : null;
    }
}
