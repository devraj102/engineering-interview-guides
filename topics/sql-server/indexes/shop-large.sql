-- The large shop database of the book "SQL Server Indexes and Query Tuning".
-- It creates 1 million orders and 2.5 million order lines in about a minute.
-- Run the whole file again whenever you want the original state back.
-- Use it only on a test server: it deletes the database ShopLarge first.
-- It needs SQL Server 2022 or later, because of GENERATE_SERIES.
USE master;
GO
IF DB_ID('ShopLarge') IS NOT NULL
BEGIN
    ALTER DATABASE ShopLarge SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ShopLarge;
END;
CREATE DATABASE ShopLarge;
GO
ALTER DATABASE ShopLarge SET RECOVERY SIMPLE;
GO
USE ShopLarge;
GO
-- One processor per query keeps the plans in the book short.
ALTER DATABASE SCOPED CONFIGURATION SET MAXDOP = 1;
GO
CREATE TABLE Customers (
    CustomerId int NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    Name       nvarchar(50) NOT NULL,
    Email      varchar(60)  NOT NULL,
    City       nvarchar(30) NOT NULL,
    Country    char(2)      NOT NULL
);
CREATE TABLE Products (
    ProductId int NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Name      nvarchar(50)   NOT NULL,
    Category  nvarchar(20)   NOT NULL,
    Price     decimal(10, 2) NOT NULL
);
CREATE TABLE Orders (
    OrderId    int NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    CustomerId int            NOT NULL,
    OrderDate  datetime2      NOT NULL,
    Status     varchar(10)    NOT NULL,
    Amount     decimal(10, 2) NOT NULL,
    Address    nvarchar(60)   NOT NULL
);
CREATE TABLE OrderLines (
    OrderId    int NOT NULL,
    LineNumber int NOT NULL,
    ProductId  int NOT NULL,
    Quantity   int NOT NULL,
    Price      decimal(10, 2) NOT NULL,
    CONSTRAINT PK_OrderLines PRIMARY KEY (OrderId, LineNumber)
);
GO
-- 100,000 customers. Each city belongs to one country.
INSERT INTO Customers WITH (TABLOCK)
SELECT s.value, CONCAT(N'Customer ', s.value),
       CONCAT('user', s.value, '@example.com'), c.City, c.Country
FROM GENERATE_SERIES(1, 100000) AS s
JOIN (VALUES (0, N'Delhi', 'IN'),  (1, N'Mumbai', 'IN'), (2, N'Pune', 'IN'),
             (3, N'London', 'GB'), (4, N'Leeds', 'GB'),  (5, N'Izmir', 'TR'),
             (6, N'Ankara', 'TR'), (7, N'Lyon', 'FR'),   (8, N'Paris', 'FR'),
             (9, N'Berlin', 'DE')) AS c (Id, City, Country) ON c.Id = s.value % 10;
INSERT INTO Products WITH (TABLOCK)
SELECT value, CONCAT(N'Product ', value),
       CHOOSE(value % 4 + 1, N'Safety', N'Light', N'Extras', N'Tools'),
       value % 90 + 10
FROM GENERATE_SERIES(1, 1000);
-- 1 million orders in three years.
-- Customer 1 is a wholesaler with 100,000 orders. Customers 2 to 11 have
-- 1,000 orders each. All the others have 8 or 9.
-- Only orders of the last days are still open.
INSERT INTO Orders WITH (TABLOCK)
SELECT value,
       CASE WHEN value % 10 = 0 THEN 1
            WHEN value % 100 = 1 THEN 2 + value / 100 % 10
            ELSE 12 + CAST(value AS bigint) * 7919 % 99989 END,
       DATEADD(second, value * 94, CAST('2023-01-01' AS datetime2)),
       CASE WHEN value > 998000 AND value % 4 <> 0 THEN 'Open'
            WHEN value % 50 = 7 THEN 'Cancelled' ELSE 'Shipped' END,
       value % 490 + 10,
       CONCAT(N'Street ', value % 9973, N', house ', value % 97)
FROM GENERATE_SERIES(1, 1000000);
-- One to four lines for each order.
INSERT INTO OrderLines WITH (TABLOCK)
SELECT o.value, n.value, 1 + (o.value * 31 + n.value * 7) % 1000,
       1 + (o.value + n.value) % 3, (o.value + n.value) % 90 + 10
FROM GENERATE_SERIES(1, 1000000) AS o
JOIN GENERATE_SERIES(1, 4) AS n ON n.value <= o.value % 4 + 1;
GO
UPDATE STATISTICS Customers WITH FULLSCAN;
UPDATE STATISTICS Products WITH FULLSCAN;
UPDATE STATISTICS Orders WITH FULLSCAN;
UPDATE STATISTICS OrderLines WITH FULLSCAN;
GO
