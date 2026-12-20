using Newtonsoft.Json;

namespace WebApi.Models.HotelSearch
{
    public class TboPaxRoom
    {
        [JsonProperty("Adults")]
        public int Adults { get; set; }

        [JsonProperty("Children")]
        public int Children { get; set; }

        [JsonProperty("ChildrenAges")]
        public List<int> ChildrenAges { get; set; } = new();
    }

}
