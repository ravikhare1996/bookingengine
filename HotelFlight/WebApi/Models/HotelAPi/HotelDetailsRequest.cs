using System.Text.Json.Serialization;

namespace WebApi.Models.HotelAPi
{
    public class HotelDetailsRequest
    {
        [JsonPropertyName("CheckIn")]
        public DateTime CheckIn { get; set; }

        [JsonPropertyName("CheckOut")]
        public DateTime CheckOut { get; set; }

        [JsonPropertyName("NoOfRooms")]
        public int NoOfRooms { get; set; }

        [JsonPropertyName("GuestNationality")]
        public string GuestNationality { get; set; }

        [JsonPropertyName("Rooms")]
        public List<RoomPaxInfo> Rooms { get; set; }  // ✅ ye field zaroor ho
    }

    public class RoomPaxInfo
    {
        [JsonPropertyName("Adults")]
        public int Adults { get; set; }

        [JsonPropertyName("Children")]
        public int Children { get; set; }

        [JsonPropertyName("ChildrenAges")]
        public List<int> ChildrenAges { get; set; }
    }
}
