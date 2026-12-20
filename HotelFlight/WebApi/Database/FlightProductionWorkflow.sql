/* Run in the same database used by ConnectionStrings:ConnStr.
   Additive and rerunnable. Run FlightBookingStageLogs.sql as well.
   No live URLs or credentials are invented by this migration. */
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.FlightBookings',N'U') IS NULL
    THROW 51010,'Existing flight booking tables must be installed before this migration.',1;
IF COL_LENGTH(N'dbo.FlightBookings',N'SupplierProfileId') IS NULL
    ALTER TABLE dbo.FlightBookings ADD SupplierProfileId int NULL;
IF COL_LENGTH(N'dbo.FlightBookings',N'SupplierEnvironment') IS NULL
    ALTER TABLE dbo.FlightBookings ADD SupplierEnvironment varchar(4) NULL;
IF COL_LENGTH(N'dbo.FlightBookings',N'OwnerId') IS NULL
    ALTER TABLE dbo.FlightBookings ADD OwnerId nvarchar(150) NULL;
IF OBJECT_ID(N'dbo.FlightApiClients',N'U') IS NULL
CREATE TABLE dbo.FlightApiClients(
    Id int IDENTITY PRIMARY KEY, OwnerId nvarchar(150) NOT NULL,
    TokenHash char(64) NOT NULL UNIQUE, IsAdmin bit NOT NULL DEFAULT 0,
    IsEnabled bit NOT NULL DEFAULT 1, ExpiresUtc datetime2 NULL,
    CreatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'dbo.FlightSupplierProfiles',N'U') IS NULL
CREATE TABLE dbo.FlightSupplierProfiles(
    Id int IDENTITY PRIMARY KEY, Environment varchar(4) NOT NULL UNIQUE CHECK(Environment IN('Test','Live')),
    Version int NOT NULL DEFAULT 1, OptionsJson nvarchar(max) NOT NULL CHECK(ISJSON(OptionsJson)=1),
    PasswordProtected nvarchar(max) NULL, PasswordSecretName nvarchar(300) NULL,
    IsEnabled bit NOT NULL DEFAULT 0, UpdatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CHECK(PasswordProtected IS NOT NULL OR PasswordSecretName IS NOT NULL)
);
IF OBJECT_ID(N'dbo.FlightSupplierTokens',N'U') IS NULL
CREATE TABLE dbo.FlightSupplierTokens(
    ProfileId int NOT NULL REFERENCES dbo.FlightSupplierProfiles(Id), ProfileVersion int NOT NULL,
    AuthenticationProtected nvarchar(max) NOT NULL, ExpiresUtc datetime2 NOT NULL, InvalidatedUtc datetime2 NULL,
    CreatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(), PRIMARY KEY(ProfileId,ProfileVersion)
);
IF OBJECT_ID(N'dbo.FlightSearchSessions',N'U') IS NULL
CREATE TABLE dbo.FlightSearchSessions(
    Id bigint IDENTITY PRIMARY KEY, TraceId nvarchar(150) NOT NULL, OwnerId nvarchar(150) NOT NULL,
    ProfileId int NOT NULL REFERENCES dbo.FlightSupplierProfiles(Id), ProfileVersion int NOT NULL,
    JourneyType nvarchar(30) NOT NULL, SelectionJson nvarchar(max) NOT NULL CHECK(ISJSON(SelectionJson)=1),
    ExpiresUtc datetime2 NOT NULL, CreatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_FlightSearchSessions UNIQUE(TraceId,OwnerId)
);
IF OBJECT_ID(N'dbo.FlightSupplierAttempts',N'U') IS NULL
BEGIN
CREATE TABLE dbo.FlightSupplierAttempts(
    Id bigint IDENTITY PRIMARY KEY, IdentityHash char(64) NOT NULL UNIQUE,
    OwnerId nvarchar(150) NOT NULL, ProfileId int NOT NULL REFERENCES dbo.FlightSupplierProfiles(Id),
    ProfileVersion int NOT NULL, JourneyType nvarchar(30) NOT NULL, Stage nvarchar(30) NOT NULL,
    Leg nvarchar(30) NULL, TraceId nvarchar(150) NULL, ResultIndex nvarchar(2000) NULL,
    RequestProtected nvarchar(max) NOT NULL, ResponseProtected nvarchar(max) NULL, MutationResultProtected nvarchar(max) NULL,
    RequestKey nvarchar(100) NULL, RequestKeyHash char(64) NULL, ExpectedItineraryJson nvarchar(max) NULL, State nvarchar(30) NOT NULL,
    PNR nvarchar(50) NULL, SupplierBookingId int NULL, LastTicketDate nvarchar(100) NULL,
    CheckCount int NOT NULL DEFAULT 0, LeaseUntilUtc datetime2 NULL,
    NextCheckUtc datetime2 NOT NULL DEFAULT DATEADD(MINUTE,6,SYSUTCDATETIME()),
    CreatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(), UpdatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
);
CREATE INDEX IX_FlightAttempts_Reconcile ON dbo.FlightSupplierAttempts(State,NextCheckUtc) INCLUDE(LeaseUntilUtc);
CREATE INDEX IX_FlightAttempts_OwnerBooking ON dbo.FlightSupplierAttempts(OwnerId,PNR,SupplierBookingId);
CREATE UNIQUE INDEX UX_FlightAttempts_RequestKey ON dbo.FlightSupplierAttempts(RequestKeyHash) WHERE RequestKeyHash IS NOT NULL;
END;
IF OBJECT_ID(N'dbo.FlightWorkflowEvents',N'U') IS NULL
BEGIN
CREATE TABLE dbo.FlightWorkflowEvents(
    Id bigint IDENTITY PRIMARY KEY, AttemptId bigint NULL REFERENCES dbo.FlightSupplierAttempts(Id),
    OwnerId nvarchar(150) NOT NULL, ProfileId int NOT NULL, JourneyType nvarchar(30) NOT NULL,
    CorrelationId nvarchar(100) NOT NULL, Stage nvarchar(50) NOT NULL, Status nvarchar(30) NOT NULL,
    DetailsJson nvarchar(max) NULL, CreatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
);
CREATE INDEX IX_FlightWorkflowEvents_Attempt ON dbo.FlightWorkflowEvents(AttemptId,CreatedUtc);
END;
COMMIT;
GO
/* Profile examples: populate OptionsJson from the URLs CONFIRMED by TBO.
   PasswordSecretName points to a server configuration secret; it is never returned.
   Alternatively PUT api/FlightOperations/profile/{id}/credentials encrypts a password
   into PasswordProtected in the DB, using the shared persistent Data Protection key ring.
   Test and Live have different rows; do not overwrite a profile with bookings in progress. */
