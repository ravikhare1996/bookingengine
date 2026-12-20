using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelSearch;

namespace WebApi.Services;

// A missing context (including after restart) fails closed and requires a new Search.
public sealed record HotelOfferContext(string Nationality, DateTime ExpiresAtUtc, HotelOfferRoom[] Rooms)
{
    public static string Key(string bookingCode) => "hotel-offer-context:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(bookingCode)));

    public static void Remember(IMemoryCache cache, string bookingCode, HotelSearchRequest search, DateTime startedUtc)
    {
        var expiry = startedUtc.AddMinutes(40);
        if (expiry <= DateTime.UtcNow) return;
        var value = new HotelOfferContext(search.GuestNationality.ToUpperInvariant(), expiry,
            search.Rooms.Select(r => new HotelOfferRoom(r.Adults, r.ChildrenAges?.ToArray() ?? Array.Empty<int>())).ToArray());
        cache.Set(Key(bookingCode), value, expiry);
    }

    public static void Validate(IMemoryCache cache, HotelBookRequest request, DateTime nowUtc)
    {
        if (!cache.TryGetValue(Key(request.BookingCode), out HotelOfferContext? offer) || offer == null || nowUtc >= offer.ExpiresAtUtc)
            throw new ValidationException("Hotel Search session is missing or expired. Start a fresh search before booking.");
        if (!string.Equals(offer.Nationality, request.GuestNationality, StringComparison.OrdinalIgnoreCase))
            throw new ValidationException("Booking nationality must match the original Search.");
        if (offer.Rooms.Length != request.HotelRoomsDetails.Count)
            throw new ValidationException("Booking room count must match the original Search.");
        for (var i = 0; i < offer.Rooms.Length; i++)
        {
            var passengers = request.HotelRoomsDetails[i].HotelPassenger;
            if (passengers.Count(p => p.PaxType == PaxType.Adult) != offer.Rooms[i].Adults ||
                !passengers.Where(p => p.PaxType == PaxType.Child).Select(p => p.Age ?? -1).Order()
                    .SequenceEqual(offer.Rooms[i].ChildAges.Order()))
                throw new ValidationException("Booking adults, children and child ages in each room must match the original Search.");
        }
    }
}

public sealed record HotelOfferRoom(int Adults, int[] ChildAges);
