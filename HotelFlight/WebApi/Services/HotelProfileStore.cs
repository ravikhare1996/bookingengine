using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using WebApi.Models.HotelAPi;

namespace WebApi.Services;

public sealed class HotelProfileStore
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<HotelProfileStore> _logger;
    private static ApiConfig? _cachedConfig;
    private static DateTime _cacheExpiresUtc = DateTime.MinValue;
    private static readonly object _syncLock = new();

    public HotelProfileStore(IConfiguration configuration, ILogger<HotelProfileStore> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public static void InvalidateCache()
    {
        lock (_syncLock)
        {
            _cachedConfig = null;
            _cacheExpiresUtc = DateTime.MinValue;
        }
    }

    public ApiConfig GetActiveConfig(ApiConfig? fallback = null)
    {
        lock (_syncLock)
        {
            if (_cachedConfig != null && DateTime.UtcNow < _cacheExpiresUtc)
            {
                return _cachedConfig;
            }
        }

        try
        {
            var connStr = _configuration.GetConnectionString("ConnStr");
            if (string.IsNullOrWhiteSpace(connStr))
            {
                return fallback ?? new ApiConfig();
            }

            using var connection = new SqlConnection(connStr);
            connection.Open();

            using var command = new SqlCommand(@"
                SELECT TOP 1 Id, Environment, Version, OptionsJson, AgencyPasswordProtected, StaticPasswordProtected, PasswordSecretName, IsEnabled
                FROM dbo.HotelSupplierProfiles
                WHERE IsEnabled = 1
                ORDER BY Id ASC", connection);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var env = reader.GetString(reader.GetOrdinal("Environment"));
                var optionsJson = reader.GetString(reader.GetOrdinal("OptionsJson"));

                var config = ParseConfig(env, optionsJson, fallback);
                lock (_syncLock)
                {
                    _cachedConfig = config;
                    _cacheExpiresUtc = DateTime.UtcNow.AddSeconds(15);
                }
                return config;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load active hotel supplier profile from database; using fallback configuration.");
        }

        return fallback ?? new ApiConfig();
    }

    public static ApiConfig ParseConfig(string environment, string optionsJson, ApiConfig? fallback = null)
    {
        var config = fallback != null ? CloneConfig(fallback) : new ApiConfig();
        config.CredentialMode = environment;

        if (string.IsNullOrWhiteSpace(optionsJson)) return config;

        var json = JObject.Parse(optionsJson);

        config.ClientId = json.Value<string>("ClientId") ?? config.ClientId;
        config.EndUserIp = json.Value<string>("EndUserIp") ?? config.EndUserIp;

        var agencyUser = json.Value<string>("AgencyUserName");
        if (!string.IsNullOrWhiteSpace(agencyUser)) config.AgencyCredentials.UserName = agencyUser;

        var agencyPass = json.Value<string>("AgencyPassword");
        if (!string.IsNullOrWhiteSpace(agencyPass)) config.AgencyCredentials.Password = agencyPass;

        var staticUser = json.Value<string>("StaticUserName");
        if (!string.IsNullOrWhiteSpace(staticUser)) config.StaticCredentials.UserName = staticUser;

        var staticPass = json.Value<string>("StaticPassword");
        if (!string.IsNullOrWhiteSpace(staticPass)) config.StaticCredentials.Password = staticPass;

        config.AuthenticateUrl = json.Value<string>("AuthenticateUrl") ?? config.AuthenticateUrl;
        config.LogoutUrl = json.Value<string>("LogoutUrl") ?? config.LogoutUrl;
        config.GetAgencyBalanceUrl = json.Value<string>("GetAgencyBalanceUrl") ?? config.GetAgencyBalanceUrl;

        config.HotelSearchUrl = json.Value<string>("HotelSearchUrl") ?? config.HotelSearchUrl;
        config.HotelPreBookUrl = json.Value<string>("HotelPreBookUrl") ?? config.HotelPreBookUrl;
        config.HotelBookUrl = json.Value<string>("HotelBookUrl") ?? config.HotelBookUrl;
        config.HotelBookingDetailUrl = json.Value<string>("HotelBookingDetailUrl") ?? config.HotelBookingDetailUrl;
        config.HotelVoucherUrl = json.Value<string>("HotelVoucherUrl") ?? config.HotelVoucherUrl;
        config.HotelCancelUrl = json.Value<string>("HotelCancelUrl") ?? config.HotelCancelUrl;
        config.HotelChangeRequestStatusUrl = json.Value<string>("HotelChangeRequestStatusUrl") ?? config.HotelChangeRequestStatusUrl;

        config.CountryListUrl = json.Value<string>("CountryListUrl") ?? config.CountryListUrl;
        config.CityListUrl = json.Value<string>("CityListUrl") ?? config.CityListUrl;
        config.TboHotelCodeListUrl = json.Value<string>("TboHotelCodeListUrl") ?? config.TboHotelCodeListUrl;
        config.HotelDetailsUrl = json.Value<string>("HotelDetailsUrl") ?? config.HotelDetailsUrl;

        config.ApplyCredentialMode();
        return config;
    }

    private static ApiConfig CloneConfig(ApiConfig source)
    {
        return new ApiConfig
        {
            ClientId = source.ClientId,
            EndUserIp = source.EndUserIp,
            CredentialMode = source.CredentialMode,
            AgencyCredentials = new HotelCredentials { UserName = source.AgencyCredentials.UserName, Password = source.AgencyCredentials.Password },
            StaticCredentials = new HotelCredentials { UserName = source.StaticCredentials.UserName, Password = source.StaticCredentials.Password },
            AuthenticateUrl = source.AuthenticateUrl,
            LogoutUrl = source.LogoutUrl,
            GetAgencyBalanceUrl = source.GetAgencyBalanceUrl,
            HotelSearchUrl = source.HotelSearchUrl,
            HotelPreBookUrl = source.HotelPreBookUrl,
            HotelBookUrl = source.HotelBookUrl,
            HotelBookingDetailUrl = source.HotelBookingDetailUrl,
            HotelVoucherUrl = source.HotelVoucherUrl,
            HotelCancelUrl = source.HotelCancelUrl,
            HotelChangeRequestStatusUrl = source.HotelChangeRequestStatusUrl,
            CountryListUrl = source.CountryListUrl,
            CityListUrl = source.CityListUrl,
            TboHotelCodeListUrl = source.TboHotelCodeListUrl,
            HotelDetailsUrl = source.HotelDetailsUrl,
            DisallowedHotelPans = source.DisallowedHotelPans
        };
    }
}

public class HotelDatabaseOptionsConfigurator : IPostConfigureOptions<ApiConfig>
{
    private readonly HotelProfileStore _store;

    public HotelDatabaseOptionsConfigurator(HotelProfileStore store)
    {
        _store = store;
    }

    public void PostConfigure(string? name, ApiConfig options)
    {
        var active = _store.GetActiveConfig(options);
        options.ClientId = active.ClientId;
        options.EndUserIp = active.EndUserIp;
        options.CredentialMode = active.CredentialMode;
        options.AgencyCredentials.UserName = active.AgencyCredentials.UserName;
        options.AgencyCredentials.Password = active.AgencyCredentials.Password;
        options.StaticCredentials.UserName = active.StaticCredentials.UserName;
        options.StaticCredentials.Password = active.StaticCredentials.Password;
        options.AuthenticateUrl = active.AuthenticateUrl;
        options.LogoutUrl = active.LogoutUrl;
        options.GetAgencyBalanceUrl = active.GetAgencyBalanceUrl;
        options.HotelSearchUrl = active.HotelSearchUrl;
        options.HotelPreBookUrl = active.HotelPreBookUrl;
        options.HotelBookUrl = active.HotelBookUrl;
        options.HotelBookingDetailUrl = active.HotelBookingDetailUrl;
        options.HotelVoucherUrl = active.HotelVoucherUrl;
        options.HotelCancelUrl = active.HotelCancelUrl;
        options.HotelChangeRequestStatusUrl = active.HotelChangeRequestStatusUrl;
        options.CountryListUrl = active.CountryListUrl;
        options.CityListUrl = active.CityListUrl;
        options.TboHotelCodeListUrl = active.TboHotelCodeListUrl;
        options.HotelDetailsUrl = active.HotelDetailsUrl;
    }
}
