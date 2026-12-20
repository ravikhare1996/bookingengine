using WebApi.Models.HotelSearch;

namespace WebApi.Services;

public static class HotelSearchFiltering
{
    public static List<HotelSearchResultDto> Apply(IEnumerable<HotelSearchResultDto> hotels, HotelSearchRequest request, string? ignore = null)
    {
        var f = request.Filters;
        return hotels.Where(h =>
            Contains(h.HotelName, f.PropertyName) && Contains(h.Address, f.Address) &&
            (ignore == "starRatings" || ((!request.MinStarRating.HasValue || h.HotelRating >= request.MinStarRating) &&
                (!request.MaxStarRating.HasValue || h.HotelRating <= request.MaxStarRating) &&
                (f.StarRatings.Count == 0 && !f.IncludeUnrated || h.HotelRating.HasValue && f.StarRatings.Contains(h.HotelRating.Value) || f.IncludeUnrated && h.HotelRating == 0))) &&
            (ignore == "amenities" || Selected(f.AmenityIds, h.Amenities.Select(a => a.Id))) &&
            (ignore == "propertyTypes" || Selected(f.PropertyTypeIds, new[] { h.PropertyTypeId })) &&
            (ignore == "locations" || Selected(f.LocationIds, new[] { h.LocationId })) &&
            (ignore == "brands" || Selected(f.BrandIds, new[] { h.BrandId })) &&
            (ignore == "guestRatingCategories" || Selected(f.GuestRatingCategories, new[] { h.GuestRatingDescription })) &&
            (string.IsNullOrWhiteSpace(f.Currency) || string.Equals(h.Currency, f.Currency, StringComparison.OrdinalIgnoreCase)))
            .Select(h => h.WithRooms(h.Rooms.Where(r =>
                (string.IsNullOrWhiteSpace(f.RoomName) || (r.Name ?? new()).Any(n => Contains(n, f.RoomName))) &&
                (ignore == "priceRange" || ((!request.MinBudget.HasValue || r.SellingPrice >= request.MinBudget) && (!request.MaxBudget.HasValue || r.SellingPrice <= request.MaxBudget))) &&
                (ignore == "mealTypes" || Selected(f.MealTypes, new[] { r.MealType })) &&
                (ignore == "cancellationTypes" || Selected(f.CancellationTypes, new[] { Cancellation(r) })) &&
                (ignore == "promotions" || Selected(f.PromotionIds, r.PromotionIds))
            ).ToList())).Where(h => h.Rooms.Count > 0).ToList();
    }

    public static string? Cancellation(TboRoom room) => room.CancellationType ?? (room.IsRefundable == false ? "NonRefundable" : null);

    public static Dictionary<string, object?> Facets(List<HotelSearchResultDto> hotels, HotelSearchRequest request)
    {
        var facets = new Dictionary<string, object?>();
        foreach (var group in new[] { "starRatings", "mealTypes", "cancellationTypes", "amenities", "propertyTypes", "locations", "brands", "promotions", "guestRatingCategories" })
        {
            var matches = Apply(hotels, request, group);
            var values = matches.SelectMany(h => Values(h, group).Where(v => !string.IsNullOrWhiteSpace(v.Value)).DistinctBy(v => v.Value, StringComparer.OrdinalIgnoreCase)
                .Select(v => (Hotel: h.HotelCode, v.Value, v.Label)));
            facets[group] = values.GroupBy(v => v.Value, StringComparer.OrdinalIgnoreCase).OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                .Select(g => new { value = group == "starRatings" ? (object)int.Parse(g.Key) : g.Key, label = g.First().Label, count = g.Select(v => v.Hotel).Distinct().Count() }).ToArray();
        }
        var priceHotels = Apply(hotels, request, "priceRange");
        var prices = priceHotels.SelectMany(h => h.Rooms).Select(r => r.SellingPrice).ToArray();
        facets["priceRange"] = new { min = prices.Length == 0 ? (decimal?)null : prices.Min(), max = prices.Length == 0 ? (decimal?)null : prices.Max(), currency = priceHotels.FirstOrDefault()?.Currency, histogram = Array.Empty<object>() };
        return facets;
    }

    private static IEnumerable<(string Value, string Label)> Values(HotelSearchResultDto h, string group) => group switch
    {
        "starRatings" => h.HotelRating.HasValue ? new[] { (h.HotelRating.Value.ToString(), h.HotelRating == 0 ? "Unrated" : $"{h.HotelRating} stars") } : Array.Empty<(string, string)>(),
        "mealTypes" => h.Rooms.Select(r => (r.MealType, r.MealType)),
        "cancellationTypes" => h.Rooms.Select(Cancellation).Where(v => v != null).Select(v => (v!, v!)),
        "amenities" => h.Amenities.Select(a => (a.Id, a.Name)),
        "propertyTypes" => Pair(h.PropertyTypeId, h.PropertyType),
        "locations" => Pair(h.LocationId, h.Locality),
        "brands" => Pair(h.BrandId, h.BrandName),
        "promotions" => h.Rooms.SelectMany(r => r.PromotionIds).Select(v => (v, v)),
        "guestRatingCategories" => Pair(h.GuestRatingDescription, h.GuestRatingDescription),
        _ => Array.Empty<(string, string)>()
    };
    private static IEnumerable<(string, string)> Pair(string? id, string? label) => id == null ? Array.Empty<(string, string)>() : new[] { (id, label ?? id) };
    private static bool Contains(string? value, string? filter) => string.IsNullOrWhiteSpace(filter) || value?.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase) == true;
    private static bool Selected(IEnumerable<string> selected, IEnumerable<string?> values) => !selected.Any() || values.Any(v => v != null && selected.Contains(v, StringComparer.OrdinalIgnoreCase));
}
