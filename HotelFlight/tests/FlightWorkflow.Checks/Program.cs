using System.Net;
using System.Reflection;
using System.Text;
using FlightObject;
using FlightWeberviceTbo;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebApi.Services;
using WebApi.Models.FlightAPI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.AspNetCore.DataProtection;

var passed = 0;
void Check(bool condition, string name) { if (!condition) throw new Exception(name); passed++; Console.WriteLine($"PASS {name}"); }
void Blocked(Action action, string name)
{ try { action(); } catch (FlightWorkflowException) { Check(true, name); return; } throw new Exception(name); }

List<string> GstErrors(string? number, bool complete = true, bool topLevel = false)
{
    var passenger = new FlightObject.Passenger { PaxType = 1, IsLeadPax = true };
    var request = new FlightBookRequest { Passengers = new() { passenger } };
    if (topLevel)
        request.GST = new GstDetails { GSTNumber = number, GSTCompanyName = "Example",
            GSTCompanyEmail = "accounts@example.com", GSTCompanyAddress = "Example address", GSTCompanyContactNumber = "9999999999" };
    else
    {
        passenger.GSTNumber = number;
        if (number != null && complete)
        {
            passenger.GSTCompanyName = "Example"; passenger.GSTCompanyEmail = "accounts@example.com";
            passenger.GSTCompanyAddress = "Example address"; passenger.GSTCompanyContactNumber = "9999999999";
        }
    }
    return WebApi.Controllers.FlightAPI.FlightBookingValidator.ValidateRequest(request, null)
        .Where(error => error.Contains("GST")).ToList();
}
Check(GstErrors("27ABCDE1234F1Z5").Any(e => e.Contains("checksum")), "Sample passenger GSTIN is rejected before supplier booking");
Check(GstErrors("27ABCDE1234F1Z5", topLevel: true).Any(e => e.Contains("checksum")), "Top-level GSTIN receives the same validation");
Check(GstErrors("27AAPFU0939F1ZV").Count == 0, "Complete GST details with a valid checksum are accepted");
Check(GstErrors("27AAPFU0939F1ZV", complete: false).Any(e => e.Contains("together")), "Incomplete optional GST details are rejected");
Check(GstErrors(null).Count == 0, "Optional GST may be omitted entirely");
var panPolicy = typeof(WebApi.Controllers.FlightAPI.FlightController).GetMethod("ApplyQuotedPanPolicy", BindingFlags.NonPublic | BindingFlags.Static)!;
var panPassenger = new FlightObject.Passenger { PAN="ABCDE1234F", GuardianDetails=new() { PAN="ABCDE1234F" } };
panPolicy.Invoke(null, new object[] { new[] { panPassenger }, new CommonTbo.generaltbo.FareQuoteResponse() });
Check(panPassenger.PAN == null && panPassenger.GuardianDetails.PAN == null, "Unrequested passenger and guardian PAN are omitted from supplier payloads");
var mandatoryPanQuote = JsonConvert.DeserializeObject<CommonTbo.generaltbo.FareQuoteResponse>("""{"Results":{"IsPanRequiredAtTicket":true}}""")!;
panPassenger.PAN="ABCDE1234F";
panPolicy.Invoke(null, new object[] { new[] { panPassenger }, mandatoryPanQuote });
Check(panPassenger.PAN == "ABCDE1234F", "Required PAN remains available for supplier booking and ticketing");
Check(GstErrors(" 36ACCFA5916B1zu ").Count == 0, "User GSTIN is normalized before checksum validation");
Check(GstErrors(" 36ACCFA5916B1zu ", topLevel: true).Count == 0, "Top-level GSTIN also accepts whitespace and lowercase");
var gstPassenger = System.Text.Json.JsonSerializer.Deserialize<FlightObject.Passenger>("""{"GSTNumber":" 36ACCFA5916B1zu "}""")!;
Check(gstPassenger.GSTNumber == "36ACCFA5916B1ZU", "Browser-bound GSTIN is uppercase in the outbound passenger model");
var gstOptionalQuote = JsonConvert.DeserializeObject<CommonTbo.generaltbo.FareQuoteResponse>("""{"Results":{"GSTAllowed":true,"IsGSTMandatory":false}}""")!;
var gstRequiredQuote = JsonConvert.DeserializeObject<CommonTbo.generaltbo.FareQuoteResponse>("""{"Results":{"GSTAllowed":true,"IsGSTMandatory":true}}""")!;
var noGstRequest = new FlightBookRequest { Passengers = new() { new FlightObject.Passenger { PaxType=1, IsLeadPax=true } } };
Check(!WebApi.Controllers.FlightAPI.FlightBookingValidator.ValidateRequest(noGstRequest, gstOptionalQuote).Any(e => e.Contains("GST")), "GSTAllowed alone does not require GST details");
Check(WebApi.Controllers.FlightAPI.FlightBookingValidator.ValidateRequest(noGstRequest, gstRequiredQuote).Any(e => e.Contains("GST Details")), "IsGSTMandatory requires complete lead passenger GST details");
Check(!WebApi.Controllers.FlightAPI.FlightChangeAcceptance.Price(new FlightBookRequest()) &&
      WebApi.Controllers.FlightAPI.FlightChangeAcceptance.Price(new FlightBookRequest { IsPriceChangedAccepted = true }) &&
      WebApi.Controllers.FlightAPI.FlightChangeAcceptance.Price(new FlightBookRequest { IsPriceChangeAccepted = true }) &&
      !WebApi.Controllers.FlightAPI.FlightChangeAcceptance.Schedule(new FlightBookRequest()) &&
      WebApi.Controllers.FlightAPI.FlightChangeAcceptance.Schedule(new FlightBookRequest { IsTimeChangedAccepted = true }),
    "Explicit price aliases and schedule consent are preserved as distinct booking acceptances");
