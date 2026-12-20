using WebApi.Models.HotelSearch;
using WebApi.Services;
using System.Text.Json;

static class ContractChecks
{
    public static void Run()
    {
        var hotels = new List<HotelSearchResultDto>
        {
            new() { HotelCode = 1, HotelName = "Alpha", HotelRating = 3, Currency = "INR", Amenities = new() { new("wifi", "WiFi") }, Rooms = new()
            {
                new() { BookingCode = "cheap", TotalFare = 100, MealType = "Breakfast", IsRefundable = false, Name = new() { "Twin" } },
                new() { BookingCode = "expensive", TotalFare = 500, MealType = "RoomOnly", CancellationType = "FreeCancellation", Name = new() { "Suite" } }
            } },
            new() { HotelCode = 2, HotelName = "Beta", HotelRating = 5, Currency = "INR", Amenities = new() { new("wifi", "WiFi") }, Rooms = new()
            {
                new() { BookingCode = "match", TotalFare = 150, MealType = "Breakfast", CancellationType = "FreeCancellation", Name = new() { "Twin" } },
                new() { BookingCode = "match2", TotalFare = 160, MealType = "Breakfast", CancellationType = "FreeCancellation", Name = new() { "Twin" } }
            } }
        };
        var request = new HotelSearchRequest { MaxBudget = 200, Filters = new() { MealTypes = new() { "Breakfast" }, CancellationTypes = new() { "FreeCancellation" }, StarRatings = new() { 3, 5 } } };
        var result = HotelSearchFiltering.Apply(hotels, request);
        if (result.Count != 1 || result[0].HotelCode != 2 || result[0].MinPrice != 150) throw new Exception("Filters must match the same offer");
        var facets = JsonSerializer.SerializeToElement(HotelSearchFiltering.Facets(hotels, request));
        if (facets.GetProperty("amenities")[0].GetProperty("count").GetInt32() != 1) throw new Exception("Facets must count distinct hotels, not rooms");
        if (facets.GetProperty("cancellationTypes").GetArrayLength() != 2) throw new Exception("Facet must ignore its own selection");
        request.Filters = new(); request.MaxBudget = null; request.MinBudget = 400;
        result = HotelSearchFiltering.Apply(hotels, request);
        if (result.Count != 1 || result[0].Rooms.Count != 1 || result[0].MinPrice != 500) throw new Exception("Budget must retain matching higher priced rooms");
        if (hotels[0].Rooms.Count != 2) throw new Exception("Filtering mutated the search snapshot");
        if (HotelSearchFiltering.Cancellation(new() { IsRefundable = true }) != null) throw new Exception("Refundability must not imply free cancellation");
        if (Newtonsoft.Json.JsonConvert.DeserializeObject<TboRoom>("{}")!.IsRefundable != null) throw new Exception("Unknown refundability must remain null");
        Console.WriteLine("PASS: same-offer filtering, disjunctive facets, distinct counts, snapshot immutability and unknown refundability");
    }
}
