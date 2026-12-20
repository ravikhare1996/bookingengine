-- Delhi/Mumbai search: no new pricing table or mandatory schema migration.
-- Run in the same database configured by ConnectionStrings:ConnStr.
-- These are supplier city IDs, not names entered by the user.
SELECT c.City_Id,c.CityName,c.CountryId,COUNT(h.HotelCode) AS HotelCount,
       SUM(CASE WHEN h.Detail_Updated=1 THEN 1 ELSE 0 END) AS DetailsSynced
FROM HMS.Cities c LEFT JOIN HMS.Hotels h ON h.City_ID=c.City_Id
WHERE c.CountryId='IN' AND c.City_Id IN (130443,144306)
GROUP BY c.City_Id,c.CityName,c.CountryId;

SELECT TOP (20) h.HotelCode,h.HotelName,h.City_ID,h.HotelRating,
       (SELECT COUNT(*) FROM HMS.HotelImages i WHERE i.HotelCode=h.HotelCode) AS Images
FROM HMS.Hotels h WHERE h.City_ID IN (130443,144306)
ORDER BY h.City_ID,h.HotelCode;

-- Optional performance indexes. Review existing equivalent indexes before running.
-- No hotel master rows are fabricated by this script; use TBO city sync endpoints.
/*
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('HMS.Hotels') AND name='IX_Hotels_City_Search')
    CREATE INDEX IX_Hotels_City_Search ON HMS.Hotels(City_ID,HotelRating,HotelCode);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('HMS.HotelImages') AND name='IX_HotelImages_SearchThumbnail')
    CREATE INDEX IX_HotelImages_SearchThumbnail ON HMS.HotelImages(HotelCode,SortOrder,Id) INCLUDE(ImageUrl);
*/
