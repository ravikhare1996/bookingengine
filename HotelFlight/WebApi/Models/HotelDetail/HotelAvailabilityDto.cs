using WebApi.Models.HotelSearch;
namespace WebApi.Models.HotelDetail
{
    public class HotelAvailabilityDto
    {
        public string? Currency { get; set; }
        public int TotalRoomOffers => Rooms.Count;
        public bool IsAvailable { get; set; }
        public bool AvailabilityCheckFailed { get; set; }
        public List<AvailableRoomDto> Rooms { get; set; } = new();
    }

    public class AvailableRoomDto
    {
        public decimal SellingPrice => Price;
        public bool? TaxIncluded { get; set; }
        public string? CancellationType { get; set; }
        public DateTimeOffset? FreeCancellationUntil { get; set; }
        public List<string> RoomPromotion { get; set; } = new();
        public string? Inclusion { get; set; }
        public string? MealType => MealPlan;
        public List<RoomAllocation> Allocations { get; set; } = new();
        public string RoomName { get; set; }
        public List<string> RoomNames { get; set; } = new();
        public decimal? TotalTax { get; set; }
        public List<TboCancelPolicy> CancelPolicies { get; set; } = new();
        public List<TboSupplement> Supplements { get; set; } = new();
        // TBO Search calls this value BookingCode. It must be sent unchanged to PreBook/Book.
        public string BookingCode { get; set; } = string.Empty;
        // Kept temporarily so existing frontends do not break. It is the same supplier BookingCode,
        // not a separate rate-plan identifier.
        public string RatePlanCode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Currency { get; set; }
        public bool? IsRefundable { get; set; }
        public string MealPlan { get; set; }
    }

}

public record RoomAllocation(int RoomIndex, string? RoomName, int Adults, int Children, List<int> ChildrenAges, decimal? Price = null);
