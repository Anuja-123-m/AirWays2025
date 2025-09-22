create database flywithmedb
use flywithmedb
DROP DATABASE flywithmedb
create table TblAirport(
	airportId int identity(1,1) primary key,
	airportName nvarchar(20) not null,
	city nvarchar(15) not null
)

create table TblUser(
	userId int identity(1,1) primary key,
	userName nvarchar(10) not null,
	password nvarchar(30) not null,
	airportId int foreign key references TblAirport(airportId)
)

create table TblFlight(
	flightId int identity(1,1) primary key,
	flightNum int not null,
	DepPortId int foreign key references TblAirport(airportId),
	DepDate date not null,
	DepTime time not null,
	ArrPortId int foreign key references TblAirport(airportId),
	ArrDate date not null,
	ArrTime time not null
)

insert into TblAirport(airportName, city) values ('Trivandrum', 'India');
insert into TblAirport(airportName, city) values ('london', 'paris');
insert into TblAirport(airportName, city) values ('Tokoyo', 'Japan');

select * from TblAirport
select * from TblUser
select * from TblFlight

insert into TblUser (userName,password,airportId) values ('Anuju','Anuju@123',1)

insert into TblFlight (flightNum,DepPortId,DepDate,DepTime,ArrPortId,ArrDate,ArrTime) values(101, 1, '2025-10-01', '06:30:00', 2, '2025-10-01', '08:45:00');
insert into TblFlight (flightNum,DepPortId,DepDate,DepTime,ArrPortId,ArrDate,ArrTime) values(106, 3, '2025-10-01', '12:30:00', 1, '2025-10-01', '18:00:00');

CREATE PROCEDURE sp_ReturnCityId
    @UserName NVARCHAR(10),
    @Password NVARCHAR(30),
    @CityId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Initialize output
    SET @CityId = NULL;

    -- Select the airport's city ID (assuming airportId is the city identifier)
    SELECT TOP 1 @CityId = u.airportId
    FROM TblUser u
    INNER JOIN TblAirport a ON u.airportId = a.airportId
    WHERE u.userName = @UserName
      AND u.password = @Password;
END;
GO

CREATE OR ALTER PROCEDURE sp_GetAllFlights
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        f.flightNum AS FlightNumber,
        dep.airportId AS DepAirportId,
        dep.airportName AS DepAirportName,
        arr.airportId AS ArrAirportId,
        arr.airportName AS ArrAirportName,
        f.DepDate,
        f.DepTime,
        f.ArrDate,
        f.ArrTime
    FROM TblFlight f
    INNER JOIN TblAirport dep ON f.DepPortId = dep.airportId
    INNER JOIN TblAirport arr ON f.ArrPortId = arr.airportId
    ORDER BY f.DepDate, f.DepTime;
END;
GO

CREATE OR ALTER PROCEDURE sp_AddFlight
    @FlightNumber INT,
    @DepAirportID INT,
    @ArrAirportID INT,
    @DepDate DATE,
    @DepTime TIME,
    @ArrDate DATE,
    @ArrTime TIME
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO TblFlight (flightNum, DepPortId, DepDate, DepTime, ArrPortId, ArrDate, ArrTime)
    VALUES (@FlightNumber, @DepAirportID, @DepDate, @DepTime, @ArrAirportID, @ArrDate, @ArrTime);

    -- Return the newly inserted FlightID
    SELECT SCOPE_IDENTITY() AS NewFlightID;
END;
GO
-- Update flight
CREATE OR ALTER PROCEDURE sp_UpdateFlight
    @FlightNumber INT,
    @DepAirportId INT,
    @ArrAirportId INT,
    @DepDate DATE,
    @DepTime TIME,
    @ArrDate DATE,
    @ArrTime TIME
AS
BEGIN
    UPDATE Flights
    SET DepAirportId = @DepAirportId,
        ArrAirportId = @ArrAirportId,
        DepDate = @DepDate,
        DepTime = @DepTime,
        ArrDate = @ArrDate,
        ArrTime = @ArrTime
    WHERE FlightNumber = @FlightNumber;
END
GO