using System.Globalization;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Extensions.Caching.Memory;
using WebApi.Models.HotelDetail;
using WebApi.Models.HotelSearch;

namespace WebApi.Repositories;

public interface IHotelSearchRepository
{
    Task<List<HotelSearchResultDto>> GetCandidatesAsync(HotelSearchRequest request, CancellationToken cancellationToken = default);
    Task<List<LocationSearchResultDto>> SearchAsync(LocationSearchRequest request);
}

public class HotelSearchRepository : IHotelSearchRepository
{
    private readonly string _connectionString;
    private readonly IMemoryCache? _cache;
    public HotelSearchRepository(IConfiguration configuration, IMemoryCache? cache = null)
    {
        _connectionString = configuration.GetConnectionString("ConnStr")!;
        _cache = cache;
    }

    public async Task<List<HotelSearchResultDto>> GetCandidatesAsync(HotelSearchRequest request, CancellationToken cancellationToken = default)
    {
        var selectedCodes = request.HotelCodes.Distinct().ToArray();
        var cacheKey = $"sql-candidates:{request.CityId}";
        if (selectedCodes.Length == 0 && _cache != null && _cache.TryGetValue(cacheKey, out List<HotelSearchResultDto>? cached) && cached != null)
        {
            return CloneList(cached);
        }
        var sql = @"
SELECT h.HotelCode, h.HotelName, h.Address, h.HotelRating, h.Latitude, h.Longitude,
       c.CityName, COALESCE(co.CountryCode,h.CountryCode) AS CountryCode,
       COALESCE(co.CountryName,h.CountryName) AS CountryName,
       CAST(NULL AS nvarchar(max)) AS ThumbnailImage
FROM HMS.Hotels h
JOIN HMS.Cities c ON c.City_Id = h.City_ID
LEFT JOIN HMS.Countries co ON co.CountryCode = c.CountryId
WHERE h.City_ID = @CityId
ORDER BY CASE WHEN h.HotelRating IS NULL THEN 0 ELSE h.HotelRating END DESC, h.HotelCode;
SELECT f.HotelCode, f.FacilityName FROM HMS.HotelFacilities f JOIN HMS.Hotels h ON h.HotelCode=f.HotelCode WHERE h.City_ID=@CityId;
WITH RankedImages AS (
    SELECT i.HotelCode, i.ImageUrl,
           ROW_NUMBER() OVER (PARTITION BY i.HotelCode ORDER BY i.SortOrder, i.Id) as rn
    FROM HMS.HotelImages i
    JOIN HMS.Hotels h ON h.HotelCode = i.HotelCode
    WHERE h.City_ID = @CityId
)
SELECT HotelCode, ImageUrl FROM RankedImages WHERE rn <= 3;";
        // Apply explicit hotel selection before loading city-wide rooms/images.
        // Keep city scoping and bind every hotel code as a parameter.
        if (selectedCodes.Length is > 0 and <= 2000)
        {
            var filter = " AND h.HotelCode IN (" + string.Join(",", selectedCodes.Select((_, i) => "@hotelCode" + i)) + ")";
            sql = sql.Replace("h.City_ID = @CityId", "h.City_ID = @CityId" + filter, StringComparison.Ordinal)
                .Replace("h.City_ID=@CityId", "h.City_ID=@CityId" + filter, StringComparison.Ordinal);
        }
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@CityId", SqlDbType.Int).Value = request.CityId;
        if (selectedCodes.Length is > 0 and <= 2000)
            for (var i = 0; i < selectedCodes.Length; i++)
                cmd.Parameters.Add("@hotelCode" + i, SqlDbType.BigInt).Value = selectedCodes[i];
        cmd.Parameters.Add("@MinStar", SqlDbType.Int).Value = (object?)request.MinStarRating ?? DBNull.Value;
        cmd.Parameters.Add("@MaxStar", SqlDbType.Int).Value = (object?)request.MaxStarRating ?? DBNull.Value;
        await conn.OpenAsync(cancellationToken);
        using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        var hotels = new List<HotelSearchResultDto>();
        while (await reader.ReadAsync(cancellationToken))
            hotels.Add(new HotelSearchResultDto
            {
                HotelCode = Convert.ToInt64(reader["HotelCode"]),
                HotelName = reader["HotelName"].ToString(),
                Address = reader["Address"].ToString(),
                HotelRating = reader["HotelRating"] is DBNull ? null : Convert.ToInt32(reader["HotelRating"]),
                CityName = reader["CityName"].ToString(),
                CountryCode = reader["CountryCode"].ToString(),
                CountryName = reader["CountryName"].ToString(),
                HotelCountryName = reader["CountryName"].ToString(),
                Latitude = ParseCoordinate(reader["Latitude"]),
                Longitude = ParseCoordinate(reader["Longitude"]),
                ThumbnailImage = reader["ThumbnailImage"] is DBNull ? null : reader["ThumbnailImage"].ToString()
            });
        var byCode = hotels.ToDictionary(h => h.HotelCode);
        await reader.NextResultAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            if (byCode.TryGetValue(Convert.ToInt64(reader["HotelCode"]), out var hotel) && reader["FacilityName"] is not DBNull)
            {
                var name = reader["FacilityName"].ToString()!;
                hotel.Facilities.Add(name);
                hotel.Amenities.Add(new HotelAmenity(name.Trim().ToLowerInvariant(), name));
            }
        await reader.NextResultAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            if (byCode.TryGetValue(Convert.ToInt64(reader["HotelCode"]), out var hotel) && reader["ImageUrl"] is not DBNull)
            {
                var imageUrl = reader["ImageUrl"].ToString()!;
                hotel.ThumbnailImage ??= imageUrl;
                hotel.Images.Add(new HotelImage(imageUrl));
            }
        if (selectedCodes.Length == 0 && _cache != null && hotels.Count > 0)
        {
            _cache.Set(cacheKey, hotels, TimeSpan.FromMinutes(30));
            return CloneList(hotels);
        }
        return hotels;
    }

