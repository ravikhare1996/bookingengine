using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text;
using WebApi.Models.HotelAPi;
using WebApi.Services;

static class CertificationSync
{
    record City(int CityId, string CityName, string CountryCode, int Hotels, int Details);
    public static async Task Run(string root)
    {
        var output = Path.Combine(root, "artifacts", "hotel-certification", DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(output);
        var config = new ConfigurationBuilder().SetBasePath(Path.Combine(root, "WebApi"))
            .AddJsonFile("appsettings.json").AddJsonFile("appsettings.Local.json", true).AddEnvironmentVariables().Build();
        var options = new ApiConfig();
        config.GetSection("Tbo:Credentials").Bind(options);
        config.GetSection("Tbo:Hotel").Bind(options);
        options.CredentialMode = "Test";
        options.ApplyCredentialMode();
        string Secure(string url)
        {
            var uri = new UriBuilder(url);
            if (uri.Scheme == "http") { uri.Scheme = "https"; uri.Port = -1; }
            if (uri.Scheme != "https") throw new InvalidOperationException("HTTPS required");
            return uri.Uri.AbsoluteUri;
        }
        options.CountryListUrl = Secure(options.CountryListUrl);
        options.CityListUrl = Secure(options.CityListUrl);
        options.TboHotelCodeListUrl = Secure(options.TboHotelCodeListUrl);
        options.HotelDetailsUrl = Secure(options.HotelDetailsUrl);
        options.HotelSearchUrl = Secure(options.HotelSearchUrl);
        options.HotelPreBookUrl = Secure(options.HotelPreBookUrl);
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(65) };
        var api = new ApiClient(http);
        var opt = Options.Create(options);
        var countries = new CountrySyncService(api, opt, config);
        var cities = new CitySyncService(api, countries, opt, config);
        var hotels = new HotelSyncService(api, countries, cities, opt, config, NullLogger<HotelSyncService>.Instance);
        var detail = new HotelDetailSyncService(api, opt, config);
        var steps = new List<object>();
        var cases = Enumerable.Range(1, 8).Select(i => new Case { Number = i, Destination = i <= 4 ? "Domestic" : "International", Status = "NotRun" }).ToArray();
        async Task Save() => await File.WriteAllTextAsync(Path.Combine(output, "report.json"), JsonConvert.SerializeObject(new { generatedAt = DateTime.UtcNow, credentialMode = "Test", bookingSubmitted = false, steps, cases }, Formatting.Indented));
        async Task<bool> Step(string name, Func<Task<object?>> action)
        {
            Console.WriteLine(name + " started");
            var console = Console.Out;
            try
            {
                // Supplier exceptions can include raw response data. Report only controlled summaries.
                Console.SetOut(TextWriter.Null);
                var result = await action();
                Console.SetOut(console);
                steps.Add(new { name, status = "Completed", result });
                Console.WriteLine(name + " completed");
                return true;
            }
            catch (Exception ex)
            {
                Console.SetOut(console);
                var reason = ex is SqlException sql ? $"SQL error {sql.Number}" : ex is HttpRequestException h ? $"HTTP error {h.StatusCode}" : ex.GetType().Name;
                steps.Add(new { name, status = "Failed", reason });
                Console.WriteLine(name + " failed: " + reason);
                return false;
            }
            finally { await Save(); }
        }
        async Task<List<City>> Coverage()
        {
            using var connection = new SqlConnection(config.GetConnectionString("ConnStr"));
            using var command = new SqlCommand("SELECT c.City_Id,c.CityName,c.CountryId,COUNT(h.HotelCode),SUM(CASE WHEN h.Detail_Updated=1 THEN 1 ELSE 0 END) FROM HMS.Cities c LEFT JOIN HMS.Hotels h ON h.City_ID=c.City_Id WHERE (c.CountryId='IN' AND (c.CityName LIKE '%Mumbai%' OR c.CityName LIKE '%Delhi%')) OR (c.CountryId='AE' AND c.CityName LIKE '%Dubai%') GROUP BY c.City_Id,c.CityName,c.CountryId ORDER BY COUNT(h.HotelCode) DESC", connection);
            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            var rows = new List<City>();
            while (await reader.ReadAsync()) rows.Add(new(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetInt32(4)));
            return rows;
        }
        async Task<List<long>> Codes(int cityId, int take)
        {
            using var connection = new SqlConnection(config.GetConnectionString("ConnStr"));
            using var command = new SqlCommand("SELECT TOP (@take) HotelCode FROM HMS.Hotels WHERE City_ID=@city ORDER BY ISNULL(Detail_Updated,0) DESC,HotelCode", connection);
            command.Parameters.AddWithValue("@take", take); command.Parameters.AddWithValue("@city", cityId);
            await connection.OpenAsync(); using var reader = await command.ExecuteReaderAsync();
            var codes = new List<long>(); while (await reader.ReadAsync()) codes.Add(reader.GetInt64(0)); return codes;
        }
        Console.WriteLine("Report directory: " + output);
        await Save();
        List<City> coverage = new();
        if (!await Step("Database coverage", async () => { coverage = await Coverage(); return coverage; }))
        {
            foreach (var c in cases) { c.Status = "Blocked"; c.Reason = "Database unavailable; no sync or reservation performed."; }
            Environment.ExitCode = 2;
            await Save(); return;
        }
        foreach (var country in new[] { "IN", "AE" })
        {
            if (!coverage.Any(c => c.CountryCode == country))
            {
                await Step("Countries master", async () => { await countries.SyncCountriesAsync(); return null; });
                await Step("Cities master " + country, async () => { await cities.SyncCitiesForCountryAsync(country); return null; });
                coverage = await Coverage();
            }
            var city = coverage.FirstOrDefault(c => c.CountryCode == country);
            var selectedCases = cases.Where(c => (c.Number <= 4) == (country == "IN")).ToArray();
            if (city == null) { foreach (var c in selectedCases) { c.Status = "Blocked"; c.Reason = "Destination master unavailable"; } await Save(); continue; }
            Console.WriteLine($"Selected {city.CityName} ({city.CityId}): {city.Hotels} hotels, {city.Details} details");
            foreach (var c in selectedCases) c.CityId = city.CityId;
            await Step("Hotel master " + city.CityId, async () => { await hotels.SyncHotelsForCityAsync(city.CityId); return (await Coverage()).First(c => c.CityId == city.CityId); });
            var codes = await Codes(city.CityId, 100);
            foreach (var code in codes.Take(5))
                if (!await Step("Hotel details " + code, async () => { await detail.SyncHotelAsync(code); return new { hotelCode = code }; })) break;
            bool denied = false;
            foreach (var test in selectedCases)
            {
                if (denied || codes.Count == 0) { test.Status = "Blocked"; test.Reason = denied ? "Test Search credentials/access rejected" : "No hotel master codes"; continue; }
                var pattern = (test.Number - 1) % 4;
                var rooms = pattern switch
                {
                    0 => new[] { new { Adults = 1, Children = 0, ChildrenAges = Array.Empty<int>() } },
                    1 => new[] { new { Adults = 2, Children = 2, ChildrenAges = new[] { 5, 8 } } },
                    2 => new[] { new { Adults = 1, Children = 0, ChildrenAges = Array.Empty<int>() }, new { Adults = 1, Children = 0, ChildrenAges = Array.Empty<int>() } },
                    _ => new[] { new { Adults = 1, Children = 2, ChildrenAges = new[] { 5, 8 } }, new { Adults = 2, Children = 0, ChildrenAges = Array.Empty<int>() } }
                };
                var payload = new { CheckIn = DateTime.UtcNow.AddDays(14).ToString("yyyy-MM-dd"), CheckOut = DateTime.UtcNow.AddDays(16).ToString("yyyy-MM-dd"), HotelCodes = string.Join(',', codes), GuestNationality = "IN", PaxRooms = rooms, ResponseTime = 23, IsDetailedResponse = true, Filters = new { Refundable = false, NoOfRooms = rooms.Length, MealType = "All" } };
                await File.WriteAllTextAsync(Path.Combine(output, $"case-{test.Number}-search-request.json"), JsonConvert.SerializeObject(payload, Formatting.Indented));
                test.Status = "Running"; await Save();
                await Step("Case " + test.Number + " Search/PreBook", async () =>
                {
                    using var request = new HttpRequestMessage(HttpMethod.Post, options.HotelSearchUrl);
                    request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.UserName}:{options.Password}")));
                    request.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                    using var response = await http.SendAsync(request);
                    var body = await response.Content.ReadAsStringAsync();
                    JObject json;
                    try { json = JObject.Parse(body); } catch { test.Status = "Blocked"; test.Reason = $"Non-JSON Search response HTTP {(int)response.StatusCode}"; return new { httpStatus = (int)response.StatusCode }; }
                    await File.WriteAllTextAsync(Path.Combine(output, $"case-{test.Number}-search-response.json"), json.ToString());
                    var status = (int?)json["Status"]?["Code"];
                    if (!response.IsSuccessStatusCode || status != 200)
                    {
                        denied = response.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden || status is 401 or 403;
                        test.Status = "Blocked"; test.Reason = $"Search HTTP {(int)response.StatusCode}, supplier status {status}";
                        return new { httpStatus = (int)response.StatusCode, supplierStatus = status };
                    }
                    var offer = json["HotelResult"]?.SelectMany(h => h["Rooms"] ?? new JArray()).FirstOrDefault();
                    if (offer == null) { test.Status = "NoAvailability"; return null; }
                    var bookingCode = (string)offer["BookingCode"]!;
                    var prebook = await new HotelPreBookService(http, opt).PreBookAsync(bookingCode);
                    await File.WriteAllTextAsync(Path.Combine(output, $"case-{test.Number}-prebook-response.json"), JsonConvert.SerializeObject(prebook, Formatting.Indented));
                    test.Status = "SearchPreBookVerified"; test.Reason = "Reservation and GetBookingDetail not executed; not a certification pass.";
                    return new { supplierStatus = status, prebook.Status };
                });
                if (test.Status == "Running") { test.Status = "Blocked"; test.Reason = "Search/PreBook failed; see step report"; }
                await Save();
            }
        }
        await Step("Final database coverage", async () => await Coverage());
        await Save();
        Environment.ExitCode = cases.All(c => c.Status == "SearchPreBookVerified") ? 0 : 2;
        Console.WriteLine("Completed bounded sync/readiness run. No booking was submitted.");
    }
    class Case
    {
        public int Number { get; set; }
        public string Destination { get; set; } = "";
        public int? CityId { get; set; }
        public string Status { get; set; } = "";
        public string? Reason { get; set; }
    }
}
