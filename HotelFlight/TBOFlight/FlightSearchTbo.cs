using CommonTbo;
using Flightobject;
using FlightObject;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using TBOFlight;
using WebApi.Models.FlightAPI;
using static CommonTbo.generaltbo;


namespace FlightWeberviceTbo
{
    public class FlightSearchTbo : IFlightSupplierClient
    {
        private readonly HttpClient _httpClient;
        private readonly TboFlightOptions _options;
        private readonly Func<string, string, Task>? _observeBookingRequest;
        private static readonly JsonSerializerSettings JsonSettings = new()
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        private TimeSpan StandardTimeout => TimeSpan.FromSeconds(Math.Max(1, _options.StandardTimeoutSeconds));
        private TimeSpan SearchTimeout => TimeSpan.FromSeconds(Math.Clamp(_options.SearchTimeoutSeconds, 1, 180));
        private TimeSpan BookingTimeout => TimeSpan.FromSeconds(Math.Max(1, _options.BookingTimeoutSeconds));
        private string EndUserIp => _options.EndUserIp ?? string.Empty;

        public FlightSearchTbo(HttpClient httpClient, TboFlightOptions options,
            Func<string, string, Task>? observeBookingRequest = null)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _observeBookingRequest = observeBookingRequest;
        }

        private string Endpoint(string configuredUrl, string legacyEndpoint)
        {
            if (!string.IsNullOrWhiteSpace(configuredUrl))
                return configuredUrl.Trim();

            if (legacyEndpoint is "Logout" or "GetAgencyBalance" &&
                Uri.TryCreate(_options.AuthenticateUrl, UriKind.Absolute, out var authenticationUri))
                return new Uri(authenticationUri, legacyEndpoint).AbsoluteUri;

            if (!string.IsNullOrWhiteSpace(_options.BaseUrl))
                return _options.BaseUrl.TrimEnd('/') + "/" + legacyEndpoint;

            throw new InvalidOperationException($"TBO flight endpoint '{legacyEndpoint}' is not configured.");
        }

        public async Task<FlightResponse?> FlightSearchAsync(Flightobject.SearchRequest searchRequest)
        {
            if (string.IsNullOrWhiteSpace(searchRequest.TokenId))
                return CreateDiagnosticResponse<FlightResponse>(null, 503,
                    "Server-managed TBO authentication is missing. Search was not sent to the supplier.", false);
            try
            {
                string url = Endpoint(_options.SearchUrl, "Search");
                string TokenId = searchRequest.TokenId;

                var requestObject = new
                {
                    EndUserIp = string.IsNullOrWhiteSpace(searchRequest.EndUserIp) ? EndUserIp : searchRequest.EndUserIp,
                    TokenId = TokenId,
                    AdultCount = searchRequest.AdultCount,
                    ChildCount = searchRequest.ChildCount,
                    InfantCount = searchRequest.InfantCount,
                    DirectFlight = searchRequest.DirectFlight,
                    OneStopFlight = searchRequest.OneStopFlight,
                    JourneyType = Convert.ToInt16(searchRequest.IsSpecialReturn
                        ? Flightobject.JourneyType.SpecialReturn
                        : searchRequest.JourneyType),
                    PreferredAirlines = SplitCsv(searchRequest.PreferredAirlines),
                    Segments = searchRequest.Segments.Select(seg => new
                    {
                        Origin = seg.Origin,
                        Destination = seg.Destination,
                        FlightCabinClass = seg.FlightCabinClass == 0 ? 1 : seg.FlightCabinClass,
                        PreferredDepartureTime = seg.PreferredDepartureTime?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty,
                        PreferredArrivalTime = seg.PreferredArrivalTime?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty
                    }).ToList(),
                    Sources = SplitCsv(searchRequest.Sources)
                };
                //searchRequest
                string jsonRequest = JsonConvert.SerializeObject(requestObject, JsonSettings);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                //searchRes
                using var response = await PostAsyncWithTimeout(url, content, SearchTimeout);
                string jsonResponse = await response.Content.ReadAsStringAsync();

                var flightResponse = DeserializeWithDiagnostics<FlightResponse>(
                    jsonResponse,
                    (int)response.StatusCode);

                if (flightResponse != null)
                {
                    flightResponse.TokenId = TokenId;
                }

                return flightResponse;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in FlightSearchAsync: " + ex.Message);
                return CreateDiagnosticResponse<FlightResponse>(
                    null,
                    ex is OperationCanceledException ? 504 : 502,
                    ex is OperationCanceledException
                        ? $"TBO Search did not complete within {SearchTimeout.TotalSeconds:0} seconds. No supplier response was received."
                        : ex.Message,
                    timedOut: ex is OperationCanceledException);
            }
        }
        public async Task<generaltbo.AuthObject?> AuthenticateAsync(CancellationToken cancellationToken = default)
        {
            Authentication objAuth = new Authentication();
            if (string.IsNullOrWhiteSpace(_options.ClientId) ||
                string.IsNullOrWhiteSpace(_options.UserName) ||
                string.IsNullOrWhiteSpace(_options.Password) ||
                string.IsNullOrWhiteSpace(EndUserIp))
            {
                return new generaltbo.AuthObject
                {
                    TransportError = "TBO authentication configuration is incomplete."
                };
            }

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(StandardTimeout);

            return await objAuth.LoginAsync(
                _httpClient,
                _options.ClientId,
                _options.UserName,
                _options.Password,
                EndUserIp,
                _options.AuthenticateUrl,
                timeout.Token);
        }

