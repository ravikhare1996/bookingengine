using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace WebApi.Services;

public class SupplierEnvironmentStatus
{
    public string FlightEnvironment { get; set; } = "Test";
    public string HotelEnvironment { get; set; } = "Test";

    public bool IsFlightLive => string.Equals(FlightEnvironment, "Live", StringComparison.OrdinalIgnoreCase);
    public bool IsHotelLive => string.Equals(HotelEnvironment, "Live", StringComparison.OrdinalIgnoreCase);
    public bool IsAllLive => IsFlightLive && IsHotelLive;
    public bool IsAllTest => !IsFlightLive && !IsHotelLive;
}

public class SupplierEnvironmentService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SupplierEnvironmentService>? _logger;
    private static readonly object _syncLock = new();
    private static SupplierEnvironmentStatus? _cachedStatus;
    private static DateTime _cacheExpiresUtc = DateTime.MinValue;

    public SupplierEnvironmentService(IConfiguration configuration, ILogger<SupplierEnvironmentService>? logger = null)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public static void InvalidateCache()
    {
        lock (_syncLock)
        {
            _cachedStatus = null;
            _cacheExpiresUtc = DateTime.MinValue;
        }
    }

    public SupplierEnvironmentStatus GetStatus()
    {
        lock (_syncLock)
        {
            if (_cachedStatus != null && DateTime.UtcNow < _cacheExpiresUtc)
            {
                return _cachedStatus;
            }
        }

        string flightEnv = "Test";
        string hotelEnv = "Test";

        try
        {
            var connStr = _configuration.GetConnectionString("ConnStr")
                ?? _configuration["ConnectionStrings:ConnStr"]
                ?? _configuration["AppSettings:ConnStr"];

            if (!string.IsNullOrWhiteSpace(connStr))
            {
                using var connection = new SqlConnection(connStr);
                connection.Open();

                using var flightCmd = new SqlCommand("SELECT TOP 1 Environment FROM dbo.FlightSupplierProfiles WHERE IsEnabled = 1 ORDER BY Id ASC", connection);
                var fVal = flightCmd.ExecuteScalar();
                if (fVal != null && fVal != DBNull.Value && !string.IsNullOrWhiteSpace(fVal.ToString()))
                {
                    flightEnv = fVal.ToString()!.Trim();
                }

                using var hotelCmd = new SqlCommand("SELECT TOP 1 Environment FROM dbo.HotelSupplierProfiles WHERE IsEnabled = 1 ORDER BY Id ASC", connection);
                var hVal = hotelCmd.ExecuteScalar();
                if (hVal != null && hVal != DBNull.Value && !string.IsNullOrWhiteSpace(hVal.ToString()))
                {
                    hotelEnv = hVal.ToString()!.Trim();
                }
            }
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Could not query active supplier profiles from database; falling back to Test.");
        }

        var status = new SupplierEnvironmentStatus
        {
            FlightEnvironment = flightEnv,
            HotelEnvironment = hotelEnv
        };

        lock (_syncLock)
        {
            _cachedStatus = status;
            _cacheExpiresUtc = DateTime.UtcNow.AddSeconds(15);
        }

        return status;
    }
}
