using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using WebApi.Controllers.HotelAPi;
using WebApi.Models.HotelAPi;
using WebApi.Repositories;
using WebApi.Services;

static class BackendBookingReplayChecks
{
    public static async Task RunAsync(string root)
    {
        root = Path.GetFullPath(root);
        var configuration = new ConfigurationBuilder().SetBasePath(Path.Combine(root, "WebApi"))
            .AddJsonFile("appsettings.json").AddJsonFile("appsettings.Local.json", true).AddEnvironmentVariables().Build();
        if (configuration["Tbo:Hotel:CredentialMode"] != "Test") throw new Exception("Test backend database required");
        using var handler = new RecordedSupplier();
        using var supplier = new HttpClient(handler); // No real network transport exists.
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.Configuration.AddConfiguration(configuration);
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddControllers().AddApplicationPart(typeof(HotelBookingController).Assembly);
        builder.Services.AddSingleton<IOptions<ApiConfig>>(Options.Create(new ApiConfig { CredentialMode = "Test", UserName = "synthetic", Password = "synthetic", HotelPreBookUrl = "https://recorded.invalid/prebook", HotelBookUrl = "https://recorded.invalid/book" }));
        builder.Services.AddSingleton(supplier);
        builder.Services.AddMemoryCache(); builder.Services.AddDataProtection();
        builder.Services.AddScoped<HotelPreBookService>(); builder.Services.AddScoped<HotelBookingService>(); builder.Services.AddScoped<HotelBookingAuditRepository>();
        builder.Services.AddScoped<IHotelBookingAuditRepository>(sp => sp.GetRequiredService<HotelBookingAuditRepository>());
        await using var app = builder.Build();
        app.MapControllers(); await app.StartAsync();
        using var local = new HttpClient { BaseAddress = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single()) };
        var hashes = new List<string>(); var results = new List<object>();
        try
        {
            foreach (var folder in Directory.GetDirectories(Path.Combine(root, "tbohoteltestcases"), "case-*").Order())
            {
                using var reader = new Newtonsoft.Json.JsonTextReader(new StringReader(File.ReadAllText(Directory.GetFiles(folder, "Book.request*.json").Single()).Replace("[REDACTED-PAN]", "ABCDE1234F"))) { FloatParseHandling = Newtonsoft.Json.FloatParseHandling.Decimal };
                var request = JObject.Load(reader);
                var code = "BACKEND-REPLAY-" + Guid.NewGuid().ToString("N"); request["BookingCode"] = code;
                request["ClientReferenceId"] = "RPL-" + Guid.NewGuid().ToString("N")[..20];
                foreach (var guest in request["HotelRoomsDetails"]!.SelectMany(r => r["HotelPassenger"]!))
                {
                    guest["FirstName"] = "Synthetic"; guest["LastName"] = "Verification";
                    if (guest["Email"] != null) guest["Email"] = "verification@example.invalid";
                    if (guest["Phoneno"] != null) guest["Phoneno"] = "9999999999";
                }
                handler.Prebook = JObject.Parse(File.ReadAllText(Path.Combine(folder, "PreBook.response.json")));
                handler.Prebook["HotelResult"]![0]!["Rooms"]![0]!["BookingCode"] = code;
                handler.Book = File.ReadAllText(Path.Combine(folder, "Book.response.json"));
                handler.Expected = request;
                var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code))); hashes.Add(hash);
                var before = handler.BookCalls;
                using var response = await local.PostAsync("/api/hotels/book", new StringContent(request.ToString(), Encoding.UTF8, "application/json"));
                if (response.StatusCode != HttpStatusCode.OK) throw new Exception($"Replay Book endpoint failed: {Path.GetFileName(folder)} HTTP {(int)response.StatusCode}");
                var result = JObject.Parse(await response.Content.ReadAsStringAsync());
                if ((int?)result["bookingId"] <= 0 || (string?)result["hotelBookingStatus"] != "Confirmed") throw new Exception("Backend replay lost confirmed result");
                using var repeat = await local.PostAsync("/api/hotels/book", new StringContent(request.ToString(), Encoding.UTF8, "application/json"));
                if (repeat.StatusCode != HttpStatusCode.OK || handler.BookCalls != before + 1) throw new Exception("Repeated backend request submitted duplicate Book");
                await using var db = new SqlConnection(configuration.GetConnectionString("ConnStr")); await db.OpenAsync();
                await using var count = new SqlCommand("SELECT BookingStatus,(SELECT COUNT(*) FROM HMS.HotelBookingRooms r WHERE r.HotelBookingId=b.Id),(SELECT COUNT(*) FROM HMS.HotelBookingPassengers p WHERE p.HotelBookingId=b.Id) FROM HMS.HotelBookings b WHERE BookingCodeHash=@hash", db);
                count.Parameters.AddWithValue("@hash", hash); await using var saved = await count.ExecuteReaderAsync();
                if (!await saved.ReadAsync() || saved.GetString(0) != "Confirmed" || saved.GetInt32(1) != request["HotelRoomsDetails"]!.Count() || saved.GetInt32(2) != request["HotelRoomsDetails"]!.Sum(r => r["HotelPassenger"]!.Count())) throw new Exception("Backend replay persistence mismatch");
                results.Add(new { @case = Path.GetFileName(folder), httpStatus = 200, persisted = true, duplicateBookPrevented = true, supplier = "Recorded responses; no external reservation" });
                Console.WriteLine($"Backend HTTP Book -> actual audit database verified: {Path.GetFileName(folder)} (recorded supplier, duplicate prevented)");
            }
        }
        finally
        {
            foreach (var hash in hashes)
            {
                await using var db = new SqlConnection(configuration.GetConnectionString("ConnStr")); await db.OpenAsync();
                await using var cleanup = new SqlCommand("SET XACT_ABORT ON; BEGIN TRANSACTION; DELETE e FROM HMS.HotelBookingEvents e JOIN HMS.HotelBookings b ON b.Id=e.HotelBookingId WHERE b.BookingCodeHash=@hash; DELETE FROM HMS.HotelBookings WHERE BookingCodeHash=@hash; COMMIT;", db);
                cleanup.Parameters.AddWithValue("@hash", hash); await cleanup.ExecuteNonQueryAsync();
            }
            await app.StopAsync();
            Directory.CreateDirectory(Path.Combine(root, "output", "hotel-backend-verification"));
            await File.WriteAllTextAsync(Path.Combine(root, "output", "hotel-backend-verification", "booking-replay-report.json"), System.Text.Json.JsonSerializer.Serialize(results, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        }
    }

    private sealed class RecordedSupplier : HttpMessageHandler
    {
        public JObject Prebook = null!; public JObject Expected = null!; public string Book = ""; public int BookCalls;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = await request.Content!.ReadAsStringAsync(ct);
            using var reader = new Newtonsoft.Json.JsonTextReader(new StringReader(body)) { FloatParseHandling = Newtonsoft.Json.FloatParseHandling.Decimal };
            var payload = JObject.Load(reader);
            string response;
            if (request.RequestUri!.AbsolutePath == "/prebook") response = Prebook.ToString();
            else if (request.RequestUri.AbsolutePath == "/book")
            {
                if ((string?)payload["BookingCode"] != (string?)Expected["BookingCode"] || (decimal)payload["NetAmount"]! != (decimal)Expected["NetAmount"]! || payload["HotelRoomsDetails"]!.Count() != Expected["HotelRoomsDetails"]!.Count()) throw new Exception("Actual backend outbound payload mismatch");
                if (payload["HotelRoomsDetails"]!.SelectMany(r => r["HotelPassenger"]!).Any(p => (string?)p["Title"] is not ("Mr" or "Mrs" or "Miss" or "Ms"))) throw new Exception("Unsupported title reached supplier boundary");
                BookCalls++; response = Book;
            }
            else throw new Exception("Unexpected recorded supplier operation");
            return new(HttpStatusCode.OK) { Content = new StringContent(response, Encoding.UTF8, "application/json") };
        }
    }
}
