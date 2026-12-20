namespace WebApi.Models.FlightAPI;

public sealed class GetBookingDetailsRequest
{
    public string? TokenId { get; set; }
    public string? BookingId { get; set; }
    public string? PNR { get; set; }
    public string? TraceId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}
