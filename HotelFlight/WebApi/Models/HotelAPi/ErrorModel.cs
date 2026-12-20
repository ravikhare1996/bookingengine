using System.Text.Json.Serialization;

namespace WebApi.Models.HotelAPi
{
    public class ErrorModel
    {
        [JsonPropertyName("ErrorCode")] public int ErrorCode { get; set; }
        [JsonPropertyName("ErrorMessage")] public string? ErrorMessage { get; set; }
    }
}
namespace TboApiIntegration.Models
{
    public class ErrorModel
    {
        [JsonPropertyName("ErrorCode")] public int ErrorCode { get; set; }
        [JsonPropertyName("ErrorMessage")] public string? ErrorMessage { get; set; }
    }
}