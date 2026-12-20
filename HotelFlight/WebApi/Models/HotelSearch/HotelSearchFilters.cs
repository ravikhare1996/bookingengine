namespace WebApi.Models.HotelSearch;

public class HotelSearchFilters
{
    public string? PropertyName { get; set; }
    public string? Address { get; set; }
    public string? RoomName { get; set; }
    public List<int> StarRatings { get; set; } = new();
    public bool IncludeUnrated { get; set; }
    public List<string> MealTypes { get; set; } = new();
    public List<string> CancellationTypes { get; set; } = new();
    public List<string> AmenityIds { get; set; } = new();
    public List<string> PropertyTypeIds { get; set; } = new();
    public List<string> LocationIds { get; set; } = new();
    public List<string> BrandIds { get; set; } = new();
    public List<string> PromotionIds { get; set; } = new();
    public List<string> GuestRatingCategories { get; set; } = new();
    public string? Currency { get; set; }
}

public record HotelAmenity(string Id, string Name, string? Category = null);
public record HotelImage(string Url, string? Category = null, string? Caption = null);
public record HotelFacet(string Value, string Label, int Count);
public record HotelPriceRange(decimal? Min, decimal? Max, string? Currency);
public class HotelSearchFacets
{
    public Dictionary<string, List<HotelFacet>> Options { get; set; } = new();
    public HotelPriceRange? PriceRange { get; set; }
}
