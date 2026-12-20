namespace FlightObject;

/// <summary>
/// Fare data normalized from the supplier FareQuote response and used while
/// dividing the fare across passengers for Book/Ticket.
/// </summary>
public sealed class FareBreakdown
{
    public int PassengerType { get; set; }
    public int PassengerCount { get; set; }
    public decimal BaseFare { get; set; }
    public decimal Tax { get; set; }
    public double TransactionFee { get; set; }
    public double AirTransFee { get; set; }
    public double YQTax { get; set; }
    public string? Currency { get; set; }
    public double AdditionalTxnFeePub { get; set; }
    public double AdditionalTxnFeeOfrd { get; set; }
    public double PGCharge { get; set; }
    public object? OtherCharges { get; set; }
    public object? Discount { get; set; }
    public object? PublishedFare { get; set; }
    public object? OfferedFare { get; set; }
    public object? TdsOnCommission { get; set; }
    public object? TdsOnPLB { get; set; }
    public object? TdsOnIncentive { get; set; }
    public object? ServiceFee { get; set; }
}
