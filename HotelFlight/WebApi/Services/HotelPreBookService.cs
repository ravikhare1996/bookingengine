using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using WebApi.Models.HotelAPi;

namespace WebApi.Services;

public class HotelPreBookException : Exception
{
    public int? SupplierStatus { get; }
    public string ErrorCode { get; }
    public int? SupplierHttpStatus { get; }
    public string? SupplierDescription { get; init; }
    public HotelPreBookException(string message, int? supplierStatus = null,
        string errorCode = "HOTEL_PREBOOK_INVALID_OFFER", int? supplierHttpStatus = null) : base(message)
    { SupplierStatus = supplierStatus; ErrorCode = errorCode; SupplierHttpStatus = supplierHttpStatus; }
}

public class HotelPreBookService
{
    private readonly HttpClient _httpClient;
    private readonly ApiConfig _config;
    public HotelPreBookService(HttpClient httpClient, IOptions<ApiConfig> config)
    { _httpClient = httpClient; _config = config.Value; }

    public Task<PreBookResponse> PreBookAsync(string bookingCode, CancellationToken cancellationToken = default) =>
        PreBookAsync(new PreBookRequest { BookingCode = bookingCode }, cancellationToken);

    public async Task<PreBookResponse> PreBookAsync(PreBookRequest input, CancellationToken cancellationToken = default)
    {
        System.ComponentModel.DataAnnotations.Validator.ValidateObject(input,
            new System.ComponentModel.DataAnnotations.ValidationContext(input), true);
        if (string.IsNullOrWhiteSpace(_config.AgencyCredentials.UserName) || string.IsNullOrWhiteSpace(_config.AgencyCredentials.Password))
            throw new HotelPreBookException("Hotel API credentials are not configured.", errorCode: "HOTEL_PREBOOK_CONFIGURATION");
        if (!Uri.TryCreate(_config.HotelPreBookUrl, UriKind.Absolute, out var uri) || uri.Scheme != "https")
            throw new HotelPreBookException("Configure an HTTPS PreBook endpoint.", errorCode: "HOTEL_PREBOOK_CONFIGURATION");
        using var request = new HttpRequestMessage(HttpMethod.Post, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
            Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_config.AgencyCredentials.UserName}:{_config.AgencyCredentials.Password}")));
        var requestJson = JsonConvert.SerializeObject(new
        {
            BookingCode = input.BookingCode,
            PaymentMode = "Limit"
        });
        request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");
        // TBO CERTIFICATION - PREBOOK REQUEST: Breakpoint below; hover requestJson -> JSON Visualizer -> Copy.
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        // TBO CERTIFICATION - HTTP ERROR: Breakpoint BELOW, before an HTTP failure throws.
        // Watch response.Content.ReadAsStringAsync().GetAwaiter().GetResult() for the raw error body.
        if (!response.IsSuccessStatusCode)
            throw new HotelPreBookException("Supplier PreBook HTTP request failed. Check supplier access and endpoint configuration.",
                errorCode: "HOTEL_PREBOOK_HTTP_ERROR", supplierHttpStatus: (int)response.StatusCode);
        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        // TBO CERTIFICATION - PREBOOK RESPONSE: Breakpoint below; hover requestJson / responseJson -> JSON Visualizer -> Copy.
        var result = JsonConvert.DeserializeObject<PreBookResponse>(responseJson,
            new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        if (result?.Status?.Code != 200)
        {
            if (string.Equals(result?.Status?.Description?.Trim().TrimEnd('.'), "Insufficient Balance", StringComparison.OrdinalIgnoreCase))
                throw new HotelPreBookException("The hotel's supplier agency account has insufficient balance. Ask the account administrator or TBO support to restore the account balance/credit before retrying.",
                    result?.Status?.Code, "HOTEL_SUPPLIER_INSUFFICIENT_BALANCE", (int)response.StatusCode)
                { SupplierDescription = "Insufficient Balance." };
            throw new HotelPreBookException("Supplier rejected PreBook. Check supplierStatus and verify a fresh Search offer using the same hotel credentials.",
                result?.Status?.Code, "HOTEL_PREBOOK_SUPPLIER_REJECTED", (int)response.StatusCode)
            { SupplierDescription = SafeDescription(result?.Status?.Description, input.BookingCode) };
        }
        if (result.HotelResult.Count != 1 || string.IsNullOrWhiteSpace(result.HotelResult[0].Currency) ||
            result.HotelResult[0].Rooms.Count == 0 || result.HotelResult[0].Rooms.Any(r =>
                r.BookingCode != input.BookingCode || r.TotalFare <= 0))
            throw new HotelPreBookException("Supplier returned an incomplete verified offer.");
        result.VerifiedAtUtc = DateTime.UtcNow;
        result.CorporateBookingsEnabled = _config.CorporateBookingsEnabled || result.ValidationInfo?.CorporateBookingAllowed == true;
        foreach (var hotel in result.HotelResult)
            foreach (var room in hotel.Rooms) room.Currency = hotel.Currency;
        using (var document = System.Text.Json.JsonDocument.Parse(responseJson))
        {
            var validation = document.RootElement.EnumerateObject().FirstOrDefault(p => p.Name.Equals("ValidationInfo", StringComparison.OrdinalIgnoreCase));
            if (result.ValidationInfo != null && validation.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                var known = typeof(PreBookValidationInfo).GetProperties().Select(p => p.Name).Append("CorporateBokingAllowed").ToHashSet(StringComparer.OrdinalIgnoreCase);
                foreach (var flag in validation.Value.EnumerateObject())
                    if (!known.Contains(flag.Name)) result.ValidationInfo.AdditionalFlags[flag.Name] = flag.Value.Clone();
            }
        }
        result.SessionId = response.Headers.TryGetValues("sessionId", out var sessions) ? sessions.FirstOrDefault() : null;
        result.PriceChanged = null;
        if (input.ExpectedSellingPrice.HasValue)
        {
            var hotel = result.HotelResult[0];
            result.PriceChanged = !string.Equals(hotel.Currency, input.ExpectedCurrency, StringComparison.OrdinalIgnoreCase) ||
                hotel.Rooms.Any(r => r.SellingPrice != input.ExpectedSellingPrice.Value);
        }
        return result;
    }

    private string? SafeDescription(string? description, string bookingCode)
    {
        if (string.IsNullOrWhiteSpace(description)) return null;
        foreach (var secret in new[] { bookingCode, _config.AgencyCredentials.UserName, _config.AgencyCredentials.Password })
            if (!string.IsNullOrEmpty(secret)) description = description.Replace(secret, "[redacted]", StringComparison.Ordinal);
        description = new string(description.Where(c => !char.IsControl(c)).ToArray());
        return description.Length > 300 ? description[..300] : description;
    }
}
