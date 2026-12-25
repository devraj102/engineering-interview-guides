-- The small shop database of the book "SQL Server Queries and T-SQL".
-- Run the whole file again whenever you want the original data back.
IF DB_ID('Shop') IS NULL CREATE DATABASE Shop;
GO
USE Shop;
GO
DROP TABLE IF EXISTS OrderLines, Orders, Products, Customers, Employees,
                     Logins, Visits, Bookings;
GO
CREATE TABLE Customers (
    CustomerId int CONSTRAINT PK_Customers PRIMARY KEY,
    Name       nvarchar(50) NOT NULL,
    City       nvarchar(50) NULL,
    ReferredBy int NULL REFERENCES Customers (CustomerId)
);
CREATE TABLE Products (
    ProductId int CONSTRAINT PK_Products PRIMARY KEY,
    Name      nvarchar(50) NOT NULL,
    Category  nvarchar(50) NOT NULL,
    Price     decimal(10, 2) NOT NULL,
    Stock     int NOT NULL
);
CREATE TABLE Orders (
    OrderId    int CONSTRAINT PK_Orders PRIMARY KEY,
    CustomerId int NULL REFERENCES Customers (CustomerId),   -- NULL: a guest
    OrderDate  date NOT NULL,
    Amount     decimal(10, 2) NOT NULL
);
CREATE TABLE OrderLines (
    OrderId   int NOT NULL REFERENCES Orders (OrderId),
    ProductId int NOT NULL REFERENCES Products (ProductId),
    Quantity  int NOT NULL,
    Price     decimal(10, 2) NOT NULL,
    PRIMARY KEY (OrderId, ProductId)
);
CREATE TABLE Employees (
    EmployeeId int CONSTRAINT PK_Employees PRIMARY KEY,
    Name       nvarchar(50) NOT NULL,
    Department nvarchar(50) NOT NULL,
    Salary     int NOT NULL,
    ManagerId  int NULL REFERENCES Employees (EmployeeId)
);
CREATE TABLE Logins (
    CustomerId int NOT NULL,
    LoginDay   date NOT NULL,
    PRIMARY KEY (CustomerId, LoginDay)
);
CREATE TABLE Visits (
    CustomerId int NOT NULL,
    VisitedAt  datetime2(0) NOT NULL
);
CREATE TABLE Bookings (
    BookingId int CONSTRAINT PK_Bookings PRIMARY KEY,
    Room      nvarchar(10) NOT NULL,
    StartsAt  datetime2(0) NOT NULL,
    EndsAt    datetime2(0) NOT NULL
);
GO
INSERT INTO Customers VALUES
    (1, N'Asha', N'Delhi',  NULL),
    (2, N'Ben',  N'London', 1),
    (3, N'Chen', NULL,      1),
    (4, N'Dana', N'Delhi',  2),
    (5, N'Elif', N'Izmir',  NULL);
INSERT INTO Products VALUES
    (1, N'Helmet', N'Safety', 90, 5),
    (2, N'Lamp',   N'Light',  40, 8),
    (3, N'Lock',   N'Safety', 60, 3),
    (4, N'Bell',   N'Extras', 15, 20),
    (5, N'Pump',   N'Extras', 20, 7);
INSERT INTO Orders VALUES
    (101, 1,    '2026-01-05', 120),
    (102, 2,    '2026-01-05', 80),
    (103, 1,    '2026-01-06', 40),
    (104, 3,    '2026-01-08', 190),
    (105, 2,    '2026-01-09', 80),
    (106, 1,    '2026-01-12', 60),
    (107, 4,    '2026-01-13', 150),
    (108, NULL, '2026-01-13', 30);
INSERT INTO OrderLines VALUES
    (101, 1, 1, 90), (101, 4, 2, 15),
    (102, 2, 2, 40),
    (103, 2, 1, 40),
    (104, 1, 1, 90), (104, 2, 1, 40), (104, 3, 1, 60),
    (105, 2, 2, 40),
    (106, 3, 1, 60),
    (107, 1, 1, 90), (107, 3, 1, 60),
    (108, 4, 2, 15);
INSERT INTO Employees VALUES
    (1, N'Ivy',  N'Office',    9000, NULL),
    (2, N'Jon',  N'Sales',     5000, 1),
    (3, N'Kim',  N'Sales',     6000, 1),
    (4, N'Leo',  N'Sales',     6000, 3),
    (5, N'Mia',  N'Warehouse', 4000, 1),
    (6, N'Nils', N'Warehouse', 4500, 5),
    (7, N'Omar', N'Warehouse', 3500, 5);
INSERT INTO Logins VALUES
    (1, '2026-01-05'), (1, '2026-01-06'), (1, '2026-01-07'),
    (1, '2026-01-09'), (1, '2026-01-10'),
    (2, '2026-01-05'), (2, '2026-01-07');
INSERT INTO Visits VALUES
    (1, '2026-01-05 10:00'), (1, '2026-01-05 10:10'), (1, '2026-01-05 10:25'),
    (1, '2026-01-05 11:30'), (1, '2026-01-05 11:50'),
    (2, '2026-01-05 10:05'), (2, '2026-01-05 10:40');
INSERT INTO Bookings VALUES
    (1, N'Blue', '2026-01-05 09:00', '2026-01-05 10:00'),
    (2, N'Blue', '2026-01-05 09:30', '2026-01-05 11:00'),
    (3, N'Blue', '2026-01-05 11:00', '2026-01-05 12:00'),
    (4, N'Red',  '2026-01-05 09:00', '2026-01-05 12:00');
GO
