using System.Net;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelDetail;
using WebApi.Models.HotelSearch;
using WebApi.PriceHint;
using WebApi.Services;

static class AvailabilityContextChecks
{
    public static async Task RunAsync()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var config = new ApiConfig { HotelSearchUrl = "https://supplier.invalid/search" };
        config.AgencyCredentials.UserName = "test";
        config.AgencyCredentials.Password = "test";
        using var http = new HttpClient(new Supplier());
        var client = new TboHotelSearchClient(http, Options.Create(config), new ConfigurationBuilder().Build());
        var service = new HotelAvailabilityService(client, NullLogger<HotelAvailabilityService>.Instance, cache);
        var request = new WebApi.Models.HotelDetail.HotelDetailsRequest { CheckIn = DateTime.Today.AddDays(5), CheckOut = DateTime.Today.AddDays(6), NoOfRooms = 1,
            GuestNationality = "IN", Rooms = new() { new TboPaxRoom { Adults = 2, Children = 1, ChildrenAges = new() { 8 } } } };
        var result = await service.GetAvailabilityAsync(123, request);
        cache.TryGetValue(HotelOfferContext.Key("details-offer"), out HotelOfferContext? context);
        if (!result.IsAvailable || context == null)
            throw new Exception("Details offers must register booking context.");
        if (context.Nationality != "IN" || context.Rooms.Single().Adults != 2 || context.Rooms.Single().ChildAges.Single() != 8 ||
            context.ExpiresAtUtc > DateTime.UtcNow.AddMinutes(40) || context.ExpiresAtUtc < DateTime.UtcNow.AddMinutes(39))
            throw new Exception("Details context must preserve occupancy, nationality and bounded lifetime.");
        Console.WriteLine("PASS: details Search registers fresh booking context with original occupancy and expiry.");
    }
    sealed class Supplier : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"Status\":{\"Code\":200},\"HotelResult\":[{\"HotelCode\":123,\"Currency\":\"INR\",\"Rooms\":[{\"BookingCode\":\"details-offer\",\"Name\":[\"Family\"],\"TotalFare\":100}]}]}") });
    }
}
