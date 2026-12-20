using System.Text.Json.Serialization;

namespace WebApi.Models.HotelAPi
{
    public class GetAgencyBalanceRequest
    {
        
            [JsonPropertyName("ClientId")] public string ClientId { get; set; } = "ApiIntegrationNew";
            [JsonPropertyName("TokenAgencyId")] public string TokenAgencyId { get; set; } = string.Empty;
            [JsonPropertyName("TokenMemberId")] public string TokenMemberId { get; set; } = string.Empty;
            [JsonPropertyName("EndUserIp")] public string EndUserIp { get; set; } = "127.0.0.1";
            [JsonPropertyName("TokenId")] public string TokenId { get; set; } = string.Empty;
        
    }
}

