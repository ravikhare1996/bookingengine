using Microsoft.Extensions.Options;
using WebApi.Models.HotelAPi;
using TboApiIntegration.Models;
using ApiConfig = WebApi.Models.HotelAPi.ApiConfig;
using Newtonsoft.Json;
using System.Text;
using System.Net.Http.Headers;
using HotelAPI.Models;

namespace WebApi.Services
{
    public class HotelsClient
    {
        private readonly ApiClient _client;
        private readonly ApiConfig _config;
        private readonly HotelProfileStore? _profileStore;
        private readonly TokenManager _tokenManager;
        private ApiConfig Config => _profileStore?.GetActiveConfig(_config) ?? _config;
        public string? TokenId { get; private set; }
        public string? TokenAgencyId { get; private set; }
        public string? TokenMemberId { get; private set; }

        public HotelsClient(ApiClient client, TokenManager tokenManager, IOptions<ApiConfig> config, HotelProfileStore? profileStore = null)
        {
            _client = client;
            _tokenManager = tokenManager;
            _config = config.Value;
            _profileStore = profileStore;
        }

        public async Task<CountryListResponse> GetCountriesAsync()
        {
            var byteArray = Encoding.ASCII.GetBytes($"{Config.StaticCredentials.UserName}:{Config.StaticCredentials.Password}");
            var request = new HttpRequestMessage(HttpMethod.Get, Config.CountryListUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
            var response = await _client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var respString = await response.Content.ReadAsStringAsync();
            Console.WriteLine("CountryList Raw Response: " + respString);
            return JsonConvert.DeserializeObject<CountryListResponse>(respString)!;
        }

        public async Task<CityListResponse> GetCitiesAsync(string countryCode)
        {
            var creds = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{Config.StaticCredentials.UserName}:{Config.StaticCredentials.Password}"));
            var payload = new { CountryCode = countryCode };
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var request = new HttpRequestMessage(HttpMethod.Post, Config.CityListUrl) { Content = content };
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", creds);
            using var response = await _client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                throw new Exception($"CityList POST failed: {response.StatusCode}, Body: {err}");
            }
            var respString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<CityListResponse>(respString)!;
        }

        public async Task<HotelCodesResponse> GetHotelCodesAsync(int cityCode)
        {
            var byteArray = Encoding.ASCII.GetBytes($"{Config.StaticCredentials.UserName}:{Config.StaticCredentials.Password}");
            var url = $"{Config.HotelCodeListUrl}?CityCode={cityCode}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
            var response = await _client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var respString = await response.Content.ReadAsStringAsync();
            Console.WriteLine("HotelCodeList Raw Response: " + respString);
            var hotelCodes = JsonConvert.DeserializeObject<HotelCodesResponse>(respString);
            if (hotelCodes == null)
            {
                Console.WriteLine("Warning: Deserialized response is null!");
                return new HotelCodesResponse { HotelCodes = new List<int>() };
            }
            return hotelCodes;
        }

        private async Task<GetHotelResultResponse> GetHotelDetailsAsync(int hotelCode)
        {
            var byteArray = Encoding.ASCII.GetBytes($"{Config.StaticCredentials.UserName}:{Config.StaticCredentials.Password}");
            var payload = new
            {
                HotelCodes = hotelCode,
                Language = "EN",
                IsRoomDetailRequired = true
            };
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, Config.HotelDetailsUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
            request.Content = content;

            var response = await _client.SendAsync(request);
            var respString = await response.Content.ReadAsStringAsync();

            Console.WriteLine("HotelDetails Raw Response: " + respString);

            response.EnsureSuccessStatusCode();

            return JsonConvert.DeserializeObject<GetHotelResultResponse>(respString)!;
        }

        public async Task<string> AuthenticateAsync()
        {
            var payload = new
            {
                ClientId = Config.ClientId,
                UserName = Config.AgencyCredentials.UserName,
                Password = Config.AgencyCredentials.Password,
                EndUserIp = Config.EndUserIp,
            };
            var tokenResponse = await _client.PostAsync<TokenResponse>(Config.AuthenticateUrl, payload);
            TokenId = tokenResponse.TokenId;
            TokenAgencyId = tokenResponse.Member.AgencyId.ToString();
            TokenMemberId = tokenResponse.Member.MemberId.ToString();
            return TokenId;
        }

        public async Task<GetHotelResultResponse> SearchHotelsAsync(GetHotelResultRequest request)
        {
            var url = Config.HotelSearchUrl;
            var jsonRequest = JsonConvert.SerializeObject(request);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = content
            };

            var authString = $"{Config.AgencyCredentials.UserName}:{Config.AgencyCredentials.Password}";
            var encodedAuth = Convert.ToBase64String(Encoding.ASCII.GetBytes(authString));
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Basic", encodedAuth);
            httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await _client.SendAsync(httpRequest);
            var respString = await response.Content.ReadAsStringAsync();

            Console.WriteLine("HotelSearch Raw Response: " + respString);

            response.EnsureSuccessStatusCode();

            return JsonConvert.DeserializeObject<Models.HotelAPi.GetHotelResultResponse>(respString)!;
        }

        public async Task<GetAgencyBalanceResponse> GetAgencyBalanceAsync()
        {
            if (string.IsNullOrEmpty(_tokenManager.TokenId))
            {
                await _tokenManager.AuthenticateAsync();
            }
            var payload = new
            {
                ClientId = Config.ClientId,
                TokenId = _tokenManager.TokenId,
                EndUserIp = Config.EndUserIp
            };
            return await _client.PostAsync<GetAgencyBalanceResponse>(Config.GetAgencyBalanceUrl, payload);
        }
    }
}
