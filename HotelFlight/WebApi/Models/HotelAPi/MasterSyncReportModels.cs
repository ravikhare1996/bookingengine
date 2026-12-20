namespace WebApi.Models.HotelAPi;

public sealed class MasterSyncReportRequest
{
    // Empty means every city; pass [418069, 144306] for Delhi NCR and Mumbai.
    public List<int> CityIds { get; set; } = new();
}

public sealed class MasterSyncCityReport
{
    public int CityId { get; set; }
    public string CityName { get; set; } = "";
    public string CountryCode { get; set; } = "";
    public int HotelCount { get; set; }
    public int DetailsSynced { get; set; }
    public int DetailsPending { get; set; }
    public int HotelsWithImages { get; set; }
    public int HotelsWithoutImages { get; set; }
    public DateTime? LastHotelMasterUpdatedUtc { get; set; }
}
