using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using System.Data;
using WebApi.Models.FlightAPI;
using WebApi.Models.HotelAPi;

namespace WebApi.DAL.FlightAPI;

public sealed class GetFlightDal
{
    private readonly string _connectionString;
    private readonly IMemoryCache _cache;

    public GetFlightDal(IConfiguration configuration, IMemoryCache cache)
    {
        _connectionString = configuration.GetConnectionString("ConnStr")
            ?? throw new InvalidOperationException("Connection string 'ConnStr' is not configured.");
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
    }

    public async Task<List<GetFlightSearchEntity>> GetFlightFromCitiesAsync(
        string term,
        string? code,
        CancellationToken cancellationToken = default)
    {
        var result = new List<GetFlightSearchEntity>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("GetFlightFromCities", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@SearchTerm", SqlDbType.NVarChar, 100).Value =
            (object?)term ?? DBNull.Value;
        command.Parameters.Add("@CityCode", SqlDbType.NVarChar, 10).Value =
            string.IsNullOrWhiteSpace(code) ? DBNull.Value : code.Trim();

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new GetFlightSearchEntity
            {
                FlightFrom = ReadString(reader, "DisplayText"),
                City_Code = ReadString(reader, "CityCode")
            });
        }

        var query = term?.Trim() ?? string.Empty;
        return result
            .OrderBy(item => string.Equals(item.City_Code, code?.Trim(), StringComparison.OrdinalIgnoreCase) ? 0
                : string.Equals(item.City_Code, query, StringComparison.OrdinalIgnoreCase) ? 1
                : item.City_Code?.StartsWith(query, StringComparison.OrdinalIgnoreCase) == true ? 2 : 3)
            .ThenBy(item => item.FlightFrom, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<List<GetFlightSearchEntity>> GetCountriesAsync(
        string? searchText,
        CancellationToken cancellationToken = default)
    {
        var result = new List<GetFlightSearchEntity>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(@"
            SELECT DISTINCT COUNTRYCODE, COUNTRYNAME
            FROM AirportDetailsFlights
            WHERE COUNTRYCODE IS NOT NULL
              AND (
                    COUNTRYNAME LIKE '%' + @search + '%'
                 OR COUNTRYCODE LIKE '%' + @search + '%'
              )
            ORDER BY COUNTRYNAME", connection);
        command.Parameters.Add("@search", SqlDbType.NVarChar, 100).Value = searchText ?? string.Empty;

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new GetFlightSearchEntity
            {
                CountryCode = ReadString(reader, "COUNTRYCODE"),
                CountryName = ReadString(reader, "COUNTRYNAME")
            });
        }

        return result;
    }

    public async Task<List<HotelCountryMaster>> GetAllHotelCountriesAsync(
        CancellationToken cancellationToken = default)
    {
        const string cacheKey = "flight-hotel-countries";
        if (_cache.TryGetValue(cacheKey, out List<HotelCountryMaster>? cached) && cached != null)
            return cached;

        var result = new List<HotelCountryMaster>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(@"
            SELECT Id, CountryCode, CountryName
            FROM HotelCountryMaster
            ORDER BY CountryName", connection);

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new HotelCountryMaster
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                CountryCode = ReadString(reader, "CountryCode"),
                CountryName = ReadString(reader, "CountryName")
            });
        }

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(30));
        return result;
    }

    public async Task<List<HotelCountryMaster>> SearchHotelCountriesAsync(
        string searchText,
        CancellationToken cancellationToken = default)
    {
        var result = new List<HotelCountryMaster>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(@"
            SELECT Id, CountryCode, CountryName
            FROM HotelCountryMaster
            WHERE CountryName LIKE '%' + @Search + '%'
               OR CountryCode LIKE '%' + @Search + '%'
            ORDER BY CountryName", connection);
        command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = searchText;

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new HotelCountryMaster
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                CountryCode = ReadString(reader, "CountryCode"),
                CountryName = ReadString(reader, "CountryName")
            });
        }

        return result;
    }

    public async Task<List<GetFlightSearchEntity>> GetCitiesByCountryAsync(
        string countryCode,
        CancellationToken cancellationToken = default)
    {
        var normalizedCountryCode = countryCode.Trim().ToUpperInvariant();
        var cacheKey = $"flight-cities:{normalizedCountryCode}";
        if (_cache.TryGetValue(cacheKey, out List<GetFlightSearchEntity>? cached) && cached != null)
            return cached;

        var result = new List<GetFlightSearchEntity>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(@"
            SELECT DISTINCT CITYCODE, CITYNAME
            FROM AirportDetailsFlights
            WHERE COUNTRYCODE = @CountryCode
            ORDER BY CITYNAME", connection);
        command.Parameters.Add("@CountryCode", SqlDbType.NVarChar, 10).Value = normalizedCountryCode;

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new GetFlightSearchEntity
            {
                CityCode = ReadString(reader, "CITYCODE"),
                CityName = ReadString(reader, "CITYNAME")
            });
        }

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(30));
        return result;
    }

    private static string? ReadString(SqlDataReader reader, string column)
    {
        return reader[column] == DBNull.Value ? null : reader[column]?.ToString();
    }
}
