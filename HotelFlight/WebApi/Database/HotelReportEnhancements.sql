-- Additive migration. Existing master data and booking rows are not rewritten.
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    IF SCHEMA_ID(N'HMS') IS NULL EXEC(N'CREATE SCHEMA HMS');

    IF OBJECT_ID(N'HMS.HotelSyncState', N'U') IS NULL
        CREATE TABLE HMS.HotelSyncState (
            HotelCode bigint NOT NULL PRIMARY KEY,
            DetailStatus varchar(24) NULL, ImageStatus varchar(24) NULL,
            LastAttemptUtc datetime2 NULL, LastSuccessUtc datetime2 NULL,
            LastImageSuccessUtc datetime2 NULL, AttemptCount int NOT NULL DEFAULT 0,
            ConsecutiveFailures int NOT NULL DEFAULT 0,
            LastErrorCode varchar(64) NULL, LastErrorMessage nvarchar(250) NULL,
            NextRetryUtc datetime2 NULL
        );

    IF OBJECT_ID(N'HMS.HotelSyncJobs', N'U') IS NULL
        CREATE TABLE HMS.HotelSyncJobs (
            JobId uniqueidentifier NOT NULL PRIMARY KEY, IdempotencyHash char(64) NOT NULL UNIQUE,
            PayloadHash char(64) NOT NULL, Mode varchar(24) NOT NULL,
            Status varchar(24) NOT NULL, BatchSize int NOT NULL, MaxItems int NOT NULL,
            CreatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(), UpdatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
            Actor nvarchar(200) NULL, CompanyId nvarchar(100) NULL
        );

    IF OBJECT_ID(N'HMS.HotelSyncJobItems', N'U') IS NULL
        CREATE TABLE HMS.HotelSyncJobItems (
            JobId uniqueidentifier NOT NULL REFERENCES HMS.HotelSyncJobs(JobId),
            ItemKey bigint NOT NULL, Status varchar(24) NOT NULL DEFAULT 'Pending',
            AttemptCount int NOT NULL DEFAULT 0, NextRetryUtc datetime2 NULL,
            LeaseUntilUtc datetime2 NULL, LeaseToken uniqueidentifier NULL,
            FailureCode varchar(64) NULL, FailureMessage nvarchar(250) NULL,
            ImagesRecovered int NOT NULL DEFAULT 0,
            PRIMARY KEY(JobId,ItemKey)
        );

    IF OBJECT_ID(N'HMS.HotelSyncHttpRequests', N'U') IS NULL
        CREATE TABLE HMS.HotelSyncHttpRequests (
            RequestKey char(64) NOT NULL PRIMARY KEY, PayloadHash char(64) NOT NULL,
            StatusCode int NOT NULL, ResultJson nvarchar(max) NOT NULL,
            CreatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
        );

    IF OBJECT_ID(N'HMS.HotelBookings', N'U') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'CheckIn') IS NULL
        EXEC(N'ALTER TABLE HMS.HotelBookings ADD CheckIn date NULL');

    IF OBJECT_ID(N'HMS.HotelBookings', N'U') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'CheckOut') IS NULL
        EXEC(N'ALTER TABLE HMS.HotelBookings ADD CheckOut date NULL');

    IF OBJECT_ID(N'HMS.HotelBookingRooms', N'U') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookingRooms', N'Adults') IS NULL
        EXEC(N'ALTER TABLE HMS.HotelBookingRooms ADD Adults int NULL');

    IF OBJECT_ID(N'HMS.HotelBookingRooms', N'U') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookingRooms', N'Children') IS NULL
        EXEC(N'ALTER TABLE HMS.HotelBookingRooms ADD Children int NULL');

    IF OBJECT_ID(N'HMS.HotelBookingPassengers', N'U') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookingPassengers', N'RoomSequence') IS NULL
        EXEC(N'ALTER TABLE HMS.HotelBookingPassengers ADD RoomSequence int NULL');

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'HMS.HotelSyncState') AND name=N'IX_HotelSyncState_Retry')
        CREATE INDEX IX_HotelSyncState_Retry ON HMS.HotelSyncState(DetailStatus,ImageStatus,NextRetryUtc)
            INCLUDE(LastAttemptUtc,LastSuccessUtc,AttemptCount,ConsecutiveFailures);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'HMS.HotelSyncJobItems') AND name=N'IX_HotelSyncJobItems_Claim')
        CREATE INDEX IX_HotelSyncJobItems_Claim ON HMS.HotelSyncJobItems(Status,NextRetryUtc,JobId,ItemKey)
            INCLUDE(LeaseUntilUtc,LeaseToken,AttemptCount);

    IF OBJECT_ID(N'HMS.HotelBookings', N'U') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'CreatedAtUtc') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'BookingStatus') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'SupplierBookingId') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'SupplierBookingRefNo') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'ConfirmationNo') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'HotelCode') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'Currency') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'BookedNetAmount') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'VerifiedNetAmount') IS NOT NULL
       AND COL_LENGTH(N'HMS.HotelBookings', N'VoucherStatus') IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'HMS.HotelBookings') AND name=N'IX_HotelBookings_Report')
        EXEC(N'CREATE INDEX IX_HotelBookings_Report ON HMS.HotelBookings(CreatedAtUtc DESC,BookingStatus) INCLUDE(SupplierBookingId,SupplierBookingRefNo,ConfirmationNo,HotelCode,Currency,BookedNetAmount,VerifiedNetAmount,VoucherStatus)');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
