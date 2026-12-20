using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelSearch;
using WebApi.Services;

static class OfferContextChecks
{
    public static void Run()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var now = DateTime.UtcNow;
        var search = new HotelSearchRequest { GuestNationality = "IN", Rooms = new() { new() { Adults = 1, Children = 1, ChildrenAges = new() { 8 } } } };
        var request = new HotelBookRequest { BookingCode = "context-test", GuestNationality = "IN", HotelRoomsDetails = new() { new() { HotelPassenger = new() {
            new() { PaxType = PaxType.Adult }, new() { PaxType = PaxType.Child, Age = 8 }
        } } } };
        void Reject()
        {
            try { HotelOfferContext.Validate(cache, request, now); }
            catch (ValidationException) { return; }
            throw new Exception("Mismatched or expired Search context accepted");
        }
        Reject();
        HotelOfferContext.Remember(cache, request.BookingCode, search, now);
        HotelOfferContext.Validate(cache, request, now);
        request.GuestNationality = "US"; Reject(); request.GuestNationality = "IN";
        request.HotelRoomsDetails[0].HotelPassenger[1].Age = 9; Reject();
        request.HotelRoomsDetails[0].HotelPassenger[1].Age = 8;
        var expiry = now.AddMinutes(40);
        HotelOfferContext.Validate(cache, request, expiry.AddTicks(-1));
        now = expiry; Reject();
        now = expiry.AddTicks(1); Reject();
        foreach (var count in new[] { 1, 20, 50, 100 })
            if (TboSearchRequest.ResponseTimeFor(count) is < 5 or > 23)
                throw new Exception("Search response time outside reviewed bounds");
        Console.WriteLine("Hotel original Search expiry, nationality, child-age and response-time checks passed.");
    }
}
