using FlightObject;
using Flightobject;
using TBOFlight;
using WebApi.Models.FlightAPI;
using static CommonTbo.generaltbo;

namespace FlightWeberviceTbo;

/// <summary>
/// Application code depends on this contract instead of constructing a TBO
/// transport client. A different supplier can implement the same contract.
/// </summary>
public interface IFlightSupplierClient
{
    Task<CommonTbo.generaltbo.AuthObject?> AuthenticateAsync(CancellationToken cancellationToken = default);
    Task<string?> GetTokenAsync(CancellationToken cancellationToken = default);
    Task<FlightResponse?> FlightSearchAsync(Flightobject.SearchRequest searchRequest);
    Task<FareRuleRoot?> GetFareRuleAsync(FareRuleRequest request);
    Task<CommonTbo.generaltbo.FareQuoteResponse?> GetFareQuoteAsync(FareQuoteRequest request);
    Task<string?> GetSSRAsync(SSRRequest request);
    Task<ReturnMessageDataset?> BookAsync(FlightBookingPayload request);
    Task<ReturnMessageDataset?> TicketAsync(FlightBookingPayload request);
    Task<ReturnMessageDataset?> GenerateTicketForPNRAsync(TicketConfirmationRequest request);
    Task<BookingDetailsResponseRoot?> GetBookingDetailsAsync(
        string tokenId,
        string? bookingId,
        string? pnr,
        string? traceId,
        string? firstName = null,
        string? lastName = null);
    Task<SendChangeResponseRoot?> SendChangeRequestAsync(SendChangeRequest request);
    Task<ChangeRequestStatusResponseRoot?> GetChangeRequestStatusAsync(string tokenId, long changeRequestId);
    Task<CancellationChargesResponseRoot?> GetCancellationChargesAsync(string tokenId, int bookingId, int requestType = 1);
    Task<ReleasePnrResponseRoot?> ReleasePnrAsync(string tokenId, int bookingId, string source);
    Task<CommonTbo.generaltbo.LogoutObject?> LogoutAsync(string tokenId, int tokenAgencyId, int tokenMemberId, string? endUserIp = null);
    Task<CommonTbo.generaltbo.RootObject?> GetAgencyBalanceAsync(string tokenId, int tokenAgencyId, int tokenMemberId, string? endUserIp = null);
}
