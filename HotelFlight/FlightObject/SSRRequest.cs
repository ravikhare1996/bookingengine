using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FlightObject
{
    public class SSRRequest
    {
        public string? EndUserIp { get; set; }
        public string? TokenId { get; set; }
        public string? TraceId { get; set; }
        public string? ResultIndex { get; set; }
    }
    public class SSRResponseLCC
    {
        public string? TraceId { get; set; }
        public int ResponseStatus { get; set; }

        public List<Baggage>? Baggage { get; set; }
        public List<MealDynamic>? MealDynamic { get; set; }
        public SeatDynamic? SeatDynamic { get; set; }

        public Error? Error { get; set; }
    }
    public class Baggage
    {
        public int WayType { get; set; }          // 1=Segment, 2=FullJourney
        public string? Code { get; set; }
        public string? Weight { get; set; }
        public string? Currency { get; set; }
        public decimal Price { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? AirlineCode { get; set; }
        public string? FlightNumber { get; set; }
        public int Description { get; set; }      // Included / Direct
        public string? Text { get; set; }
    }
    public class MealDynamic
    {
        public int WayType { get; set; }
        public string? Code { get; set; }
        public int Description { get; set; }
        public string? AirlineDescription { get; set; }
        public string? Quantity { get; set; }
        public decimal Price { get; set; }
        public string? Currency { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? AirlineCode { get; set; }
        public string? FlightNumber { get; set; }
    }
    public class SeatDynamic
    {
        public List<Seat>? Seats { get; set; }
    }

    public class Seat
    {
        public string? AirlineCode { get; set; }
        public string? FlightNumber { get; set; }
        public string? CraftType { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public int AvailablityType { get; set; }
        public int Description { get; set; }
        public string? Code { get; set; }
        public string? RowNo { get; set; }
        public string? SeatNo { get; set; }
        public int SeatType { get; set; }
        public int SeatWayType { get; set; }
        public int Compartment { get; set; }
        public int Deck { get; set; }
        public string? Currency { get; set; }
        public decimal Price { get; set; }
    }

}