var returnOnlyConsent = new FlightBookRequest { ReturnIsPriceChangedAccepted = true, ReturnIsTimeChangedAccepted = true };
Check(WebApi.Controllers.FlightAPI.FlightChangeAcceptance.Price(returnOnlyConsent, "Return") &&
      !WebApi.Controllers.FlightAPI.FlightChangeAcceptance.Price(returnOnlyConsent, "Onward") &&
      WebApi.Controllers.FlightAPI.FlightChangeAcceptance.Schedule(returnOnlyConsent, "Return") &&
      !WebApi.Controllers.FlightAPI.FlightChangeAcceptance.Schedule(returnOnlyConsent, "Onward"),
    "Round-trip return retry consent cannot silently accept a new onward fare or schedule change");
Check(WebApi.Controllers.FlightAPI.FlightChangeAcceptance.SpecialReturnIndex(new FlightBookRequest
      { ResultIndex = "international-combined" }) == "international-combined" &&
      WebApi.Controllers.FlightAPI.FlightChangeAcceptance.SpecialReturnIndex(new FlightBookRequest
      { OnwardResultIndex = "OB1", ReturnResultIndex = "IB1" }) == "OB1,IB1",
    "Special Return preserves single international indices and composes only the two domestic indices");

var countQuote = JsonConvert.DeserializeObject<CommonTbo.generaltbo.FareQuoteResponse>("""{"Results":{"FareBreakdown":[{"PassengerType":1,"PassengerCount":2}]}}""")!;
var countErrors = WebApi.Controllers.FlightAPI.FlightBookingValidator.ValidateRequest(new FlightBookRequest
    { Passengers = new() { new FlightObject.Passenger { PaxType = 1 } } }, countQuote);
Check(countErrors.Any(error => error.Contains("Passenger count for PaxType 1")), "Passenger count changes require a fresh search before booking");
var foreignDomestic = JsonConvert.DeserializeObject<CommonTbo.generaltbo.FareQuoteResponse>("""{"Results":{"Segments":[[{"Origin":{"Airport":{"CountryCode":"US"}},"Destination":{"Airport":{"CountryCode":"US"}}}]]}}""")!;
var foreignContext = new FlightBookRequest();
typeof(WebApi.Controllers.FlightAPI.FlightController).GetMethod("ApplyFareQuoteContext", BindingFlags.NonPublic | BindingFlags.Static)!
    .Invoke(null, new object[] { foreignContext, foreignDomestic });
Check(foreignContext.IsInternational, "A journey wholly outside India still uses TBO international validation");

var profile = new TboFlightOptions { ClientId = "client", UserName = "user", Password = "secret", EndUserIp = "127.0.0.1",
    AuthenticateUrl = "http://api.tektravels.com/SharedServices/SharedData.svc/rest/Authenticate",
    BaseUrl = "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest" };
FlightWorkflowStore.ValidateProfile(profile, "Test"); Check(true, "Official Test profile accepted");
Blocked(() => FlightWorkflowStore.ValidateProfile(profile, "Live"), "Test endpoints cannot be used with Live credentials");
var credentialFallbackConfig = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Tbo:Credentials:ClientId"] = "configured-client",
    ["Tbo:Credentials:UserName"] = "configured-user",
    ["Tbo:Credentials:EndUserIp"] = "127.0.0.2",
    ["Tbo:Credentials:Password"] = "configured-live-password",
    ["Tbo:Credentials:TestPassword"] = "configured-test-password"
}).Build();
var liveFallback = FlightWorkflowStore.ApplyConfigurationFallbacks(new TboFlightOptions(), "Live", credentialFallbackConfig);
Check(liveFallback.ClientId == "configured-client" && liveFallback.UserName == "configured-user" &&
      liveFallback.EndUserIp == "127.0.0.2" && liveFallback.Password == "configured-live-password" &&
      liveFallback.BaseUrl!.Contains("tektravels.com", StringComparison.OrdinalIgnoreCase),
    "Unpopulated Live profile fields fall back to configured values without a hardcoded password");
var testFallback = FlightWorkflowStore.ApplyConfigurationFallbacks(new TboFlightOptions(), "Test", credentialFallbackConfig);
Check(testFallback.Password == "configured-test-password", "Test password fallback remains isolated from Live credentials");
var populatedFallback = FlightWorkflowStore.ApplyConfigurationFallbacks(new TboFlightOptions
    { ClientId = "db-client", UserName = "db-user", Password = "db-password", EndUserIp = "127.0.0.3" }, "Live", credentialFallbackConfig);
Check(populatedFallback.ClientId == "db-client" && populatedFallback.UserName == "db-user" &&
      populatedFallback.Password == "db-password" && populatedFallback.EndUserIp == "127.0.0.3",
    "Populated database profile fields take precedence over configuration fallbacks");
profile.SearchUrl = "https://attacker.example/Search";
Blocked(() => FlightWorkflowStore.ValidateProfile(profile, "Test"), "Arbitrary supplier URLs rejected");
profile.SearchUrl = "https://api.travelboutiqueonline.com/Search";
Blocked(() => FlightWorkflowStore.ValidateProfile(profile, "Test"), "Mixed environment method overrides rejected");
profile.SearchUrl = "";
profile.FareQuoteUrl = "https://apitest.tektravels.com/Flight/FareQuote";
Blocked(() => FlightWorkflowStore.ValidateProfile(profile, "Test"), "Mixed Test flight service families rejected before supplier calls");
profile.FareQuoteUrl = profile.BaseUrl + "/FareQuote";
FlightWorkflowStore.ValidateProfile(profile, "Test"); Check(true, "Consistent flight method overrides accepted");
profile.FareQuoteUrl = "";
var currentTestProfile = JsonConvert.DeserializeObject<TboFlightOptions>(JsonConvert.SerializeObject(profile))!;
currentTestProfile.AuthenticateUrl = "http://sharedapi.tektravels.com/SharedData.svc/rest/Authenticate";
currentTestProfile.BaseUrl = "http://apitest.tektravels.com/BookingEngineService_Air/AirService.svc/rest";
FlightWorkflowStore.ValidateProfile(currentTestProfile, "Test");
Check(true, "Current TBO shared authentication and apitest flight hosts are accepted for Test");
Blocked(() => FlightWorkflowStore.ValidateProfile(currentTestProfile, "Live"), "Current Test hosts cannot be used for Live");
Check(FlightTokenProvider.DailyExpiry(new DateTime(2026,10,22,18,28,0,DateTimeKind.Utc), "India Standard Time")
    == new DateTime(2026,10,22,18,30,0,DateTimeKind.Utc), "Daily token expires at configured midnight, not 24 hours after login");
