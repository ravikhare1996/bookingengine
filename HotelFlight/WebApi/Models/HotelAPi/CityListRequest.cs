using System.Text.Json.Serialization;

namespace WebApi.Models.HotelAPi
{
  
    public class CityListRequest 
    { 
        [JsonPropertyName("CountryCode")] public string CountryCode { get; set; } = string.Empty; 
    } 
}