    private static List<HotelSearchResultDto> CloneList(List<HotelSearchResultDto> source)
    {
        var list = new List<HotelSearchResultDto>(source.Count);
        for (var i = 0; i < source.Count; i++)
        {
            var h = source[i];
            list.Add(new HotelSearchResultDto
            {
                HotelCode = h.HotelCode,
                HotelName = h.HotelName,
                Address = h.Address,
                HotelRating = h.HotelRating,
                CityName = h.CityName,
                CountryCode = h.CountryCode,
                CountryName = h.CountryName,
                HotelCountryName = h.HotelCountryName,
                Latitude = h.Latitude,
                Longitude = h.Longitude,
                ThumbnailImage = h.ThumbnailImage,
                Images = new List<HotelImage>(h.Images),
                Facilities = new List<string>(h.Facilities),
                Amenities = new List<HotelAmenity>(h.Amenities)
            });
        }
        return list;
    }

    private static decimal? ParseCoordinate(object value) =>
        decimal.TryParse(value.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;

    public async Task<List<LocationSearchResultDto>> SearchAsync(LocationSearchRequest request)
    {
        const string sql = @"
SELECT c.City_Id AS CityId, c.CityName, COALESCE(co.CountryName,'') AS CountryName,
       COALESCE(co.CountryCode,c.CountryId) AS CountryCode,
       CONCAT(c.CityName, ', ', COALESCE(co.CountryName,c.CountryId), ' (', hc.HotelCount, ' hotels)') AS DisplayText,
       hc.HotelCount
FROM HMS.Cities c
LEFT JOIN HMS.Countries co ON c.CountryId = co.CountryCode
CROSS APPLY (SELECT COUNT(*) AS HotelCount FROM HMS.Hotels h WHERE h.City_ID = c.City_Id) hc
WHERE (@CountryCode IS NULL OR c.CountryId = @CountryCode)
  AND hc.HotelCount > 0
  AND (c.CityName LIKE '%' + @Term + '%' OR co.CountryName LIKE '%' + @Term + '%')
ORDER BY c.CityName, c.City_Id
OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Term", SqlDbType.NVarChar, 100).Value = request.SearchText;
        cmd.Parameters.Add("@CountryCode", SqlDbType.NVarChar, 2).Value = (object?)request.CountryCode ?? DBNull.Value;
        cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = (request.Page - 1) * request.PageSize;
        cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = request.PageSize;
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        var results = new List<LocationSearchResultDto>();
        while (await reader.ReadAsync())
            results.Add(new LocationSearchResultDto
            {
                CityId = Convert.ToInt32(reader["CityId"]), CityName = reader["CityName"].ToString()!,
                CountryName = reader["CountryName"].ToString()!, CountryCode = reader["CountryCode"].ToString()!,
                DisplayText = reader["DisplayText"].ToString()!, HotelCount = Convert.ToInt32(reader["HotelCount"])
            });
        return results;
    }
}