IF NOT EXISTS(SELECT 1 FROM dbo.FlightSupplierProfiles WHERE Environment='Test')
INSERT dbo.FlightSupplierProfiles(Environment,OptionsJson,PasswordSecretName)
VALUES('Test',N'{"ClientId":"","UserName":"","EndUserIp":"","AuthenticateUrl":"http://api.tektravels.com/SharedServices/SharedData.svc/rest/Authenticate","BaseUrl":"http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest","StandardTimeoutSeconds":60,"BookingTimeoutSeconds":300}',N'Tbo:FlightSecrets:TestPassword');
IF NOT EXISTS(SELECT 1 FROM dbo.FlightSupplierProfiles WHERE Environment='Live')
INSERT dbo.FlightSupplierProfiles(Environment,OptionsJson,PasswordSecretName)
VALUES('Live',N'{"ClientId":"","UserName":"","EndUserIp":"","AuthenticateUrl":"","BaseUrl":"","StandardTimeoutSeconds":60,"BookingTimeoutSeconds":300}',N'Tbo:FlightSecrets:LivePassword');
GO
/* OPTIONAL: run this block once to provision an ADMIN SERVER credential.
   Store the returned token securely. Never embed an administrator token in a browser.
   For ordinary callers use IsAdmin=0 and a separate stable OwnerId per access boundary.

DECLARE @token varchar(64)=CONVERT(varchar(64),CRYPT_GEN_RANDOM(32),2);
INSERT dbo.FlightApiClients(OwnerId,TokenHash,IsAdmin)
VALUES(N'flight-operations',CONVERT(varchar(64),HASHBYTES('SHA2_256',@token),2),1);
SELECT @token AS BearerToken;
*/
/* Logs / recovery queries (no secret payload decryption):
SELECT TOP(100) Id,OwnerId,JourneyType,Stage,Leg,TraceId,PNR,SupplierBookingId,State,CheckCount,UpdatedUtc
FROM dbo.FlightSupplierAttempts ORDER BY Id DESC;
SELECT TOP(200) * FROM dbo.FlightWorkflowEvents ORDER BY Id DESC;
SELECT TOP(200) * FROM dbo.FlightBookingStageLogs ORDER BY Id DESC;
*/
