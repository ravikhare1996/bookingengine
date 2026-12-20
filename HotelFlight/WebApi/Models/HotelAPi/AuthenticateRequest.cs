using Newtonsoft.Json;

namespace WebApi.Models.HotelAPi
{
    // ===============================================
    //           AUTHENTICATE REQUEST
    // ===============================================

    public class AuthenticateRequest
    {
        [JsonProperty("ClientId")]
        public string ClientId { get; set; }

        [JsonProperty("UserName")]
        public string UserName { get; set; }

        [JsonProperty("Password")]
        public string Password { get; set; }

        [JsonProperty("EndUserIp")]
        public string EndUserIp { get; set; }
    }
}
