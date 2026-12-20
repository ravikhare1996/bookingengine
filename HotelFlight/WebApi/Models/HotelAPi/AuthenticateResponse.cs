using Newtonsoft.Json;

namespace WebApi.Models.HotelAPi
{
    // ===============================================
    //           AUTHENTICATE RESPONSE
    // ===============================================

    public class AuthenticateResponse
    {
        [JsonProperty("Status")]
        public int Status { get; set; }
        [JsonProperty("TokenId")]
        public string TokenId { get; set; }
        [JsonProperty("Error")]
        public ErrorDetails Error { get; set; }
        [JsonProperty("Member")]
        public Member Member { get; set; }
    }

    public class Member
    {
        [JsonProperty("FirstName")]
        public string FirstName { get; set; }

        [JsonProperty("LastName")]
        public string LastName { get; set; }

        [JsonProperty("Email")]
        public string Email { get; set; }

        [JsonProperty("MemberId")]
        public int MemberId { get; set; }

        [JsonProperty("AgencyId")]
        public int AgencyId { get; set; }

        [JsonProperty("LoginName")]
        public string LoginName { get; set; }

        [JsonProperty("LoginDetails")]
        public string LoginDetails { get; set; }

        [JsonProperty("isPrimaryAgent")]
        public bool IsPrimaryAgent { get; set; }
    }

    public class ErrorDetails
    {
        [JsonProperty("ErrorCode")]
        public int ErrorCode { get; set; }

        [JsonProperty("ErrorMessage")]
        public string ErrorMessage { get; set; }
    }
}