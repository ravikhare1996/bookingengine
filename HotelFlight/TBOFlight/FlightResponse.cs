using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBOFlight
{
    public class FlightResponse : TboResponseBase
    {
        public Response? Response { get; set; }
        public string? TokenId { get; set; }
    }

    public class Response
    {
        public int ResultRecommendationType { get; set; }
        public int ResponseStatus { get; set; }
        public Error? Error { get; set; }
        public string? TraceId { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public List<List<FlightOption>> Results { get; set; } = new();
    }

    public class Error
    {
        public int ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class FlightOption
    {
        public List<string> FareInclusions { get; set; } = new();
        public string? FirstNameFormat { get; set; }
        public bool IsBookableIfSeatNotAvailable { get; set; }
        public bool IsHoldAllowed { get; set; }
        public bool IsFreeMealAvailable { get; set; }
        public bool IsHoldAllowedWithSSR { get; set; }
        public bool IsHoldMandatoryWithSSR { get; set; }
        public string? LastNameFormat { get; set; }
        public string? ResultIndex { get; set; }
        public int Source { get; set; }
        public bool IsLCC { get; set; }
        public bool IsRefundable { get; set; }
        public bool IsPanRequiredAtBook { get; set; }
        public bool IsPanRequiredAtTicket { get; set; }
        public bool IsPassportRequiredAtBook { get; set; }
        public bool IsPassportRequiredAtTicket { get; set; }
        public bool GSTAllowed { get; set; }
        public bool IsCouponAppilcable { get; set; }
        public bool IsGSTMandatory { get; set; }
        public string? AirlineRemark { get; set; }
        public bool IsPassportFullDetailRequiredAtBook { get; set; }
        public string? ResultFareType { get; set; }
        public Fare? Fare { get; set; }
        public List<FareBreakdownItem> FareBreakdown { get; set; } = new();
        public List<List<Segment>> Segments { get; set; } = new();
        public string? LastTicketDate { get; set; }
        public string? TicketAdvisory { get; set; }
        public List<FareRule> FareRules { get; set; } = new();
        public string? AirlineCode { get; set; }
        public List<List<MiniFareRule>> MiniFareRules { get; set; } = new();
        public string? ValidatingAirline { get; set; }
        public FareClassification? FareClassification { get; set; }
        public PenaltyCharges? PenaltyCharges { get; set; }
    }
    public class PenaltyCharges
    {
        public string? ReissueCharge { get; set; }
        public string? CancellationCharge { get; set; }
    }
    public class Fare
    {
        public int ServiceFeeDisplayType { get; set; }
        public string? Currency { get; set; }
        // ✅ FIXED: int -> double for all currency fields
        public double BaseFare { get; set; }
        public double Tax { get; set; }
        public List<TaxBreakupItem> TaxBreakup { get; set; } = new();
        public double YQTax { get; set; }
        public double AdditionalTxnFeeOfrd { get; set; }
        public double AdditionalTxnFeePub { get; set; }
        public double PGCharge { get; set; }
        public double OtherCharges { get; set; }
        public List<ChargeBUItem> ChargeBU { get; set; } = new();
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
    public class TaxBreakupItem
    {
        public string? Key { get; set; }
        public double Value { get; set; }
    }

    public class ChargeBUItem
    {
        public string? Key { get; set; }
        public double Value { get; set; }
    }

    public class FareBreakdownItem
    {
        public string? Currency { get; set; }
        public int PassengerType { get; set; }
        public int PassengerCount { get; set; }
        // ✅ FIXED: int -> double
        public double BaseFare { get; set; }
        public double Tax { get; set; }
        public List<TaxBreakupItem> TaxBreakUp { get; set; } = new();
        public double YQTax { get; set; }
        public double AdditionalTxnFeeOfrd { get; set; }
        public double AdditionalTxnFeePub { get; set; }
        public double PGCharge { get; set; }
        public double SupplierReissueCharges { get; set; }
    }

    public class Segment
    {
        public string? Baggage { get; set; }
        public string? CabinBaggage { get; set; }
        public int CabinClass { get; set; }
        public string? SupplierFareClass { get; set; }
        public int TripIndicator { get; set; }
        public int SegmentIndicator { get; set; }
        public Airline? Airline { get; set; }
        public int NoOfSeatAvailable { get; set; }
        public FlightPoint? Origin { get; set; }
        public FlightPoint? Destination { get; set; }
        public int Duration { get; set; }
        public int GroundTime { get; set; }
        public int Mile { get; set; }
        public bool StopOver { get; set; }
        public string? FlightInfoIndex { get; set; }
        public string? StopPoint { get; set; }
        public DateTime? StopPointArrivalTime { get; set; }
        public DateTime? StopPointDepartureTime { get; set; }
        public string? Craft { get; set; }
        public string? Remark { get; set; }
        public bool IsETicketEligible { get; set; }
        public string? FlightStatus { get; set; }
        public string? Status { get; set; }
        public FareClassification? FareClassification { get; set; }
    }

    public class Airline
    {
        public string? AirlineCode { get; set; }
        public string? AirlineName { get; set; }
        public string? FlightNumber { get; set; }
        public string? FareClass { get; set; }
        public string? OperatingCarrier { get; set; }
    }
    public class FlightPoint
    {
        public Airport? Airport { get; set; }
        public DateTime? DepTime { get; set; } // Used for Origin
        public DateTime? ArrTime { get; set; } // Used for Destination
    }

    public class Airport
    {
        public string? AirportCode { get; set; }
        public string? AirportName { get; set; }
        public string? Terminal { get; set; }
        public string? CityCode { get; set; }
        public string? CityName { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }
    }

    public class FareRule
    {
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? Airline { get; set; }
        public string? FareBasisCode { get; set; }
        public string? FareRuleDetail { get; set; }
        public string? FareRestriction { get; set; }
        public string? FareFamilyCode { get; set; }
        public string? FareRuleIndex { get; set; }
    }

    public class MiniFareRule
    {
        public string? JourneyPoints { get; set; }
        public string? Type { get; set; }
        public string? From { get; set; }
        public string? To { get; set; }
        public string? Unit { get; set; }
        public string? Details { get; set; }
        public bool OnlineReissueAllowed { get; set; }
        public bool OnlineRefundAllowed { get; set; }
    }

    public class FareClassification
    {
        public string? Color { get; set; }
        public string? Type { get; set; }
    }
}