Check(FlightTokenProvider.DailyExpiry(new DateTime(2026,10,22,18,31,0,DateTimeKind.Utc), "India Standard Time")
    == new DateTime(2026,10,23,18,30,0,DateTimeKind.Utc), "Daily rollover selects the next supplier day");

var redacted = FlightPrivacy.Redact("""{"TokenId":"SECRET_TOKEN","Passengers":[{"FirstName":"PRIVATE_NAME","PassportNo":"PRIVATE_DOC","Email":"PRIVATE_EMAIL","Fare":{"Tax":10}}]}""")!;
Check(!redacted.Contains("SECRET_TOKEN") && !redacted.Contains("PRIVATE_"), "Nested credentials and traveller fields redacted from logs");
Check(redacted.Contains("10"), "Operational fare evidence retained");
Check(FlightPrivacy.Redact("unstructured secret") == "[Unstructured payload omitted]", "Malformed payload is not logged verbatim");

var held = new BookingDetailResult { PNR = "TESTPNR", Status = 1, FlightItinerary = new WebApi.Models.FlightAPI.FlightItinerary
{ Passenger = new() { new WebApi.Models.FlightAPI.Passenger { FirstName = "A", LastName = "B" } } } };
Check(FlightTicketState.Resolve(held) == "Held", "Successful booking lookup does not mean ticketed");
held.TicketStatus = "1";
Check(FlightTicketState.Resolve(held) == "Held", "Success without passenger ticket numbers remains held");
held.FlightItinerary.Passenger[0].Ticket = new WebApi.Models.FlightAPI.Ticket { TicketNumber = "1234567890", Status = "OK" };
Check(FlightTicketState.Resolve(held) == "Ticketed", "Verified success with all ticket numbers is ticketed");
held.TicketStatus = "5";
Check(FlightTicketState.Resolve(held) == "PendingVerification", "Supplier in-progress status is not ticketed");
held.TicketStatus = "0";
Check(FlightTicketState.Resolve(held) == "NeedsReview", "Failed supplier ticket state needs review");
held.TicketStatus = null;
Check(FlightTicketState.Resolve(held) == "Ticketed", "Actual individual confirmed tickets support older response shape");
held.FlightItinerary.Passenger.Add(new WebApi.Models.FlightAPI.Passenger());
Check(FlightTicketState.Resolve(held) == "Held", "Partially issued passenger list is not fully ticketed");
Check(FlightBookingProjection.FromSupplier(held).TicketStatus == 0, "Legacy projection preserves unverified ticket state");
PdfSharp.Fonts.GlobalFontSettings.FontResolver = new WebApi.Services.CustomFontResolver();
Blocked(() => FlightIssuedTicketPdf.Generate(held), "Partially issued booking cannot produce an issued-ticket PDF");
held.TicketStatus = "1";
held.FlightItinerary.Passenger[1].Ticket = new WebApi.Models.FlightAPI.Ticket { TicketNumber = "1234567891", Status = "OK" };
var ticketPdf = FlightIssuedTicketPdf.Generate(held);
Check(Encoding.ASCII.GetString(ticketPdf,0,5) == "%PDF-", "Verified issued tickets produce a real PDF");
using (var pdfStream = new MemoryStream(ticketPdf))
using (var pdf = PdfSharp.Pdf.IO.PdfReader.Open(pdfStream, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import))
    Check(pdf.PageCount >= 2, "Issued-ticket PDF preserves both passengers on separate pages");

var runtime = new FlightRuntime { Owner = "owner-a", ProfileId = 1, ProfileVersion = 1 };
runtime.QuotedItineraries["r1"] = "DEL-BOM-2030-01-01-6E-123";
runtime.QuotedItineraries["r2"] = runtime.QuotedItineraries["r1"];
const string pax = """{"TokenId":"old","Passengers":[{"FirstName":"A","LastName":"B","PaxType":1}],"IsPriceChangedAccepted":false}""";
var identity = FlightWorkflowStore.AttemptIdentity(runtime, "Book", "trace1", "r1", pax);
Check(identity == FlightWorkflowStore.AttemptIdentity(runtime, "Book", "trace2", "r2", pax.Replace("old", "new").Replace("false", "true")), "Fresh search/token/price consent does not bypass itinerary idempotency");
Check(identity != FlightWorkflowStore.AttemptIdentity(runtime, "Ticket", "trace1", "r1", pax), "Non-LCC Book and Ticket remain separate operations");
var conflict = new FlightWorkflowException(409, "Existing attempt requires review.")
    { ExistingAttempt = new FlightAttemptConflict(1, "SamePassengerItinerary", "NeedsReview", "old-trace", null, null, "Ticket") };
