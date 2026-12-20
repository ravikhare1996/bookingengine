namespace WebApi.Models.FlightAPI;

public sealed class FlightSessionRequest
{
    public string? TokenId { get; set; }
    public string? TokenAgencyId { get; set; }
    public string? TokenMemberId { get; set; }
    public string? EndUserIp { get; set; }
}
