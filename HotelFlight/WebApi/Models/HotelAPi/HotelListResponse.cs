namespace WebApi.Models.HotelAPi
{
    public class HotelItem
    {
        public int City_ID { get; set; }
        public long HotelCode { get; set; }
        public string HotelName { get; set; }
        public HotelRating HotelRating { get; set; }
        public string Address { get; set; }
        public string Attractions { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public string Description { get; set; }
        public string FaxNumber { get; set; }
        public string HotelFacilities { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
    }
    public enum HotelRating
    {
        All = 0,
        OneStar = 1,
        TwoStar = 2,
        ThreeStar = 3,
        FourStar = 4,
        FiveStar = 5
    }
    public class HotelListResponse
    {
        public Status Status { get; set; } = new Status();
        public List<HotelItem> CityList { get; set; } = new List<HotelItem>();
    }
}