        public async Task<string?> GetTokenAsync(CancellationToken cancellationToken = default)
        {
            return (await AuthenticateAsync(cancellationToken))?.TokenId;
        }
        //public async Task<FlightObject.FareRuleResponse> GetFareRuleAsync(FareRuleRequest request)
        //{
        //    return await SendAsync<FlightObject.FareRuleResponse>(request, "FareRule");
        //}
        // Return type ko 'FareRuleRoot' karein
        public async Task<FlightObject.FareRuleRoot?> GetFareRuleAsync(FareRuleRequest request)
        {
            // Generic method me Root class pass karein
            return await SendAsync<FlightObject.FareRuleRoot>(request, Endpoint(_options.FareRuleUrl, "FareRule"));
        }
        public async Task<CommonTbo.generaltbo.FareQuoteResponse?> GetFareQuoteAsync(FareQuoteRequest request)
        {
            var rootObject = await SendAsync<FareQuoteObject>(request, Endpoint(_options.FareQuoteUrl, "FareQuote"));
            var quote = rootObject?.Response ?? new FareQuoteResponse();
            if (rootObject != null)
                CopyDiagnostics(rootObject, quote);
            if (rootObject?.Response == null && string.IsNullOrWhiteSpace(quote.TransportError))
                quote.TransportError = "TBO FareQuote did not contain a valid Response envelope.";
            return quote;
        }
        public async Task<string?> GetSSRAsync(SSRRequest request)
        {
            string url = Endpoint(_options.SsrUrl, "SSR");
            var json = JsonConvert.SerializeObject(request, JsonSettings);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await PostAsyncWithTimeout(url, content, StandardTimeout);
            return await response.Content.ReadAsStringAsync();
        }

