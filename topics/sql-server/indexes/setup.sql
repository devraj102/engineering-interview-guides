-- Tables and data for the book "SQL Server: Indexes and Query Tuning".
-- It creates its own database, InterviewShopLarge, and works only there.
-- Run it again whenever you want fresh data. If the database exists, the script drops it
-- with everything in it, and creates a new one.
-- It needs SQL Server 2016 SP1 or later. Some examples of the book need 2022, and answer 8.1 needs 2025.
-- It adds a million orders, so it needs some seconds and about 300 MB on the disk.

USE master;
GO
IF DB_ID('InterviewShopLarge') IS NOT NULL
BEGIN
    -- Close all other connections to it. Otherwise, it can't be dropped.
    ALTER DATABASE InterviewShopLarge SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE InterviewShopLarge;
END;
GO
CREATE DATABASE InterviewShopLarge;
GO
USE InterviewShopLarge;
GO
-- Stop here if the database couldn't be created, so that no other database is changed.
IF DB_NAME() <> 'InterviewShopLarge' RETURN;

SET NOCOUNT ON;
ALTER DATABASE CURRENT SET RECOVERY SIMPLE;
ALTER DATABASE CURRENT SET AUTO_CLOSE OFF;
-- Query Store remembers every query, so that the chapter about tuning can find the slow one.
ALTER DATABASE CURRENT SET QUERY_STORE = ON
    (OPERATION_MODE = READ_WRITE, QUERY_CAPTURE_MODE = ALL);
-- One processor for each query, so that the plans are short and the same on every computer.
ALTER DATABASE SCOPED CONFIGURATION SET MAXDOP = 1;

CREATE TABLE Customers (
    CustomerId int          NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    Name       varchar(50)  NOT NULL,
    City       varchar(30)  NOT NULL
);
CREATE TABLE Orders (
    OrderId     int          NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    OrderNumber varchar(20)  COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    CustomerId  int          NOT NULL,
    OrderDate   datetime2    NOT NULL,
    Status      varchar(10)  NOT NULL,
    Amount      decimal(9,2) NOT NULL,
    Address     varchar(200) NOT NULL
);

-- 50,000 customers in 10 cities.
WITH Digits AS (SELECT d FROM (VALUES (0),(1),(2),(3),(4),(5),(6),(7),(8),(9)) AS v (d)),
Numbers AS (
    SELECT TOP (50000) ROW_NUMBER() OVER (ORDER BY a.d, b.d, c.d, d.d, e.d) AS n
    FROM Digits a CROSS JOIN Digits b CROSS JOIN Digits c CROSS JOIN Digits d CROSS JOIN Digits e
)
INSERT INTO Customers WITH (TABLOCK) (CustomerId, Name, City)
SELECT n, IIF(n = 1, 'Big Dealer', CONCAT('Customer ', n)),
       CHOOSE(n % 10 + 1, 'Berlin', 'Paris', 'Madrid', 'Rome', 'Vienna',
                          'Prague', 'Oslo', 'Dublin', 'Lisbon', 'Athens')
FROM   Numbers ORDER BY n;

-- One order each minute since 1 January 2025. Every eighth order belongs to customer 1.
-- Customer 50,000 is new and has one order, and customer 49,999 has none yet.
-- All others have 17 or 18 orders each.
-- The newest 2,000 orders are still open.
WITH Digits AS (SELECT d FROM (VALUES (0),(1),(2),(3),(4),(5),(6),(7),(8),(9)) AS v (d)),
Numbers AS (
    SELECT ROW_NUMBER() OVER (ORDER BY a.d, b.d, c.d, d.d, e.d, f.d) AS n
    FROM Digits a CROSS JOIN Digits b CROSS JOIN Digits c
         CROSS JOIN Digits d CROSS JOIN Digits e CROSS JOIN Digits f
)
INSERT INTO Orders WITH (TABLOCK)
       (OrderId, OrderNumber, CustomerId, OrderDate, Status, Amount, Address)
SELECT n, CONCAT('SO-', RIGHT(CONCAT('000000', n), 7)),
       CASE WHEN n = 999999 THEN 50000
            WHEN n % 8 = 0  THEN 1
            ELSE 2 + (n * 7919) % 49997 END,
       DATEADD(minute, n, '2025-01-01'),
       IIF(n > 998000, 'Open', 'Shipped'),
       10 + (n * 37) % 490,
       CONCAT('Street ', n % 500, ', Building ', n % 20, ', Floor ', n % 9,
              ', leave the parcel at the front desk')
FROM   Numbers ORDER BY n;

UPDATE STATISTICS Customers WITH FULLSCAN;
UPDATE STATISTICS Orders WITH FULLSCAN;
ALTER DATABASE CURRENT SET QUERY_STORE CLEAR;
