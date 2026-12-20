using Newtonsoft.Json;

namespace WebApi.Models.HotelSearch
{
    public class TboHotelSearchResult
    {
        [JsonProperty("Hotels")]
        public List<TboSearchedHotel> Hotels { get; set; } = new();
    }

}
