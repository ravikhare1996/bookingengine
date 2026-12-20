/*
 Run once on the hotel database before enabling Hotel booking persistence.
 The script is idempotent: existing tables are not dropped or overwritten.
 Sensitive values must be saved encrypted by the API. Do not store TBO Basic
 credentials, API tokens, full card data, or unmasked request JSON in these tables.
*/
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF SCHEMA_ID(N'HMS') IS NULL EXEC(N'CREATE SCHEMA HMS');

IF OBJECT_ID(N'HMS.HotelBookings', N'U') IS NULL
BEGIN
    CREATE TABLE HMS.HotelBookings
    (
        Id                   BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HotelBookings PRIMARY KEY,
        BookingCorrelationId UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_HotelBookings_Correlation DEFAULT NEWID(),
        IdempotencyKeyHash   CHAR(64) NOT NULL,
        SupplierBookingId    INT NULL,
        SupplierBookingRefNo NVARCHAR(100) NULL,
        ConfirmationNo       NVARCHAR(100) NULL,
        TraceId              NVARCHAR(100) NULL,
        HotelCode            BIGINT NULL,
        BookingCodeHash      CHAR(64) NOT NULL,
        GuestNationality     CHAR(2) NOT NULL,
        Currency             CHAR(3) NULL,
        RequestedNetAmount   DECIMAL(18,2) NOT NULL,
        VerifiedNetAmount    DECIMAL(18,2) NULL,
        BookedNetAmount      DECIMAL(18,2) NULL,
        BookingStatus        NVARCHAR(40) NOT NULL,
        VoucherStatus        BIT NULL,
        IsPriceChanged       BIT NOT NULL CONSTRAINT DF_HotelBookings_IsPriceChanged DEFAULT 0,
        IsCancellationPolicyChanged BIT NOT NULL CONSTRAINT DF_HotelBookings_IsCancelPolicyChanged DEFAULT 0,
        CancellationStatus   NVARCHAR(40) NULL,
        CancellationRequestId INT NULL,
        CreatedAtUtc         DATETIME2(3) NOT NULL CONSTRAINT DF_HotelBookings_Created DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc         DATETIME2(3) NOT NULL CONSTRAINT DF_HotelBookings_Updated DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_HotelBookings_Correlation UNIQUE (BookingCorrelationId)
    );
END;

