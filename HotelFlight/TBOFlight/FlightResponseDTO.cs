using System.Text.Json.Serialization;

namespace TBOFlight;

public sealed class ResponseDto
{
    // One-way/multi-city returns a list; return journeys return ResultsDto.
    public object? Results { get; set; }
    public int ResponseStatus { get; set; }
    public ErrorDto? Error { get; set; }
    public string? TraceId { get; set; }
    public string? Origin { get; set; }
    public string? TokenId { get; set; }
}

public sealed class ErrorDto
{
    public int ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
}

public sealed class ResultsDto
{
    public List<FlightOptionDto> Onward { get; set; } = new();
    public List<FlightOptionDto> Return { get; set; } = new();
}

public sealed class FlightOptionDto
{
    public List<string> FareInclusions { get; set; } = new();
    public string? FirstNameFormat { get; set; }
    public bool IsBookableIfSeatNotAvailable { get; set; }
    public bool IsHoldAllowed { get; set; }
    public bool IsFreeMealAvailable { get; set; }
    public bool IsHoldAllowedWithSSR { get; set; }
    public bool IsHoldMandatoryWithSSR { get; set; }
    public bool IsUpsellAllowed { get; set; }
    public string? LastNameFormat { get; set; }
    public string? ResultIndex { get; set; }
    public int Source { get; set; }
    public bool IsLCC { get; set; }
    public bool IsRefundable { get; set; }
    public bool IsPanRequiredAtBook { get; set; }
    public bool IsPanRequiredAtTicket { get; set; }
    public bool IsPassportRequiredAtBook { get; set; }
    public bool IsPassportRequiredAtTicket { get; set; }
    public bool IsPassportFullDetailRequiredAtBook { get; set; }
    public bool GSTAllowed { get; set; }
    public bool IsCouponAppilcable { get; set; }
    public bool IsGSTMandatory { get; set; }
    public string? AirlineRemark { get; set; }
    public string? ResultFareType { get; set; }
    public FareDto? Fare { get; set; }
    public List<FareBreakdownItemDto> FareBreakdown { get; set; } = new();
    public List<List<SegmentDto>> Segments { get; set; } = new();
    public string? LastTicketDate { get; set; }
    public string? TicketAdvisory { get; set; }
    public List<FareRuleDto> FareRules { get; set; } = new();
    public PenaltyChargesDto? PenaltyCharges { get; set; }
    public string? AirlineCode { get; set; }
    public List<List<MiniFareRuleDto>> MiniFareRules { get; set; } = new();
    public string? ValidatingAirline { get; set; }
    public FareClassificationDto? FareClassification { get; set; }
    public string? FlightType { get; set; }
}

public sealed class FareDto
{
    public int ServiceFeeDisplayType { get; set; }
    public string? Currency { get; set; }
    public double BaseFare { get; set; }
    public double Tax { get; set; }
    [JsonPropertyName("TaxBreakup")]
    public List<TaxBreakupItemDto> TaxBreakup { get; set; } = new();
    public double YQTax { get; set; }
    public double AdditionalTxnFeeOfrd { get; set; }
    public double AdditionalTxnFeePub { get; set; }
    public double PGCharge { get; set; }
    public double OtherCharges { get; set; }
    [JsonPropertyName("ChargeBU")]
    public List<ChargeBUItemDto> ChargeBU { get; set; } = new();
    public double Discount { get; set; }
    public double PublishedFare { get; set; }
    public double CommissionEarned { get; set; }
    public double PLBEarned { get; set; }
    public double IncentiveEarned { get; set; }
    public double OfferedFare { get; set; }
    public double TdsOnCommission { get; set; }
    public double TdsOnPLB { get; set; }
    public double TdsOnIncentive { get; set; }
    public double ServiceFee { get; set; }
    public double TotalBaggageCharges { get; set; }
    public double TotalMealCharges { get; set; }
    public double TotalSeatCharges { get; set; }
    public double TotalSpecialServiceCharges { get; set; }
}

