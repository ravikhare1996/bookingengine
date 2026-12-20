using WebApi.Models.HotelAPi;
namespace WebApi.Services;

public sealed class HotelSyncReports(HotelReportDb db)
{
    // One row per hotel; never join image/room child rows directly into aggregates.
    public const string Rows = """
WITH H AS (
 SELECT h.HotelCode,h.HotelName,h.City_ID CityId,c.CityName,c.CountryId CountryCode,h.UpdatedOn,
 CAST(CASE WHEN h.Detail_Updated=1 THEN 1 ELSE 0 END AS int) Complete,
 s.DetailStatus,s.ImageStatus,s.LastAttemptUtc,s.LastSuccessUtc,s.AttemptCount,s.LastErrorCode,
 s.LastErrorMessage,s.NextRetryUtc,s.ConsecutiveFailures,
 (SELECT COUNT(*) FROM HMS.HotelImages i WHERE i.HotelCode=h.HotelCode AND NULLIF(LTRIM(RTRIM(i.ImageUrl)),'') IS NOT NULL) ImageCount,
 CAST(CASE WHEN s.LastSuccessUtc < DATEADD(day,-15,SYSUTCDATETIME()) THEN 1 ELSE 0 END AS int) Stale,
 CAST(CASE WHEN s.ConsecutiveFailures>=3 THEN 0 WHEN s.NextRetryUtc>SYSUTCDATETIME() THEN 0 ELSE 1 END AS bit) RetryEligible
 FROM HMS.Hotels h LEFT JOIN HMS.Cities c ON c.City_Id=h.City_ID
 LEFT JOIN HMS.HotelSyncState s ON s.HotelCode=h.HotelCode
)
""";
    public static string Predicate(string? status) => status switch
    {
        null or "" => "1=1",
        "detailsPending" or "pendingDetails" => "Complete=0",
        "imagesMissing" or "missingImages" => "ImageCount=0",
        "failed" => "(DetailStatus='failed' OR ImageStatus='failed')",
        "failedDetails" => "DetailStatus='failed'",
        "stale" or "staleDetails" => "Stale=1",
        _ => throw new ArgumentException("Unsupported status/mode.")
    };
    public async Task<object> Hotels(HotelSyncQuery q, CancellationToken ct)
    {
        var sort = q.Sort switch { "hotelCode" => "HotelCode", "-hotelCode" => "HotelCode DESC", "hotelName" => "HotelName,HotelCode", "-hotelName" => "HotelName DESC,HotelCode", "lastAttemptUtc" => "LastAttemptUtc,HotelCode", "-lastAttemptUtc" => "LastAttemptUtc DESC,HotelCode", _ => throw new ArgumentException("Unsupported sort.") };
        var where = $" WHERE {Predicate(q.Status)} AND (@city IS NULL OR CityId=@city) AND (@code IS NULL OR HotelCode=@code) AND (@name IS NULL OR HotelName LIKE '%'+@name+'%') AND (@search IS NULL OR HotelName LIKE '%'+@search+'%' OR CONVERT(varchar(30),HotelCode)=@search)";
        (string, object?)[] args = [("@city",q.CityId),("@code",q.HotelCode),("@name",q.HotelName),("@search",q.Search),("@offset",(q.Page-1)*q.PageSize),("@take",q.PageSize)];
        var count = await db.Query(Rows+"SELECT COUNT(*) totalCount FROM H"+where,ct,args);
        var items = await db.Query(Rows+"""
SELECT HotelCode hotelCode,HotelName hotelName,CityId cityId,
COALESCE(DetailStatus,CASE WHEN Complete=1 THEN 'complete' ELSE 'pending' END) detailStatus,
COALESCE(ImageStatus,CASE WHEN ImageCount>0 THEN 'available' END) imageStatus,
ImageCount imageCount,LastAttemptUtc lastAttemptUtc,LastSuccessUtc lastSuccessUtc,AttemptCount attemptCount,
LastErrorCode lastErrorCode,CASE WHEN LastErrorCode IS NOT NULL THEN 'Sync failed; retry later or contact administrator.' END lastErrorMessage,
NextRetryUtc nextRetryUtc,RetryEligible retryEligible
FROM H
"""+where+$" ORDER BY {sort} OFFSET @offset ROWS FETCH NEXT @take ROWS ONLY",ct,args);
        var total = Convert.ToInt32(count[0]["totalCount"]);
        return new { items,totalCount=total,q.Page,q.PageSize,hasMore=(long)q.Page*q.PageSize<total };
    }
    public async Task<List<Dictionary<string,object?>>> Cities(MasterSyncReportRequest q, CancellationToken ct)
    {
        if (q.CityIds != null && q.CityIds.Count > 0)
        {
            if (q.CityIds.Count > 2000 || q.CityIds.Any(x => x <= 0))
                throw new ArgumentException("Provide valid positive city IDs.");
        }
        var cityList = (q.CityIds != null && q.CityIds.Count > 0)
            ? string.Join(',', q.CityIds.Distinct())
            : "";
        return await db.Query(Rows+"""
SELECT c.City_Id cityId,c.CityName cityName,c.CountryId countryCode,COUNT(H.HotelCode) hotelCount,
COALESCE(SUM(H.Complete),0) detailsSynced,
COUNT(H.HotelCode)-COALESCE(SUM(H.Complete),0) detailsPending,
COALESCE(SUM(CASE WHEN H.ImageCount>0 THEN 1 ELSE 0 END),0) hotelsWithImages,
COALESCE(SUM(CASE WHEN H.ImageCount=0 THEN 1 ELSE 0 END),0) hotelsWithoutImages,
MAX(H.UpdatedOn) lastHotelMasterUpdatedUtc,
CASE WHEN COUNT(H.AttemptCount)>0 THEN SUM(CASE WHEN H.DetailStatus='failed' THEN 1 ELSE 0 END) END detailsFailed,
CASE WHEN COUNT(H.LastSuccessUtc)>0 THEN SUM(H.Stale) END staleDetails,
SUM(CASE WHEN H.RetryEligible=1 AND (H.Complete=0 OR H.ImageStatus='failed' OR H.Stale=1) THEN 1 ELSE 0 END) retryEligibleHotels,
MAX(H.LastAttemptUtc) lastAttemptUtc,MAX(H.LastSuccessUtc) lastSuccessUtc,
CAST(100.0*SUM(H.Complete)/NULLIF(COUNT(H.HotelCode),0) AS decimal(6,2)) detailsCoveragePercent,
CAST(100.0*SUM(CASE WHEN H.ImageCount>0 THEN 1 ELSE 0 END)/NULLIF(COUNT(H.HotelCode),0) AS decimal(6,2)) imageCoveragePercent,
CASE WHEN COUNT(H.ImageStatus)>0 THEN SUM(CASE WHEN H.ImageStatus='notRequested' THEN 1 ELSE 0 END) END imagesNotRequested,
CASE WHEN COUNT(H.ImageStatus)>0 THEN SUM(CASE WHEN H.ImageStatus='noImages' THEN 1 ELSE 0 END) END supplierHasNoImages,
CASE WHEN COUNT(H.ImageStatus)>0 THEN SUM(CASE WHEN H.ImageStatus='failed' THEN 1 ELSE 0 END) END imageFetchFailed,
SUM(CASE WHEN H.HotelCode IS NOT NULL AND H.ImageStatus IS NULL THEN 1 ELSE 0 END) imageStatusUnknown
FROM HMS.Cities c LEFT JOIN H ON H.CityId=c.City_Id
WHERE (@cities='' AND H.CityId IS NOT NULL) OR (@cities<>'' AND c.City_Id IN(SELECT TRY_CAST(value AS int) FROM STRING_SPLIT(@cities,',')))
GROUP BY c.City_Id,c.CityName,c.CountryId ORDER BY c.CityName,c.City_Id
""", ct, ("@cities", cityList));
    }

    public async Task<List<Dictionary<string,object?>>> SearchCities(string term, CancellationToken ct)
    {
        return await db.Query("""
SELECT TOP 30 c.City_Id AS cityId, c.CityName AS cityName, c.CountryId AS countryCode,
       COALESCE(co.CountryName, c.CountryId) AS countryName,
       hc.HotelCount AS hotelCount
FROM HMS.Cities c
LEFT JOIN HMS.Countries co ON co.CountryCode = c.CountryId
CROSS APPLY (SELECT COUNT(*) AS HotelCount FROM HMS.Hotels h WHERE h.City_ID = c.City_Id) hc
WHERE c.CityName LIKE @term + '%' 
   OR c.CityName LIKE '%' + @term + '%' 
   OR CONVERT(varchar(20), c.City_Id) = @term
ORDER BY 
    CASE WHEN CONVERT(varchar(20), c.City_Id) = @term THEN 0
         WHEN c.CityName LIKE @term + '%' THEN 1
         ELSE 2 END,
    CASE WHEN hc.HotelCount > 0 THEN 0 ELSE 1 END,
    hc.HotelCount DESC,
    c.CityName
""", ct, ("@term", term));
    }
}