var conflictPayload = JObject.FromObject(conflict.ToResponse("new-trace"));
Check(conflictPayload["TraceId"]?.ToString() == "new-trace" && conflictPayload["ExistingAttempt"]?["TraceId"]?.ToString() == "old-trace" &&
    conflictPayload["ExistingAttempt"]?["StatusUrl"]?.ToString() == "/api/FlightOperations/attempts/1" && conflictPayload["Retryable"]?.Value<bool>() == false,
    "Duplicate after fresh search exposes original attempt status URL without confusing old and current traces");
Check(conflictPayload["ExistingAttempt"]?["ConflictType"]?.ToString() == "SamePassengerItinerary" && !conflictPayload.ToString().Contains("RequestProtected"),
    "Conflict identifies its reason without returning protected passenger requests");
runtime.Owner = "owner-b";
Check(identity != FlightWorkflowStore.AttemptIdentity(runtime, "Book", "trace1", "r1", pax), "Attempt identity is owner scoped");
runtime.Owner = "owner-a"; runtime.ProfileId = 2;
Check(identity != FlightWorkflowStore.AttemptIdentity(runtime, "Book", "trace1", "r1", pax), "Attempt identity is environment/profile scoped");

var capture = new CaptureHandler();
var client = new FlightSearchTbo(new HttpClient(capture), profile);
const string incomingSsrPassenger = """[{"FirstName":"TEST","LastName":"PASSENGER","PaxType":1,"Baggage":[{"Code":"SBHC","Price":6000,"AirlineCode":"IX","FlightNumber":"1465","Origin":"DEL","Destination":"BOM"}],"MealDynamic":[{"Code":"NoMeal","Price":0,"Quantity":0}],"SeatDynamic":[{"Code":"29D","SeatNo":"D","RowNo":"29","Price":300}]}]""";
var boundPassengers = System.Text.Json.JsonSerializer.Deserialize<List<FlightObject.Passenger>>(incomingSsrPassenger)!;
Check(boundPassengers[0].Baggage is System.Text.Json.JsonElement, "Regression input reproduces ASP.NET object-valued SSR model binding");
var passengerMapper = typeof(WebApi.Controllers.FlightAPI.FlightController).GetMethod("GetUpdatedPaxList", BindingFlags.NonPublic | BindingFlags.Instance)!;
var mapperController = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(WebApi.Controllers.FlightAPI.FlightController));
var fuelBreakdown = new List<FlightObject.FareBreakdown> { new() { PassengerType=1, PassengerCount=1, BaseFare=3350, Tax=1616, YQTax=850 } };
var fuelPassengers = (List<FlightObject.Passenger>)passengerMapper.Invoke(mapperController, new object?[] {
    new List<FlightObject.Passenger> { new() { PaxType=1 } }, fuelBreakdown, "INR", null })!;
Check(fuelPassengers[0].Fare.PublishedFare == 4966 && fuelPassengers[0].Fare.OfferedFare == 4966,
    "YQTax is retained as a tax component without being added to passenger totals twice");
var exactQuotePassengers = (List<FlightObject.Passenger>)passengerMapper.Invoke(mapperController, new object?[] {
    new List<FlightObject.Passenger> { new() { PaxType=1 } }, fuelBreakdown, "INR",
    new CommonTbo.generaltbo.Fare { PublishedFare=4966, OfferedFare=4800 } })!;
Check(exactQuotePassengers[0].Fare.PublishedFare == 4966 && exactQuotePassengers[0].Fare.OfferedFare == 4800,
    "Single-passenger payload preserves exact FareQuote published and offered totals");
string? observedBookingRequest = null;
var observedClient = new FlightSearchTbo(new HttpClient(capture), profile,
    (_, json) => { observedBookingRequest = FlightPrivacy.Redact(json); return Task.CompletedTask; });
exactQuotePassengers[0].GSTNumber = "36ACCFA5916B1zu";
exactQuotePassengers[0].Title = "MR";
await observedClient.TicketAsync(new FlightBookingPayload { TokenId="PRIVATE_TOKEN", TraceId="trace", ResultIndex="index", Passengers=exactQuotePassengers });
Check(JObject.Parse(capture.Body!)["Passengers"]?[0]?["GSTNumber"]?.ToString() == "36ACCFA5916B1ZU",
    "Normalized user GSTIN reaches the actual outbound Ticket JSON");
Check(observedBookingRequest != null && !observedBookingRequest.Contains("PRIVATE_TOKEN") &&
    !observedBookingRequest.Contains("36ACCFA") && JObject.Parse(observedBookingRequest)["Passengers"]?[0]?["Fare"]?["BaseFare"]?.Value<int>() == 3350,
    "Final supplier request audit preserves mapped fares while redacting credentials and GSTIN");
var supplierFare = JObject.Parse(capture.Body!)["Passengers"]![0]!["Fare"]!;
Check(JObject.Parse(capture.Body!)["Passengers"]![0]!["Title"]!.ToString() == "Mr" &&
      JObject.Parse(capture.Body!)["Passengers"]![0]!["GSTCompanyEmail"]!.ToString() == "",
    "Supplier title and empty optional GST strings match the documented request representation");
var firstReference = JObject.Parse(capture.Body!)["AgentReferenceNo"]!.ToString();
await observedClient.TicketAsync(new FlightBookingPayload { TokenId="PRIVATE_TOKEN", TraceId="trace", ResultIndex="return-index", Passengers=exactQuotePassengers });
Check(!string.IsNullOrWhiteSpace(firstReference) && firstReference != JObject.Parse(capture.Body!)["AgentReferenceNo"]!.ToString(),
    "Separate return selections receive different supplier agent references");
Check(supplierFare["Tax"]!.Value<int>() == 1616 && supplierFare["YQTax"]!.Value<int>() == 850 &&
      supplierFare["PublishedFare"] == null && supplierFare["OfferedFare"] == null && supplierFare["ChargeBU"] == null,
    "Book/Ticket sends documented fare inputs without response-only totals and charge breakdown");
