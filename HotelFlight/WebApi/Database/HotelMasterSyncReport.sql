-- City-wise sync/image/pending report. For Delhi NCR + Mumbai use 418069,144306.
DECLARE @CityIds NVARCHAR(MAX) = N'418069,144306';
SELECT c.City_Id AS CityId,c.CityName,c.CountryId AS CountryCode,
 COUNT(h.HotelCode) AS HotelCount,
 COALESCE(SUM(CASE WHEN ISNULL(h.Detail_Updated,0)=1 THEN 1 ELSE 0 END),0) AS DetailsSynced,
 COALESCE(SUM(CASE WHEN ISNULL(h.Detail_Updated,0)=0 THEN 1 ELSE 0 END),0) AS DetailsPending,
 COUNT(DISTINCT CASE WHEN i.HotelCode IS NOT NULL THEN h.HotelCode END) AS HotelsWithImages,
 COUNT(h.HotelCode)-COUNT(DISTINCT CASE WHEN i.HotelCode IS NOT NULL THEN h.HotelCode END) AS HotelsWithoutImages,
 MAX(h.UpdatedOn) AS LastHotelMasterUpdatedUtc
FROM HMS.Cities c LEFT JOIN HMS.Hotels h ON h.City_ID=c.City_Id
LEFT JOIN HMS.HotelImages i ON i.HotelCode=h.HotelCode
WHERE c.City_Id IN (SELECT TRY_CAST(value AS INT) FROM STRING_SPLIT(@CityIds, ','))
GROUP BY c.City_Id,c.CityName,c.CountryId ORDER BY c.CityName;

-- Exact hotels pending static detail/image sync, ready for controlled batch processing.
SELECT TOP (100) h.City_ID,h.HotelCode,h.HotelName,h.Detail_Updated
FROM HMS.Hotels h
WHERE h.City_ID IN (SELECT TRY_CAST(value AS INT) FROM STRING_SPLIT(@CityIds, ','))
  AND (ISNULL(h.Detail_Updated,0)=0 OR NOT EXISTS (SELECT 1 FROM HMS.HotelImages i WHERE i.HotelCode=h.HotelCode))
ORDER BY h.City_ID,h.HotelCode;
