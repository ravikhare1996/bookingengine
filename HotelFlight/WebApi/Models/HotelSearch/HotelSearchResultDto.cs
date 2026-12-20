namespace WebApi.Models.HotelSearch
{
    public class HotelSearchResultDto
    {
        public string? Locality { get; set; }
        public string? LocationId { get; set; }
        public string? PropertyType { get; set; }
        public string? PropertyTypeId { get; set; }
        public string? BrandName { get; set; }
        public string? BrandId { get; set; }
        public decimal? GuestRatingScore { get; set; }
        public decimal? GuestRatingScale { get; set; }
        public string? GuestRatingDescription { get; set; }
        public int? ReviewCount { get; set; }
        public string? ReviewSource { get; set; }
        public List<string> Facilities { get; set; } = new();
        public List<HotelAmenity> Amenities { get; set; } = new();
        public List<HotelImage> Images { get; set; } = new();
        public bool? TaxIncluded { get; set; }
        public int TotalRoomOffers => Rooms.Count;
        public HotelSearchResultDto WithRooms(List<TboRoom> rooms)
        {
            var copy = (HotelSearchResultDto)MemberwiseClone();
            copy.Rooms = rooms;
            copy.MinPrice = rooms.Count == 0 ? null : rooms.Min(r => r.SellingPrice);
            return copy;
        }
        public long HotelCode { get; set; }

        public string? HotelName { get; set; }

        public string? CityName { get; set; }

        public string? CountryName { get; set; }

        public string? CountryCode { get; set; }

        public string? HotelCountryName { get; set; }

        public string? Address { get; set; }

        public int? HotelRating { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public decimal? MinPrice { get; set; }

        public string? Currency { get; set; }

        public bool IsSoldOut { get; set; }

        public DateTime? PriceValidTill { get; set; }

        public string? ThumbnailImage { get; set; }
        public string PriceSource { get; set; } = "TBO";
        public string PriceBasis { get; set; } = "Total stay for requested occupancy; verify final amount in PreBook";
        public List<TboRoom> Rooms { get; set; } = new();
    }


}
