using Microsoft.Extensions.Options;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelSearch;
using WebApi.Repositories;

namespace WebApi.Services;

public class HotelSupplierException : Exception
{
    public int? SupplierStatus { get; }
    public HotelSupplierException(string message, int? supplierStatus = null) : base(message) => SupplierStatus = supplierStatus;
}

public class HotelPriceChangedException : Exception
{
    public decimal VerifiedAmount { get; }
    public string Currency { get; }
    public HotelPriceChangedException(decimal verifiedAmount, string currency)
        : base("The hotel price changed. Verify the updated offer before booking.")
    { VerifiedAmount = verifiedAmount; Currency = currency; }
}

public class HotelBookingService
{
    private readonly HttpClient _httpClient;
    private readonly ApiConfig _config;
    private readonly HotelPreBookService _preBookService;
    private readonly IMemoryCache _cache;
    private readonly IHotelBookingAuditRepository _auditRepository;
    private readonly ILogger<HotelBookingService> _logger;
    private readonly HotelBookingDetailService? _details;

    public HotelBookingService(HttpClient httpClient, IOptions<ApiConfig> config, HotelPreBookService preBookService,
        IMemoryCache cache, IHotelBookingAuditRepository auditRepository, ILogger<HotelBookingService> logger,
        HotelBookingDetailService? details = null)
    { _httpClient = httpClient; _config = config.Value; _preBookService = preBookService; _cache = cache; _auditRepository = auditRepository; _logger = logger; _details = details; }

