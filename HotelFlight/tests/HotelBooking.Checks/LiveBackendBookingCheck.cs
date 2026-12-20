using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

static class LiveBackendBookingCheck
{
    public static async Task RunAsync(string root, string baseUrl, decimal ceiling)
    {
        root = Path.GetFullPath(root);
        var endpoint = new Uri(baseUrl);
        if (!endpoint.IsLoopback || endpoint.Scheme != "http") throw new Exception("Local backend URL required");
        var configuration = new ConfigurationBuilder().SetBasePath(Path.Combine(root, "WebApi"))
            .AddJsonFile("appsettings.json").AddJsonFile("appsettings.Local.json", true).AddEnvironmentVariables().Build();
        if (configuration["Tbo:Hotel:CredentialMode"] != "Test") throw new Exception("Test configuration required");
        var folder = Path.Combine(root, "output", "hotel-live-backend-booking");
        Directory.CreateDirectory(folder);
        var lockPath = Path.Combine(root, ".local-private", "backend-live-single-adult-20261104.lock");
        if (File.Exists(lockPath)) throw new Exception("Live backend booking already attempted; reconcile instead of repeating");
        using var http = new HttpClient { BaseAddress = endpoint, Timeout = TimeSpan.FromSeconds(150) };
        var ip = (await http.GetStringAsync("https://api.ipify.org")).Trim();
        var fixture = Path.Combine(root, "tbohoteltestcases", "case-01-domestic");
        var oldSearch = Parse(await File.ReadAllTextAsync(Path.Combine(fixture, "Search.request.json")));
        var oldPrebook = Parse(await File.ReadAllTextAsync(Path.Combine(fixture, "PreBook.response.json")));
        var hotelCode = (long)oldPrebook["HotelResult"]![0]!["HotelCode"]!;
        int city;
        await using (var db = new SqlConnection(configuration.GetConnectionString("ConnStr")))
        {
            await db.OpenAsync();
            await using var query = new SqlCommand("SELECT TOP(1) City_ID FROM HMS.Hotels WHERE HotelCode=@hotel", db);
            query.Parameters.AddWithValue("@hotel", hotelCode);
            city = Convert.ToInt32(await query.ExecuteScalarAsync() ?? throw new Exception("Selected hotel missing from backend static master"));
        }
        async Task<JObject> Call(string step, string route, JObject payload)
        {
            await File.WriteAllTextAsync(Path.Combine(folder, step + ".request.redacted.json"), Redact(payload).ToString());
            using var response = await http.PostAsync(route, new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json"));
            var raw = await response.Content.ReadAsStringAsync();
            var body = Parse(raw);
            await File.WriteAllTextAsync(Path.Combine(folder, step + ".response.redacted.json"), Redact(body).ToString());
            await File.WriteAllTextAsync(Path.Combine(folder, step + ".metadata.json"), new JObject { ["backendUrl"] = endpoint + route.TrimStart('/'), ["httpStatus"] = (int)response.StatusCode, ["receivedAtUtc"] = DateTime.UtcNow.ToString("O"), ["credentialMode"] = "Test" }.ToString());
            if (!response.IsSuccessStatusCode) throw new Exception($"Backend {step} returned HTTP {(int)response.StatusCode}; inspect saved redacted logs, do not repeat Book");
            return body;
        }
        var searchRequest = new JObject
        {
            ["cityId"] = city, ["hotelCodes"] = new JArray(hotelCode), ["checkIn"] = oldSearch["CheckIn"]!.DeepClone(), ["checkOut"] = oldSearch["CheckOut"]!.DeepClone(),
            ["guestNationality"] = "IN", ["noOfRooms"] = 1, ["rooms"] = new JArray(new JObject { ["adults"] = 1, ["children"] = 0, ["childrenAges"] = new JArray() })
        };
        var search = await Call("01-Search", "api/hotels/search", searchRequest);
        var offers = search["hotels"]!.SelectMany(h => h["rooms"] ?? new JArray()).Where(r => r["bookingCode"] != null).OrderBy(r => (decimal?)r["totalFare"] ?? decimal.MaxValue).Take(5);
        JObject? prebook = null;
        foreach (var offer in offers)
        {
            prebook = await Call("02-PreBook", "api/hotels/prebook", new JObject { ["bookingCode"] = offer["bookingCode"]!.DeepClone() });
            if ((decimal?)prebook["hotelResult"]?[0]?["rooms"]?[0]?["netAmount"] is > 0) break;
        }
        if (prebook == null) throw new Exception("No fresh offer; Book not submitted");
        var room = prebook["hotelResult"]![0]!["rooms"]![0]!;
        var amount = (decimal)room["netAmount"]!;
        Console.WriteLine($"Fresh backend PreBook: hotel {hotelCode}, NetAmount INR {amount.ToString(CultureInfo.InvariantCulture)}; ceiling INR {ceiling}");
        if (amount <= 0 || amount > ceiling) throw new Exception("Fresh amount exceeds remaining approval; Book not submitted");
        var rules = prebook["validationInfo"]!;
        if ((bool?)rules["panMandatory"] == true || (int?)rules["panCountRequired"] > 0 || (bool?)rules["passportMandatory"] == true || (bool?)rules["packageDetailsMandatory"] == true || (bool?)rules["departureDetailsMandatory"] == true)
            throw new Exception("Fresh offer requires additional guest data; Book not submitted");
        var original = Directory.GetFiles(fixture, "Book.request*.json").Single();
        var booking = Parse(await File.ReadAllTextAsync(original));
        booking["BookingCode"] = room["bookingCode"]!.DeepClone(); booking["NetAmount"] = amount;
        booking["ClientReferenceId"] = "TBO-" + Guid.NewGuid().ToString("N")[..20]; booking["EndUserIp"] = ip;
        foreach (var p in booking["HotelRoomsDetails"]!.SelectMany(r => r["HotelPassenger"]!)) ((JObject)p).Remove("PAN");
        using (var attempt = new FileStream(lockPath, FileMode.CreateNew, FileAccess.Write))
        using (var writer = new StreamWriter(attempt))
            await writer.WriteAsync(new JObject { ["clientReferenceId"] = booking["ClientReferenceId"]!.DeepClone(), ["netAmount"] = amount, ["bookingCode"] = booking["BookingCode"]!.DeepClone(), ["createdAtUtc"] = DateTime.UtcNow.ToString("O") }.ToString());
        var book = await Call("03-Book", "api/hotels/book", booking);
        var id = (int?)book["bookingId"] ?? 0;
        if (id <= 0) throw new Exception("Backend Book has no booking ID; do not repeat");
        var detail = await Call("04-GetBookingDetails", "api/hotels/booking-detail", new JObject { ["bookingId"] = id, ["endUserIp"] = ip });
        var confirmed = (string?)book["hotelBookingStatus"] == "Confirmed" && (string?)detail["hotelBookingStatus"] == "Confirmed" && (int?)detail["bookingId"] == id;
        if (!confirmed) throw new Exception("Booking outcome not confirmed; reconcile instead of repeating");
        await using var database = new SqlConnection(configuration.GetConnectionString("ConnStr")); await database.OpenAsync();
        await using var verify = new SqlCommand("SELECT TOP(1) b.Id,b.BookingStatus,(SELECT COUNT(*) FROM HMS.HotelBookingRooms r WHERE r.HotelBookingId=b.Id),(SELECT COUNT(*) FROM HMS.HotelBookingPassengers p WHERE p.HotelBookingId=b.Id),(SELECT COUNT(*) FROM HMS.HotelBookingEvents e WHERE e.HotelBookingId=b.Id) FROM HMS.HotelBookings b WHERE b.SupplierBookingId=@id", database);
        verify.Parameters.AddWithValue("@id", id); await using var saved = await verify.ExecuteReaderAsync();
        if (!await saved.ReadAsync() || saved.GetString(1) != "Confirmed" || saved.GetInt32(2) != 1 || saved.GetInt32(3) != 1 || saved.GetInt32(4) < 2) throw new Exception("Supplier confirmed, but backend persistence verification failed; do not book again");
        var summary = new JObject { ["bookingId"] = id, ["confirmationNo"] = book["confirmationNo"]!.DeepClone(), ["hotel"] = detail["hotelName"]!.DeepClone(), ["status"] = "Confirmed", ["netAmountINR"] = amount, ["localBookingId"] = saved.GetInt64(0), ["databasePersisted"] = true, ["rooms"] = 1, ["passengers"] = 1, ["checkIn"] = searchRequest["checkIn"]!.DeepClone(), ["checkOut"] = searchRequest["checkOut"]!.DeepClone(), ["actualRunningBackend"] = endpoint.ToString() };
        await File.WriteAllTextAsync(Path.Combine(folder, "RESULT.json"), summary.ToString());
        Console.WriteLine(summary.ToString());
    }
    private static JObject Parse(string json)
    {
        using var reader = new JsonTextReader(new StringReader(json)) { FloatParseHandling = FloatParseHandling.Decimal, DateParseHandling = DateParseHandling.None };
        return JObject.Load(reader);
    }
    private static JToken Redact(JToken token)
    {
        var copy = token.DeepClone();
        foreach (var property in ((JContainer)copy).Descendants().OfType<JProperty>().Where(p => new[] { "PAN", "TokenId", "Password", "Authorization" }.Contains(p.Name, StringComparer.OrdinalIgnoreCase)).ToArray()) property.Value = "[REDACTED]";
        return copy;
    }
}
