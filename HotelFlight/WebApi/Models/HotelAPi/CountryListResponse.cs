using System.Text.Json.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace WebApi.Models.HotelAPi
{
   
        public class CountryItem { [JsonPropertyName("Code")] public string? Code { get; set; } [JsonPropertyName("Name")] public string? Name { get; set; } }
        public class CountryListResponse {  [JsonPropertyName("CountryList")] public List<CountryItem>? CountryList { get; set; } }

    
}