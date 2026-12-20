using System;
using System.Collections.Generic;

namespace WebApi.Models.FlightAPI
{
    // 1. Request Model (Search Filters)
    public class FlightSearchRequestdatabase
    {
        public string? PnrNo { get; set; }
        public string? BookingRef { get; set; }
        public string? BookingType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    // 2. Response Model (Table/Card Data)
    public class FlightTicketViewModel
    {
        public long BookingId { get; set; }
        public string? PNR { get; set; }
        public string? BookingRefNo { get; set; }
        public string? PassengerName { get; set; }
        public string? Route { get; set; }
        public string? AirlineCode { get; set; }
        public decimal TotalAmount { get; set; }
        public string? BookingDate { get; set; }
        public string? TicketStatus { get; set; }
        public int PaxCount { get; set; }
    }
}

