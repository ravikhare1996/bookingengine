using System;
using System.Collections.Generic;

namespace WebApi.Models
{
    // 1. Root Object
    public class TboRootObject
    {
        public TboMainResponse? Response { get; set; }
    }

    // 2. Outer Response Wrapper
    public class TboMainResponse
    {
        public int ResponseStatus { get; set; }
        public string? TraceId { get; set; }
        public TboBookingDetail? Response { get; set; }
    }

    // 3. Actual Booking Data
    public class TboBookingDetail
    {
        public string? PNR { get; set; }
        public int BookingId { get; set; }
        public int Status { get; set; }
        public int TicketStatus { get; set; }
        public List<InvoiceData> Invoice { get; set; } = new();
        public FlightItinerary? FlightItinerary { get; set; }
    }

    // 4. Itinerary Details
    public class FlightItinerary
    {
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? AirlineCode { get; set; }
        public FareData? Fare { get; set; }
        public List<PassengerData> Passenger { get; set; } = new();
        public List<SegmentData> Segments { get; set; } = new();
        public List<InvoiceData> Invoice { get; set; } = new();
    }

    // 5. Invoice Data
    public class InvoiceData
    {
        public string? InvoiceNo { get; set; }
        public decimal InvoiceAmount { get; set; }
        public DateTime InvoiceCreatedOn { get; set; }
    }

    public class FareData
    {
        public decimal PublishedFare { get; set; }
        public decimal BaseFare { get; set; }
        public decimal Tax { get; set; }
    }

    public class PassengerData
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public string? ContactNo { get; set; }

        public string? Email { get; set; }
        public string? PassportNo { get; set; }
        public DateTime? PassportExpiry { get; set; }

        public string? GSTNumber { get; set; }

        public TicketData? Ticket { get; set; }
        public string? TicketNumber { get; set; }
    }

    public class TicketData
    {
        public int TicketId { get; set; }
        public string? TicketNumber { get; set; }
        public DateTime? IssueDate { get; set; } // Nullable DateTime
        public string? ValidatingAirline { get; set; }
        public string? Status { get; set; }
    }

    public class SegmentData
    {
        public AirlineData? Airline { get; set; }
        public OriginDestData? Origin { get; set; }
        public OriginDestData? Destination { get; set; }
        public object? CabinClass { get; set; }
    }

    public class AirlineData
    {
        public string? AirlineCode { get; set; }
        public string? FlightNumber { get; set; }
        public string? FareClass { get; set; }
    }

    public class OriginDestData
    {
        public AirportData? Airport { get; set; }
        public DateTime DepTime { get; set; }
        public DateTime ArrTime { get; set; }
    }

    public class AirportData
    {
        public string? AirportCode { get; set; }
        public string? AirportName { get; set; }
        public string? CityName { get; set; }
    }
}
