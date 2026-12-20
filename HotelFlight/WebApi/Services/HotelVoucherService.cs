using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using System.Net.Http.Headers;
using System.Text;
using WebApi.Models.HotelAPi;
using WebApi.Repositories;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Services;

public sealed class HotelVoucherRejectedException(string message, int? responseStatus = null) : Exception(message)
{
    public int? ResponseStatus { get; } = responseStatus;
}

public class HotelVoucherService
{
    private readonly HttpClient _httpClient;
    private readonly ApiConfig _config;
    private readonly HotelBookingDetailService? _details;
    private readonly TokenManager? _tokens;
    private readonly IHotelBookingAuditRepository? _audit;
    private readonly ILogger<HotelVoucherService>? _logger;
    public HotelVoucherService(HttpClient httpClient, IOptions<ApiConfig> config, HotelBookingDetailService? details = null,
        TokenManager? tokens = null, IHotelBookingAuditRepository? audit = null, ILogger<HotelVoucherService>? logger = null)
    { _httpClient = httpClient; _config = config.Value; _details = details; _tokens = tokens; _audit = audit; _logger = logger; }

    public async Task<GenerateVoucherResponse> GenerateVoucherAsync(GenerateVoucherRequest input, CancellationToken cancellationToken = default)
    {
        if (input.BookingId <= 0 || !System.Net.IPAddress.TryParse(input.EndUserIp, out var ip) ||
            ip.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            throw new ValidationException("Voucher requires BookingId and a valid end-user IPv4 address.");
        if (_details == null || _tokens == null || _audit == null)
            throw new HotelSupplierException("Hotel voucher recovery is not configured.");
        if (!Uri.TryCreate(_config.HotelVoucherUrl, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new HotelSupplierException("Configure an HTTPS hotel voucher endpoint.");
        if (string.IsNullOrWhiteSpace(_config.AgencyCredentials.UserName) || string.IsNullOrWhiteSpace(_config.AgencyCredentials.Password))
            throw new HotelSupplierException("Hotel API credentials are not configured.");
        var lookup = new GetBookingDetailRequest { BookingId = input.BookingId, EndUserIp = input.EndUserIp };
        var current = await _details.GetBookingDetailAsync(lookup, cancellationToken);
        if (current.BookingId != input.BookingId || current.Status != 1)
            throw new ValidationException("Voucher requires a verified confirmed booking.");
        if (current.VoucherStatus) return FromDetail(current);
        HotelHoldDeadline.Validate(new[] { current.LastVoucherDate }.Concat((current.Rooms ?? new()).Select(r => r.LastVoucherDate)),
            new[] { current.LastCancellationDate }.Concat((current.Rooms ?? new()).Select(r => r.LastCancellationDate)), DateTimeOffset.UtcNow);
        var panRooms = ValidateVoucherPanDetails(input.HotelRoomsDetails, current, _config.DisallowedHotelPans);
        var payload = new
        {
            BookingId = input.BookingId,
            EndUserIp = input.EndUserIp,
            IsCorporate = false,
            HotelRoomsDetails = panRooms,
            TokenId = await _tokens.AuthenticateAsync()
        };
        if (!await _audit.ReserveVoucherAsync(input.BookingId, cancellationToken))
            throw new HotelPendingOperationException("Voucher", null, lookup, current);
        using var request = new HttpRequestMessage(HttpMethod.Post, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_config.AgencyCredentials.UserName}:{_config.AgencyCredentials.Password}")));
        request.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
        HotelHoldDeadline.Validate(new[] { current.LastVoucherDate }.Concat((current.Rooms ?? new()).Select(r => r.LastVoucherDate)),
            new[] { current.LastCancellationDate }.Concat((current.Rooms ?? new()).Select(r => r.LastCancellationDate)), DateTimeOffset.UtcNow);
        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode) throw new HotelSupplierException("Hotel supplier could not generate the voucher.", (int)response.StatusCode);
            var root = Newtonsoft.Json.Linq.JObject.Parse(json);
            var result = (root["GenerateVoucherResult"] ?? root).ToObject<GenerateVoucherResponse>();
            if (result is { VoucherStatus: true, Status: BookingStatus.Confirmed, ResponseStatus: ResponseStatus.Successfull } &&
                result.BookingId == input.BookingId && result.Error?.ErrorCode is not > 0)
            {
                return result;
            }

            _logger?.LogWarning("TBO GenerateVoucher did not confirm booking {BookingId}. Supplier response status {ResponseStatus}; error code {ErrorCode}.",
                input.BookingId, result?.ResponseStatus, result?.Error?.ErrorCode);
            GetBookingDetailResponse? detail;
            using (var verification = new CancellationTokenSource(TimeSpan.FromSeconds(75)))
            {
                try { detail = await _details.GetBookingDetailAsync(lookup, verification.Token); }
                catch (Exception verificationError) when (verificationError is OperationCanceledException or HttpRequestException or JsonException or HotelSupplierException)
                { throw new HotelPendingOperationException("Voucher", null, lookup, null); }
            }
            if (detail is { Status: 1, VoucherStatus: true } && detail.BookingId == input.BookingId)
                return FromDetail(detail);
            if (detail is { Status: 1, VoucherStatus: false } && detail.BookingId == input.BookingId)
            {
                var responseStatus = (int)(result?.ResponseStatus ?? ResponseStatus.NotSet);
                var errorCode = result?.Error?.ErrorCode;
                await _audit.RecordVoucherRejectionAsync(input.BookingId, responseStatus, errorCode, cancellationToken);
                var supplierMessage = SafeSupplierMessage(result?.Error?.ErrorMessage, input.HotelRoomsDetails);
                var reason = string.IsNullOrWhiteSpace(supplierMessage) ? string.Empty : " TBO message: " + supplierMessage;
                throw new HotelVoucherRejectedException(
                    $"TBO did not issue the voucher (ResponseStatus {responseStatus}, ErrorCode {errorCode?.ToString() ?? "not supplied"}). BookingDetail confirms the booking remains on hold. Check the guest PAN/details and retry before the supplier deadline.{reason}",
                    responseStatus);
            }
            throw new HotelPendingOperationException("Voucher", null, lookup, detail);
        }
        catch (Exception ex) when (ex is OperationCanceledException or HttpRequestException or JsonException or HotelSupplierException)
        {
            GetBookingDetailResponse? detail = null;
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(75));
            try { detail = await _details.GetBookingDetailAsync(lookup, deadline.Token); }
            catch (Exception recoveryError) when (recoveryError is OperationCanceledException or HttpRequestException or JsonException or HotelSupplierException) { }
            if (detail is { Status: 1, VoucherStatus: true } && detail.BookingId == input.BookingId) return FromDetail(detail);
            throw new HotelPendingOperationException("Voucher", null, lookup, detail);
        }
    }

