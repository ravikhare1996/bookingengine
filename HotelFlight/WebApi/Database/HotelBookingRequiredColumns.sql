-- Add only columns used by the current booking audit repository.
-- Existing rows are not changed or removed.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH(N'HMS.HotelBookings', N'CheckIn') IS NULL
    ALTER TABLE HMS.HotelBookings ADD CheckIn date NULL;
IF COL_LENGTH(N'HMS.HotelBookings', N'CheckOut') IS NULL
    ALTER TABLE HMS.HotelBookings ADD CheckOut date NULL;
IF COL_LENGTH(N'HMS.HotelBookingRooms', N'Adults') IS NULL
    ALTER TABLE HMS.HotelBookingRooms ADD Adults int NULL;
IF COL_LENGTH(N'HMS.HotelBookingRooms', N'Children') IS NULL
    ALTER TABLE HMS.HotelBookingRooms ADD Children int NULL;
IF COL_LENGTH(N'HMS.HotelBookingPassengers', N'RoomSequence') IS NULL
    ALTER TABLE HMS.HotelBookingPassengers ADD RoomSequence int NULL;
COMMIT TRANSACTION;