var declineMethod = typeof(WebApi.Controllers.FlightAPI.FlightController).GetMethod("OfferedDeclineSsr", BindingFlags.NonPublic | BindingFlags.Static)!;
var declineQuote = JsonConvert.DeserializeObject<CommonTbo.generaltbo.FareQuoteResponse>("""{"Results":{"Segments":[[{"Origin":{"Airport":{"AirportCode":"DEL"}},"Destination":{"Airport":{"AirportCode":"BOM"}}}]]}}""")!;
var declineOptions = JArray.Parse("""[{"Code":"NoMeal","Price":0,"Quantity":0,"Origin":"DEL","Destination":"BOM","WayType":2},{"Code":"NoMeal","Price":0,"Origin":"BLR","Destination":"DEL"},{"Code":"NoMeal","Price":600,"Origin":"DEL","Destination":"BOM"},{"Code":"PAID","Price":100,"Origin":"DEL","Destination":"BOM"}]""");
var declined = (JArray)declineMethod.Invoke(null, new object?[] { declineOptions, "MealDynamic", declineQuote })!;
Check(declined.Count == 1 && JToken.DeepEquals(declined[0], declineOptions[0]),
    "Unselected LCC meal uses only the matching supplier-offered zero-price decline object unchanged");
Check(declineMethod.Invoke(null, new object?[] { new JArray(), "SeatDynamic", declineQuote }) == null,
    "NoSeat is never fabricated when the supplier does not offer it");
var mappedPassengers = (List<FlightObject.Passenger>)passengerMapper.Invoke(mapperController, new object?[] { boundPassengers,
    new List<FlightObject.FareBreakdown> { new() { PassengerType = 1, PassengerCount = 1, BaseFare = 100, Tax = 10 } }, "INR", null })!;
var preservedPassenger = JObject.FromObject(mappedPassengers[0]);
foreach (var ssrField in new[] { "Baggage", "MealDynamic", "SeatDynamic" })
    Check(JToken.DeepEquals(preservedPassenger[ssrField], JArray.Parse(incomingSsrPassenger)[0][ssrField]),
        $"Fare mapping preserves original {ssrField} supplier identity, price and nested JSON");
var requestSnapshot = FlightSupplierJson.Serialize(new FlightBookRequest { Passengers = boundPassengers });
Check(!requestSnapshot.Contains("ValueKind") && JObject.Parse(requestSnapshot)["Passengers"]?[0]?["Baggage"]?[0]?["Code"]?.ToString() == "SBHC",
    "Durable booking request serialization retains SSR objects instead of CLR JsonElement metadata");
capture.Reply = """{"Response":{"ResponseStatus":1,"Error":{"ErrorCode":0},"Response":{"PNR":"TESTSSR","BookingId":42,"Status":1}}}""";
await client.TicketAsync(new FlightBookingPayload { TokenId = "backend", TraceId = "trace", ResultIndex = "result", Passengers = mappedPassengers });
Check(JObject.Parse(capture.Body!)["Passengers"]?[0]?["Baggage"]?[0]?["Code"]?.ToString() == "SBHC" &&
      JObject.Parse(capture.Body!)["Passengers"]?[0]?["SeatDynamic"]?[0]?["Price"]?.Value<int>() == 300,
    "Mapped SSR identities and prices reach the supplier Ticket payload intact");
capture = new CaptureHandler();
client = new FlightSearchTbo(new HttpClient(capture), profile);
var missingAuthentication = await client.FlightSearchAsync(new Flightobject.SearchRequest());
Check(capture.Body == null && missingAuthentication?.HttpStatusCode == 503,
    "Search without a server token never reaches TBO");
foreach (var journey in new[] { Flightobject.JourneyType.OneWay, Flightobject.JourneyType.Return, Flightobject.JourneyType.MultiCity })
{
    var legs = journey == Flightobject.JourneyType.OneWay ? 1 : journey == Flightobject.JourneyType.Return ? 2 : 3;
    capture.Reply = """{"Response":{"ResponseStatus":1,"TraceId":"owned-search","Results":[]}}""";
    var searchResult = await client.FlightSearchAsync(new Flightobject.SearchRequest { JourneyType = journey, TokenId = "backend", AdultCount = 1,
        Segments = Enumerable.Range(0,legs).Select(i => new Flightobject.FSegment { Origin = "DEL", Destination = "BOM",
            PreferredDepartureTime = new DateTime(2030,1,i+1), PreferredArrivalTime = new DateTime(2030,1,i+1) }).ToList() });
    var sent = JObject.Parse(capture.Body!);
    Check(sent["JourneyType"]!.Value<int>() == (int)journey && sent["Segments"]!.Count() == legs, $"{journey} preserves journey type and all search legs");
    Check(sent["TokenId"]?.ToString() == "backend", $"{journey} sends the server token to TBO");
    Check(searchResult?.RawResponseJson == capture.Reply, $"{journey} retains the exact supplier response body");
}
capture.Reply = """{"Response":{"ResponseStatus":2,"Error":{"ErrorCode":25,"ErrorMessage":"No result found"},"TraceId":"supplier-trace","NewSupplierField":{"value":123.4500}}}""";
var supplierFailure = await client.FlightSearchAsync(new Flightobject.SearchRequest { TokenId = "backend" });
var rawSupplier = typeof(WebApi.Controllers.FlightAPI.FlightController)
    .GetMethod("GetSupplierResponse", BindingFlags.NonPublic | BindingFlags.Static)!
    .Invoke(null, new object?[] { supplierFailure });
Check(JToken.DeepEquals(JToken.Parse(System.Text.Json.JsonSerializer.Serialize(rawSupplier)), JToken.Parse(capture.Reply)),
    "Supplier JSON including unknown fields survives the API response without typed-model loss");
