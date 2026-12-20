namespace WebApi.Models.HotelSearch;

public static class HotelSearchValidation
{
    public static bool IsNationalityAllowed(string? guestNationality, string? destinationCountry) =>
        string.Equals(guestNationality, "IN", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(destinationCountry, "IN", StringComparison.OrdinalIgnoreCase);

    public static IEnumerable<string> Errors(HotelSearchRequest r)
    {
        if (r.Filters == null || r.HotelCodes == null) { yield return "filters and hotelCodes must not be null."; yield break; }
        var f = r.Filters;
        if (f.StarRatings == null || new[] { f.MealTypes, f.CancellationTypes, f.AmenityIds, f.PropertyTypeIds, f.LocationIds, f.BrandIds, f.PromotionIds, f.GuestRatingCategories }.Any(v => v == null || v.Any(string.IsNullOrWhiteSpace)))
            yield return "Filter arrays must not be null or contain empty values.";
        if (f.StarRatings?.Any(s => s is < 1 or > 5) == true) yield return "starRatings values must be 1 to 5; use includeUnrated for unrated properties.";
        if (r.HotelCodes.Any(c => c <= 0)) yield return "Hotel codes must be positive.";
        if (r.CityId <= 0) yield return "Select a valid city.";
        if (r.CheckIn.Date < DateTime.UtcNow.Date) yield return "CheckIn must not be in the past.";
        if (r.CheckOut.Date <= r.CheckIn.Date) yield return "CheckOut must be after CheckIn.";
        if (string.IsNullOrWhiteSpace(r.GuestNationality) || r.GuestNationality.Length != 2 ||
            !r.GuestNationality.All(char.IsAsciiLetter))
            yield return "GuestNationality must be a two-letter country code.";
        if (r.NoOfRooms is < 1 or > 6) yield return "Search allows 1 to 6 rooms per request.";
        if (r.Rooms == null || r.Rooms.Count is 0 or > 6 || r.NoOfRooms != r.Rooms.Count)
            yield return "NoOfRooms must match the non-empty Rooms array (1 to 6 rooms).";
        if (r.Rooms != null)
            foreach (var room in r.Rooms)
            {
                if (room == null) { yield return "Each room must contain occupancy."; continue; }
                if (room.Adults is < 1 or > 8) yield return "Each room requires 1 to 8 adults.";
                if (room.Children is < 0 or > 4) yield return "Each room allows 0 to 4 children.";
                if ((room.ChildrenAges?.Count ?? 0) != room.Children ||
                    (room.ChildrenAges?.Any(a => a is < 0 or > 17) ?? false))
                    yield return "ChildrenAges must contain one age (0 to 17) per child.";
            }
        if (r.Page < 1 || r.PageSize is < 1 or > 100 || (long)(r.Page - 1) * r.PageSize > int.MaxValue)
            yield return "Page must be positive and PageSize must be between 1 and 100.";
        if (r.MinBudget < 0 || r.MaxBudget < 0 || r.MinBudget > r.MaxBudget)
            yield return "Budget must be non-negative and MinBudget must not exceed MaxBudget.";
        if (r.MinStarRating is < 0 or > 5 || r.MaxStarRating is < 0 or > 5 || r.MinStarRating > r.MaxStarRating)
            yield return "Star ratings must be between 0 and 5 with minimum not exceeding maximum.";
        if (!new[] { "Price", "PriceDesc", "Rating", "Name", "Recommended" }.Contains(r.SortBy, StringComparer.OrdinalIgnoreCase))
            yield return "SortBy must be Price, PriceDesc, Rating, Name or Recommended.";
    }
}


