using Newtonsoft.Json;

namespace WebApi.Models.HotelDetail
{
    public class TboHotelDetailsResponse
    {
        public TboStatus Status { get; set; }
        public List<TboHotelDetail> HotelDetails { get; set; }
    }

    public class TboStatus
    {
        public int Code { get; set; }
        public string Description { get; set; }
    }

    public class TboHotelDetail
    {
        public long HotelCode { get; set; }
        public string Description { get; set; }
        public string HotelPolicy { get; set; }

        public List<string> HotelFacilities { get; set; }
        public List<string>? Images { get; set; }
        public Dictionary<string, string> Attractions { get; set; }
        public List<TboHotelRoom>? RoomDetails { get; set; }

    }

    public class TboHotelImage
    {
        public string Url { get; set; }
        public string Category { get; set; }
    }

    public class TboAttraction
    {
        public string AttractionName { get; set; }
        public string Distance { get; set; }
    }
    public class TboHotelRoom
    {
        public int RoomId { get; set; }

        public string RoomName { get; set; }

        public string RoomSize { get; set; }

        public string RoomDescription { get; set; }

        [JsonProperty("imageURL")]
        public List<string> ImageUrls { get; set; } = new();
    }

}

