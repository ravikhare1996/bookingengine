using WebApi.Models.FlightAPI;

namespace WebApi.Services;

public static class FlightTicketState
{
    public static string Resolve(BookingDetailResult? booking)
    {
        if (booking?.FlightItinerary == null) return "Unknown";
        var status = booking.TicketStatus ?? booking.FlightItinerary.TicketStatus;
        if (status is "5" || string.Equals(status, "InProgress", StringComparison.OrdinalIgnoreCase)) return "PendingVerification";
        if (status is "0" or "2" or "3" or "4" or "9" ||
            string.Equals(status, "Failed", StringComparison.OrdinalIgnoreCase)) return "NeedsReview";
        var passengers = booking.FlightItinerary.Passenger;
        var allTickets = passengers.Count > 0 && passengers.All(p =>
            !string.IsNullOrWhiteSpace(p.Ticket?.TicketNumber) &&
            !string.Equals(p.Ticket.TicketNumber, "PENDING", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(p.Ticket.Status, "Cancelled", StringComparison.OrdinalIgnoreCase));
        var individualConfirmed = passengers.Count > 0 && passengers.All(p =>
            p.Ticket?.Status is "OK" or "1" || string.Equals(p.Ticket?.Status, "Confirmed", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(p.Ticket?.Status, "Ticketed", StringComparison.OrdinalIgnoreCase));
        if (allTickets && (status is "1" or "6" || string.Equals(status, "Successful", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(status, "Ticketed", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(status) && individualConfirmed)) return "Ticketed";
        return !string.IsNullOrWhiteSpace(booking.PNR) || !string.IsNullOrWhiteSpace(booking.FlightItinerary.PNR) ? "Held" : "Unknown";
    }
}
