using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using WebApi.Models.HotelAPi;
using WebApi.Repositories;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Services;

public class HotelCancelService
{
    private readonly HttpClient _httpClient;
    private readonly ApiConfig _config;
    private readonly HotelBookingDetailService? _details;
    private readonly TokenManager? _tokens;
    private readonly IHotelBookingAuditRepository? _audit;
    public HotelCancelService(HttpClient httpClient, IOptions<ApiConfig> config, HotelBookingDetailService? details = null,
        TokenManager? tokens = null, IHotelBookingAuditRepository? audit = null)
    { _httpClient = httpClient; _config = config.Value; _details = details; _tokens = tokens; _audit = audit; }

    public async Task<SendChangeRequestResponse> CancelHotelAsync(SendChangeRequest input, CancellationToken cancellationToken = default)
    {
        if (input.BookingId <= 0 || !System.Net.IPAddress.TryParse(input.EndUserIp, out var ip) ||
            ip.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            throw new ValidationException("Cancellation requires BookingId and a valid end-user IPv4 address.");
        if (_tokens == null || _audit == null)
            throw new HotelSupplierException("Hotel cancellation recovery is not configured.");
        if (!Uri.TryCreate(_config.HotelCancelUrl, UriKind.Absolute, out var endpoint) || endpoint.Scheme != Uri.UriSchemeHttps)
            throw new HotelSupplierException("Configure an HTTPS hotel cancellation endpoint.");
        // Never forward the browser's supplier token, or change its request object.
        var payload = new SendChangeRequest { BookingId = input.BookingId, BookingMode = input.BookingMode,
            RequestType = input.RequestType, Remarks = input.Remarks, EndUserIp = input.EndUserIp,
            TokenId = await _tokens.AuthenticateAsync() };
        var reserved = await _audit.ReserveCancellationAsync(input.BookingId, cancellationToken);
        if (!reserved) return await RecoverAsync(input);
        try
        {
            var result = await SendAsync<SendChangeRequestResponse>(_config.HotelCancelUrl, payload, cancellationToken);
            if (result.HotelChangeRequestResult is not { ResponseStatus: 1, ChangeRequestId: > 0 } change ||
                change.Error?.ErrorCode is > 0)
                return await RecoverAsync(input);
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            await _audit.RecordCancellationAsync(input.BookingId, change.ChangeRequestId, deadline.Token);
            return result;
        }
        catch (Exception ex) when (ex is OperationCanceledException or HttpRequestException or JsonException or HotelSupplierException or Microsoft.Data.SqlClient.SqlException)
        { return await RecoverAsync(input); }
    }

    private async Task<SendChangeRequestResponse> RecoverAsync(SendChangeRequest input)
    {
        var lookup = new GetBookingDetailRequest { BookingId = input.BookingId, EndUserIp = input.EndUserIp };
        GetBookingDetailResponse? detail = null;
        if (_details != null)
        {
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(75));
            try { detail = await _details.GetBookingDetailAsync(lookup, deadline.Token); }
            catch (Exception ex) when (ex is OperationCanceledException or HttpRequestException or JsonException or HotelSupplierException) { }
        }
        if (detail is { Status: 6 } && detail.BookingId == input.BookingId)
            return new SendChangeRequestResponse { ReconciledBooking = detail };
        throw new HotelPendingOperationException("Cancel", null, lookup, detail);
    }

    public async Task<GetChangeRequestStatusResponse> GetChangeRequestStatusAsync(GetChangeRequestStatusRequest input, CancellationToken cancellationToken = default)
    {
        if (_tokens == null) throw new HotelSupplierException("Hotel cancellation authentication is not configured.");
        if (input.ChangeRequestId <= 0 || !System.Net.IPAddress.TryParse(input.EndUserIp, out var ip) ||
            ip.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            throw new ValidationException("Cancellation status requires ChangeRequestId and a valid end-user IPv4 address.");
        return await SendAsync<GetChangeRequestStatusResponse>(_config.HotelChangeRequestStatusUrl,
            new GetChangeRequestStatusRequest { BookingMode = input.BookingMode, ChangeRequestId = input.ChangeRequestId,
                EndUserIp = input.EndUserIp, TokenId = await _tokens.AuthenticateAsync() }, cancellationToken);
    }

    private async Task<T> SendAsync<T>(string endpoint, object payload, CancellationToken cancellationToken)
    {
        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new HotelSupplierException("Configure an HTTPS hotel cancellation endpoint.");
        if (string.IsNullOrWhiteSpace(_config.AgencyCredentials.UserName) || string.IsNullOrWhiteSpace(_config.AgencyCredentials.Password))
            throw new HotelSupplierException("Hotel API credentials are not configured.");
        using var request = new HttpRequestMessage(HttpMethod.Post, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_config.AgencyCredentials.UserName}:{_config.AgencyCredentials.Password}")));
        request.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode) throw new HotelSupplierException("Hotel supplier could not process the cancellation request.", (int)response.StatusCode);
        return JsonConvert.DeserializeObject<T>(json) ?? throw new HotelSupplierException("Hotel supplier returned an invalid cancellation response.");
    }
}