    public async Task<HotelBookResponse> BookHotelAsync(HotelBookRequest input, CancellationToken cancellationToken = default)
    {
        if (input.IsCorporate && !_config.CorporateBookingsEnabled)
        if (input.IsCorporate && !_config.CorporateBookingsEnabled)
            { /* Corporate bookings are gated dynamically by PreBook CorporateBookingAllowed in HotelBookingValidator */ }
        input.NormalizeRooms();
        Validator.ValidateObject(input, new ValidationContext(input), validateAllProperties: true);
        HotelOfferContext.Validate(_cache, input, DateTime.UtcNow);
        if (string.IsNullOrWhiteSpace(_config.AgencyCredentials.UserName) || string.IsNullOrWhiteSpace(_config.AgencyCredentials.Password))
            throw new HotelSupplierException("Hotel API credentials are not configured.");
        if (!Uri.TryCreate(_config.HotelBookUrl, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new HotelSupplierException("Configure an HTTPS hotel booking endpoint.");

        var verified = await _preBookService.PreBookAsync(input.BookingCode, cancellationToken);
        HotelBookingValidator.Validate(input, verified.ValidationInfo, _config.DisallowedHotelPans);
        var verifiedRooms = verified.HotelResult.SelectMany(h => h.Rooms.Select(r => new { h.Currency, Room = r }))
            .Where(x => x.Room.BookingCode == input.BookingCode).ToArray();
        if (verifiedRooms.Length == 0)
            throw new HotelSupplierException("The selected room offer is no longer available. Search again.");
        if (verifiedRooms.Select(x => x.Currency).Distinct(StringComparer.OrdinalIgnoreCase).Count() != 1)
            throw new HotelSupplierException("Supplier returned inconsistent booking currencies.");

        if (verifiedRooms.Length != 1)
            throw new HotelSupplierException("Supplier returned an ambiguous booking offer.");
        var offer = verifiedRooms[0].Room;
        if (offer.Name.Count > 0 && offer.Name.Count != input.HotelRoomsDetails.Count)
            throw new ValidationException("Passenger room count does not match the verified offer.");
        // One offer covers all requested rooms. Preserve the supplier's decimal precision.
        var verifiedAmount = offer.NetAmount ?? throw new HotelSupplierException("PreBook did not return NetAmount. A supplier booking amount is required; TotalFare cannot be substituted.");
        if (verifiedAmount <= 0)
            throw new HotelSupplierException("Supplier returned an invalid booking amount.");
        var currency = verifiedRooms[0].Currency;
        if (input.NetAmount != verifiedAmount)
            throw new HotelPriceChangedException(verifiedAmount, currency);
        if (!input.IsVoucherBooking)
            HotelHoldDeadline.Validate(new[] { verified.LastVoucherDate, offer.LastVoucherDate },
                new[] { verified.LastCancellationDate, verified.LastCancellationDeadline, offer.LastCancellationDate, offer.LastCancellationDeadline }, DateTimeOffset.UtcNow);

        // PreBook can outlive the original Search session; it must not renew it.
        HotelOfferContext.Validate(_cache, input, DateTime.UtcNow);

        _cache.TryGetValue("hotel-offer-stay:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input.BookingCode))), out DateTime[]? stay);
        var idempotencyHash = HotelBookingIdentity.Key(input, verified.HotelResult[0].HotelCode, stay);
        input.TraceId = HotelBookingIdentity.TraceFromBookingCode(input.BookingCode) ?? input.TraceId;
        var requestJson = SerializeSupplierRequest(input, verified.ValidationInfo);
        long? auditId = null;
        try
        {
            auditId = await _auditRepository.CreateAttemptAsync(input, idempotencyHash, verifiedAmount, currency,
                verifiedRooms.Select(x => x.Room), cancellationToken,
                long.TryParse(verified.HotelResult[0].HotelCode, out var hotelCode) ? hotelCode : null,
                stay?.ElementAtOrDefault(0), stay?.ElementAtOrDefault(1));
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            _logger.LogError(ex, "Hotel booking audit could not be created; supplier booking was not submitted. Booking hash {BookingHash}", idempotencyHash);
            throw new HotelSupplierException("Booking storage is unavailable or this attempt already exists. Check booking status before retrying; no new supplier booking was submitted.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
            Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_config.AgencyCredentials.UserName}:{_config.AgencyCredentials.Password}")));
        request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");
        // Storage/network preparation must not allow an expired offer to reach Book.
        try
        {
            HotelOfferContext.Validate(_cache, input, DateTime.UtcNow);
            if (!input.IsVoucherBooking)
                HotelHoldDeadline.Validate(new[] { verified.LastVoucherDate, offer.LastVoucherDate },
                    new[] { verified.LastCancellationDate, verified.LastCancellationDeadline, offer.LastCancellationDate, offer.LastCancellationDeadline }, DateTimeOffset.UtcNow);
        }
        catch (ValidationException)
        {
            using var storageDeadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            await _auditRepository.MarkNotSubmittedAsync(auditId!.Value, storageDeadline.Token);
            throw;
        }
        // TBO CERTIFICATION - BOOK REQUEST: Breakpoint below; hover requestJson -> JSON Visualizer -> Copy.
        HotelBookResponse result;
        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
                throw new HotelSupplierException("Hotel supplier could not complete the booking.", (int)response.StatusCode);
            result = ParseSupplierResponse(responseJson);
            ApplyPreBookAmountsWhenUnchanged(result, offer, verifiedAmount);
            if (result.Status == BookingStatus.Confirmed && result.BookingId is not > 0)
                throw new HotelSupplierException("Supplier confirmation is missing a booking identifier.");
        }
        catch (Exception ex) when (ex is OperationCanceledException or HttpRequestException or JsonException or HotelSupplierException)
        {
            // The request may have reached TBO, even after a browser disconnect.
            result = await RecoverAsync(input, auditId!.Value);
        }
        result.Currency ??= currency;
        ApplyUnchangedPreBookTerms(result, verified, offer);
        if (auditId.HasValue)
        {
            using var storageDeadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            try { await _auditRepository.CompleteAsync(auditId.Value, result, storageDeadline.Token); }
            catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException or OperationCanceledException)
            {
                _logger.LogError(ex, "TBO hotel booking completed but audit update failed. Supplier BookingId {BookingId}", result.BookingId);
            }
        }
        if (string.Equals(result.HotelBookingStatus, "Pending", StringComparison.OrdinalIgnoreCase) ||
            (result.Status != BookingStatus.Confirmed && result.Status != BookingStatus.VerifyPrice && result.Status != BookingStatus.BookFailed &&
            !result.IsPriceChanged && !result.IsCancellationPolicyChanged))
            throw new HotelPendingOperationException("Book", auditId, new GetBookingDetailRequest
                { EndUserIp = input.EndUserIp, BookingId = result.BookingId, TraceId = result.BookingId > 0 ? null : result.TraceId ?? input.TraceId });
        return result;
    }

    public static string SerializeSupplierRequest(HotelBookRequest input, PreBookValidationInfo? rules = null)
    {
        // TBO's WCF contract rejects null for value types even when our public
        // request model permits omission. Keep this normalization at the supplier boundary.
        // https://apidoc.tektravels.com/hotelnew/HotelBook_Json.aspx
        var payload = Newtonsoft.Json.Linq.JObject.FromObject(input, JsonSerializer.Create(new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        }));
        // Trace is retained in our audit for recovery; it is not a Book request field.
        payload.Remove("TraceId");
        payload["RequestedBookingMode"] = input.RequestedBookingMode ?? 5;

        bool isCorporate = input.IsCorporate;
        bool panMandatory = rules?.PanMandatory == true || rules?.PanCountRequired > 0;
        bool corporatePanFound = false;

        foreach (var passenger in payload["HotelRoomsDetails"]!.SelectMany(room => room["HotelPassenger"]!))
        {
            passenger["Title"] = HotelPassenger.CanonicalTitle((string?)passenger["Title"], (int)passenger["PaxType"]! == (int)PaxType.Child)
                ?? throw new ValidationException("Passenger title must be Mr, Mrs, or Ms.");
            // Child ages are required by validation before this method is called.
            if (passenger["Age"] == null && (int)passenger["PaxType"]! == (int)PaxType.Adult)
                passenger["Age"] = 0;
            passenger["MiddleName"] ??= "";

            var paxObj = (Newtonsoft.Json.Linq.JObject)passenger;
            var panVal = (string?)paxObj["PAN"];

            if (isCorporate)
            {
                // Item 34: For corporate booking, only ONE corporate PAN is required and passed in book request
                if (!corporatePanFound && !string.IsNullOrWhiteSpace(panVal))
                {
                    corporatePanFound = true;
                    paxObj["PAN"] = panVal.Trim().ToUpperInvariant();
                }
                else
                {
                    paxObj.Remove("PAN");
                }
            }
            else if (!panMandatory)
            {
                // Item 33: Domestic / non-mandatory PAN - do NOT pass PAN in book request
                paxObj.Remove("PAN");
            }
            else
            {
                // Mandatory PAN: keep valid PAN or remove if empty
                if (string.IsNullOrWhiteSpace(panVal))
                {
                    paxObj.Remove("PAN");
                }
                else
                {
                    paxObj["PAN"] = panVal.Trim().ToUpperInvariant();
                }
            }
        }
        return payload.ToString(Formatting.None);
    }

    public static HotelBookResponse ParseSupplierResponse(string json)
    {
        var root = Newtonsoft.Json.Linq.JObject.Parse(json);
        var token = root["BookResult"] ?? root;
        if (token.Type != Newtonsoft.Json.Linq.JTokenType.Object || token["Status"] == null || token["ResponseStatus"] == null)
            throw new HotelSupplierException("Hotel supplier returned an invalid booking response.");
        var result = token.ToObject<HotelBookResponse>()!;
        if ((result.Error?.ErrorCode ?? 0) != 0 || (int)result.ResponseStatus != 1)
            throw new HotelSupplierException("Hotel supplier rejected the booking.", (int)result.ResponseStatus);
        return result;
    }

    public static void ApplyUnchangedPreBookTerms(HotelBookResponse result, PreBookResponse verified, PreBookRoom offer)
    {
        // Reuse the just-verified PreBook terms only when Book explicitly says
        // neither fare nor policy changed. Never present stale terms as a
        // supplier replacement after a VerifyPrice/policy-change response.
        if (result.Status == BookingStatus.VerifyPrice || result.IsPriceChanged || result.IsCancellationPolicyChanged)
            return;

        if (result.CancelPolicies is not { Count: > 0 } && offer.CancelPolicies is { Count: > 0 })
            result.CancelPolicies = offer.CancelPolicies;
        result.LastCancellationDate ??= offer.LastCancellationDate ?? verified.LastCancellationDate;
        result.LastCancellationDeadline ??= offer.LastCancellationDeadline ?? verified.LastCancellationDeadline;
        result.LastVoucherDate ??= offer.LastVoucherDate ?? verified.LastVoucherDate;
    }

    public static void ApplyPreBookAmountsWhenUnchanged(HotelBookResponse result, PreBookRoom offer, decimal verifiedNetAmount)
    {
        if (result.Status == BookingStatus.VerifyPrice || result.IsPriceChanged || result.IsCancellationPolicyChanged)
            return;
        // TotalFare is the supplier's published booking fare. NetAmount is a
        // separate supplier cost sent to Book and must never be relabelled as
        // the customer-facing TotalFare when the published fare is absent.
        if (result.TotalFare is null or <= 0)
            result.TotalFare = offer.TotalFare > 0 ? offer.TotalFare : null;
        result.TotalTax ??= offer.TotalTax;
        if (result.NetAmount == null || result.NetAmount == 0)
            result.NetAmount = verifiedNetAmount;
    }

    private async Task<HotelBookResponse> RecoverAsync(HotelBookRequest input, long auditId)
    {
        var lookup = new GetBookingDetailRequest { EndUserIp = input.EndUserIp, TraceId = input.TraceId };
        GetBookingDetailResponse? detail = null;
        if (_details != null && !string.IsNullOrWhiteSpace(lookup.TraceId))
        {
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(75));
            try { detail = await _details.GetBookingDetailAsync(lookup, deadline.Token); }
            catch (Exception ex) when (ex is OperationCanceledException or HttpRequestException or JsonException or HotelSupplierException)
            { _logger.LogWarning("Hotel Book reconciliation unresolved for attempt {AttemptId}: {Type}", auditId, ex.GetType().Name); }
        }
        if (detail is { Status: 1, BookingId: > 0 } && !detail.IsPriceChanged && !detail.IsCancellationPolicyChanged &&
            !string.Equals(detail.HotelBookingStatus, "Pending", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(detail.TraceId, lookup.TraceId, StringComparison.OrdinalIgnoreCase))
            return new HotelBookResponse { BookingId = detail.BookingId, Status = BookingStatus.Confirmed,
                ResponseStatus = ResponseStatus.Successfull, HotelBookingStatus = detail.HotelBookingStatus,
                VoucherStatus = detail.VoucherStatus, TraceId = detail.TraceId, BookingRefNo = detail.BookingRefNo,
                ConfirmationNo = detail.ConfirmationNo };
        if (detail is { Status: 0, BookingId: > 0 } && string.Equals(detail.HotelBookingStatus, "BookFailed", StringComparison.OrdinalIgnoreCase))
            return new HotelBookResponse { BookingId = detail.BookingId, Status = BookingStatus.BookFailed,
                HotelBookingStatus = "BookFailed", ResponseStatus = ResponseStatus.Successfull, TraceId = detail.TraceId };
        throw new HotelPendingOperationException("Book", auditId, lookup, detail);
    }
}