var slowClient = new FlightSearchTbo(new HttpClient(new DelayedSearchHandler()) { Timeout = Timeout.InfiniteTimeSpan },
    new TboFlightOptions { BaseUrl = "https://api.tektravels.com/test", SearchTimeoutSeconds = 1, StandardTimeoutSeconds = 60 });
var timedSearch = await slowClient.FlightSearchAsync(new Flightobject.SearchRequest { TokenId = "backend" });
Check(timedSearch?.TimedOut == true && timedSearch.HttpStatusCode == 504 && timedSearch.RawResponseJson == null &&
      timedSearch.TransportError!.Contains("No supplier response was received"),
    "Search uses its own deadline and distinguishes timeout from a real supplier response");
var quoteFailureMethod = typeof(WebApi.Controllers.FlightAPI.FlightController)
    .GetMethod("FareQuoteFailure", BindingFlags.NonPublic | BindingFlags.Static)!;
ObjectResult? QuoteFailure(CommonTbo.generaltbo.FareQuoteResponse? quote) =>
    (ObjectResult?)quoteFailureMethod.Invoke(null, new object?[] { quote });
var quoteRequest = new FareQuoteRequest { TokenId = "backend", TraceId = "trace", ResultIndex = "result" };
capture.Reply = """{"Response":{"ResponseStatus":1,"Error":{"ErrorCode":0},"TraceId":"trace","Results":{"ResultIndex":"new-result","IsLCC":true},"NewField":{"value":12}}}""";
var validQuote = await client.GetFareQuoteAsync(quoteRequest);
Check(validQuote?.Results?.ResultIndex == "new-result" && QuoteFailure(validQuote) == null && validQuote.RawResponseJson == capture.Reply,
    "FareQuote success preserves the new supplier result index and exact response");
capture.Reply = """{"Response":{"ResponseStatus":2,"Error":{"ErrorCode":25,"ErrorMessage":"No result found"},"TraceId":"trace"}}""";
var rejectedQuote = await client.GetFareQuoteAsync(quoteRequest);
Check(QuoteFailure(rejectedQuote)?.StatusCode == 400 && rejectedQuote!.RawResponseJson == capture.Reply,
    "FareQuote business rejection preserves supplier diagnostics instead of generic 500");
capture.Reply = """{"Response":{"ResponseStatus":4,"Error":{"ErrorCode":6,"ErrorMessage":"Invalid token"}}}""";
Check(QuoteFailure(await client.GetFareQuoteAsync(quoteRequest))?.StatusCode == 401, "FareQuote invalid token remains distinguishable");
foreach (var invalidReply in new[] { "", "<html>upstream unavailable</html>", "{}", "{\"Response\":{\"Results\":[]}}" })
{
    capture.Reply = invalidReply;
    var badQuote = await client.GetFareQuoteAsync(quoteRequest);
    Check(badQuote != null && badQuote.TransportError != null && badQuote.RawResponseJson == invalidReply && QuoteFailure(badQuote)?.StatusCode == 502,
        "FareQuote empty/malformed envelope retains raw diagnostics and returns 502");
}
var timedQuote = await new FlightSearchTbo(new HttpClient(new DelayedSearchHandler()) { Timeout = Timeout.InfiniteTimeSpan },
    new TboFlightOptions { BaseUrl = "https://api.tektravels.com/test", StandardTimeoutSeconds = 1 }).GetFareQuoteAsync(quoteRequest);
Check(timedQuote?.TimedOut == true && QuoteFailure(timedQuote)?.StatusCode == 504,
    "FareQuote timeout survives envelope unwrapping and returns 504 before any booking");
var delayedDetails = await new FlightSearchTbo(new HttpClient(new DelayedBookingDetailsHandler()) { Timeout = Timeout.InfiniteTimeSpan },
    new TboFlightOptions { BaseUrl = "https://api.tektravels.com/test", StandardTimeoutSeconds = 1, BookingDetailsTimeoutSeconds = 3 })
    .GetBookingDetailsAsync("backend", "42", "TESTPNR", "trace");
Check(delayedDetails?.Response?.ResponseStatus == 1 && !delayedDetails.TimedOut,
    "Booking details has a separate deadline and can exceed the standard request timeout");
capture.Reply = """{"Response":{"ResponseStatus":1,"Error":{"ErrorCode":0}}}""";
await client.GetBookingDetailsAsync("backend", "42", "TESTPNR", "trace", "First", "Last");
var idLookup = JObject.Parse(capture.Body!);
Check(idLookup["BookingId"]?.Value<int>() == 42 && idLookup["PNR"]?.ToString() == "TESTPNR" && idLookup["TraceId"] == null && idLookup["FirstName"] == null,
    "Known BookingId lookup uses documented ID/PNR mode without mixing trace or names");
await client.GetBookingDetailsAsync("backend", null, "TESTPNR", "trace", "First", "Last");
var pnrLookup = JObject.Parse(capture.Body!);
Check(pnrLookup["PNR"]?.ToString() == "TESTPNR" && pnrLookup["FirstName"]?.ToString() == "First" && pnrLookup["BookingId"] == null && pnrLookup["TraceId"] == null,
    "PNR lookup preserves supplied passenger names without inventing BookingId zero");
await client.GetBookingDetailsAsync("backend", null, null, "trace");
Check(JObject.Parse(capture.Body!)["TraceId"]?.ToString() == "trace" && JObject.Parse(capture.Body!)["PNR"] == null,
    "Trace-only reconciliation stays a separate supported lookup mode");
var timedDetails = await new FlightSearchTbo(new HttpClient(new DelayedSearchHandler()) { Timeout = Timeout.InfiniteTimeSpan },
    new TboFlightOptions { BaseUrl = "https://api.tektravels.com/test", BookingDetailsTimeoutSeconds = 1 })
    .GetBookingDetailsAsync("backend", "42", "TESTPNR", "trace");
