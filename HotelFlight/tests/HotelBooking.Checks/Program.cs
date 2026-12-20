using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelSearch;
using WebApi.Services;
if (args.Length == 0) await AvailabilityContextChecks.RunAsync();

if (args.Length > 1 && args[0] == "--verify-certification-fixtures")
{
    CertificationPayloadChecks.Run(Path.GetFullPath(args[1]));
    return;
}

if (args.Length > 1 && args[0] == "--sync-certification")
{
    await CertificationSync.Run(args[1]);
    return;
}
if (args.Length > 1 && args[0] == "--verify-backend")
{
    CertificationPayloadChecks.Run(args[1]);
    await BackendReadOnlyChecks.RunAsync(args[1]);
    return;
}
if (args.Length > 2 && args[0] == "--verify-running-backend")
{
    var endpoint = new Uri(args[2]);
    if (!endpoint.IsLoopback || endpoint.Scheme != "http") throw new Exception("A local backend HTTP URL is required");
    CertificationPayloadChecks.Run(args[1]);
    await BackendReadOnlyChecks.RunAsync(args[1], baseUrl: endpoint.AbsoluteUri);
    return;
}
if (args.Length > 1 && args[0] == "--verify-backend-db")
{
    await BackendReadOnlyChecks.RunAsync(args[1], databaseOnly: true);
    return;
}
if (args.Length > 1 && args[0] == "--setup-booking-db")
{
    await BookingDatabaseChecks.RunAsync(args[1]);
    return;
}
if (args.Length > 1 && args[0] == "--ensure-booking-schema")
{
    await BookingDatabaseChecks.RunAsync(args[1], schemaOnly: true);
    return;
}
if (args.Length > 1 && args[0] == "--verify-booking-replay")
{
    await BackendBookingReplayChecks.RunAsync(args[1]);
    return;
}
if (args.Length > 3 && args[0] == "--live-backend-book")
{
    await LiveBackendBookingCheck.RunAsync(args[1], args[2], decimal.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture));
    return;
}

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}
static JObject ParsePayload(string json) => JsonConvert.DeserializeObject<JObject>(json, new JsonSerializerSettings { FloatParseHandling = FloatParseHandling.Decimal })!;
const string passenger = """{"Title":"Mr.","FirstName":"Test","LastName":"Guest","PaxType":1,"LeadPassenger":true,"Email":"guest@example.test","Phoneno":"9999999999","PassportNo":null,"PAN":null}""";
foreach (var count in new[] { 1, 2 })
{
    var rooms = string.Join(',', Enumerable.Repeat("{\"HotelPassenger\":[" + passenger + "]}", count));
    var json = "{\"BookingCode\":\"offer\",\"GuestNationality\":\"IN\",\"NetAmount\":19944.15216771,\"RequestedBookingMode\":5,\"ClientReferenceId\":\"test-reference\",\"HotelRoomsDetails\":[" + rooms + "]}";
    var request = System.Text.Json.JsonSerializer.Deserialize<HotelBookRequest>(json)!;
    request.EndUserIp = "127.0.0.1"; request.NormalizeRooms();
    Validator.ValidateObject(request, new ValidationContext(request), true);
    var payload = ParsePayload(HotelBookingService.SerializeSupplierRequest(request));
    Check(payload["HotelPassenger"] == null, "Root passengers must not be sent");
    Check(payload["HotelRoomsDetails"]!.Count() == count, "Room grouping lost");
    Check(payload["HotelRoomsDetails"]![0]!["BookingCode"] == null, "Room booking code must not be sent");
    Check(request.GetPassengers().Count() == count, "Audit passengers lost");
    Check((decimal)payload["NetAmount"]! == 19944.15216771m, "Net amount precision lost");
    Check((int)payload["RequestedBookingMode"]! == 5, "Booking mode lost");
    Check((string?)payload["ClientReferenceId"] == "test-reference", "Client reference lost");
}
// Same frontend shape as the reported failure, using synthetic guest data.
var minimal = System.Text.Json.JsonSerializer.Deserialize<HotelBookRequest>("""
    {"endUserIp":"127.0.0.1","bookingCode":"offer","guestNationality":"IN","isVoucherBooking":true,
     "netAmount":561.1608686999999,"hotelRoomsDetails":[{"hotelPassenger":[{"paxId":0,"title":"Mr",
     "firstName":"Test","middleName":"Guest","lastName":"Example","phoneno":"9999999999",
     "email":"guest@example.test","paxType":1,"leadPassenger":true,"age":30}]}],
     "isPackageFare":false,"isCorporate":false,"isPackageDetailsMandatory":false}
    """, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web))!;
