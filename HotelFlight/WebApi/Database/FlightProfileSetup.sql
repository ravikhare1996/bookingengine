/* Run AFTER FlightProductionWorkflow.sql. Edit the values for ONE environment.
   Repeat for the other environment. This script intentionally never stores a
   plaintext supplier password. Save it through the protected backend endpoint
   or use the server secret reference shown below. */
DECLARE @Environment varchar(4)='Test'; -- Test or Live
DECLARE @ClientId nvarchar(100)=N''; -- TBO-provided value
DECLARE @UserName nvarchar(200)=N'';
DECLARE @EndUserIp nvarchar(100)=N''; -- whitelisted server egress IP
DECLARE @AuthenticateUrl nvarchar(1000)=N'';
DECLARE @FlightBaseUrl nvarchar(1000)=N'';
/* Test documentation examples:
   http://api.tektravels.com/SharedServices/SharedData.svc/rest/Authenticate
   http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest
   LIVE URLs must be copied from your TBO onboarding confirmation. */
IF @Environment NOT IN('Test','Live') OR @ClientId=N'' OR @UserName=N'' OR @EndUserIp=N''
    OR @AuthenticateUrl=N'' OR @FlightBaseUrl=N''
    THROW 51020,'Fill the supplier-confirmed profile values before running setup.',1;
IF EXISTS(SELECT 1 FROM dbo.FlightSupplierAttempts a JOIN dbo.FlightSupplierProfiles p ON p.Id=a.ProfileId
    WHERE p.Environment=@Environment AND a.State IN('Unknown','InProgress','PendingVerification','Held'))
    THROW 51021,'Resolve active bookings before replacing a supplier profile.',1;
IF EXISTS(SELECT 1 FROM dbo.FlightSupplierProfiles p WHERE p.Environment=@Environment
    AND EXISTS(SELECT 1 FROM dbo.FlightSupplierAttempts a WHERE a.ProfileId=p.Id)
    AND (JSON_VALUE(p.OptionsJson,'$.UserName')<>@UserName OR JSON_VALUE(p.OptionsJson,'$.ClientId')<>@ClientId))
    THROW 51022,'A profile with booking history cannot be assigned to another supplier account.',1;
DECLARE @Options nvarchar(max)=(SELECT @ClientId ClientId,@UserName UserName,@EndUserIp EndUserIp,
    @AuthenticateUrl AuthenticateUrl,@FlightBaseUrl BaseUrl,60 StandardTimeoutSeconds,180 SearchTimeoutSeconds,300 BookingTimeoutSeconds
    FOR JSON PATH,WITHOUT_ARRAY_WRAPPER);
UPDATE dbo.FlightSupplierProfiles SET OptionsJson=@Options,Version=Version+1,IsEnabled=1,UpdatedUtc=SYSUTCDATETIME()
WHERE Environment=@Environment;
/* Complete profile replacement clears old explicit per-method URL overrides.
   If TBO provides an exceptional method URL, add it to OptionsJson only after
   confirming it belongs to the same environment. */
SELECT Id,Environment,Version,IsEnabled,OptionsJson FROM dbo.FlightSupplierProfiles WHERE Environment=@Environment;
