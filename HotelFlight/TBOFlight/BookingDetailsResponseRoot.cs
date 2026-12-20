using System;
using System.Collections.Generic;

namespace WebApi.Models.FlightAPI
{
    public class BookingDetailsResponseRoot : TBOFlight.TboResponseBase
    {
        public BookingDetailsResponseObj? Response { get; set; }
    }

    public class BookingDetailsResponseObj
    {
        public int ResponseStatus { get; set; }
        public ErrorObj? Error { get; set; }
        public string? TraceId { get; set; }
        public BookingDetailResult? Response { get; set; }
        public string? PNR { get; set; }
        public int BookingId { get; set; }
        public bool SSRDenied { get; set; }
        public string? SSRMessage { get; set; }
        public int Status { get; set; }
        public bool IsPriceChanged { get; set; }
        public bool IsTimeChanged { get; set; }
        public string? FlightDetailChangeInfo { get; set; }
        public FlightItinerary? FlightItinerary { get; set; }
        public string? InvoiceNo { get; set; }
        public DateTime? InvoiceCreatedOn { get; set; }
        public string? TicketStatus { get; set; }
        public string? Message { get; set; }

        public BookingDetailResult ToBookingResult() => Response ?? new BookingDetailResult
        {
            ResponseStatus = ResponseStatus != 0
                ? ResponseStatus
                : FlightItinerary?.ResponseStatus ?? 0,
            PNR = PNR ?? FlightItinerary?.PNR,
            BookingId = BookingId > 0 ? BookingId : FlightItinerary?.BookingId ?? 0,
            TraceId = TraceId ?? FlightItinerary?.TraceId,
            SSRDenied = SSRDenied,
            SSRMessage = SSRMessage,
            Status = Status != 0 ? Status : FlightItinerary?.Status ?? 0,
            IsPriceChanged = IsPriceChanged,
            IsTimeChanged = IsTimeChanged,
            FlightDetailChangeInfo = FlightDetailChangeInfo,
            FlightItinerary = FlightItinerary,
            InvoiceNo = InvoiceNo ?? FlightItinerary?.InvoiceNo,
            InvoiceCreatedOn = InvoiceCreatedOn ?? FlightItinerary?.InvoiceCreatedOn,
            TicketStatus = TicketStatus ?? FlightItinerary?.TicketStatus,
            Message = Message ?? FlightItinerary?.Message
        };
    }

    public class ErrorObj
    {
        public int ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class BookingDetailResult
    {
        public int ResponseStatus { get; set; }
        public string? PNR { get; set; }
        public int BookingId { get; set; }
        public string? TraceId { get; set; }
        public bool SSRDenied { get; set; }
        public string? SSRMessage { get; set; }
        public int Status { get; set; }
        public bool IsPriceChanged { get; set; }
        public bool IsTimeChanged { get; set; }
        public string? FlightDetailChangeInfo { get; set; }
        public ErrorObj? Error { get; set; }
        public FlightItinerary? FlightItinerary { get; set; }
        public string? InvoiceNo { get; set; }
        public DateTime? InvoiceCreatedOn { get; set; }
        public string? TicketStatus { get; set; }
        public string? Message { get; set; }
    }

    public class FlightItinerary
    {
        public int ResponseStatus { get; set; }
        public string? TraceId { get; set; }
        public int BookingId { get; set; }
        public string? PNR { get; set; }
        public bool IsDomestic { get; set; }
        public string? Source { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? AirlineCode { get; set; }
        public string? ValidatingAirlineCode { get; set; }
        public string? AirlineRemark { get; set; }
        public string? AirlineRemarks { get; set; }
        public string? AirlineTollFreeNo { get; set; }
        public bool IsLCC { get; set; }
        public bool NonRefundable { get; set; }
        public string? FareType { get; set; }
        public string? LastTicketDate { get; set; }
        public bool BookingAllowedForRoamer { get; set; }
        public bool IsManual { get; set; }
        public Fare? BaseCurrencyFare { get; set; }
        public Fare? Fare { get; set; }
        public List<Passenger> Passenger { get; set; } = new();
        public List<Segment> Segments { get; set; } = new();
        public List<FareRule> FareRules { get; set; } = new();

        // ✅ Invoice Details 
        public string? InvoiceNo { get; set; }
        public DateTime? InvoiceCreatedOn { get; set; }
        public string? TicketStatus { get; set; }
        public string? Message { get; set; }
        public int Status { get; set; }
        public string? CreditNoteNo { get; set; }
        public DateTime? CreditNoteCreatedOn { get; set; }

        public PenaltyCharges? PenaltyCancellation { get; set; }
    }

