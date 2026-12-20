-- TBO's documented flight Test service. Never apply these URLs to Live.
-- Existing search sessions must be refreshed after a profile version change.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @id int, @old nvarchar(max), @new nvarchar(max);
SELECT @id=Id,@old=OptionsJson FROM dbo.FlightSupplierProfiles WITH(UPDLOCK,HOLDLOCK)
WHERE Environment=N'Test';
IF @id IS NULL THROW 51000,'Test profile is missing. Run profile setup first.',1;
IF EXISTS(SELECT 1 FROM dbo.FlightSupplierAttempts WITH(UPDLOCK,HOLDLOCK)
          WHERE ProfileId=@id AND State IN('InProgress','Unknown','PendingVerification','Held'))
    THROW 51001,'Resolve existing uncertain or held Test bookings before changing endpoints.',1;
DECLARE @base nvarchar(500)=N'http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/';
SET @new=JSON_MODIFY(@old,'$.BaseUrl',@base);
-- Literal JSON paths also support SQL Server 2016.
SET @new=JSON_MODIFY(@new,'$.SearchUrl',@base+N'Search');
SET @new=JSON_MODIFY(@new,'$.FareRuleUrl',@base+N'FareRule');
SET @new=JSON_MODIFY(@new,'$.FareQuoteUrl',@base+N'FareQuote');
SET @new=JSON_MODIFY(@new,'$.SsrUrl',@base+N'SSR');
SET @new=JSON_MODIFY(@new,'$.BookUrl',@base+N'Book');
SET @new=JSON_MODIFY(@new,'$.TicketUrl',@base+N'Ticket');
SET @new=JSON_MODIFY(@new,'$.GetBookingDetailsUrl',@base+N'GetBookingDetails');
SET @new=JSON_MODIFY(@new,'$.SendChangeRequestUrl',@base+N'SendChangeRequest');
SET @new=JSON_MODIFY(@new,'$.GetChangeRequestStatusUrl',@base+N'GetChangeRequestStatus');
SET @new=JSON_MODIFY(@new,'$.GetCancellationChargesUrl',@base+N'GetCancellationCharges');
SET @new=JSON_MODIFY(@new,'$.ReleasePnrUrl',@base+N'ReleasePNRRequest');
IF @new<>@old
BEGIN
    UPDATE dbo.FlightSupplierProfiles SET OptionsJson=@new,Version=Version+1,UpdatedUtc=SYSUTCDATETIME() WHERE Id=@id;
    UPDATE dbo.FlightSupplierTokens SET InvalidatedUtc=SYSUTCDATETIME() WHERE ProfileId=@id AND InvalidatedUtc IS NULL;
    UPDATE dbo.FlightSearchSessions SET ExpiresUtc=SYSUTCDATETIME() WHERE ProfileId=@id AND ExpiresUtc>SYSUTCDATETIME();
END;
COMMIT;
SELECT Environment,Version,IsEnabled,JSON_VALUE(OptionsJson,'$.BaseUrl') AS BaseUrl
FROM dbo.FlightSupplierProfiles WHERE Id=@id;
