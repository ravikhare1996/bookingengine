using System.Collections.Generic;

namespace FlightObject;

/// <summary>
/// Exact payload sent to TBO Book/Ticket. It intentionally contains only the
/// fields accepted by those supplier methods.
/// </summary>
public sealed class FlightBookingPayload
{
    public string ResultIndex { get; set; } = string.Empty;
    public List<Passenger> Passengers { get; set; } = new();
    public string TokenId { get; set; } = string.Empty;
    public string TraceId { get; set; } = string.Empty;
    public string? EndUserIp { get; set; }
    public bool IsPriceChangedAccepted { get; set; }
    public bool IsPriceChangeAccepted { get; set; }
    public GstDetails? GST { get; set; }
    public string? AgentReferenceNo { get; set; }
}