    public class Fare
    {
        public string? Currency { get; set; }
        public decimal BaseFare { get; set; }
        public decimal Tax { get; set; }
        public decimal YQTax { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal Discount { get; set; }
        public decimal PublishedFare { get; set; }
        public decimal CommissionEarned { get; set; }
        public decimal PLBEarned { get; set; }
        public decimal IncentiveEarned { get; set; }
        public decimal OfferedFare { get; set; }
        public decimal TdsOnCommission { get; set; }
        public decimal TdsOnPLB { get; set; }
        public decimal TdsOnIncentive { get; set; }
        public decimal ServiceFee { get; set; }
        public decimal TotalBaggageCharges { get; set; }
        public decimal TotalMealCharges { get; set; }
        public decimal TotalSeatCharges { get; set; }
        public decimal TotalSpecialServiceCharges { get; set; }
        public decimal AdditionalTxnFeePub { get; set; }
        public decimal AdditionalTxnFeeOfrd { get; set; }
        public decimal AirlineTransFee { get; set; }
        public decimal TransactionFee { get; set; }
        public decimal PGCharge { get; set; }
        public List<ChargeBreakdown> TaxBreakup { get; set; } = new();
        public List<ChargeBreakdown> ChargeBU { get; set; } = new();
    }

    public class Passenger
    {
        public int PaxId { get; set; }
        public string? Title { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Middlename { get; set; }
        public string? PaxType { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? PassportNo { get; set; }
        public DateTime? PassportExpiry { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public string? PassportIssueCountryCode { get; set; }
        public string? PAN { get; set; }
        public string? Nationality { get; set; }
        public string? AddressLine2 { get; set; }
        public string? AddressLine1 { get; set; }
        public string? City { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }
        public string? ContactNo { get; set; }
        public string? Email { get; set; }
        public bool IsLeadPax { get; set; }
        public Fare? Fare { get; set; }
        public Ticket? Ticket { get; set; }
        public string? GSTNumber { get; set; }
        public List<SegmentAdditionalInfo> SegmentAdditionalInfo { get; set; } = new();
        public object? Baggage { get; set; }
        public object? MealDynamic { get; set; }
        public object? SeatDynamic { get; set; }
        public object? Seat { get; set; }
        public object? Meal { get; set; }
    }

    public class Ticket
    {
        public int TicketId { get; set; }
        public string? TicketNumber { get; set; }
        public DateTime? IssueDate { get; set; }
        public string? ValidatingAirline { get; set; }
        public string? Remarks { get; set; }
        public string? Status { get; set; }
        public string? TicketStatus { get; set; }
    }

    public class Segment
    {
        public string? Baggage { get; set; }
        public string? CabinBaggage { get; set; }
        public int? TripIndicator { get; set; }
        public int? SegmentIndicator { get; set; }
        public Airline? Airline { get; set; }
        public string? AirlinePNR { get; set; }
        public SegmentPoint? Origin { get; set; }
        public SegmentPoint? Destination { get; set; }
        public int? AccumulatedDuration { get; set; }
        public int? Duration { get; set; }
        public int? GroundTime { get; set; }
        public int? Mile { get; set; }
        public bool? StopOver { get; set; }
        public string? StopPoint { get; set; }
        public DateTime? StopPointArrivalTime { get; set; }
        public DateTime? StopPointDepartureTime { get; set; }
        public string? Craft { get; set; }
        public string? Remark { get; set; }
        public bool? IsETicketEligible { get; set; }
        public string? FlightStatus { get; set; }
        public string? Status { get; set; }
    }

    public class SegmentPoint
    {
        public Airport? Airport { get; set; }
        public DateTime? DepTime { get; set; }
        public DateTime? ArrTime { get; set; }
    }

    public class Airline
    {
        public string? AirlineCode { get; set; }
        public string? AirlineName { get; set; }
        public string? FlightNumber { get; set; }
        public string? FareClass { get; set; }
        public string? OperatingCarrier { get; set; }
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

    public class SegmentAdditionalInfo
    {
        public string? FareBasis { get; set; }
        public DateTime? NVA { get; set; }
        public DateTime? NVB { get; set; }
        public string? Baggage { get; set; }
        public string? Meal { get; set; }
    }

    public class ChargeBreakdown
    {
        public string? Key { get; set; }
        public decimal Value { get; set; }
    }

    public class FareRule
    {
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? Airline { get; set; }
        public string? FareRuleDetail { get; set; }
    }

    public class PenaltyCharges
    {
        public string? ReissueChargeAmount { get; set; }
        public string? CancellationChargeAmount { get; set; }
    }
}
