using ALNASA.PORTAL.UI.Infrastructure;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Threading;
using System.Web;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json.Linq;
using ALNASA.PORTAL.UI.Models;

namespace ALNASA.PORTAL.UI.Controllers
{
    // The backend bearer credential must never be returned to the browser.
    public class FlightGatewayController : Controller
    {
        private static string GetConfigValue(string key, string fallback = null)
        {
            try
            {
                var env = Environment.GetEnvironmentVariable(key);
                if (!string.IsNullOrWhiteSpace(env)) return env;
            }
            catch { }
            try
            {
                var setting = PortalSettings.AppSettings[key];
                if (!string.IsNullOrWhiteSpace(setting)) return setting;
            }
            catch { }
            try
            {
                var cm = ConfigurationManager.AppSettings[key];
                if (!string.IsNullOrWhiteSpace(cm)) return cm;
            }
            catch { }
            return fallback;
        }

        private static readonly HttpClient Client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = Timeout.InfiniteTimeSpan };
        // Covers server authentication (60s), supplier Search (180s), and response processing.
        private static readonly HttpClient SearchClient = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(270) };
        private static readonly HashSet<string> Reads = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "Authenticate", "GetFlightFromCities", "Country", "cities", "Attempts", "Attempt", "ETicket", "History" };
        private static readonly HashSet<string> Writes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "SearchFlightsAsync", "GetFareQuote", "GetFareRule", "GetSSR", "BookFlight", "BookFlightRoundTrip", "BookFlightMultiCity", "ConfirmTicket", "SyncBooking" };

        private static TimeSpan OperationDeadline(string operation)
        {
            if (operation.Equals("SearchFlightsAsync", StringComparison.OrdinalIgnoreCase)) return TimeSpan.FromSeconds(270);
            if (operation.Equals("BookFlightRoundTrip", StringComparison.OrdinalIgnoreCase)) return TimeSpan.FromSeconds(1200);
            if (operation.StartsWith("BookFlight", StringComparison.OrdinalIgnoreCase) || operation.Equals("ConfirmTicket", StringComparison.OrdinalIgnoreCase)) return TimeSpan.FromSeconds(660);
            return TimeSpan.FromSeconds(180);
        }
        private static string Field(JToken item, string name)
        {
            var obj = item as JObject;
            return obj == null ? null : obj.Properties().Where(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).Select(p => p.Value.Type == JTokenType.Null ? null : p.Value.ToString()).FirstOrDefault();
        }
        private static IEnumerable<JObject> Objects(JToken token)
        {
            var obj = token as JObject;
            if (obj != null) { yield return obj; foreach (var p in obj.Properties()) foreach (var child in Objects(p.Value)) yield return child; }
            var array = token as JArray;
            if (array != null) foreach (var item in array) foreach (var child in Objects(item)) yield return child;
        }
        private static IEnumerable<string> Values(JToken token, string property)
        {
            if (token == null) yield break;
            var obj = token as JObject;
            if (obj != null)
                foreach (var item in obj.Properties())
                {
                    if (String.Equals(item.Name, property, StringComparison.OrdinalIgnoreCase) && item.Value.Type != JTokenType.Null && !(item.Value is JContainer))
                        yield return item.Value.ToString();
                    foreach (var value in Values(item.Value, property)) yield return value;
                }
            var array = token as JArray;
            if (array != null)
                foreach (var item in array)
                    foreach (var value in Values(item, property)) yield return value;
        }

        private ActionResult Failure(int status, string message, string category = null)
        {
            Response.StatusCode = status;
            Response.TrySkipIisCustomErrors = true;
            return Json(new { message = message, category = category });
        }

        private static void MaskSupplierTokens(JToken token)
        {
            var obj = token as JObject;
            if (obj != null)
                foreach (var property in obj.Properties())
                {
                    if (property.Name.Equals("TokenId", StringComparison.OrdinalIgnoreCase) && property.Value.Type == JTokenType.String)
                    {
                        string value = (string)property.Value;
                        if (value == null || !value.StartsWith("session:", StringComparison.Ordinal)) property.Value = "server-managed";
                    }
                    else MaskSupplierTokens(property.Value);
                }
            var array = token as JArray;
            if (array != null) foreach (var item in array) MaskSupplierTokens(item);
        }

        [AcceptVerbs("GET", "POST")]
        [Microsoft.AspNetCore.SystemWebAdapters.PreBufferRequestStream]
        public async Task<ActionResult> Call(string id)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            bool read = String.Equals(Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase);
            bool search = id.Equals("SearchFlightsAsync", StringComparison.OrdinalIgnoreCase);
            bool book = id.StartsWith("BookFlight", StringComparison.OrdinalIgnoreCase);
            bool detail = id.Equals("Attempt", StringComparison.OrdinalIgnoreCase);
            bool pdf = id.Equals("ETicket", StringComparison.OrdinalIgnoreCase);

            string customerKey;
            if (Session["UserId"] != null)
            {
                customerKey = Convert.ToString(Session["CompanyId"] ?? 1) + ":" + Convert.ToString(Session["UserId"]);
            }
            else if (Session["B2CUserId"] != null)
            {
                Session["UserId"] = Convert.ToInt32(Session["B2CUserId"]);
                if (Session["CompanyId"] == null) Session["CompanyId"] = 1;
                customerKey = Convert.ToString(Session["CompanyId"]) + ":" + Convert.ToString(Session["UserId"]);
            }
            else
            {
                // Support guest / unauthenticated searches and checkout seamlessly
                var guestId = Session["GuestSessionId"] as string;
                if (string.IsNullOrEmpty(guestId))
                {
                    guestId = Session["SessionId"] != null ? Session["SessionId"].ToString() : Session.SessionID;
                    if (string.IsNullOrEmpty(guestId)) guestId = Guid.NewGuid().ToString("N");
                    try { Session["GuestSessionId"] = guestId; } catch { }
                }
                customerKey = "guest:" + guestId;
            }

            if (String.IsNullOrEmpty(id) || !(read ? Reads : Writes).Contains(id)) return Failure(404, "Flight operation is not available.");
            // Validate even read requests: Authenticate can create supplier session state.
            try
            {
                await Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<Microsoft.AspNetCore.Antiforgery.IAntiforgery>(HttpContext.RequestServices).ValidateRequestAsync(HttpContext);
            }
            catch (Microsoft.AspNetCore.Antiforgery.AntiforgeryValidationException) { return Failure(403, "Reload the flight page before continuing."); }

            var credential = GetConfigValue("FLIGHT_API_BEARER_TOKEN", GetConfigValue("FlightApiBearerToken", "66B522464243DE28EC70184B9A5E035C3B9754CDF2792CC63E2D53FA7FA38A89"));
            if (String.IsNullOrWhiteSpace(credential)) return Failure(503, "Flight backend authorization is not configured on the portal server.");
            var ownerScope = GetConfigValue("FLIGHT_API_OWNER_SCOPE", GetConfigValue("FlightApiOwnerScope", "portal-flight"));
            if (String.IsNullOrWhiteSpace(ownerScope)) return Failure(503, "Flight API owner scope is not configured on the portal server.");
            var apiUrl = GetConfigValue("ApiBaseUrl", "https://flight.rstpms.com/api/Flight/");
            Uri baseUri;
            if (!Uri.TryCreate(apiUrl, UriKind.Absolute, out baseUri) ||
                (baseUri.Scheme != "http" && baseUri.Scheme != "https")) return Failure(503, "Flight backend URL is not configured.");

            baseUri = new Uri(baseUri.AbsoluteUri.TrimEnd('/') + "/");
            FlightOwnershipStore ownership;
            try { ownership = new FlightOwnershipStore(customerKey, baseUri.AbsoluteUri + "|" + ownerScope); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { return Failure(503, "Customer booking ownership storage is unavailable. No booking was submitted."); }
            JObject body = null;
            if (!read)
            {
                // MVC's JSON value provider can consume the stream before this action runs.
                // Rewind it and preserve date strings exactly as supplied to the flight API.
                try
                {
                    var input = Request.InputStream;
                    if (input.CanSeek) input.Position = 0;
                    using (var reader = new StreamReader(input, System.Text.Encoding.UTF8, true, 1024, true))
                    using (var json = new Newtonsoft.Json.JsonTextReader(reader) { DateParseHandling = Newtonsoft.Json.DateParseHandling.None })
                        body = JObject.Load(json);
                }
                catch (Exception ex) when (ex is Newtonsoft.Json.JsonException || ex is ArgumentException) { return Failure(400, "Invalid flight request."); }
                if (body == null) return Failure(400, "Flight request is required.");
                foreach (var property in body.Properties().Where(p => p.Name.StartsWith("_", StringComparison.Ordinal) || new[] { "TokenId", "TokenAgencyId", "TokenMemberId" }.Contains(p.Name, StringComparer.OrdinalIgnoreCase)).ToList()) property.Remove();
                foreach (var property in body.Properties().Where(p => p.Name.Equals("EndUserIp", StringComparison.OrdinalIgnoreCase)).ToList()) property.Remove();
                body["EndUserIp"] = GetConfigValue("FlightEndUserIp", "163.128.34.114");
            }
            string trace = read ? Request.QueryString["traceId"] : Field(body, "TraceId");
            string attemptId = Request.QueryString["attemptId"];
            string key = Request.Headers["Idempotency-Key"];
            try
            {
                if (id.Equals("History", StringComparison.OrdinalIgnoreCase)) return Content(ownership.History().ToString(), "application/json");
                if (detail || pdf)
                {
                    trace = ownership.AttemptTrace(attemptId, pdf);
                    if (trace == null) return Failure(403, "This booking attempt is not owned by the signed-in customer or is not verified Ticketed.");
                }
                bool scoped = !read && !search || id.Equals("Attempts", StringComparison.OrdinalIgnoreCase);
                if (scoped && (String.IsNullOrEmpty(trace) || !ownership.OwnsTrace(trace))) return Failure(403, "This flight search is not owned by the signed-in customer. Start a fresh search.");
                if (!read && !search)
                {
                    string pnr = Field(body, "PNR"), bookingId = Field(body, "BookingId");
                    if ((!String.IsNullOrEmpty(pnr) || !String.IsNullOrEmpty(bookingId)) && !ownership.OwnsReference(trace, pnr, bookingId)) return Failure(403, "Booking reference is not owned by the signed-in customer.");
                    foreach (var name in new[] { "ResultIndex", "OnwardResultIndex", "ReturnResultIndex" })
                    {
                        string index = Field(body, name);
                        if (!String.IsNullOrEmpty(index) && !ownership.AllowsIndex(trace, index)) return Failure(409, "Wrong flight selection. Perform a fresh search.");
                    }
                }
                if (book || id.Equals("ConfirmTicket", StringComparison.OrdinalIgnoreCase))
                {
                    if (String.IsNullOrEmpty(key) || key.Length > 100 || key.Any(c => !(Char.IsLetterOrDigit(c) || c == '-' || c == ':' || c == '_'))) return Failure(400, "A stable booking operation key of at most 100 characters is required.");
                    if (book)
                    {
                        if (Field(body, "ResultIndex") != null && (Field(body, "OnwardResultIndex") != null || Field(body, "ReturnResultIndex") != null)) return Failure(400, "Conflicting flight index forms.");
                        string singleIndex = Field(body, "ResultIndex"), outwardIndex = Field(body, "OnwardResultIndex"), returnIndex = Field(body, "ReturnResultIndex");
                        if (String.IsNullOrEmpty(singleIndex) && (String.IsNullOrEmpty(outwardIndex) || String.IsNullOrEmpty(returnIndex) || !id.Equals("BookFlightRoundTrip", StringComparison.OrdinalIgnoreCase))) return Failure(400, "The selected booking route requires one supplier index or both return indices.");
                        var passengers = body["Passengers"] as JArray ?? body["passengers"] as JArray;
                        if (passengers != null && passengers.Any(p => !new[] { "1", "2", "3" }.Contains(Field(p, "PaxType")))) return Failure(409, "Passenger types changed. Perform a fresh search.");
                        var profile = ownership.Profile(trace);
                        if (profile == null || passengers == null) return Failure(409, "Passenger profile is missing. Perform a fresh search.");
                        foreach (var pair in new[] { new { Name = "AdultCount", Type = "1" }, new { Name = "ChildCount", Type = "2" }, new { Name = "InfantCount", Type = "3" } })
                        {
                            int expected; Int32.TryParse(Field(profile, pair.Name), out expected);
                            if (passengers.Count(p => Field(p, "PaxType") == pair.Type) != expected) return Failure(409, "Passenger profile changed. Perform a fresh search; existing booking attempts are preserved.");
                        }
                        if (!ownership.BeginIntent(trace, key, id, String.IsNullOrEmpty(singleIndex) ? 2 : 1)) return Failure(409, "An existing booking intent is recorded for this search. Retrieve its attempts; do not create a new key.");
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is Newtonsoft.Json.JsonException) { return Failure(503, "Customer ownership cannot be verified. No booking was submitted; retain your attempt references."); }

            string path = "Flight/" + id;
            if (id.Equals("Attempts", StringComparison.OrdinalIgnoreCase)) path = "FlightOperations/attempts";
            if (pdf) path = "ETicket/eticket";
            if (detail) path = "FlightOperations/attempts/" + Uri.EscapeDataString(attemptId);
            var apiRoot = new Uri(baseUri, "../");
            var destination = new UriBuilder(new Uri(apiRoot, path));
            var query = HttpUtility.ParseQueryString(String.Empty);
            foreach (string queryName in new[] { "term", "countryCode", "traceId", "attemptId" })
                if (Request.QueryString[queryName] != null) query[queryName] = Request.QueryString[queryName];
            destination.Query = query.ToString();

            using (var request = new HttpRequestMessage(read ? HttpMethod.Get : HttpMethod.Post, destination.Uri))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", credential.Trim());
                if (!read) request.Content = new StringContent(body.ToString(), System.Text.Encoding.UTF8, "application/json");

                if (id.StartsWith("BookFlight", StringComparison.OrdinalIgnoreCase) || id.Equals("ConfirmTicket", StringComparison.OrdinalIgnoreCase))
                {
                    if (String.IsNullOrEmpty(key) || key.Length > 100 || key.Any(c => !(Char.IsLetterOrDigit(c) || c == '-' || c == ':' || c == '_')))
                        return Failure(400, "A stable booking attempt key is required.");
                    request.Headers.Add("Idempotency-Key", key);
                }
                try
                {
                    using (var deadline = new CancellationTokenSource(OperationDeadline(id)))
                    using (var response = await (search ? SearchClient : Client).SendAsync(request, deadline.Token))
                    {
                        Response.StatusCode = (int)response.StatusCode;
                        Response.TrySkipIisCustomErrors = true;
                        if (response.Headers.Contains("X-Correlation-Id")) Response.Headers["X-Correlation-Id"] = response.Headers.GetValues("X-Correlation-Id").FirstOrDefault();
                        string media = response.Content.Headers.ContentType == null ? "application/json" : response.Content.Headers.ContentType.MediaType;
                        if (id.Equals("ETicket", StringComparison.OrdinalIgnoreCase) && response.IsSuccessStatusCode && media == "application/pdf")
                            return File(await response.Content.ReadAsByteArrayAsync(), "application/pdf", "Flight-ticket.pdf");
                        string text = await response.Content.ReadAsStringAsync();
                        JToken result = null;
                        try
                        {
                            using (var responseText = new StringReader(text))
                            using (var responseJson = new Newtonsoft.Json.JsonTextReader(responseText) { DateParseHandling = Newtonsoft.Json.DateParseHandling.None })
                                result = JToken.Load(responseJson);
                        }
                        catch (Newtonsoft.Json.JsonException) { }
                        try
                        {
                            if (search && response.IsSuccessStatusCode && result != null)
                            {
                                var profile = new JObject { ["AdultCount"] = Field(body, "AdultCount"), ["ChildCount"] = Field(body, "ChildCount"), ["InfantCount"] = Field(body, "InfantCount"), ["JourneyType"] = Field(body, "JourneyType"), ["IsSpecialReturn"] = Field(body, "IsSpecialReturn") };
                                var indices = new JArray(Values(result, "ResultIndex").Distinct());
                                foreach (var value in Values(result, "TraceId").Distinct()) ownership.Search(value, indices, profile);
                            }
                            if (!search && trace != null && result != null)
                            {
                                foreach (var value in Values(result, "ResultIndex")) ownership.AddIndex(trace, value);
                                if (book || id.Equals("ConfirmTicket", StringComparison.OrdinalIgnoreCase))
                                    foreach (var item in Objects(result))
                                    {
                                        string pnr = Field(item, "PNR"), bookingId = Field(item, "BookingId") ?? Field(item, "SupplierBookingId");
                                        if (pnr != null && bookingId != null) ownership.AddReference(trace, pnr, bookingId);
                                    }
                                if (id.Equals("Attempts", StringComparison.OrdinalIgnoreCase) && response.IsSuccessStatusCode)
                                {
                                    var list = result as JArray;
                                    if (list == null) return Failure(502, "Attempt list response is not the documented array.");
                                    var ownedItems = new JArray();
                                    foreach (var item in list)
                                    {
                                        if (Field(item, "TraceId") != trace) continue;
                                        ownership.AddAttempt(trace, Field(item, "Id") ?? Field(item, "attemptId"), Field(item, "State"), Field(item, "PNR"), Field(item, "SupplierBookingId"));
                                        ownedItems.Add(item.DeepClone());
                                    }
                                    result = ownedItems;
                                }
                                if (detail && response.IsSuccessStatusCode)
                                {
                                    string returnedId = Field(result, "attemptId");
                                    if (returnedId != null && !returnedId.Equals(attemptId, StringComparison.OrdinalIgnoreCase)) return Failure(502, "Backend attempt detail did not match the owned reference.");
                                    ownership.AddAttempt(trace, attemptId, Field(result, "state"), Values(result, "PNR").FirstOrDefault(), Values(result, "BookingId").FirstOrDefault());
                                }
                            }
                        }
                        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is Newtonsoft.Json.JsonException) { return Failure(503, "Booking ownership storage could not be updated. Preserve references and retrieve status; do not submit again."); }
                        // Only return backend JSON; never forward redirects, HTML, or upstream authorization headers.
                        if (result == null) return Json(new { message = response.IsSuccessStatusCode ? "Unrecognized flight response; retrieve booking status." : text.TrimStart().StartsWith("<", StringComparison.Ordinal) ? "Flight backend returned an error page. Preserve references and retrieve status." : text, correlationId = response.Headers.Contains("X-Correlation-Id") ? response.Headers.GetValues("X-Correlation-Id").FirstOrDefault() : null });
                        MaskSupplierTokens(result);
                        return Content(result.ToString(), "application/json");
                    }
                }
                catch (TaskCanceledException) { return Failure(504, search ? "The flight backend did not complete the search within the gateway deadline. No supplier response is available; run a fresh search." : "Flight request timed out. Retrieve the attempt status before retrying.", search ? "FlightSearchGatewayTimeout" : "FlightGatewayTimeout"); }
                catch (HttpRequestException)
                {
                    if (id.Equals("GetFlightFromCities", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            var bll = new ALNASA.PORTAL.BLL.Flight.FlightSearchManager();
                            var cities = bll.GetFlightFromCities(Request.QueryString["term"] ?? "");
                            if (cities != null && cities.Count > 0 && !cities[0].StartsWith("Error:", StringComparison.OrdinalIgnoreCase))
                            {
                                Response.StatusCode = 200;
                                return Json(cities);
                            }
                        }
                        catch { }
                    }
                    return Failure(502, "Flight backend could not be reached. Retrieve the attempt status before retrying.");
                }
            }
        }
    }
}
