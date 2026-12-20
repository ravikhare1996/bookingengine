using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelSearch;
using WebApi.Repositories;

namespace WebApi.Services;

public class HotelBookingDetailService
{
    private readonly HttpClient _httpClient;
    private readonly ApiConfig _config;
    private readonly TokenManager _tokens;
    private readonly IHotelBookingAuditRepository? _audit;
    private readonly ILogger<HotelBookingDetailService>? _logger;
    public HotelBookingDetailService(HttpClient httpClient, IOptions<ApiConfig> config, TokenManager tokens,
        IHotelBookingAuditRepository? audit = null, ILogger<HotelBookingDetailService>? logger = null)
    { _httpClient = httpClient; _config = config.Value; _tokens = tokens; _audit = audit; _logger = logger; }

    public async Task<GetBookingDetailResponse> GetBookingDetailAsync(GetBookingDetailRequest input, CancellationToken cancellationToken = default)
    {
        if (!Uri.TryCreate(_config.HotelBookingDetailUrl, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new HotelSupplierException("Configure an HTTPS hotel booking-detail endpoint.");
        System.ComponentModel.DataAnnotations.Validator.ValidateObject(input,
            new System.ComponentModel.DataAnnotations.ValidationContext(input), true);
        cancellationToken.ThrowIfCancellationRequested();
        var token = await _tokens.AuthenticateAsync();
        for (var attempt = 0; attempt < 2; attempt++)
        {
            // Supplier authentication belongs to the backend, never to the browser.
            var payload = new { input.EndUserIp, TokenId = token, input.BookingId,
                input.ConfirmationNo, input.TraceId, input.ClientReferenceNo, input.FirstName, input.LastName };
            using var request = CreateRequest(uri, payload, out var requestJson);
            // TBO CERTIFICATION - BOOKING DETAIL REQUEST: Breakpoint below; hover requestJson -> JSON Visualizer -> Copy.
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            // TBO CERTIFICATION - BOOKING DETAIL RESPONSE: Breakpoint below; hover requestJson / responseJson -> JSON Visualizer -> Copy.
            if (!response.IsSuccessStatusCode) throw new HotelSupplierException("Hotel supplier could not retrieve booking status.", (int)response.StatusCode);
            // Keep supplier ISO strings intact. JObject.Parse eagerly turns them into
            // DateTime tokens, which ToObject<string> formats using a different culture.
            using var textReader = new StringReader(responseJson);
            using var jsonReader = new JsonTextReader(textReader) { DateParseHandling = DateParseHandling.None };
            var root = Newtonsoft.Json.Linq.JObject.Load(jsonReader);
            var result = root["GetBookingDetailResult"] ?? root;
            if (result.Type != Newtonsoft.Json.Linq.JTokenType.Object || result["ResponseStatus"]?.Type != Newtonsoft.Json.Linq.JTokenType.Integer)
                throw new HotelSupplierException("Hotel supplier returned an invalid booking-detail response.");
            var status = (int)result["ResponseStatus"]!;
            if (attempt == 0 && status == 4)
            {
                token = await _tokens.AuthenticateAsync(rejectedToken: token);
                continue;
            }
            if (status != 1 || (int?)result["Error"]?["ErrorCode"] != 0)
                throw new HotelSupplierException(status is 4 or 5
                    ? "Hotel supplier authentication failed. Check backend agency credentials and environment."
                    : "Hotel supplier rejected the booking-detail request.", status);
            if (result["Status"]?.Type != Newtonsoft.Json.Linq.JTokenType.Integer)
                throw new HotelSupplierException("Hotel supplier returned an invalid booking-detail response.");
            var detail = result.ToObject<GetBookingDetailResponse>()!;
            if (input.BookingId.HasValue && detail.BookingId != input.BookingId.Value)
                throw new HotelSupplierException("Hotel supplier returned a different booking identifier.");
            if (!input.BookingId.HasValue && !string.IsNullOrWhiteSpace(input.TraceId) &&
                !string.Equals(input.TraceId, detail.TraceId, StringComparison.OrdinalIgnoreCase))
                throw new HotelSupplierException("Hotel supplier returned a different booking trace.");
            if (_audit != null)
            {
                using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                try {
                    await _audit.ReconcileAsync(detail, deadline.Token);
                    var fare=await _audit.GetBookedFareAsync(detail.BookingId,deadline.Token);
                    if(fare!=null && (string.IsNullOrWhiteSpace(detail.Currency) || string.Equals(detail.Currency, fare.Currency, StringComparison.OrdinalIgnoreCase))){
                        if (!detail.IsPriceChanged)
                        {
                            detail.TotalFare??=(double)fare.TotalFare;
                            detail.TotalTax??=fare.TotalTax.HasValue?(double)fare.TotalTax.Value:null;
                        }
                        detail.Currency??=fare.Currency;
                        if(fare.Rooms?.Count==detail.Rooms?.Count)for(var i=0;i<detail.Rooms.Count;i++){
                            var room=detail.Rooms[i];var saved=fare.Rooms.FirstOrDefault(r=>r.Sequence==(room.RoomIndex>0?room.RoomIndex:i+1));
                            if(saved!=null){room.VerifiedRoomName=saved.Name;room.VerifiedMealType=saved.MealType;ApplyVerifiedTerms(detail,room,saved);}
                        }
                        if (fare.Rooms?.Count == detail.Rooms?.Count && !detail.IsCancellationPolicyChanged)
                        {
                            SetCommonDeadline(detail.LastCancellationDate, fare.Rooms, terms => terms.LastCancellationDate, value => detail.LastCancellationDate = value);
                            SetCommonDeadline(detail.LastCancellationDeadline, fare.Rooms, terms => terms.LastCancellationDeadline ?? terms.LastCancellationDate, value => detail.LastCancellationDeadline = value);
                            SetCommonDeadline(detail.LastVoucherDate, fare.Rooms, terms => terms.LastVoucherDate, value => detail.LastVoucherDate = value);
                        }
                    }
                }
                catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException or OperationCanceledException)
                { _logger?.LogError(ex, "Hotel status verified but audit reconciliation failed for booking {BookingId}", detail.BookingId); }
            }
            return detail;
        }
        throw new HotelSupplierException("Hotel supplier could not retrieve booking status.");
    }

    private HttpRequestMessage CreateRequest(Uri uri, object payload, out string requestJson)
    {
        if (string.IsNullOrWhiteSpace(_config.AgencyCredentials.UserName) || string.IsNullOrWhiteSpace(_config.AgencyCredentials.Password))
            throw new HotelSupplierException("Hotel API credentials are not configured.");
        var request = new HttpRequestMessage(HttpMethod.Post, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_config.AgencyCredentials.UserName}:{_config.AgencyCredentials.Password}")));
        requestJson = JsonConvert.SerializeObject(payload,
            new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");
        return request;
    }

    private static void ApplyVerifiedTerms(GetBookingDetailResponse detail, BookingDetailRoom room, HotelBookedRoom saved)
    {
        // The stored terms are from the successful PreBook used for this exact
        // booking. Supplier BookingDetail stays primary; don't overwrite it or
        // apply stale terms if the supplier reports a policy change.
        if (detail.IsCancellationPolicyChanged || string.IsNullOrWhiteSpace(saved.VerifiedTermsJson)) return;
        var terms = ReadVerifiedTerms(saved.VerifiedTermsJson);
        if (terms == null) return;

        if (room.CancelPolicies == null || room.CancelPolicies.Count == 0)
        {
            var mappedPolicies = terms.CancelPolicies?.Select(p => new BookingCancelPolicy
            {
                Index = p.Index,
                FromDate = p.FromDate,
                ToDate = p.ToDate,
                ChargeType = p.ChargeType,
                Currency = p.Currency,
                Charge = p.CancellationCharge.HasValue ? (double)p.CancellationCharge.Value : null,
                CancellationCharge = p.CancellationCharge.HasValue ? (double)p.CancellationCharge.Value : null
            }).ToList() ?? new List<BookingCancelPolicy>();
            if (mappedPolicies.Any(p => !string.IsNullOrWhiteSpace(p.Index)))
            {
                var index = saved.Sequence.ToString(System.Globalization.CultureInfo.InvariantCulture);
                room.CancelPolicies = mappedPolicies.Where(p => string.IsNullOrWhiteSpace(p.Index) || p.Index == index).ToList();
            }
            else if (saved.Sequence == 1 && (detail.CancelPolicies == null || detail.CancelPolicies.Count == 0))
            {
                // TBO says unindexed policies apply to the whole booking. Keep
                // them once at booking level rather than repeating per room.
                detail.CancelPolicies = mappedPolicies;
            }
        }

        room.LastCancellationDate ??= terms.LastCancellationDate;
        room.LastCancellationDeadline ??= terms.LastCancellationDeadline ?? terms.LastCancellationDate;
        room.LastVoucherDate ??= terms.LastVoucherDate;
    }

    private static void SetCommonDeadline(string? existing, IReadOnlyList<HotelBookedRoom> rooms,
        Func<VerifiedRoomTerms, string?> pick, Action<string> set)
    {
        if (!string.IsNullOrWhiteSpace(existing)) return;
        var values = rooms.Select(r => string.IsNullOrWhiteSpace(r.VerifiedTermsJson) ? null : ReadVerifiedTerms(r.VerifiedTermsJson))
            .Select(t => t == null ? null : pick(t)).ToArray();
        if (values.Length > 0 && values.All(v => !string.IsNullOrWhiteSpace(v)) &&
            values.Distinct(StringComparer.Ordinal).Count() == 1) set(values[0]!);
    }

    private static VerifiedRoomTerms? ReadVerifiedTerms(string json)
    {
        try
        {
            var token = JToken.Parse(json);
            // Older rows stored just the CancelPolicies array; keep them readable.
            if (token is JArray legacy)
                return new VerifiedRoomTerms { CancelPolicies = legacy.ToObject<List<TboCancelPolicy>>() };
            return token.ToObject<VerifiedRoomTerms>();
        }
        catch (JsonException) { return null; }
    }

    private sealed class VerifiedRoomTerms
    {
        public List<TboCancelPolicy>? CancelPolicies { get; set; }
        public string? LastCancellationDate { get; set; }
        public string? LastCancellationDeadline { get; set; }
        public string? LastVoucherDate { get; set; }
    }
}