Validator.ValidateObject(minimal, new ValidationContext(minimal), true);
var oldPayload = ParsePayload(JsonConvert.SerializeObject(minimal));
Check(oldPayload["RequestedBookingMode"]!.Type == JTokenType.Null && oldPayload["AgencyId"]!.Type == JTokenType.Null,
    "Reported null integer serialization was not reproduced");
foreach (var explicitNull in new[] { false, true })
{
    if (explicitNull) minimal = JsonConvert.DeserializeObject<HotelBookRequest>(oldPayload.ToString())!;
    var fixedPayload = ParsePayload(HotelBookingService.SerializeSupplierRequest(minimal));
    Check((int)fixedPayload["RequestedBookingMode"]! == 5, "Missing/null booking mode must use TBO sample mode");
    Check(fixedPayload["AgencyId"] == null, "Absent agency ID must be omitted, not sent as null or invented");
    Check(!fixedPayload.Descendants().Any(t => t.Type == JTokenType.Null), "Supplier payload contains null values");
    var guest = fixedPayload["HotelRoomsDetails"]![0]!["HotelPassenger"]![0]!;
    Check((int)guest["PaxId"]! == 0 && (int)guest["Age"]! == 30, "Guest integer values changed");
    Check((decimal)fixedPayload["NetAmount"]! == 561.1608686999999m, "Reported net amount lost precision");
    Check(minimal.RequestedBookingMode == null, "Supplier serialization mutated the frontend request");
}
minimal.RequestedBookingMode = 3;
minimal.AgencyId = 123;
minimal.GetPassengers().Single().Age = null;
minimal.GetPassengers().Single().MiddleName = null!;
var explicitPayload = ParsePayload(HotelBookingService.SerializeSupplierRequest(minimal));
Check((int)explicitPayload["RequestedBookingMode"]! == 3 && (int)explicitPayload["AgencyId"]! == 123,
    "Explicit optional integers must be preserved");
var adult = explicitPayload["HotelRoomsDetails"]![0]!["HotelPassenger"]![0]!;
Check((int)adult["Age"]! == 0 && (string?)adult["MiddleName"] == "", "Optional adult age/middle name defaults incorrect");
minimal.GetPassengers().Single().PaxType = PaxType.Child;
Check(minimal.Validate(new ValidationContext(minimal)).Any(), "Missing child age must remain invalid");
minimal.GetPassengers().Single().Age = 7;
Check((int)ParsePayload(HotelBookingService.SerializeSupplierRequest(minimal))["HotelRoomsDetails"]![0]!["HotelPassenger"]![0]!["Age"]! == 7,
    "Child age changed");
Console.WriteLine("Hotel supplier null integer regression checks passed.");

var legacy = new HotelBookRequest { BookingCode = "offer", GuestNationality = "IN", NetAmount = 1,
    HotelRoomsDetails = new() { new() }, HotelPassenger = new() { JsonConvert.DeserializeObject<HotelPassenger>(passenger)! } };