public sealed class TaxBreakupItemDto
{
    [JsonPropertyName("key")]
    public string? Key { get; set; }
    [JsonPropertyName("value")]
    public double Value { get; set; }
}

public sealed class ChargeBUItemDto
{
    [JsonPropertyName("key")]
    public string? Key { get; set; }
    [JsonPropertyName("value")]
    public double Value { get; set; }
}

public sealed class FareBreakdownItemDto
{
    public string? Currency { get; set; }
    public int PassengerType { get; set; }
    public int PassengerCount { get; set; }
    public double BaseFare { get; set; }
    public double Tax { get; set; }
    [JsonPropertyName("TaxBreakUp")]
    public List<TaxBreakupItemDto> TaxBreakup { get; set; } = new();
    public double YQTax { get; set; }
    public double AdditionalTxnFeeOfrd { get; set; }
    public double AdditionalTxnFeePub { get; set; }
    public double PGCharge { get; set; }
    public double SupplierReissueCharges { get; set; }
}

public sealed class SegmentDto
{
    public string? Baggage { get; set; }
    public string? CabinBaggage { get; set; }
    public int CabinClass { get; set; }
    public int TripIndicator { get; set; }
    public int SegmentIndicator { get; set; }
    public AirlineDto? Airline { get; set; }
    public int NoOfSeatAvailable { get; set; }
    public FlightPointDto? Origin { get; set; }
    public FlightPointDto? Destination { get; set; }
    public int Duration { get; set; }
    public int GroundTime { get; set; }
    public int Mile { get; set; }
    public bool StopOver { get; set; }
    public string? StopPoint { get; set; }
    public DateTime? StopPointArrivalTime { get; set; }
    public DateTime? StopPointDepartureTime { get; set; }
    public string? Craft { get; set; }
    public string? Remark { get; set; }
    public bool IsETicketEligible { get; set; }
    public string? FlightStatus { get; set; }
    public string? Status { get; set; }
    public FareClassificationDto? FareClassification { get; set; }
    public string? SupplierFareClass { get; set; }
    public string? FlightInfoIndex { get; set; }
}

public sealed class AirlineDto
{
    public string? AirlineCode { get; set; }
    public string? AirlineName { get; set; }
    public string? FlightNumber { get; set; }
    public string? FareClass { get; set; }
    public string? OperatingCarrier { get; set; }
}

public sealed class FlightPointDto
{
    public AirportDto? Airport { get; set; }
    public DateTime? DepTime { get; set; }
    public DateTime? ArrTime { get; set; }
    public string? FormattedDepTime => DepTime?.ToString("HH:mm");
    public string? FormattedArrTime => ArrTime?.ToString("HH:mm");
}

public sealed class AirportDto
{
    public string? AirportCode { get; set; }
    public string? AirportName { get; set; }
    public string? Terminal { get; set; }
    public string? CityCode { get; set; }
    public string? CityName { get; set; }
    public string? CountryCode { get; set; }
    public string? CountryName { get; set; }
}

public sealed class FareRuleDto
{
    public string? Origin { get; set; }
    public string? Destination { get; set; }
    public string? Airline { get; set; }
    public string? FareBasisCode { get; set; }
    public string? FareRestriction { get; set; }
    public string? FareRuleDetail { get; set; }
    public string? FareFamilyCode { get; set; }
    public string? FareRuleIndex { get; set; }
}

public sealed class PenaltyChargesDto
{
    public string? ReissueCharge { get; set; }
    public string? CancellationCharge { get; set; }
}

public sealed class MiniFareRuleDto
{
    public string? JourneyPoints { get; set; }
    public string? Type { get; set; }
    public string? Details { get; set; }
    public bool OnlineReissueAllowed { get; set; }
    public bool OnlineRefundAllowed { get; set; }
    public string? From { get; set; }
    public string? To { get; set; }
}

public sealed class FareClassificationDto
{
    public string? Color { get; set; }
    public string? Type { get; set; }
}
