using WebApi.Models.HotelAPi;

namespace WebApi.Services;

public sealed class HotelPendingOperationException(string operation, long? attemptId, GetBookingDetailRequest lookup,
    GetBookingDetailResponse? booking = null) : Exception("The supplier outcome requires status verification. Do not resubmit this operation.")
{
    public string Operation { get; } = operation;
    public long? AttemptId { get; } = attemptId;
    public GetBookingDetailRequest Lookup { get; } = lookup;
    public GetBookingDetailResponse? Booking { get; } = booking;
}

public sealed class HotelDuplicateBookingException(long attemptId, int? bookingId, string? traceId)
    : Exception("An existing booking attempt matches this stay and guests. Retrieve its status; do not submit another Book.")
{
    public long AttemptId { get; } = attemptId;
    public int? BookingId { get; } = bookingId;
    public string? TraceId { get; } = traceId;
}