legacy.EndUserIp = "127.0.0.1"; legacy.NormalizeRooms();
Validator.ValidateObject(legacy, new ValidationContext(legacy), true);
Check(legacy.GetPassengers().Count() == 1, "Legacy single-room normalization failed");
var namePax = legacy.GetPassengers().Single();
foreach (var invalidName in new[] { "A", new string('A', 26), "Test!", "Test1" })
{
    namePax.FirstName = invalidName;
    Check(legacy.Validate(new ValidationContext(legacy)).Any(), "Invalid first name accepted");
    namePax.FirstName = "Test"; namePax.LastName = invalidName;
    Check(legacy.Validate(new ValidationContext(legacy)).Any(), "Invalid last name accepted");
    namePax.LastName = "Guest";
}
namePax.FirstName = new string('A', 25);
Validator.ValidateObject(legacy, new ValidationContext(legacy), true);
namePax.FirstName = "Test";
Console.WriteLine("Hotel 2–25 character and special-character name checks passed.");
var result = HotelBookingService.ParseSupplierResponse("""{"BookResult":{"ResponseStatus":1,"Status":1,"HotelBookingStatus":"Confirmed","BookingId":1674790,"BookingRefNo":"ref1,ref2","InvoiceNumber":"invoice","TraceId":"trace","Error":{"ErrorCode":0,"ErrorMessage":""}}}""");
Check(result.BookingId == 1674790 && result.BookingRefNo == "ref1,ref2" && result.InvoiceNumber == "invoice" && result.TraceId == "trace", "Wrapped response lost fields");
var changedPolicy = HotelBookingService.ParseSupplierResponse("""{"BookResult":{"ResponseStatus":1,"Status":3,"HotelBookingStatus":"VerifyPrice","IsCancellationPolicyChanged":true,"TotalFare":155.75,"CancelPolicies":[{"Index":"1","FromDate":"2027-04-10 00:00:00","ChargeType":"Percentage","CancellationCharge":100}],"LastCancellationDeadline":"2027-04-11 23:59:59","Error":{"ErrorCode":0}}}""");
Check(changedPolicy.TotalFare == 155.75m && changedPolicy.CancelPolicies?.Single().CancellationCharge == 100 && changedPolicy.LastCancellationDeadline == "2027-04-11 23:59:59", "Changed Book terms were not mapped");
var verifiedTerms = new PreBookResponse { LastCancellationDate = "2027-04-11 23:59:59", LastVoucherDate = "2027-04-10 23:59:59" };
var verifiedRoom = new PreBookRoom { TotalFare = 120, TotalTax = 10, LastCancellationDeadline = "2027-04-11 23:59:59", CancelPolicies = new() { new TboCancelPolicy { Index = "1", FromDate = "2027-04-10 00:00:00", ChargeType = "Percentage", CancellationCharge = 100 } } };
var unchangedBook = new HotelBookResponse { Status = BookingStatus.Confirmed };
HotelBookingService.ApplyPreBookAmountsWhenUnchanged(unchangedBook, verifiedRoom, 99m);
HotelBookingService.ApplyUnchangedPreBookTerms(unchangedBook, verifiedTerms, verifiedRoom);
Check(unchangedBook.TotalFare == 120m && unchangedBook.NetAmount == 99m && unchangedBook.CancelPolicies?.Count == 1 && unchangedBook.LastCancellationDeadline == "2027-04-11 23:59:59", "Unchanged supplier Book response did not retain verified published fare and cancellation terms");
var missingPublishedFare = new HotelBookResponse { Status = BookingStatus.Confirmed };
HotelBookingService.ApplyPreBookAmountsWhenUnchanged(missingPublishedFare, new PreBookRoom { TotalFare = 0 }, 99m);
Check(missingPublishedFare.TotalFare == null && missingPublishedFare.NetAmount == 99m,
    "Supplier NetAmount was incorrectly relabeled as published TotalFare when PreBook omitted TotalFare");
var changedFareBook = new HotelBookResponse { Status = BookingStatus.VerifyPrice, IsPriceChanged = true, TotalFare = 155.75m };
HotelBookingService.ApplyPreBookAmountsWhenUnchanged(changedFareBook, verifiedRoom, 99m);
HotelBookingService.ApplyUnchangedPreBookTerms(changedFareBook, verifiedTerms, verifiedRoom);
Check(changedFareBook.TotalFare == 155.75m && changedFareBook.NetAmount == null && changedFareBook.CancelPolicies == null && changedFareBook.LastCancellationDeadline == null, "Changed Book response was replaced with stale PreBook amounts or terms");
foreach (var invalid in new[] { "{}", "{\"BookResult\":null}", """{"BookResult":{"ResponseStatus":2,"Status":0,"Error":{"ErrorCode":5}}}""" })
{
    try { HotelBookingService.ParseSupplierResponse(invalid); throw new Exception("Invalid response accepted"); }
    catch (HotelSupplierException) { }
}
Console.WriteLine("Hotel booking request/response checks passed.");
foreach (var title in new[] { "Captain", "Dr", "" })
{
    var invalidTitle = JsonConvert.DeserializeObject<HotelBookRequest>(JsonConvert.SerializeObject(minimal))!;
    invalidTitle.GetPassengers().Single().Title = title;
    Check(invalidTitle.Validate(new ValidationContext(invalidTitle)).Any(v => v.ErrorMessage!.Contains("title", StringComparison.OrdinalIgnoreCase)), "Unsupported title accepted");
}
minimal.GetPassengers().Single().Title = "Mr.";
minimal.GetPassengers().Single().Age = 18;
Check(minimal.Validate(new ValidationContext(minimal)).Any(v => v.ErrorMessage!.Contains("0 to 17")), "Child over documented Book age accepted");
minimal.GetPassengers().Single().Age = 17;
Check((string?)ParsePayload(HotelBookingService.SerializeSupplierRequest(minimal))["HotelRoomsDetails"]![0]!["HotelPassenger"]![0]!["Title"] == "Mr", "Sample title alias was not normalized");
Console.WriteLine("Hotel documented title and child-age regression checks passed.");
minimal.GetPassengers().Single().Title = "Master";
Check((string?)ParsePayload(HotelBookingService.SerializeSupplierRequest(minimal))["HotelRoomsDetails"]![0]!["HotelPassenger"]![0]!["Title"] == "Mr", "Legacy child title was not normalized");

