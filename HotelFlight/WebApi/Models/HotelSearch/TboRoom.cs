using Newtonsoft.Json;

namespace WebApi.Models.HotelSearch
{
    //public class TboRoom
    //{
    //    [JsonProperty("Name")]
    //    public string Name { get; set; }

    //    [JsonProperty("Price")]
    //    public TboRoomPrice Price { get; set; }

    //    [JsonProperty("AvailabilityType")]
    //    public string AvailabilityType { get; set; }
    //}

    public class TboRoom
    {
        [JsonProperty("Name")]
        public List<string> Name { get; set; } = new();

        [JsonProperty("BookingCode")]
        public string BookingCode { get; set; }

        [JsonProperty("Inclusion")]
        public string Inclusion { get; set; }

        [JsonProperty("TotalFare")]
        public decimal TotalFare { get; set; }

        [JsonProperty("TotalTax")]
        public decimal? TotalTax { get; set; }

        [JsonProperty("RoomPromotion")]
        [JsonConverter(typeof(FlattenedListConverter<string>))]
        public List<string> RoomPromotion { get; set; } = new();

        public decimal? RecommendedSellingRate { get; set; }
        public decimal SellingPrice => Math.Max(TotalFare, RecommendedSellingRate ?? 0);
        public decimal ExtraGuestCharges { get; set; }
        public List<TboCancelPolicy> CancelPolicies { get; set; } = new();
        [JsonConverter(typeof(FlattenedListConverter<TboSupplement>))]
        public List<TboSupplement> Supplements { get; set; } = new();

        [JsonProperty("MealType")]
        public string MealType { get; set; }

        [JsonProperty("IsRefundable")]
        public bool? IsRefundable { get; set; }
        public string? CancellationType { get; set; }
        public DateTimeOffset? FreeCancellationUntil { get; set; }
        public bool? TaxIncluded { get; set; }
        public string? Currency { get; set; }
        public List<string> RoomNames => Name;
        public string? RoomDescription { get; set; }
        public string? RoomSize { get; set; }
        public string? BedType { get; set; }
        public int? MaxGuests { get; set; }
        public bool? IsPackageFare { get; set; }
        public List<string> PromotionIds { get; set; } = new();

        [JsonProperty("WithTransfers")]
        public bool WithTransfers { get; set; }
    }

    public class TboCancelPolicy
    {
        public string? ToDate { get; set; }
        public string? Currency { get; set; }
        public string? Index { get; set; }
        public string? FromDate { get; set; }
        public string? ChargeType { get; set; }
        // Keep omission distinct from an explicit zero charge; zero means free cancellation.
        public decimal? CancellationCharge { get; set; }
    }

    public class TboSupplement
    {
        public int? Index { get; set; }
        public string? Type { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? Currency { get; set; }
    }

}
