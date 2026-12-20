using Newtonsoft.Json;

namespace WebApi.Models.HotelSearch
{
    public class TboSearchRequest
    {
        public static int ResponseTimeFor(int hotelCount) => Math.Clamp(5 + (int)Math.Ceiling(Math.Clamp(hotelCount, 0, 100) * 18m / 100m), 5, 23);
        [JsonProperty("CheckIn")]
        public string CheckIn { get; set; }

        [JsonProperty("CheckOut")]
        public string CheckOut { get; set; }

        [JsonProperty("HotelCodes")]
        public string HotelCodes { get; set; }

        [JsonProperty("GuestNationality")]
        public string GuestNationality { get; set; }

        [JsonProperty("PaxRooms")]
        public List<TboPaxRoom> PaxRooms { get; set; } = new();

        [JsonProperty("IsDetailedResponse")]
        public bool IsDetailedResponse { get; set; } = false;

        [JsonProperty("ResponseTime")]
        public int ResponseTime { get; set; } = 23;
        public TboSearchFilters Filters { get; set; } = new();
    }

}

namespace WebApi.Models.HotelSearch
{
    public class TboSearchFilters
    {
        public bool Refundable { get; set; }
        // TBO's Search sample puts NoOfRooms inside Filters. Zero asks TBO to
        // return all available rate/room offers; PaxRooms carries guest occupancy.
        public int NoOfRooms { get; set; } = 0;
        public string MealType { get; set; } = "All";
    }
}
