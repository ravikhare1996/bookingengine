using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebApi.Models.FlightAPI;
using WebApi.Models;

namespace WebApi.Services;

public static class FlightBookingProjection
{
    public static TboBookingDetail FromSupplier(BookingDetailResult data)
    {
        var snapshot = JObject.FromObject(data, JsonSerializer.Create(new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }));
        // Supplier TicketStatus is a nullable/string status; the legacy projection
        // uses an integer flag. Map it explicitly rather than coercing the wire value.
        snapshot.Remove("TicketStatus");
        var projection = snapshot.ToObject<TboBookingDetail>()
            ?? throw new InvalidOperationException("Booking detail projection failed.");
        projection.TicketStatus = FlightTicketState.Resolve(data) == "Ticketed" ? 1 : 0;
        if (projection.FlightItinerary != null)
        {
            foreach (var passenger in projection.FlightItinerary.Passenger)
                passenger.TicketNumber = passenger.Ticket?.TicketNumber;
            if (!string.IsNullOrWhiteSpace(data.FlightItinerary?.InvoiceNo) && data.FlightItinerary.InvoiceCreatedOn.HasValue)
            {
                var invoice = new InvoiceData { InvoiceNo = data.FlightItinerary.InvoiceNo,
                    InvoiceCreatedOn = data.FlightItinerary.InvoiceCreatedOn.Value,
                    InvoiceAmount = data.FlightItinerary.Fare?.PublishedFare ?? 0 };
                projection.Invoice.Add(invoice); projection.FlightItinerary.Invoice.Add(invoice);
            }
        }
        return projection;
    }
}
