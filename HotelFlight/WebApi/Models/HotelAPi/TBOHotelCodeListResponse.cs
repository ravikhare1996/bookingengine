namespace WebApi.Models.HotelAPi
{

    public class TBOHotelCodeListResponse
    {
       
        public List<Hotel> Hotels { get; set; }
    }

    public class Hotel
    {
        public int HotelCode { get; set; }
        public string HotelName { get; set; }
        public string HotelRating { get; set; }
        public string Address { get; set; }
        public string Attractions { get; set; }
        public string CountryName { get; set; }
        public int CountryCode { get; set; }
        public string Description { get; set; }
        public int FaxNumber { get; set; }
        public string HotelFacilities { get; set; }
    }
}