        private static string[]? SplitCsv(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var values = value
                .Split(new[] { ',', ';', '|', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(item => item.Trim())
                .Where(item => item.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            return values.Length == 0 ? null : values;
        }
        //public async Task<generaltbo.ReturnMessageDataset> BookAsync(FlightBookRequest request)
        //{
        //    return await SendBookingPayload(request, "Book");
        //}
        //public async Task<generaltbo.ReturnMessageDataset> TicketAsync(FlightBookRequest request)
        //{
        //    return await SendBookingPayload(request, "Ticket");
        //}
        public async Task<generaltbo.ReturnMessageDataset?> BookAsync(FlightBookingPayload request)
        {
            return await SendBookingPayload(request, "Book");
        }

        public async Task<generaltbo.ReturnMessageDataset?> TicketAsync(FlightBookingPayload request)
        {
            return await SendBookingPayload(request, "Ticket");
        }
        public async Task<generaltbo.ReturnMessageDataset?> GenerateTicketForPNRAsync(TicketConfirmationRequest request)
        {
            string url = Endpoint(_options.TicketUrl, "Ticket");
            ApplyGstToLeadPassenger(request.Passengers, request.GST);
            NormalizePassengerSsrForNewtonsoft(request.Passengers);
            var isPriceChangeAccepted = request.IsPriceChangedAccepted || request.IsPriceChangeAccepted;
            var endUserIp = string.IsNullOrWhiteSpace(request.EndUserIp) ? EndUserIp : request.EndUserIp;
            object payload = request.IsLCC
                ? new
                {
                    EndUserIp = endUserIp,
                    TokenId = request.TokenId,
                    TraceId = request.TraceId,
                    ResultIndex = request.ResultIndex,
                    Passengers = SupplierPassengers(request.Passengers),
                    AgentReferenceNo = SupplierReference(request.TraceId, request.ResultIndex),
                    IsPriceChangeAccepted = isPriceChangeAccepted
                }
                : new
                {
                    EndUserIp = endUserIp,
                    TokenId = request.TokenId,
                    TraceId = request.TraceId,
                    PNR = request.PNR,
                    BookingId = ParseBookingId(request.BookingId),
                    Passport = request.Passport,
                    IsPriceChangeAccepted = isPriceChangeAccepted
                };

            return await SendToTboGeneric(payload, url);
        }
        private async Task<generaltbo.ReturnMessageDataset?> SendBookingPayload(FlightBookingPayload request, string endpoint)
        {
            string url = endpoint.Equals("Book", StringComparison.OrdinalIgnoreCase)
                ? Endpoint(_options.BookUrl, endpoint)
                : Endpoint(_options.TicketUrl, endpoint);
            NormalizePassengerSsrForNewtonsoft(request.Passengers);
            ApplyGstToLeadPassenger(request.Passengers, request.GST);
            var tboPayload = new
            {
                request.ResultIndex,
                Passengers = SupplierPassengers(request.Passengers),
                request.TokenId,
                request.TraceId,
                EndUserIp = string.IsNullOrWhiteSpace(request.EndUserIp) ? EndUserIp : request.EndUserIp,
                IsPriceChangeAccepted = request.IsPriceChangedAccepted || request.IsPriceChangeAccepted,
                AgentReferenceNo = request.AgentReferenceNo ?? SupplierReference(request.TraceId, request.ResultIndex)
            };
            return await SendToTboGeneric(tboPayload, url);
        }

        private static void NormalizePassengerSsrForNewtonsoft(IEnumerable<FlightObject.Passenger>? passengers)
        {
            if (passengers == null)
                return;

            foreach (var passenger in passengers)
            {
                passenger.Baggage = NormalizeSsrValue(passenger.Baggage);
                passenger.MealDynamic = NormalizeSsrValue(passenger.MealDynamic);
                passenger.SeatDynamic = NormalizeSsrValue(passenger.SeatDynamic);
                passenger.Meal = NormalizeSsrValue(passenger.Meal);
                passenger.Seat = NormalizeSsrValue(passenger.Seat);
            }
        }

        private static JArray SupplierPassengers(IEnumerable<FlightObject.Passenger> passengers)
        {
            return new JArray(passengers.Select(passenger =>
            {
                var json = JObject.FromObject(passenger);
                foreach (var property in json.Properties().Where(p => p.Value.Type == JTokenType.Null).ToList()) property.Remove();
                json["Title"] = passenger.Title?.Trim().ToUpperInvariant() switch
                { "MR" => "Mr", "MRS" => "Mrs", "MS" => "Ms", "MISS" => "Miss", "MSTR" => "Mstr", _ => passenger.Title };
                foreach (var field in new[] { "GSTCompanyAddress", "GSTCompanyContactNumber", "GSTCompanyName", "GSTNumber", "GSTCompanyEmail" })
                    if (json[field] == null) json[field] = "";
                var fare = passenger.Fare;
                // Book/Ticket's Fare request is not the Search/FareQuote Fare response.
                // Response-only totals, TDS and ChargeBU must not leak into this contract.
                json["Fare"] = new JObject
                {
                    ["BaseFare"] = fare.BaseFare,
                    ["Tax"] = fare.Tax,
                    ["YQTax"] = fare.YQTax,
                    ["TransactionFee"] = fare.TransactionFee,
                    ["AirTransFee"] = fare.AirTransFee,
                    ["AdditionalTxnFeePub"] = fare.AdditionalTxnFeePub,
                    ["AdditionalTxnFeeOfrd"] = fare.AdditionalTxnFeeOfrd,
                    ["OtherCharges"] = fare.OtherCharges
                };
                return json;
            }));
        }

        private static string SupplierReference(string? trace, string? index) => Convert.ToHexString(
            System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(trace + "|" + index)))[..32];

        private static void ApplyGstToLeadPassenger(
            IEnumerable<FlightObject.Passenger>? passengers,
            GstDetails? gst)
        {
            if (gst == null || passengers == null)
                return;

            var leadPassenger = passengers.FirstOrDefault(passenger => passenger.IsLeadPax)
                ?? passengers.FirstOrDefault();
            if (leadPassenger == null)
                return;

            leadPassenger.GSTCompanyName = gst.GSTCompanyName;
            leadPassenger.GSTCompanyAddress = gst.GSTCompanyAddress;
            leadPassenger.GSTCompanyContactNumber = gst.GSTCompanyContactNumber;
            leadPassenger.GSTCompanyEmail = gst.GSTCompanyEmail ?? gst.GSTCompanyContactEmail;
            leadPassenger.GSTNumber = gst.GSTNumber;
        }

        private static object? NormalizeSsrValue(object? value)
        {
            try
            {
                if (value is System.Text.Json.JsonElement element)
                    return JToken.Parse(element.GetRawText());

                if (value is string text && !string.IsNullOrWhiteSpace(text))
                    return JToken.Parse(text);

                return value;
            }
            catch
            {
                return value;
            }
        }
        
        private async Task<generaltbo.ReturnMessageDataset?> SendToTboGeneric(object payload, string url)
        {
            string? jsonResponse = null;

            try
            {
                // 1. Prepare Request
                var settings = new JsonSerializerSettings { DateFormatString = "yyyy-MM-ddTHH:mm:ss" };
                settings.NullValueHandling = NullValueHandling.Ignore;
                settings.MissingMemberHandling = MissingMemberHandling.Ignore;
                var jsonRequest = JsonConvert.SerializeObject(payload, settings);
                if (_observeBookingRequest != null)
                    await _observeBookingRequest(url, jsonRequest);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                // 2. Send Request
                using var response = await PostAsyncWithTimeout(url, content, BookingTimeout);
                jsonResponse = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(jsonResponse) || !jsonResponse.TrimStart().StartsWith("{"))
                {
                    return new generaltbo.ReturnMessageDataset
                    {
                        StatusCode = (int)response.StatusCode >= 400 ? (int)response.StatusCode : 502,
                        Message = "TBO returned a non-JSON response.",
                        ErrorMessage = jsonResponse,
                        RawResponseJson = jsonResponse
                    };
                }

                // --- 🛑 PARSING LOGIC START 🛑 ---

                // Hum manually parse karenge taaki koi data loss na ho
                JObject rootJson = JObject.Parse(jsonResponse);

                // TBO responses are seen in both forms:
                // { Error, TraceId, ResponseStatus, Response: { ... } }
                // and { Response: { Error, TraceId, ResponseStatus, Response: { ... } } }.
                var nestedResponse = rootJson["Response"] as JObject;
                bool rootIsEnvelope = rootJson["ResponseStatus"] != null || rootJson["Error"] != null;
                JToken envelope = rootIsEnvelope ? rootJson : nestedResponse ?? rootJson;
                JToken? innerBookingData = envelope.Type == JTokenType.Object
                    ? envelope["Response"]
                    : null;
                if (innerBookingData?.Type == JTokenType.Null)
                    innerBookingData = null;

                if (innerBookingData == null && nestedResponse != null &&
                    (nestedResponse["PNR"] != null || nestedResponse["BookingId"] != null))
                {
                    innerBookingData = nestedResponse;
                }

                // 3. Extract Status & Error
                int statusCode = ReadIntToken(innerBookingData?["Status"])
                    ?? ReadIntToken(envelope["ResponseStatus"])
                    ?? ReadIntToken(rootJson["ResponseStatus"])
                    ?? 0;
                string? errorMsg = (string?)envelope["Error"]?["ErrorMessage"]
                    ?? (string?)rootJson["Error"]?["ErrorMessage"];
                int errorCode = ReadIntToken(envelope["Error"]?["ErrorCode"])
                    ?? ReadIntToken(rootJson["Error"]?["ErrorCode"])
                    ?? 0;
                bool isPriceChanged = ReadBoolToken(innerBookingData?["IsPriceChanged"]) || ReadBoolToken(envelope["IsPriceChanged"]);
                bool isTimeChanged = ReadBoolToken(innerBookingData?["IsTimeChanged"]) || ReadBoolToken(envelope["IsTimeChanged"]);
                string? flightDetailChangeInfo = (string?)innerBookingData?["FlightDetailChangeInfo"];

                // Keep the supplier response as JSON here. The Web API layer
                // owns the canonical booking persistence model.
                JObject? bookingData = null;

                if (innerBookingData != null && innerBookingData.Type != JTokenType.Null)
                {
                    bookingData = innerBookingData as JObject ??
                        innerBookingData.ToObject<JObject>(JsonSerializer.Create(JsonSettings));
                }

                // 5. Return Result
                return new generaltbo.ReturnMessageDataset
                {
                    StatusCode = errorCode == 0 ? statusCode : 0,
                    Message = !string.IsNullOrWhiteSpace(errorMsg)
                        ? errorMsg
                        : statusCode == 1 ? "Request Processed" : "TBO booking request failed.",
                    ErrorMessage = errorMsg,
                    ErrorCode = errorCode,
                    TraceId = (string?)rootJson["TraceId"] ?? (string?)envelope["TraceId"],
                    IsPriceChanged = isPriceChanged,
                    IsTimeChanged = isTimeChanged,
                    FlightDetailChangeInfo = flightDetailChangeInfo,

                    // Direct properties assign karo
                    PNR = bookingData?["PNR"]?.ToString() ?? bookingData?["FlightItinerary"]?["PNR"]?.ToString(),
                    BookingId = ReadIntToken(bookingData?["BookingId"]) ?? ReadIntToken(bookingData?["FlightItinerary"]?["BookingId"]) ?? 0,

                    // Keep the complete supplier payload for persistence.
                    Response = bookingData,
                    RawResponseJson = jsonResponse
                };
                // --- 🛑 PARSING LOGIC END 🛑 ---
            }
            catch (TaskCanceledException)
            {
                return new generaltbo.ReturnMessageDataset
                {
                    StatusCode = 504,
                    Message = "TBO Book/Ticket request timed out. Check booking status with GetBookingDetails before retrying.",
                    RawResponseJson = jsonResponse
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TBO Book/Ticket request failed: {ex.Message}");
                return new generaltbo.ReturnMessageDataset
                {
                    StatusCode = 502,
                    Message = "TBO transport or response parsing failed.",
                    ErrorMessage = ex.Message,
                    RawResponseJson = jsonResponse
                };
            }
        }



        private async Task<T?> SendAsync<T>(object requestData, string url, TimeSpan? timeout = null)
            where T : class
        {
            string? jsonResponse = null;
            try
            {
                var json = JsonConvert.SerializeObject(requestData, JsonSettings);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using var response = await PostAsyncWithTimeout(url, content, timeout ?? StandardTimeout);
                jsonResponse = await response.Content.ReadAsStringAsync();

                return DeserializeWithDiagnostics<T>(jsonResponse, (int)response.StatusCode);
            }
            catch (TaskCanceledException ex)
            {
                return CreateDiagnosticResponse<T>(jsonResponse, 504, ex.Message, timedOut: true);
            }
            catch (Exception ex)
            {
                return CreateDiagnosticResponse<T>(jsonResponse, 502, ex.Message, timedOut: false);
            }
        }

        private static T? DeserializeWithDiagnostics<T>(string? jsonResponse, int statusCode)
            where T : class
        {
            if (string.IsNullOrWhiteSpace(jsonResponse))
            {
                return CreateDiagnosticResponse<T>(
                    jsonResponse,
                    statusCode == 0 ? 502 : statusCode,
                    "TBO returned an empty response.",
                    timedOut: false);
            }

            try
            {
                var result = JsonConvert.DeserializeObject<T>(jsonResponse, JsonSettings)
                    ?? CreateDiagnosticResponse<T>(jsonResponse, statusCode, "TBO returned an empty JSON object.", false);
                SetDiagnostics(result, jsonResponse, statusCode, null, false);
                return result;
            }
            catch (Exception ex)
            {
                return CreateDiagnosticResponse<T>(jsonResponse, statusCode, ex.Message, false);
            }
        }

        private static T? CreateDiagnosticResponse<T>(
            string? rawResponseJson,
            int statusCode,
            string? transportError,
            bool timedOut)
            where T : class
        {
            T? result;
            try
            {
                result = Activator.CreateInstance<T>();
            }
            catch
            {
                return null;
            }

            SetDiagnostics(result, rawResponseJson, statusCode, transportError, timedOut);
            return result;
        }

        private static void CopyDiagnostics(TboResponseBase source, TboResponseBase target)
        {
            target.RawResponseJson = source.RawResponseJson;
            target.HttpStatusCode = source.HttpStatusCode;
            target.TransportError = source.TransportError;
            target.TimedOut = source.TimedOut;
        }

        private static void SetDiagnostics(
            object? result,
            string? rawResponseJson,
            int statusCode,
            string? transportError,
            bool timedOut)
        {
            if (result is TboResponseBase response)
            {
                response.RawResponseJson = rawResponseJson;
                response.HttpStatusCode = statusCode;
                response.TransportError = transportError;
                response.TimedOut = timedOut;
                return;
            }

            // FareRuleRoot lives in FlightObject and cannot reference this
            // transport assembly, so set its diagnostics through its public
            // optional properties.
            var type = result?.GetType();
            type?.GetProperty("RawResponseJson")?.SetValue(result, rawResponseJson);
            type?.GetProperty("HttpStatusCode")?.SetValue(result, statusCode);
            type?.GetProperty("TransportError")?.SetValue(result, transportError);
            type?.GetProperty("TimedOut")?.SetValue(result, timedOut);
        }

        private static int? ReadIntToken(JToken? token)
        {
            if (token == null || token.Type == JTokenType.Null)
                return null;

            return int.TryParse(token.ToString(), out var value) ? value : null;
        }

        private static bool ReadBoolToken(JToken? token)
        {
            if (token == null || token.Type == JTokenType.Null)
                return false;

            if (token.Type == JTokenType.Boolean)
                return token.Value<bool>();

            return bool.TryParse(token.ToString(), out var value) && value;
        }

        private async Task<HttpResponseMessage> PostAsyncWithTimeout(
            string url,
            HttpContent content,
            TimeSpan timeout)
        {
            using var cancellation = new System.Threading.CancellationTokenSource(timeout);
            return await _httpClient.PostAsync(url, content, cancellation.Token);
        }
        // FlightSearchTbo.cs ke andar

        // FlightSearchTbo.cs ke andar paste karein

        public async Task<BookingDetailsResponseRoot?> GetBookingDetailsAsync(
            string tokenId,
            string? bookingId,
            string? pnr,
            string? traceId,
            string? firstName = null,
            string? lastName = null)
        {
            // Use one documented lookup mode. Keep the workflow TraceId locally,
            // but do not mix trace/name lookup with a known supplier BookingId.
            var request = new JObject { ["EndUserIp"] = EndUserIp, ["TokenId"] = tokenId };
            if (ParseBookingId(bookingId) is { } id)
            {
                request["BookingId"] = id;
                if (!string.IsNullOrWhiteSpace(pnr)) request["PNR"] = pnr;
            }
            else if (!string.IsNullOrWhiteSpace(pnr))
            {
                request["PNR"] = pnr;
                if (!string.IsNullOrWhiteSpace(firstName)) request["FirstName"] = firstName;
                if (!string.IsNullOrWhiteSpace(lastName)) request["LastName"] = lastName;
            }
            else request["TraceId"] = traceId ?? string.Empty;

            return await SendAsync<BookingDetailsResponseRoot>(request,
                Endpoint(_options.GetBookingDetailsUrl, "GetBookingDetails"),
                TimeSpan.FromSeconds(Math.Clamp(_options.BookingDetailsTimeoutSeconds, 1, 180)));
        }

        private static int? ParseBookingId(string? value)
        {
            return int.TryParse(value, out var bookingId) && bookingId > 0
                ? bookingId
                : null;
        }
        // FlightSearchTbo.cs ke andar paste karein
        // FlightSearchTbo.cs ke andar paste karein

        public async Task<SendChangeResponseRoot?> SendChangeRequestAsync(SendChangeRequest request)
        {
            if (string.IsNullOrEmpty(request.EndUserIp))
                request.EndUserIp = EndUserIp;

            if ((request.TicketId == null || request.TicketId.Count == 0) && request.Sectors?.Count > 0)
            {
                request.TicketId = request.Sectors
                    .SelectMany(sector => (sector.TicketId ?? string.Empty)
                        .Split(',', StringSplitOptions.RemoveEmptyEntries))
                    .Select(ticketId => int.TryParse(ticketId.Trim(), out var parsed) ? parsed : 0)
                    .Where(ticketId => ticketId > 0)
                    .Distinct()
                    .ToList();
            }

            return await SendAsync<SendChangeResponseRoot>(request,
                Endpoint(_options.SendChangeRequestUrl, "SendChangeRequest"));
        }
        // FlightSearchTbo.cs ke andar paste karein

        public async Task<ChangeRequestStatusResponseRoot?> GetChangeRequestStatusAsync(string tokenId, long changeRequestId)
        {
            var request = new GetChangeRequestStatusRequest
            {
                EndUserIp = EndUserIp,
                TokenId = tokenId,
                ChangeRequestId = changeRequestId
            };

            var result = await SendAsync<ChangeRequestStatusResponseRoot>(request,
                Endpoint(_options.GetChangeRequestStatusUrl, "GetChangeRequestStatus"));

            if (result?.Response == null &&
                (result?.ResponseStatus != 0 || result?.ChangeRequestId > 0 || result?.Error != null))
            {
                result.Response = new ChangeRequestStatusResponseObj
                {
                    ResponseStatus = result.ResponseStatus,
                    Error = result.Error,
                    TraceId = result.TraceId,
                    ChangeRequestId = result.ChangeRequestId,
                    RefundedAmount = result.RefundedAmount,
                    CancellationCharge = result.CancellationCharge,
                    ServiceTaxOnRAF = result.ServiceTaxOnRAF,
                    ChangeRequestStatus = result.ChangeRequestStatus
                };
            }

            return result;
        }
        // FlightSearchTbo.cs ke andar paste karein

        public async Task<CancellationChargesResponseRoot?> GetCancellationChargesAsync(string tokenId, int bookingId, int requestType = 1)
        {
            var request = new GetCancellationChargesRequest
            {
                EndUserIp = EndUserIp,
                TokenId = tokenId,
                BookingId = bookingId,
                RequestType = requestType,
                BookingMode = 5
            };

            return await SendAsync<CancellationChargesResponseRoot>(request,
                Endpoint(_options.GetCancellationChargesUrl, "GetCancellationCharges"));
        }
        public async Task<ReleasePnrResponseRoot?> ReleasePnrAsync(string tokenId, int bookingId, string source)
        {
            var request = new ReleasePnrRequest
            {
                EndUserIp = EndUserIp,
                TokenId = tokenId,
                BookingId = bookingId,
                Source = source
            };

            return await SendAsync<ReleasePnrResponseRoot>(request,
                Endpoint(_options.ReleasePnrUrl, "ReleasePNRRequest"));
        }

        public async Task<generaltbo.LogoutObject?> LogoutAsync(
            string tokenId,
            int tokenAgencyId,
            int tokenMemberId,
            string? endUserIp = null)
        {
            var request = new
            {
                ClientId = _options.ClientId,
                TokenAgencyId = tokenAgencyId,
                TokenMemberId = tokenMemberId,
                EndUserIp = string.IsNullOrWhiteSpace(endUserIp) ? EndUserIp : endUserIp,
                TokenId = tokenId
            };

            return await SendAsync<generaltbo.LogoutObject>(
                request,
                Endpoint(_options.LogoutUrl, "Logout"));
        }

        public async Task<generaltbo.RootObject?> GetAgencyBalanceAsync(
            string tokenId,
            int tokenAgencyId,
            int tokenMemberId,
            string? endUserIp = null)
        {
            var request = new
            {
                ClientId = _options.ClientId,
                TokenAgencyId = tokenAgencyId,
                TokenMemberId = tokenMemberId,
                EndUserIp = string.IsNullOrWhiteSpace(endUserIp) ? EndUserIp : endUserIp,
                TokenId = tokenId
            };

            return await SendAsync<generaltbo.RootObject>(
                request,
                Endpoint(_options.GetAgencyBalanceUrl, "GetAgencyBalance"));
        }
    }
}