    private static List<GenerateVoucherRoom> ValidateVoucherPanDetails(
        List<GenerateVoucherRoom>? suppliedRooms,
        GetBookingDetailResponse current,
        IEnumerable<string>? disallowedPans)
    {
        var bookedRooms = current.Rooms ?? new List<BookingDetailRoom>();
        if (bookedRooms.Count == 0 || suppliedRooms == null || suppliedRooms.Count != bookedRooms.Count)
            throw new ValidationException("TBO requires PAN details with the supplier PaxId for held-booking voucher generation. Provide one voucher passenger list for each booked room.");

        var prohibited = (disallowedPans ?? Array.Empty<string>())
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var seenPaxIds = new HashSet<int>();
        var panCount = 0;
        var sanitized = new List<GenerateVoucherRoom>(bookedRooms.Count);

        for (var roomIndex = 0; roomIndex < bookedRooms.Count; roomIndex++)
        {
            var suppliedRoom = suppliedRooms[roomIndex];
            if (suppliedRoom?.HotelPassenger == null)
                throw new ValidationException("Voucher passenger details are invalid.");

            var bookedPassengers = bookedRooms[roomIndex].HotelPassenger ?? new List<HotelPassenger>();
            var sanitizedPassengers = new List<GenerateVoucherPassenger>(suppliedRoom.HotelPassenger.Count);
            foreach (var supplied in suppliedRoom.HotelPassenger)
            {
                if (supplied == null || supplied.PaxId <= 0 || !seenPaxIds.Add(supplied.PaxId))
                    throw new ValidationException("Each voucher PAN must use one distinct supplier PaxId from the matching booked room.");

                if (!bookedPassengers.Any(passenger => passenger.PaxId == supplied.PaxId))
                    throw new ValidationException("Voucher PaxId does not belong to the matching booked room. Refresh booking details and try again.");

                var pan = supplied.PAN?.Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(pan) || !Regex.IsMatch(pan, "^[A-Z]{5}[0-9]{4}[A-Z]$", RegexOptions.CultureInvariant))
                    throw new ValidationException("Each voucher PAN must contain five letters, four digits and one final letter.");
                if (prohibited.Contains(pan))
                    throw new ValidationException("Agency/TBO PAN is not allowed. Provide the eligible guest's PAN.");

                sanitizedPassengers.Add(new GenerateVoucherPassenger { PaxId = supplied.PaxId, PAN = pan });
                panCount++;
            }
            sanitized.Add(new GenerateVoucherRoom { HotelPassenger = sanitizedPassengers });
        }

        if (panCount == 0)
            throw new ValidationException("TBO requires at least one eligible guest PAN when generating a voucher for a held booking.");
        return sanitized;
    }

    private static string SafeSupplierMessage(string? message, IEnumerable<GenerateVoucherRoom>? rooms)
    {
        var safe = (message ?? string.Empty).Trim();
        foreach (var pan in (rooms ?? Array.Empty<GenerateVoucherRoom>())
            .Where(r => r?.HotelPassenger != null)
            .SelectMany(r => r.HotelPassenger)
            .Where(p => !string.IsNullOrWhiteSpace(p?.PAN))
            .Select(p => p.PAN!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase))
            safe = safe.Replace(pan, "[redacted]", StringComparison.OrdinalIgnoreCase);
        safe = Regex.Replace(safe, @"[A-Z]{5}[0-9]{4}[A-Z]", "[redacted]", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        return safe.Length > 240 ? safe[..240] : safe;
    }

    private static GenerateVoucherResponse FromDetail(GetBookingDetailResponse detail) => new()
    {
        BookingId = detail.BookingId, Status = BookingStatus.Confirmed, VoucherStatus = detail.VoucherStatus,
        ResponseStatus = ResponseStatus.Successfull, TraceId = detail.TraceId, BookingRefNo = detail.BookingRefNo,
        ConfirmationNo = detail.ConfirmationNo, HotelBookingStatus = detail.HotelBookingStatus
    };
}
