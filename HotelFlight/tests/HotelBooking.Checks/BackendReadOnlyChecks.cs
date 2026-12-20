using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using WebApi.Controllers.HotelAPi;
using WebApi.Models.HotelAPi;
using WebApi.PriceHint;
using WebApi.Repositories;
using WebApi.Services;

static class BackendReadOnlyChecks
{
    // Runs real application controllers/services in an isolated HTTP host, without
    // unrelated background workers. Outbound reservation writes are blocked.
    public static async Task RunAsync(string root, bool databaseOnly = false, string? baseUrl = null)
    {
        root = Path.GetFullPath(root);
        var config = new ConfigurationBuilder().SetBasePath(Path.Combine(root, "WebApi"))
            .AddJsonFile("appsettings.json").AddJsonFile("appsettings.Local.json", true).AddEnvironmentVariables().Build();
        var settings = new ApiConfig();
        config.GetSection("Tbo:Credentials").Bind(settings);
        config.GetSection("Tbo:Hotel").Bind(settings);
        settings.ApplyCredentialMode();
        if (settings.CredentialMode != "Test") throw new Exception("Test configuration required");
        using var outbound = new HttpClient(new ReadOnlySupplierHandler()) { Timeout = TimeSpan.FromSeconds(65) };
        settings.EndUserIp = (await outbound.GetStringAsync("https://api.ipify.org")).Trim();
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { ContentRootPath = Path.Combine(root, "WebApi"), EnvironmentName = "Development" });
        builder.Logging.ClearProviders();
        builder.Configuration.AddConfiguration(config);
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddControllers().AddApplicationPart(typeof(HotelBookingDetailController).Assembly);
        builder.Services.AddSingleton<IOptions<ApiConfig>>(Options.Create(settings));
        builder.Services.AddSingleton(outbound);
        builder.Services.AddMemoryCache();
        builder.Services.AddDataProtection();
        builder.Services.AddSingleton<ApiClient>();
        builder.Services.AddSingleton<TokenManager>();
        builder.Services.AddScoped<HotelBookingDetailService>();
        builder.Services.AddScoped<HotelPreBookService>();
        builder.Services.AddScoped<HotelBookingService>();
        builder.Services.AddScoped<HotelBookingAuditRepository>();
        builder.Services.AddScoped<IHotelBookingAuditRepository>(sp => sp.GetRequiredService<HotelBookingAuditRepository>());
        builder.Services.AddSingleton<IHotelSearchRepository, HotelSearchRepository>();
        builder.Services.AddSingleton<ITboHotelSearchClient, TboHotelSearchClient>();
        builder.Services.AddScoped<HotelSearchService>();
        await using var app = builder.Build();
        app.Use(async (context, next) =>
        {
            try { await next(context); }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                var sql = ex as SqlException;
                await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new { errorType = ex.GetType().Name, sqlNumber = sql?.Number, schemaError = sql?.Number is 207 or 208 ? sql.Message : null }));
            }
        });
        app.MapControllers();
        if (baseUrl == null) await app.StartAsync();
        var address = baseUrl ?? app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        using var local = new HttpClient { BaseAddress = new Uri(address), Timeout = TimeSpan.FromSeconds(90) };
        var report = new List<object>();
        try
        {
            foreach (var folder in (databaseOnly ? Array.Empty<string>() : Directory.GetDirectories(Path.Combine(root, "tbohoteltestcases"), "case-*")).Order())
            {
                var fixture = JObject.Parse(await File.ReadAllTextAsync(Path.Combine(folder, "Book.response.json")))["BookResult"]!;
                var id = (int)fixture["BookingId"]!;
                using var response = await local.PostAsJsonAsync("/api/hotels/booking-detail", new { bookingId = id, endUserIp = settings.EndUserIp });
                var json = JObject.Parse(await response.Content.ReadAsStringAsync());
                var passed = response.StatusCode == HttpStatusCode.OK && (int?)json["bookingId"] == id
                    && string.Equals((string?)json["hotelBookingStatus"], "Confirmed", StringComparison.OrdinalIgnoreCase);
                report.Add(new { check = "LiveBackendBookingDetail", @case = Path.GetFileName(folder), bookingId = id, httpStatus = (int)response.StatusCode, passed, errorCode = (string?)json["errorCode"], supplierStatus = (int?)json["supplierStatus"] });
                Console.WriteLine(passed ? $"Backend HTTP booking-detail verified: {id} Confirmed" : $"Backend HTTP lookup {id}: {(int)response.StatusCode}, error {(string?)json["errorCode"]}, supplier status {(int?)json["supplierStatus"]}");
            }
            if (!databaseOnly)
            {
            var samplePath = Directory.GetFiles(Path.Combine(root, "tbohoteltestcases", "case-06-international"), "Book.request*.json").Single();
            var invalid = JObject.Parse((await File.ReadAllTextAsync(samplePath)).Replace("[REDACTED-PAN]", "ABCDE1234F"));
            invalid["HotelRoomsDetails"]![0]!["HotelPassenger"]![0]!["Title"] = "Master";
            using (var rejected = await local.PostAsync("/api/hotels/book", new StringContent(invalid.ToString(), System.Text.Encoding.UTF8, "application/json")))
            {
                if (rejected.StatusCode != HttpStatusCode.BadRequest) throw new Exception("Backend did not reject unsupported title at HTTP boundary");
                report.Add(new { check = "InvalidTitleRejectedAtBackendEndpoint", httpStatus = 400, passed = true });
            }
            }
            // Read-only database/search verification. Never insert script-created bookings.
            try
            {
                var cs = new SqlConnectionStringBuilder(config.GetConnectionString("ConnStr")) { ConnectTimeout = 8 };
                await using var db = new SqlConnection(cs.ConnectionString);
                await db.OpenAsync();
                report.Add(new { check = "DatabaseConnectivity", passed = true });
                await using var count = new SqlCommand("SELECT COUNT(*) FROM HMS.HotelBookings WHERE SupplierBookingId IN (2223785,2223786,2223788,2223789,2223782,2223803,2223804,2223802)", db);
                report.Add(new { check = "ExistingCertificationBookingsInDatabase", rows = Convert.ToInt32(await count.ExecuteScalarAsync()), note = "Supplier bookings were originally created by scripts; no insert performed" });
                await using var command = new SqlCommand("SELECT TOP(1) City_ID FROM HMS.Hotels WHERE HotelCode=5042188", db);
                var city = await command.ExecuteScalarAsync();
                if (city is null or DBNull) throw new Exception("Verified test hotel is missing from local static master");
                using var search = await local.PostAsJsonAsync("/api/hotels/search", new { cityId = Convert.ToInt32(city), hotelCodes = new[] { 5042188L }, checkIn = DateTime.Today.AddDays(14), checkOut = DateTime.Today.AddDays(16), guestNationality = "IN", noOfRooms = 1, rooms = new[] { new { adults = 1, children = 0, childrenAges = Array.Empty<int>() } } });
                var searchJson = JObject.Parse(await search.Content.ReadAsStringAsync());
                if (!search.IsSuccessStatusCode)
                {
                    report.Add(new { check = "LiveBackendSearchWithDatabase", httpStatus = (int)search.StatusCode, passed = false, errorType = (string?)searchJson["errorType"], sqlNumber = (int?)searchJson["sqlNumber"], schemaError = (string?)searchJson["schemaError"] });
                    throw new Exception("Live backend Search failed; see safe report");
                }
                var code = searchJson.Descendants().OfType<JProperty>().FirstOrDefault(p => p.Name.Equals("bookingCode", StringComparison.OrdinalIgnoreCase))?.Value.Value<string>();
                report.Add(new { check = "LiveBackendSearchWithDatabase", httpStatus = (int)search.StatusCode, hasOffer = code != null, passed = code != null });
                if (code != null)
                {
                    using var prebook = await local.PostAsJsonAsync("/api/hotels/prebook", new { bookingCode = code });
                    report.Add(new { check = "LiveBackendPreBook", httpStatus = (int)prebook.StatusCode, passed = prebook.IsSuccessStatusCode });
                }
            }
            catch (Exception ex)
            {
                var sql = ex as SqlException;
                report.Add(new { check = "DatabaseSearchPersistence", passed = false, failureType = ex.GetType().Name, sqlNumber = sql?.Number, schemaError = sql?.Number is 207 or 208 ? sql.Message : null });
                Console.WriteLine($"Database/search verification incomplete ({ex.GetType().Name}); no database writes performed.");
            }
        }
        finally
        {
            Directory.CreateDirectory(Path.Combine(root, "output", "hotel-backend-verification"));
            var reportName = baseUrl != null ? "restarted-backend-report.json" : databaseOnly ? "database-report.json" : "read-only-report.json";
            await File.WriteAllTextAsync(Path.Combine(root, "output", "hotel-backend-verification", reportName), System.Text.Json.JsonSerializer.Serialize(report, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
            if (baseUrl == null) await app.StopAsync();
        }
    }

    private sealed class ReadOnlySupplierHandler : DelegatingHandler
    {
        public ReadOnlySupplierHandler() : base(new HttpClientHandler()) { }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var path = request.RequestUri!.AbsolutePath.TrimEnd('/').Split('/').Last().ToLowerInvariant();
            if (!(request.RequestUri.Host == "api.ipify.org" && request.Method == HttpMethod.Get)
                && !(new[] { "authenticate", "getbookingdetail", "search", "prebook" }.Contains(path)
                    && new[] { "sharedapi.tektravels.com", "hotelbe.tektravels.com", "affiliate.tektravels.com" }.Contains(request.RequestUri.Host)))
                throw new InvalidOperationException("Outbound action blocked by read-only verification transport");
            return base.SendAsync(request, ct);
        }
    }
}