// A deliberately different accepted amount must report supplier NetAmount, not selling price.
foreach (var net in new decimal?[] { 19944.15216771m, null })
{
    var config = Microsoft.Extensions.Options.Options.Create(new ApiConfig
    { UserName = "test", Password = "test", HotelPreBookUrl = "https://example.invalid/prebook", HotelBookUrl = "https://example.invalid/book" });
    using var client = new HttpClient(new PreBookHandler(net));
    using var cache = new Microsoft.Extensions.Caching.Memory.MemoryCache(new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions());
    var service = new HotelBookingService(client, config, new HotelPreBookService(client, config), cache, null!, Microsoft.Extensions.Logging.Abstractions.NullLogger<HotelBookingService>.Instance);
    var request = new HotelBookRequest { BookingCode = "offer", GuestNationality = "IN", NetAmount = 1,
        HotelRoomsDetails = new() { new() { HotelPassenger = new() { JsonConvert.DeserializeObject<HotelPassenger>(passenger)! } }, new() { HotelPassenger = new() { JsonConvert.DeserializeObject<HotelPassenger>(passenger)! } } } };
    HotelOfferContext.Remember(cache, "offer", new WebApi.Models.HotelSearch.HotelSearchRequest
    {
        GuestNationality = "IN",
        Rooms = new() { new() { Adults = 1 }, new() { Adults = 1 } }
    }, DateTime.UtcNow);
    request.EndUserIp = "127.0.0.1"; try { await service.BookHotelAsync(request); throw new Exception("Price mismatch was accepted"); }
    catch (HotelPriceChangedException ex)
    { Check(net.HasValue && ex.VerifiedAmount == net.Value && ex.Currency == "INR", "Wrong combined booking amount"); }
    catch (HotelSupplierException ex) when (!net.HasValue)
    { Check(ex.Message.Contains("NetAmount"), "Missing supplier amount must fail before Book"); }
}
Console.WriteLine("Hotel booking price checks passed.");
OfferContextChecks.Run();
await HotelRecoveryChecks.RunAsync();
ValidationChecks.Run();
await BookingDetailChecks.RunAsync();
await SupplierResponseChecks.RunAsync();
await CredentialRoutingChecks.RunAsync();
using (var authHandler = new AuthenticationHandler())
using (var authHttp = new HttpClient(authHandler))
{
    var manager = new TokenManager(new ApiClient(authHttp), Microsoft.Extensions.Options.Options.Create(new ApiConfig { AuthenticateUrl = "https://example.invalid/auth" }));
    var tokens = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => manager.AuthenticateAsync()));
    Check(authHandler.Calls == 1 && tokens.All(t => t == "test-token"), "Concurrent authentication did not reuse token");
    Console.WriteLine("Hotel daily token reuse check passed.");
}

sealed class PreBookHandler(decimal? net) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.RequestUri!.AbsolutePath != "/prebook") throw new Exception("Unexpected supplier booking call");
        var payload = new { Status = new { Code = 200 }, HotelResult = new[] { new { HotelCode = "hotel", Currency = "INR", Rooms = new[] { new { BookingCode = "offer", Name = new[] { "Room 1", "Room 2" }, TotalFare = 2617.84m, RecommendedSellingRate = 3000m, NetAmount = net } } } } };
        return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(JsonConvert.SerializeObject(payload)) });
    }
}

sealed class AuthenticationHandler : HttpMessageHandler
{
    public int Calls;
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref Calls);
        var payload = JObject.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
        if ((string?)payload["ClientId"] != "ApiIntegrationNew") throw new Exception("Wrong authentication client ID");
        return new(System.Net.HttpStatusCode.OK) { Content = new StringContent("""{"TokenId":"test-token","Member":{"AgencyId":1,"MemberId":1}}""") };
    }
}

