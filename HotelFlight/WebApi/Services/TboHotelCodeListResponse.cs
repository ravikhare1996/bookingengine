using System.Collections.Generic;
using Newtonsoft.Json;
using WebApi.Models.HotelAPi;

namespace HotelAPI.Models
{
    public class HotelCodesResponse
    {
        [JsonProperty("HotelCodes")]
        public List<int> HotelCodes { get; set; }
    }

    public class TboHotelCodesResponse
    {
        public Status Status { get; set; }

        [JsonProperty("Hotels")]
        public List<HotelItem> Hotels { get; set; }
    }

}
