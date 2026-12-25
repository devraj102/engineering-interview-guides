-- The shop database of the book "SQL Server Transactions and Locking".
-- It creates 1 million orders in a few seconds.
-- Run the whole file again whenever you want the original state back.
-- Use it only on a test server: it deletes the database ShopLocks first.
-- It needs SQL Server 2022 or later, because of GENERATE_SERIES.
USE master;
GO
IF DB_ID('ShopLocks') IS NOT NULL
BEGIN
    ALTER DATABASE ShopLocks SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ShopLocks;
END;
CREATE DATABASE ShopLocks;
GO
-- The settings of a new database on your own server, written down here
-- because the book is about them. Azure SQL Database starts differently.
-- One is different: ALLOW_SNAPSHOT_ISOLATION, so that SNAPSHOT can be tried.
ALTER DATABASE ShopLocks SET RECOVERY SIMPLE;
ALTER DATABASE ShopLocks SET READ_COMMITTED_SNAPSHOT OFF;
ALTER DATABASE ShopLocks SET ALLOW_SNAPSHOT_ISOLATION ON;   -- only allows it
ALTER DATABASE ShopLocks SET ACCELERATED_DATABASE_RECOVERY = OFF;
GO
USE ShopLocks;
GO
ALTER DATABASE SCOPED CONFIGURATION SET MAXDOP = 1;
GO
CREATE TABLE Products (
    ProductId int NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Name      nvarchar(50)   NOT NULL,
    Price     decimal(10, 2) NOT NULL,
    Stock     int            NOT NULL,
    Active    bit            NOT NULL DEFAULT 1,
    Version   rowversion     NOT NULL
);
CREATE TABLE Orders (
    OrderId    int NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    CustomerId int            NOT NULL,
    OrderDate  datetime2      NOT NULL,
    Status     varchar(10)    NOT NULL,
    Amount     decimal(10, 2) NOT NULL
);
-- A customer may hold at most three open reservations.
CREATE TABLE Reservations (
    ReservationId int IDENTITY NOT NULL
        CONSTRAINT PK_Reservations PRIMARY KEY,
    CustomerId    int NOT NULL,
    ProductId     int NOT NULL,
    INDEX IX_Reservations_Customer (CustomerId)
);
-- Work for the background workers.
CREATE TABLE Jobs (
    JobId int IDENTITY NOT NULL CONSTRAINT PK_Jobs PRIMARY KEY,
    Work  nvarchar(100) NOT NULL
);
-- Requests that are finished, so that a repeated one changes nothing.
CREATE TABLE Requests (
    RequestId uniqueidentifier NOT NULL
        CONSTRAINT PK_Requests PRIMARY KEY,
    CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO
-- 1,000 products with a stock of 10 each.
INSERT INTO Products (ProductId, Name, Price, Stock)
SELECT value, CASE value WHEN 1 THEN N'Helmet' WHEN 2 THEN N'Lamp'
                         WHEN 3 THEN N'Bell' WHEN 4 THEN N'Pump'
                         ELSE CONCAT(N'Product ', value) END,
       value % 90 + 10, 10
FROM GENERATE_SERIES(1, 1000);
-- 1 million orders of 100,000 customers, ten for each.
INSERT INTO Orders WITH (TABLOCK)
SELECT value, 1 + value % 100000,
       DATEADD(second, value * 94, CAST('2023-01-01' AS datetime2)),
       CASE WHEN value > 998000 THEN 'Open' ELSE 'Shipped' END,
       value % 490 + 10
FROM GENERATE_SERIES(1, 1000000);
INSERT INTO Reservations (CustomerId, ProductId)
VALUES (7, 1), (7, 2), (8, 1), (9, 3);
INSERT INTO Jobs (Work)
SELECT CONCAT(N'Send email ', value) FROM GENERATE_SERIES(1, 6);
GO
UPDATE STATISTICS Orders WITH FULLSCAN;
GO
