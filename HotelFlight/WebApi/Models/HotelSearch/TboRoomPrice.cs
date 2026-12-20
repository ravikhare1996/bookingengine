using Newtonsoft.Json;

namespace WebApi.Models.HotelSearch
{
    public class TboRoomPrice
    {
        [JsonProperty("Currency")]
        public string Currency { get; set; }

        [JsonProperty("TotalPrice")]
        public decimal TotalPrice { get; set; }

        [JsonProperty("PricePerNight")]
        public decimal? PricePerNight { get; set; }
    }

}