var detailsFailure = typeof(WebApi.Controllers.FlightAPI.FlightController)
    .GetMethod("BookingDetailsTransportFailure", BindingFlags.NonPublic | BindingFlags.Static)!;
Check(timedDetails?.TimedOut == true && (detailsFailure.Invoke(null, new object?[] { timedDetails }) as ObjectResult)?.StatusCode == 202,
    "Timed-out details lookup remains pending and cannot be mistaken for failed ticket issuance");
Check((detailsFailure.Invoke(null, new object?[] { new BookingDetailsResponseRoot { TransportError = "upstream unavailable" } }) as ObjectResult)?.StatusCode == 502,
    "Booking details transport failure stays distinguishable from supplier business rejection");
Check(QuoteFailure(new CommonTbo.generaltbo.FareQuoteResponse { ResponseStatus = 2, Results = new() })?.StatusCode == 502,
    "Unsuccessful quote without an error code cannot authorize booking");
var summarizeQuote = typeof(WebApi.Controllers.FlightAPI.FlightController)
    .GetMethod("SummarizeFareQuote", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, new object?[] { timedQuote });
Check(summarizeQuote!.GetType().GetProperty("Status")!.GetValue(summarizeQuote)?.ToString() == "Timeout",
    "Quote timeout is logged as Timeout rather than Success");

foreach (var lcc in new[] { true, false })
{
    capture.Reply = """{"Response":{"ResponseStatus":1,"Error":{"ErrorCode":0},"Response":{"PNR":"TESTPNR","BookingId":42,"Status":1}}}""";
    await client.GenerateTicketForPNRAsync(new TicketConfirmationRequest { IsLCC = lcc, TokenId = "backend", TraceId = "trace",
        ResultIndex = "result", PNR = "TESTPNR", BookingId = "42", Passengers = new(),
        Passport = new() { new PassportInfo { PaxId = 77, PassportNo = "TESTDOC", DateOfBirth = new DateTime(1990, 1, 1) } } });
    var ticketPayload = JObject.Parse(capture.Body!);
    Check(lcc ? ticketPayload["ResultIndex"]?.ToString() == "result" && ticketPayload["PNR"] == null && ticketPayload["Passengers"] is JArray
        : ticketPayload["PNR"]?.ToString() == "TESTPNR" && ticketPayload["BookingId"]?.Value<int>() == 42 && ticketPayload["ResultIndex"] == null &&
          ticketPayload["Passport"]?[0]?["PaxId"]?.Value<int>() == 77,
        lcc ? "LCC tickets directly with supplier index and passengers" : "Non-LCC tickets held PNR/BookingId with real supplier PaxId");
}
var prepareDocuments = typeof(WebApi.Controllers.FlightAPI.FlightController)
    .GetMethod("PrepareHeldTicketDocuments", BindingFlags.NonPublic | BindingFlags.Static)!;
var validateDocuments = typeof(WebApi.Controllers.FlightAPI.FlightController)
    .GetMethod("ValidatePassportArray", BindingFlags.NonPublic | BindingFlags.Static)!;
var domesticHeld = JsonConvert.DeserializeObject<BookingDetailResult>("""{"PNR":"HELD","FlightItinerary":{"IsDomestic":true,"Passenger":[{"PaxId":77,"FirstName":"A","LastName":"B","DateOfBirth":"1990-01-01"}]}}""")!;
var domesticTicket = new TicketConfirmationRequest { IsLCC = false, IsInternational = false };
var domesticDocumentErrors = (List<string>)prepareDocuments.Invoke(null, new object[] { domesticTicket, domesticHeld })!;
Check(domesticDocumentErrors.Count == 0 && domesticTicket.Passport![0].PaxId == 77 && domesticTicket.Passport[0].DateOfBirth.HasValue &&
      ((List<string>)validateDocuments.Invoke(null, new object[] { domesticTicket })!).Count == 0,
    "Domestic held-ticket documents retain real PaxId/DOB without requiring an optional passport");
domesticTicket.Passport![0].DateOfBirth = null;
Check(((List<string>)validateDocuments.Invoke(null, new object[] { domesticTicket })!).Any(e => e.Contains("DateOfBirth")),
    "Missing held-ticket DOB is reported before supplier ticket issuance");
var wrongPaxTicket = new TicketConfirmationRequest { Passport = new() { new PassportInfo { PaxId = 1 } } };
Check(((List<string>)prepareDocuments.Invoke(null, new object[] { wrongPaxTicket, domesticHeld })!).Count > 0,
    "Array positions cannot substitute for actual supplier PaxIds");
var duplicatePaxTicket = new TicketConfirmationRequest { Passport = new() { new PassportInfo { PaxId = 77 }, new PassportInfo { PaxId = 77 } } };
Check(((List<string>)prepareDocuments.Invoke(null, new object[] { duplicatePaxTicket, domesticHeld })!).Count > 0,
    "Duplicate passport PaxIds are rejected before ticketing");
var ambiguousPaxTicket = new TicketConfirmationRequest { Passengers = new() {
    new FlightObject.Passenger { FirstName = "A", LastName = "B" }, new FlightObject.Passenger { FirstName = "A", LastName = "B" } } };
Check(((List<string>)prepareDocuments.Invoke(null, new object[] { ambiguousPaxTicket, domesticHeld })!).Count > 0,
    "Ambiguous passenger names return validation errors rather than SingleOrDefault exceptions");
