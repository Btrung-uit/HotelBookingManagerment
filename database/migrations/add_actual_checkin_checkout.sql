USE HotelBookingDB;
GO

IF COL_LENGTH('dbo.Bookings', 'ActualCheckInAt') IS NULL
    ALTER TABLE dbo.Bookings ADD ActualCheckInAt datetime2 NULL;
GO

IF COL_LENGTH('dbo.Bookings', 'ActualCheckOutAt') IS NULL
    ALTER TABLE dbo.Bookings ADD ActualCheckOutAt datetime2 NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Bookings_ActualDates')
    ALTER TABLE dbo.Bookings
    ADD CONSTRAINT CK_Bookings_ActualDates
    CHECK (ActualCheckOutAt IS NULL OR ActualCheckInAt IS NULL OR ActualCheckOutAt > ActualCheckInAt);
GO
