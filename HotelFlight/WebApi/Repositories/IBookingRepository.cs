using WebApi.Models;
using WebApi.Models.FlightAPI; // Models namespace zaroori hai

namespace WebApi.DAL.FlightAPI
{
    public interface IBookingRepository
    {
        Task SaveBookingAsync(Models.TboRootObject root, string rawJson, CancellationToken cancellationToken = default);
        Task SaveRoundTripBookingAsync(Models.TboRootObject root, string rawJson, CancellationToken cancellationToken = default);
        Task UpdateBookingWithTicketAsync(Models.TboBookingDetail ticketDetails, string ticketRawJson, CancellationToken cancellationToken = default);
        Task<List<FlightTicketViewModel>> SearchTicketsAsync(FlightSearchRequestdatabase request, CancellationToken cancellationToken = default);
        Task<InvoiceDatacls?> GetInvoiceDataByPnrAsync(string pnr, CancellationToken cancellationToken = default);
        Task UpdateBookingStatusAsync(int bookingId, int newStatus, CancellationToken cancellationToken = default);
        Task<string?> FindDuplicateBookingAsync(FlightDuplicateBookingCriteria criteria, CancellationToken cancellationToken = default);
    }
}
