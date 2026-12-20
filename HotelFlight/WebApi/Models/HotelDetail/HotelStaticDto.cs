namespace WebApi.Models.HotelDetail
{
    public class HotelStaticDto
    {
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }
        public string? CityName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? CheckInTime { get; set; }
        public string? CheckOutTime { get; set; }
        public string? PhoneNumber { get; set; }
        public string? HotelNorms { get; set; }
        public string? Policies { get; set; }
        public List<WebApi.Models.HotelSearch.HotelImage> Gallery => Images.Select(url => new WebApi.Models.HotelSearch.HotelImage(url)).ToList();
        public List<WebApi.Models.HotelSearch.HotelAmenity> Amenities => Facilities.Select(name => new WebApi.Models.HotelSearch.HotelAmenity(name.Trim().ToLowerInvariant(), name)).ToList();
        public long HotelCode { get; set; }
        public string HotelName { get; set; }
        public int HotelRating { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }

        public List<string> Images { get; set; } = new();
        public List<string> Facilities { get; set; } = new();
        public List<string> Attractions { get; set; } = new();

        public List<StaticRoomDto> Rooms { get; set; } = new();
    }

    public class StaticRoomDto
    {
        public string? BedType { get; set; }
        public int? MaxGuests { get; set; }
        public int RoomId { get; set; }
        public string RoomName { get; set; }
        public string RoomSize { get; set; }
        public string RoomDescription { get; set; }
        public List<string> Images { get; set; } = new();
    }

}