IF OBJECT_ID(N'HMS.HotelBookingPassengers', N'U') IS NULL
BEGIN
    CREATE TABLE HMS.HotelBookingPassengers
    (
        Id                   BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HotelBookingPassengers PRIMARY KEY,
        HotelBookingId       BIGINT NOT NULL,
        PassengerSequence    SMALLINT NOT NULL,
        PaxType              TINYINT NOT NULL,
        IsLeadPassenger      BIT NOT NULL,
        Title                NVARCHAR(20) NOT NULL,
        FirstName            NVARCHAR(100) NOT NULL,
        MiddleName            NVARCHAR(100) NULL,
        LastName             NVARCHAR(100) NOT NULL,
        Age                  TINYINT NULL,
        EmailEncrypted       VARBINARY(MAX) NULL,
        PhoneEncrypted       VARBINARY(MAX) NULL,
        PassportNoEncrypted  VARBINARY(MAX) NULL,
        PassportIssueDate    DATE NULL,
        PassportExpiryDate   DATE NULL,
        PanEncrypted         VARBINARY(MAX) NULL,
        CreatedAtUtc         DATETIME2(3) NOT NULL CONSTRAINT DF_HotelBookingPassengers_Created DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_HotelBookingPassengers_Booking FOREIGN KEY (HotelBookingId) REFERENCES HMS.HotelBookings(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_HotelBookingPassengers_Sequence UNIQUE (HotelBookingId, PassengerSequence),
        CONSTRAINT CK_HotelBookingPassengers_PaxType CHECK (PaxType IN (1,2)),
        CONSTRAINT CK_HotelBookingPassengers_ChildAge CHECK (PaxType <> 2 OR Age BETWEEN 0 AND 17)
    );
END;

IF OBJECT_ID(N'HMS.HotelBookingRooms', N'U') IS NULL
BEGIN
    CREATE TABLE HMS.HotelBookingRooms
    (
        Id                   BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HotelBookingRooms PRIMARY KEY,
        HotelBookingId       BIGINT NOT NULL,
        RoomSequence         SMALLINT NOT NULL,
        BookingCodeHash      CHAR(64) NOT NULL,
        RoomName             NVARCHAR(500) NULL,
        MealType             NVARCHAR(100) NULL,
        IsRefundable         BIT NULL,
        TotalFare            DECIMAL(18,2) NULL,
        TotalTax             DECIMAL(18,2) NULL,
        CancellationPolicyJson NVARCHAR(MAX) NULL,
        CONSTRAINT FK_HotelBookingRooms_Booking FOREIGN KEY (HotelBookingId) REFERENCES HMS.HotelBookings(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_HotelBookingRooms_Sequence UNIQUE (HotelBookingId, RoomSequence)
    );
END;

IF OBJECT_ID(N'HMS.HotelBookingEvents', N'U') IS NULL
BEGIN
    CREATE TABLE HMS.HotelBookingEvents
    (
        Id                   BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HotelBookingEvents PRIMARY KEY,
        HotelBookingId       BIGINT NULL,
        BookingCorrelationId UNIQUEIDENTIFIER NOT NULL,
        EventType            NVARCHAR(50) NOT NULL,
        EventStatus          NVARCHAR(30) NOT NULL,
        HttpStatusCode       SMALLINT NULL,
        SupplierStatusCode   INT NULL,
        SupplierErrorCode    INT NULL,
        Message              NVARCHAR(2000) NULL,
        OccurredAtUtc        DATETIME2(3) NOT NULL CONSTRAINT DF_HotelBookingEvents_Occurred DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_HotelBookingEvents_Booking FOREIGN KEY (HotelBookingId) REFERENCES HMS.HotelBookings(Id) ON DELETE SET NULL
    );
END;

IF OBJECT_ID(N'HMS.HotelBookingSnapshots', N'U') IS NULL
BEGIN
    CREATE TABLE HMS.HotelBookingSnapshots
    (
        Id                   BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HotelBookingSnapshots PRIMARY KEY,
        HotelBookingId       BIGINT NOT NULL,
        SnapshotType         NVARCHAR(40) NOT NULL,
        PayloadMaskedJson    NVARCHAR(MAX) NULL,
        PayloadEncrypted     VARBINARY(MAX) NULL,
        CreatedAtUtc         DATETIME2(3) NOT NULL CONSTRAINT DF_HotelBookingSnapshots_Created DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_HotelBookingSnapshots_Booking FOREIGN KEY (HotelBookingId) REFERENCES HMS.HotelBookings(Id) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'HMS.HotelBookings') AND name = N'UX_HotelBookings_IdempotencyActive')
    CREATE UNIQUE INDEX UX_HotelBookings_IdempotencyActive ON HMS.HotelBookings(IdempotencyKeyHash)
    WHERE BookingStatus IN (N'Pending', N'Confirmed', N'VerifyPrice');
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'HMS.HotelBookings') AND name = N'IX_HotelBookings_SupplierBookingId')
    CREATE INDEX IX_HotelBookings_SupplierBookingId ON HMS.HotelBookings(SupplierBookingId) WHERE SupplierBookingId IS NOT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'HMS.HotelBookings') AND name = N'IX_HotelBookings_TraceId')
    CREATE INDEX IX_HotelBookings_TraceId ON HMS.HotelBookings(TraceId) WHERE TraceId IS NOT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'HMS.HotelBookingEvents') AND name = N'IX_HotelBookingEvents_CorrelationOccurred')
    CREATE INDEX IX_HotelBookingEvents_CorrelationOccurred ON HMS.HotelBookingEvents(BookingCorrelationId, OccurredAtUtc DESC);

COMMIT TRANSACTION;
