namespace WebApi.Models.FlightAPI
{
    public sealed class FlightDuplicateBookingCriteria
    {
        public List<FlightDuplicateSegment> Segments { get; set; } = new();
        public List<FlightDuplicatePassenger> Passengers { get; set; } = new();
    }

    public sealed class FlightDuplicateSegment
    {
        public string? AirlineCode { get; set; }
        public string? FlightNumber { get; set; }
        public string? OriginAirport { get; set; }
        public string? DestinationAirport { get; set; }
        public DateTime? DepartureTime { get; set; }
    }

    public sealed class FlightDuplicatePassenger
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
