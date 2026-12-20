using System.Text.Json.Serialization;

namespace WebApi.Models.HotelAPi
{
    public class TokenResponse
    {
        public int Status { get; set; }
        public string TokenId { get; set; } = string.Empty;
        public ApiError Error { get; set; } = new ApiError();
        public MemberInfo Member { get; set; } = new MemberInfo();
    }

    public class ApiError
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }

    public class MemberInfo
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int MemberId { get; set; }
        public int AgencyId { get; set; }
        public string LoginName { get; set; } = string.Empty;
        public string LoginDetails { get; set; } = string.Empty;
        public bool isPrimaryAgent { get; set; }
    }

}

