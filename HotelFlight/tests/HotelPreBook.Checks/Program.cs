using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text;
using WebApi.Models.HotelAPi;
using WebApi.Services;

await PreBookChecks.RunAsync();
if (args.Length > 0 && (args[0].StartsWith("--live", StringComparison.Ordinal) || args[0] == "--test-network"))
{
    var root = Path.GetFullPath(args[1]);
    var builder = new ConfigurationBuilder().SetBasePath(Path.Combine(root, "WebApi"));
    if (args[0] == "--live-local")
        builder.AddInMemoryCollection(new Dictionary<string, string?>
        { ["Tbo:Hotel:HotelSearchUrl"] = "https://affiliate.tektravels.com/HotelAPI/Search" });
    else builder.AddJsonFile("appsettings.json");
    var configuration = builder.AddJsonFile("appsettings.Local.json", optional: true).AddEnvironmentVariables().Build();
    var config = new ApiConfig();
    configuration.GetSection("Tbo:Credentials").Bind(config);
    configuration.GetSection("Tbo:Hotel").Bind(config);
    if (args[0] == "--test-network") config.CredentialMode = "Test";
    config.ApplyCredentialMode();
    Console.WriteLine($"Hotel credential mode: {config.CredentialMode}; Search/PreBook only.");
    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(35) };
    var service = new HotelPreBookService(http, Options.Create(config));
    foreach (var hotelCode in new[] { "1217889", "5142542" })
    {
        using var search = new HttpRequestMessage(HttpMethod.Post, config.HotelSearchUrl);
        search.Headers.Authorization = new AuthenticationHeaderValue("Basic",
            Convert.ToBase64String(Encoding.UTF8.GetBytes($"{config.UserName}:{config.Password}")));
        search.Content = new StringContent(JsonConvert.SerializeObject(new
        {
            CheckIn = DateTime.UtcNow.AddDays(7).ToString("yyyy-MM-dd"),
            CheckOut = DateTime.UtcNow.AddDays(8).ToString("yyyy-MM-dd"), HotelCodes = hotelCode, GuestNationality = "IN",
            PaxRooms = new[] { new { Adults = 2, Children = 0, ChildrenAges = Array.Empty<int>() } },
            ResponseTime = 23, IsDetailedResponse = true, Filters = new { Refundable = false, NoOfRooms = 0, MealType = "All" }
        }), Encoding.UTF8, "application/json");
        using var response = await http.SendAsync(search);
        response.EnsureSuccessStatusCode();
        var data = JObject.Parse(await response.Content.ReadAsStringAsync());
        if ((int?)data["Status"]?["Code"] != 200)
            throw new Exception($"Hotel Search rejected the selected credentials/request. Supplier status: {(int?)data["Status"]?["Code"]}");
        var hotel = data["HotelResult"]?.FirstOrDefault();
        var room = hotel?["Rooms"]?.FirstOrDefault();
        if (room == null) { Console.WriteLine($"LIVE {hotelCode}: no available offer for test stay."); continue; }
        PreBookResponse result;
        try { result = await service.PreBookAsync(new PreBookRequest
        {
            BookingCode = (string)room["BookingCode"]!, ExpectedCurrency = (string)hotel!["Currency"]!,
            ExpectedSellingPrice = Math.Max((decimal)room["TotalFare"]!, (decimal?)room["RecommendedSellingRate"] ?? 0)
        }); }
        catch (HotelPreBookException ex)
        {
            Console.WriteLine(JsonConvert.SerializeObject(new { HotelCode = hotelCode, ex.ErrorCode, ex.SupplierStatus, ex.SupplierHttpStatus, ex.SupplierDescription }));
            Environment.ExitCode = 1;
            continue;
        }
        var verified = result.HotelResult[0].Rooms[0];
        Console.WriteLine(JsonConvert.SerializeObject(new
        {
            HotelCode = hotelCode, result.Status, result.PriceChanged, verified.TotalFare, verified.SellingPrice,
            verified.NetAmount, HasValidationInfo = result.ValidationInfo != null,
            PolicyCount = verified.CancelPolicies.Count, RateConditionCount = result.HotelResult[0].RateConditions.Count
        }));
    }
}
