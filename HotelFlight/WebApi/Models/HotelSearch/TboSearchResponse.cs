using Newtonsoft.Json;
using WebApi.Models.HotelDetail;

namespace WebApi.Models.HotelSearch
{
    public class TboSearchResponse
    {
        [JsonProperty("Status")]
        public TboStatus? Status { get; set; }

        [JsonProperty("HotelResult")]
        public List<TboSearchedHotel> HotelResult { get; set; } = new();
    }

}