foreach (var route in new[] { "Book", "Ticket" })
{
    capture.Reply = """{"Response":{"ResponseStatus":1,"Error":{"ErrorCode":0},"TraceId":"trace","Response":{"PNR":"TESTPNR","BookingId":42,"Status":1,"FlightItinerary":{"Segments":[{"Origin":{"Airport":{"AirportCode":"DEL"}},"Destination":{"Airport":{"AirportCode":"BOM"}}},{"Origin":{"Airport":{"AirportCode":"BOM"}},"Destination":{"Airport":{"AirportCode":"BLR"}}}]}}}}""";
    var payload = new FlightBookingPayload { TokenId = "backend", TraceId = "trace", ResultIndex = "combined-result", Passengers = new() };
    var result = route == "Book" ? await client.BookAsync(payload) : await client.TicketAsync(payload);
    Check(result?.PNR == "TESTPNR" && result.BookingId == 42, $"{route} nested supplier envelope retains booking identity");
    var replay = JsonConvert.DeserializeObject<CommonTbo.generaltbo.ReturnMessageDataset>(JsonConvert.SerializeObject(result));
    Check(replay?.PNR == "TESTPNR" && replay.Response is JObject, $"{route} durable mutation snapshot supports replay");
    Check(JObject.Parse(capture.Body!)["ResultIndex"]?.ToString() == "combined-result", $"{route} preserves combined international/multicity result index");
    Check(JObject.Parse(result!.RawResponseJson!)["Response"]?["Response"]?["FlightItinerary"]?["Segments"]?.Count() == 2, $"{route} retains every itinerary segment");
}
capture.Reply = "gateway failure";
var invalid = await client.TicketAsync(new FlightBookingPayload { Passengers = new() });
Check(invalid?.StatusCode == 502, "Non-JSON supplier response cannot become booking success");
capture.Reply = """{"Response":{"ResponseStatus":1,"Error":{"ErrorCode":0},"Response":{"PNR":"PENDINGPNR","BookingId":42,"Status":5}}}""";
var pending = await client.TicketAsync(new FlightBookingPayload { Passengers = new() });
Check(pending?.StatusCode == 5, "In-progress booking status overrides successful API envelope");
var errorWithPnr = new CommonTbo.generaltbo.ReturnMessageDataset { StatusCode = 1, ErrorCode = 25,
    RawResponseJson = """{"Response":{"ResponseStatus":1,"Error":{"ErrorCode":25,"ErrorMessage":"Rejected"},"Response":{"Status":1,"PNR":"KNOWNPNR","BookingId":42}}}""" };
var normalizedError = typeof(WebApi.Controllers.FlightAPI.FlightController)
    .GetMethod("NormalizeTboResponse", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, new object?[] { errorWithPnr });
Check(normalizedError!.GetType().GetProperty("Success")!.GetValue(normalizedError)?.ToString() == "False",
    "Return booking error cannot become success merely because a PNR exists");

// Unauthenticated calls must stop before DB access, token creation or controller execution.
var config = new ConfigurationBuilder().Build();
var store = new FlightWorkflowStore(config, new EphemeralDataProtectionProvider());
var filter = new FlightWorkflowFilter(new FlightRuntime(), store, null!, NullLogger<FlightWorkflowFilter>.Instance);
var ownedSelectionMethod = typeof(FlightWorkflowFilter).GetMethod("IsOwnedSelection", BindingFlags.NonPublic | BindingFlags.Static)!;
bool OwnedSelection(string index, string journey) => (bool)ownedSelectionMethod.Invoke(null,
    new object[] { new HashSet<string>(new[] { "OB-owned", "IB-owned", "combined-international" }), index, journey })!;
Check(OwnedSelection("OB-owned,IB-owned", "SpecialReturn"), "Domestic special return accepts exactly two owned components");
Check(!OwnedSelection("OB-owned,foreign", "SpecialReturn"), "Special return cannot include an unowned component");
Check(!OwnedSelection("OB-owned,OB-owned", "SpecialReturn"), "Special return cannot book the same component twice");
Check(!OwnedSelection("OB-owned,IB-owned", "RoundTrip"), "Normal domestic return retains independent supplier operations");
Check(OwnedSelection("combined-international", "SpecialReturn"), "International special return retains its single combined supplier index");
Check(!OwnedSelection("OB-owned,IB-owned,combined-international", "SpecialReturn"), "A multicity selection cannot be fabricated by joining result indexes");
var descriptor = new ControllerActionDescriptor { ControllerTypeInfo = typeof(WebApi.Controllers.FlightAPI.FlightController).GetTypeInfo(), ActionName = "BookFlight" };
var actionContext = new ActionContext(new DefaultHttpContext(), new RouteData(), descriptor, new ModelStateDictionary());
var resource = new ResourceExecutingContext(actionContext, new List<IFilterMetadata>(), new List<Microsoft.AspNetCore.Mvc.ModelBinding.IValueProviderFactory>());
var called = false;
await filter.OnResourceExecutionAsync(resource, () => { called = true; return Task.FromResult(new ResourceExecutedContext(actionContext, new List<IFilterMetadata>())); });
Check(!called && (resource.Result as ObjectResult)?.StatusCode == 401, "Unauthenticated booking blocked before supplier/storage access");
Console.WriteLine($"{passed} flight workflow checks passed. No live supplier or database request was made.");

sealed class CaptureHandler : HttpMessageHandler
{
    public string Reply { get; set; } = "{}";
    public string? Body { get; private set; }
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    { Body = await request.Content!.ReadAsStringAsync(ct); return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(Reply, Encoding.UTF8, "application/json") }; }
}

sealed class DelayedSearchHandler : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        await Task.Delay(TimeSpan.FromSeconds(10), ct);
        return new HttpResponseMessage(HttpStatusCode.OK);
    }
}

sealed class DelayedBookingDetailsHandler : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        await Task.Delay(1200, ct);
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"Response":{"ResponseStatus":1,"Error":{"ErrorCode":0}}}""", Encoding.UTF8, "application/json") };
    }
}
