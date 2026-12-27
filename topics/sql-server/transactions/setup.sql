-- Tables and data for the book "SQL Server: Transactions and Locking".
-- It creates its own database, InterviewShopTx, and works only there.
-- Run it again whenever you want fresh data. If the database exists, the script drops it
-- with everything in it, and creates a new one.
-- It needs SQL Server 2019 or later.

USE master;
GO
IF DB_ID('InterviewShopTx') IS NOT NULL
BEGIN
    -- Close all other connections to it. Otherwise, it can't be dropped.
    ALTER DATABASE InterviewShopTx SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE InterviewShopTx;
END;
GO
CREATE DATABASE InterviewShopTx;
GO
USE InterviewShopTx;
GO
-- Stop here if the database couldn't be created, so that no other database is changed.
IF DB_NAME() <> 'InterviewShopTx' RETURN;

SET NOCOUNT ON;
ALTER DATABASE CURRENT SET RECOVERY SIMPLE;
ALTER DATABASE CURRENT SET AUTO_CLOSE OFF;
-- The defaults of SQL Server, written down. Some chapters switch them on.
ALTER DATABASE CURRENT SET READ_COMMITTED_SNAPSHOT OFF;
ALTER DATABASE CURRENT SET ALLOW_SNAPSHOT_ISOLATION OFF;

CREATE TABLE Products (
    ProductId int          NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Name      nvarchar(40) NOT NULL,
    Price     decimal(9,2) NOT NULL,
    Stock     int          NOT NULL CONSTRAINT StockNotNegative CHECK (Stock >= 0),
    Version   rowversion   NOT NULL
);
CREATE TABLE Orders (
    OrderId   int IDENTITY NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    Customer  nvarchar(40) NOT NULL,
    ProductId int          NOT NULL REFERENCES Products (ProductId),
    Quantity  int          NOT NULL,
    Status    varchar(10)  NOT NULL CONSTRAINT DF_Orders_Status DEFAULT 'New'
);
-- The people who answer the phone. At least one of them should always be on duty.
CREATE TABLE Staff (
    StaffId int          NOT NULL CONSTRAINT PK_Staff PRIMARY KEY,
    Name    nvarchar(40) NOT NULL,
    OnDuty  bit          NOT NULL
);
-- Many rows, for the examples about large changes.
CREATE TABLE ActivityLog (
    LogId int         NOT NULL CONSTRAINT PK_ActivityLog PRIMARY KEY,
    Note  varchar(20) NOT NULL
);

INSERT Products (ProductId, Name, Price, Stock) VALUES
    (1, N'Keyboard', 49.00, 10), (2, N'Mouse', 25.00, 25), (3, N'Desk lamp', 35.00, 1);
INSERT Orders (Customer, ProductId, Quantity, Status) VALUES
    (N'Maria', 1, 1, 'Paid'), (N'Tom', 2, 2, 'New'),
    (N'Lena', 1, 1, 'New'),  (N'Sam', 2, 1, 'New');
INSERT Staff VALUES (1, N'Asha', 1), (2, N'Ben', 1);

WITH Numbers AS (
    SELECT TOP (20000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects AS a CROSS JOIN sys.all_objects AS b
)
INSERT ActivityLog (LogId, Note) SELECT n, 'new' FROM Numbers;
GO
