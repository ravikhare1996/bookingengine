IF OBJECT_ID(N'dbo.FlightBookingStageLogs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.FlightBookingStageLogs
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FlightBookingStageLogs PRIMARY KEY,
        CorrelationId NVARCHAR(100) NOT NULL,
        Stage NVARCHAR(50) NOT NULL,
        Status NVARCHAR(30) NOT NULL,
        Operation NVARCHAR(100) NULL,
        TraceId NVARCHAR(150) NULL,
        TokenFingerprint CHAR(64) NULL,
        ResultIndex NVARCHAR(2000) NULL,
        PNR NVARCHAR(50) NULL,
        SupplierBookingId INT NULL,
        ErrorCode INT NULL,
        HttpStatus INT NULL,
        IsLcc BIT NULL,
        IsRoundTrip BIT NULL,
        DurationMs BIGINT NOT NULL,
        Message NVARCHAR(1000) NULL,
        DetailsJson NVARCHAR(4000) NULL,
        RequestJson NVARCHAR(MAX) NULL,
        FailureType NVARCHAR(50) NULL,
        FailureReason NVARCHAR(2000) NULL,
        SupplierMessage NVARCHAR(2000) NULL,
        ValidationErrorsJson NVARCHAR(MAX) NULL,
        ResponseSummaryJson NVARCHAR(MAX) NULL,
        ExceptionType NVARCHAR(300) NULL,
        ExceptionMessage NVARCHAR(2000) NULL,
        ExceptionStackTrace NVARCHAR(MAX) NULL,
        CreatedUtc DATETIME2(3) NOT NULL CONSTRAINT DF_FlightBookingStageLogs_CreatedUtc DEFAULT SYSUTCDATETIME()
    );
END;

IF COL_LENGTH(N'dbo.FlightBookingStageLogs', N'FailureType') IS NULL
    ALTER TABLE dbo.FlightBookingStageLogs ADD FailureType NVARCHAR(50) NULL;
IF COL_LENGTH(N'dbo.FlightBookingStageLogs', N'FailureReason') IS NULL
    ALTER TABLE dbo.FlightBookingStageLogs ADD FailureReason NVARCHAR(2000) NULL;
IF COL_LENGTH(N'dbo.FlightBookingStageLogs', N'SupplierMessage') IS NULL
    ALTER TABLE dbo.FlightBookingStageLogs ADD SupplierMessage NVARCHAR(2000) NULL;
IF COL_LENGTH(N'dbo.FlightBookingStageLogs', N'ValidationErrorsJson') IS NULL
    ALTER TABLE dbo.FlightBookingStageLogs ADD ValidationErrorsJson NVARCHAR(MAX) NULL;
IF COL_LENGTH(N'dbo.FlightBookingStageLogs', N'ResponseSummaryJson') IS NULL
    ALTER TABLE dbo.FlightBookingStageLogs ADD ResponseSummaryJson NVARCHAR(MAX) NULL;
IF COL_LENGTH(N'dbo.FlightBookingStageLogs', N'RequestJson') IS NULL
    ALTER TABLE dbo.FlightBookingStageLogs ADD RequestJson NVARCHAR(MAX) NULL;
IF COL_LENGTH(N'dbo.FlightBookingStageLogs', N'ExceptionType') IS NULL
    ALTER TABLE dbo.FlightBookingStageLogs ADD ExceptionType NVARCHAR(300) NULL;
IF COL_LENGTH(N'dbo.FlightBookingStageLogs', N'ExceptionMessage') IS NULL
    ALTER TABLE dbo.FlightBookingStageLogs ADD ExceptionMessage NVARCHAR(2000) NULL;
IF COL_LENGTH(N'dbo.FlightBookingStageLogs', N'ExceptionStackTrace') IS NULL
    ALTER TABLE dbo.FlightBookingStageLogs ADD ExceptionStackTrace NVARCHAR(MAX) NULL;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_FlightBookingStageLogs_TraceId_CreatedUtc'
      AND object_id = OBJECT_ID(N'dbo.FlightBookingStageLogs')
)
BEGIN
    CREATE INDEX IX_FlightBookingStageLogs_TraceId_CreatedUtc
        ON dbo.FlightBookingStageLogs (TraceId, CreatedUtc DESC);
END;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_FlightBookingStageLogs_CorrelationId_CreatedUtc'
      AND object_id = OBJECT_ID(N'dbo.FlightBookingStageLogs')
)
BEGIN
    CREATE INDEX IX_FlightBookingStageLogs_CorrelationId_CreatedUtc
        ON dbo.FlightBookingStageLogs (CorrelationId, CreatedUtc DESC);
END;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_FlightBookingStageLogs_FailedStages'
      AND object_id = OBJECT_ID(N'dbo.FlightBookingStageLogs')
)
BEGIN
    CREATE INDEX IX_FlightBookingStageLogs_FailedStages
        ON dbo.FlightBookingStageLogs (Status, Stage, CreatedUtc DESC)
        INCLUDE (TraceId, ErrorCode, FailureType, FailureReason, PNR, SupplierBookingId);
END;
