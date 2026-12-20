using Newtonsoft.Json;

namespace WebApi.Models.HotelSearch
{
    public class TboSearchedHotel
    {
        [JsonProperty("HotelCode")]
        public long HotelCode { get; set; }

        //Currency
        [JsonProperty("Currency")]
        public string? Currency { get; set; }

        [JsonProperty("Rooms")]
        public List<TboRoom> Rooms { get; set; } = new();
    }

}
