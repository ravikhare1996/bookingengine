namespace WebApi.Services;

public sealed class HotelDetailSyncBatchResult
{
    public int CityId { get; init; }
    public int Selected { get; init; }
    public int Succeeded { get; set; }
    public int Failed { get; set; }
    public List<HotelDetailSyncFailure> Failures { get; } = new();
}

public sealed record HotelDetailSyncFailure(long HotelCode, string Error);
