using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using TboApiIntegration.Models;
using WebApi.Models.HotelAPi;
using ApiConfig = WebApi.Models.HotelAPi.ApiConfig;

namespace WebApi.Services
{
    public class TokenManager
    {
        private readonly ApiClient _client;
        private readonly ApiConfig _config;
        private readonly HotelProfileStore? _profileStore;
        private readonly SemaphoreSlim _authenticationLock = new(1, 1);
        private DateTime _tokenDate;
        private string? _currentTokenMode;
        public string? TokenId { get; private set; }
        public string? TokenAgencyId { get; private set; }
        public string? TokenMemberId { get; private set; }
        public TokenManager(ApiClient client, IOptions<ApiConfig> config, HotelProfileStore? profileStore = null)
        {
            _client = client;
            _config = config.Value;
            _profileStore = profileStore;
        }
        public async Task<string> AuthenticateAsync(string? rejectedToken = null)
        {
            await _authenticationLock.WaitAsync();
            try
            {
            var config = _profileStore?.GetActiveConfig(_config) ?? _config;
            // TBO's daily token window is tracked in India time, not server local time.
            var today = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(5.5)).Date;
            if (_currentTokenMode != config.CredentialMode)
            {
                TokenId = null;
                _currentTokenMode = config.CredentialMode;
            }
            if (!string.IsNullOrWhiteSpace(TokenId) && _tokenDate == today && TokenId != rejectedToken) return TokenId;
            var payload = new
            {
                ClientId = string.IsNullOrWhiteSpace(config.ClientId) ? "ApiIntegrationNew" : config.ClientId,
                UserName = config.AgencyCredentials.UserName,
                Password = config.AgencyCredentials.Password,
                EndUserIp = config.EndUserIp,
            };
            var tokenResponse = await _client.PostAsync<TokenResponse>(config.AuthenticateUrl, payload);
            if (string.IsNullOrWhiteSpace(tokenResponse?.TokenId) || tokenResponse.Member == null)
                throw new HotelSupplierException("Hotel authentication did not return a valid token.");
            TokenId = tokenResponse.TokenId;
            TokenAgencyId = tokenResponse.Member.AgencyId.ToString();
            TokenMemberId = tokenResponse.Member.MemberId.ToString();
            _tokenDate = today;
            return TokenId;
            }
            finally { _authenticationLock.Release(); }
        }
    }
}
