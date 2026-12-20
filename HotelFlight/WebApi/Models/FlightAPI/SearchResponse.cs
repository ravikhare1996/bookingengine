using TBOFlight;

namespace WebApi.Models.FlightAPI;

/// <summary>
/// Public search response. ResponseDto preserves the existing one-way/return
/// result shape returned by the flight API.
/// </summary>
public sealed class SearchResponse
{
    public ResponseDto Response { get; set; } = new();
    public bool Success { get; set; }
    public string? Message { get; set; }
    public int TotalResults { get; set; }
    public object? SupplierResponse { get; set; }
}
