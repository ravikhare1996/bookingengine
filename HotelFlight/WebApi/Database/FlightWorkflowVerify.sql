/* Read-only activation check. Run after the migration and profile setup. */
IF OBJECT_ID(N'dbo.FlightApiClients',N'U') IS NULL
 OR OBJECT_ID(N'dbo.FlightSupplierProfiles',N'U') IS NULL
 OR OBJECT_ID(N'dbo.FlightSupplierTokens',N'U') IS NULL
 OR OBJECT_ID(N'dbo.FlightSearchSessions',N'U') IS NULL
 OR OBJECT_ID(N'dbo.FlightSupplierAttempts',N'U') IS NULL
 OR OBJECT_ID(N'dbo.FlightWorkflowEvents',N'U') IS NULL
 OR OBJECT_ID(N'dbo.FlightBookingStageLogs',N'U') IS NULL
 THROW 51030,'Flight workflow tables are incomplete. Run both schema scripts first.',1;
IF COL_LENGTH(N'dbo.FlightBookings',N'SupplierProfileId') IS NULL
 OR COL_LENGTH(N'dbo.FlightBookings',N'OwnerId') IS NULL
 OR COL_LENGTH(N'dbo.FlightSupplierAttempts',N'ExpectedItineraryJson') IS NULL
 OR COL_LENGTH(N'dbo.FlightSupplierAttempts',N'MutationResultProtected') IS NULL
 THROW 51031,'Flight workflow columns are incomplete.',1;
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.FlightSupplierAttempts') AND name=N'UX_FlightAttempts_RequestKey' AND is_unique=1)
 THROW 51032,'Flight request idempotency index is missing.',1;
SELECT Id,Environment,Version,IsEnabled,
 CASE WHEN PasswordProtected IS NOT NULL THEN 'Encrypted database password' ELSE 'Server secret reference' END AS CredentialStorage,
 JSON_VALUE(OptionsJson,'$.AuthenticateUrl') AS AuthenticateUrl,JSON_VALUE(OptionsJson,'$.BaseUrl') AS FlightBaseUrl
FROM dbo.FlightSupplierProfiles;
SELECT JourneyType,Stage,State,COUNT_BIG(*) AS AttemptCount FROM dbo.FlightSupplierAttempts GROUP BY JourneyType,Stage,State;
SELECT TOP(100) Id,OwnerId,JourneyType,Stage,Leg,TraceId,PNR,SupplierBookingId,State,LastTicketDate,CheckCount,UpdatedUtc
FROM dbo.FlightSupplierAttempts WHERE State IN('Unknown','NeedsReview','PendingVerification') ORDER BY Id DESC;
SELECT N'Schema checks passed. Supplier authentication and account certification are separate checks.' AS Result;
