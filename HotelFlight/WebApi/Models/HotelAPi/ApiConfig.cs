namespace WebApi.Models.HotelAPi
{
    public class HotelCredentials
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class ApiConfig
    {
        // Agent/Buyer B2B launch: corporate sales require a separate explicit opt-in.
        public bool CorporateBookingsEnabled { get; set; } = false;
        public HotelCredentials AgencyCredentials { get; set; } = new();
        public HotelCredentials StaticCredentials { get; set; } = new();
        // Environment label only. Static data credentials are never agency credentials.
        public string CredentialMode { get; set; } = "Live";
        // Populate server-side with the agency/TBO PANs; never accept this list from the UI.
        public string[] DisallowedHotelPans { get; set; } = Array.Empty<string>();
        public void ApplyCredentialMode()
        {
            if (!string.Equals(CredentialMode, "Live", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(CredentialMode, "Test", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Tbo:Hotel:CredentialMode must be Test or Live.");
            if (string.Equals(UserName, "TBOStaticAPITest", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Configure agency API credentials in Tbo:Hotel:AgencyCredentials. Static data credentials cannot be used for Search, PreBook or Book.");
        }
        public string ClientId { get; set; } = string.Empty;
        public string EndUserIp { get; set; } = string.Empty;
        public string UserName { get => AgencyCredentials.UserName; set => AgencyCredentials.UserName = value; }
        public string TokenAgencyId { get; set; } = string.Empty;
        public string TokenMemberId { get; set; } = string.Empty;
        public string Password { get => AgencyCredentials.Password; set => AgencyCredentials.Password = value; }
        public string AuthenticateUrl { get; set; } = string.Empty;
        public string LogoutUrl { get; set; } = string.Empty;
        public string GetAgencyBalanceUrl { get; set; } = string.Empty;
        public string CountryListUrl { get; set; } = string.Empty;
        public string CityListUrl { get; set; } = string.Empty;
        public string HotelDetailsUrl { get; set; } = string.Empty;
        // Compatibility aliases for older deployments; these are static-data-only.
        public string TestUsername { get => StaticCredentials.UserName; set => StaticCredentials.UserName = value; }
        public string TestPassword { get => StaticCredentials.Password; set => StaticCredentials.Password = value; }
        public string TboHotelCodeListUrl { get;  set; }= string.Empty;
        public string HotelCodeListUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string HotelPreBookUrl { get; set; } = "https://affiliate.tektravels.com/HotelAPI/PreBook";
        public string HotelSearchUrl { get; set; } = string.Empty;
        public string HotelBookUrl { get; set; } = "https://hotelbe.tektravels.com/hotelservice.svc/rest/book/";
        public string HotelBookingDetailUrl { get; set; } = "https://hotelbe.tektravels.com/hotelservice.svc/rest/Getbookingdetail";
        public string HotelVoucherUrl { get; set; } = "https://hotelbe.tektravels.com/hotelservice.svc/rest/GenerateVoucher";
        public string HotelCancelUrl { get; set; } = "https://hotelbe.tektravels.com/hotelservice.svc/rest/SendChangeRequest";
        public string HotelChangeRequestStatusUrl { get; set; } = "https://hotelbe.tektravels.com/hotelservice.svc/rest/GetChangeRequestStatus";
    }
    public class TekTravelConfig
    {
        public string ApiKey { get; set; } = string.Empty;
        public string HotelSearchUrl { get; set; } = string.Empty;
    }

}
