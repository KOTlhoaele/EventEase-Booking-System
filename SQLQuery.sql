--This is to clear the data from all tables
DELETE FROM Bookings;
DELETE FROM Events;
DELETE FROM Venues;

--This forces the ID to count back to 0 so next entry is 1
DBCC CHECKIDENT ('Bookings', RESEED, 0);
DBCC CHECKIDENT ('Events', RESEED, 0);
DBCC CHECKIDENT ('Venues', RESEED, 0);