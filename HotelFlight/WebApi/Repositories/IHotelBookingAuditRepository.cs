using WebApi.Models.HotelAPi;
using WebApi.Models.HotelSearch;

namespace WebApi.Repositories;

public interface IHotelBookingAuditRepository
{
    Task<long> CreateAttemptAsync(HotelBookRequest request, string idempotencyHash, decimal verifiedAmount, string currency,
        IEnumerable<PreBookRoom> rooms, CancellationToken ct, long? hotelCode = null, DateTime? checkIn = null, DateTime? checkOut = null);
    Task CompleteAsync(long id, HotelBookResponse response, CancellationToken ct);
    Task MarkNotSubmittedAsync(long id, CancellationToken ct);
    Task<bool> ReserveCancellationAsync(int bookingId, CancellationToken ct);
    Task RecordCancellationAsync(int bookingId, int changeRequestId, CancellationToken ct);
    Task<bool> ReserveVoucherAsync(int bookingId, CancellationToken ct);
    Task RecordVoucherRejectionAsync(int bookingId, int responseStatus, int? errorCode, CancellationToken ct) => Task.CompletedTask;
    Task ReconcileAsync(GetBookingDetailResponse detail, CancellationToken ct);
    Task<HotelBookedFare?> GetBookedFareAsync(int supplierBookingId, CancellationToken ct) => Task.FromResult<HotelBookedFare?>(null);
}
public sealed record HotelBookedFare(decimal TotalFare, decimal? TotalTax, string Currency, IReadOnlyList<HotelBookedRoom>? Rooms = null);
public sealed record HotelBookedRoom(int Sequence, string? Name, string? MealType, string? VerifiedTermsJson = null);
