USE master;
GO

IF DB_ID('ExpenseTrackerDb') IS NULL
BEGIN
    CREATE DATABASE ExpenseTrackerDb;
END
GO

USE ExpenseTrackerDb;
GO

-- 001-create-users.sql

CREATE TABLE Users
(
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    Email NVARCHAR(255) NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL
);
GO

-- 002-create-expenses.sql

CREATE TABLE Expenses
(
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    Description NVARCHAR(200) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    ExpenseDate DATETIME2 NOT NULL,

    CONSTRAINT FK_Expenses_Users
        FOREIGN KEY (UserId)
        REFERENCES Users(Id)
);
GO

-- 003-seed-data.sql

DECLARE @UserId UNIQUEIDENTIFIER =
'11111111-1111-1111-1111-111111111111';

INSERT INTO Users
(
    Id,
    Email,
    PasswordHash,
    CreatedAt
)
VALUES
(
    @UserId,
    'demo@expensetracker.com',
    '$2a$11$ReplaceWithRealHash',
    GETUTCDATE()
);