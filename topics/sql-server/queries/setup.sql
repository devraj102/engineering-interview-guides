-- Tables and data for the book "SQL Server: Queries and Stored Procedures".
-- It creates its own database, InterviewShop, and works only there.
-- Run it again whenever you want fresh data. If the database exists, the script drops it
-- with everything in it, and creates a new one.

USE master;
GO
IF DB_ID('InterviewShop') IS NOT NULL
BEGIN
    -- Close all other connections to it. Otherwise, it can't be dropped.
    ALTER DATABASE InterviewShop SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE InterviewShop;
END;
GO
CREATE DATABASE InterviewShop;
GO
USE InterviewShop;
GO
-- Stop here if the database couldn't be created, so that no other database is changed.
IF DB_NAME() <> 'InterviewShop' RETURN;

CREATE TABLE Customers (CustomerId int PRIMARY KEY, Name varchar(20) NOT NULL,
                        City varchar(20) NULL, ReferredBy int NULL);
CREATE TABLE Products (ProductId int PRIMARY KEY, Name varchar(20) NOT NULL,
                       Price int NOT NULL, Stock int NOT NULL,
                       CONSTRAINT StockNotNegative CHECK (Stock >= 0));
CREATE TABLE Orders (OrderId int PRIMARY KEY, CustomerId int NOT NULL,
                     OrderDate date NOT NULL, Amount int NOT NULL);
CREATE TABLE OrderLines (OrderId int NOT NULL, ProductId int NOT NULL,
                         Quantity int NOT NULL, PRIMARY KEY (OrderId, ProductId));
CREATE TABLE Employees (EmployeeId int PRIMARY KEY, Name varchar(20) NOT NULL,
                        Department varchar(20) NOT NULL, Salary int NOT NULL,
                        ManagerId int NULL);
CREATE TABLE Subscribers (SubscriberId int PRIMARY KEY, Email varchar(50) NOT NULL);
CREATE TABLE Logins (CustomerId int NOT NULL, LoginDate date NOT NULL);

INSERT INTO Customers VALUES
    (1, 'Ann', 'Berlin', NULL), (2, 'Bob', 'Paris', 1),
    (3, 'Cara', NULL, 1),       (4, 'Dan', 'Berlin', 2);
INSERT INTO Products VALUES
    (1, 'Keyboard', 40, 10), (2, 'Mouse', 20, 5),
    (3, 'Monitor', 150, 2),  (4, 'Cable', 10, 50);
INSERT INTO Orders VALUES
    (101, 1, '2026-01-05', 120), (102, 2, '2026-01-05', 80),
    (103, 1, '2026-01-06', 40),  (104, 3, '2026-01-08', 190),
    (105, 2, '2026-01-09', 80),  (106, 1, '2026-01-12', 60);
INSERT INTO OrderLines VALUES
    (101, 1, 2), (101, 2, 2), (102, 1, 2), (103, 2, 2), (104, 1, 1),
    (104, 3, 1), (105, 2, 4), (106, 1, 1), (106, 2, 1);
INSERT INTO Employees VALUES
    (1, 'Ivy', 'IT', 9000, NULL),   (2, 'Jon', 'IT', 9000, 1),
    (3, 'Kim', 'IT', 6000, 2),      (4, 'Leo', 'Sales', 5000, 1),
    (5, 'Mia', 'Sales', 4000, 6),   (6, 'Ned', 'Sales', 3000, 4);
INSERT INTO Subscribers VALUES
    (1, 'ann@shop.test'), (2, 'bob@shop.test'), (3, 'ann@shop.test');
INSERT INTO Logins VALUES
    (1, '2026-01-01'), (1, '2026-01-02'), (1, '2026-01-03'), (1, '2026-01-05'),
    (1, '2026-01-06'), (2, '2026-01-02'), (2, '2026-01-04');
