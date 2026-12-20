namespace WebApi.Models.HotelSearch;

public class HotelSearchPage
{
    public Guid SearchId { get; set; } = Guid.NewGuid();
    public int CityId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public string GuestNationality { get; set; } = "";
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Count => Hotels.Count;
    public int TotalCount { get; set; }
    public int FilteredCount { get; set; }
    public bool HasMore => (long)Page * PageSize < FilteredCount;
    public DateTime ExpiresAt { get; set; }
    public string FilterScope => IsPartial ? "partialResults" : "allResults";
    public string RankingBasis { get; set; } = "Price";
    public Dictionary<string, object?> Facets { get; set; } = new();
    public int SearchedHotelCount { get; set; }
    public int FailedBatchCount { get; set; }
    public bool IsPartial => FailedBatchCount > 0;
    public DateTime SearchedAtUtc { get; set; } = DateTime.UtcNow;
    public string? Message { get; set; }
    public List<HotelSearchResultDto> Hotels { get; set; } = new();
}
