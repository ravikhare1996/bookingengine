namespace FlightWeberviceTbo;

/// <summary>
/// Supplier configuration is kept outside the transport class so the same
/// client can be used for test, staging and production environments.
/// </summary>
public sealed class TboFlightOptions
{
    public string ClientId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string EndUserIp { get; set; } = string.Empty;
    public string AuthenticateUrl { get; set; } = string.Empty;
    public string LogoutUrl { get; set; } = string.Empty;
    public string GetAgencyBalanceUrl { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string SearchUrl { get; set; } = string.Empty;
    public string FareRuleUrl { get; set; } = string.Empty;
    public string FareQuoteUrl { get; set; } = string.Empty;
    public string SsrUrl { get; set; } = string.Empty;
    public string BookUrl { get; set; } = string.Empty;
    public string TicketUrl { get; set; } = string.Empty;
    public string GetBookingDetailsUrl { get; set; } = string.Empty;
    public string SendChangeRequestUrl { get; set; } = string.Empty;
    public string GetChangeRequestStatusUrl { get; set; } = string.Empty;
    public string GetCancellationChargesUrl { get; set; } = string.Empty;
    public string ReleasePnrUrl { get; set; } = string.Empty;
    public int StandardTimeoutSeconds { get; set; } = 60;
    public int SearchTimeoutSeconds { get; set; } = 180;
    public int BookingTimeoutSeconds { get; set; } = 300;
    public int BookingDetailsTimeoutSeconds { get; set; } = 120;
}
