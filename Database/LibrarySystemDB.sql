/* LibrarySystemDB.sql */
IF DB_ID(N'LibrarySystemDB') IS NULL
BEGIN
    CREATE DATABASE LibrarySystemDB;
END
GO

USE LibrarySystemDB;
GO

/* Create Tables (idempotent) */
IF OBJECT_ID('dbo.Books', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books (
        BookId INT IDENTITY(1,1) PRIMARY KEY,
        ISBN NVARCHAR(20) UNIQUE NOT NULL,
        Title NVARCHAR(200) NOT NULL,
        Author NVARCHAR(100) NOT NULL,
        PublicationYear INT NULL,
        Publisher NVARCHAR(100) NULL,
        Category NVARCHAR(50) NULL,
        AvailableCopies INT NOT NULL DEFAULT 1,
        TotalCopies INT NOT NULL DEFAULT 1,
        CONSTRAINT CHK_AvailableCopies CHECK (AvailableCopies >= 0 AND AvailableCopies <= TotalCopies)
    );
END
GO

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        Email NVARCHAR(100) UNIQUE NOT NULL,
        Phone NVARCHAR(20) NULL,
        RegistrationDate DATETIME DEFAULT GETDATE()
    );
END
GO

IF OBJECT_ID('dbo.Borrowings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Borrowings (
        BorrowingId INT IDENTITY(1,1) PRIMARY KEY,
        BookId INT NOT NULL,
        UserId INT NOT NULL,
        BorrowDate DATETIME DEFAULT GETDATE(),
        DueDate DATETIME NOT NULL,
        ReturnDate DATETIME NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Borrowed',
        CONSTRAINT FK_Borrowings_Books FOREIGN KEY (BookId) REFERENCES dbo.Books(BookId),
        CONSTRAINT FK_Borrowings_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT CHK_Status CHECK (Status IN ('Borrowed', 'Returned')),
        CONSTRAINT CHK_DueDate CHECK (DueDate > BorrowDate),
        CONSTRAINT CHK_ReturnDate CHECK (ReturnDate IS NULL OR ReturnDate >= BorrowDate)
    );
END
GO

/* Indexes (idempotent) */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Books_ISBN' AND object_id = OBJECT_ID('dbo.Books'))
    CREATE INDEX IX_Books_ISBN ON dbo.Books(ISBN);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Books_Title' AND object_id = OBJECT_ID('dbo.Books'))
    CREATE INDEX IX_Books_Title ON dbo.Books(Title);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Books_Author' AND object_id = OBJECT_ID('dbo.Books'))
    CREATE INDEX IX_Books_Author ON dbo.Books(Author);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Users_Email' AND object_id = OBJECT_ID('dbo.Users'))
    CREATE INDEX IX_Users_Email ON dbo.Users(Email);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Borrowings_BookId' AND object_id = OBJECT_ID('dbo.Borrowings'))
    CREATE INDEX IX_Borrowings_BookId ON dbo.Borrowings(BookId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Borrowings_UserId' AND object_id = OBJECT_ID('dbo.Borrowings'))
    CREATE INDEX IX_Borrowings_UserId ON dbo.Borrowings(UserId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Borrowings_Status' AND object_id = OBJECT_ID('dbo.Borrowings'))
    CREATE INDEX IX_Borrowings_Status ON dbo.Borrowings(Status);
GO

/* Seed Data (safe re-run) */
SET NOCOUNT ON;

BEGIN TRAN;

-- Seed Users
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    INSERT INTO dbo.Users (FirstName, LastName, Email, Phone, RegistrationDate)
    VALUES ('Omar', 'Alshaar', 'omar.alshaar@example.com', '0947652', GETDATE()),
           ('Maher', 'mohanna', 'maher.moh@example.com', '0985423', GETDATE()),
           ('Kamel', 'Mohammad', 'kamel.moh@example.com', '0345671', GETDATE());
END

-- Seed Books
IF NOT EXISTS (SELECT 1 FROM dbo.Books)
BEGIN
    DECLARE @now INT = YEAR(GETDATE());
    INSERT INTO dbo.Books (ISBN, Title, Author, PublicationYear, Publisher, Category, AvailableCopies, TotalCopies)
    VALUES 
     ('9780000000011', 'Clean Code', 'Robert C. Martin', 2008, 'Prentice Hall', 'Programming', 3, 3),
     ('9780000000012', 'The Pragmatic Programmer', 'Andrew Hunt', 1999, 'Addison-Wesley', 'Programming', 2, 2),
     ('9780000000013', 'Design Patterns', 'Erich Gamma', 1994, 'Addison-Wesley', 'Programming', 4, 4),
     ('9780000000014', 'Introduction to Algorithms', 'CLRS', 2009, 'MIT Press', 'Algorithms', 5, 5),
     ('9780000000015', 'Domain-Driven Design', 'Eric Evans', 2003, 'Addison-Wesley', 'Architecture', 2, 2);
END

-- Seed Borrowings (create a couple of active borrowings and one returned)
IF NOT EXISTS (SELECT 1 FROM dbo.Borrowings)
BEGIN
    DECLARE @bookCleanCode INT = (SELECT TOP 1 BookId FROM dbo.Books WHERE Title = 'Clean Code');
    DECLARE @bookPragProg INT = (SELECT TOP 1 BookId FROM dbo.Books WHERE Title = 'The Pragmatic Programmer');
    DECLARE @userAlice INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Email = 'alice.johnson@example.com');
    DECLARE @userBob INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Email = 'bob.smith@example.com');

    -- Active borrowing: Alice borrows Clean Code
    INSERT INTO dbo.Borrowings (BookId, UserId, BorrowDate, DueDate, Status)
    VALUES (@bookCleanCode, @userAlice, DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, 12, GETDATE()), 'Borrowed');

    -- Active borrowing: Bob borrows Pragmatic Programmer
    INSERT INTO dbo.Borrowings (BookId, UserId, BorrowDate, DueDate, Status)
    VALUES (@bookPragProg, @userBob, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, 9, GETDATE()), 'Borrowed');

    -- Returned borrowing (example history)
    INSERT INTO dbo.Borrowings (BookId, UserId, BorrowDate, DueDate, ReturnDate, Status)
    VALUES (@bookCleanCode, @userBob, DATEADD(DAY, -30, GETDATE()), DATEADD(DAY, -16, GETDATE()), DATEADD(DAY, -15, GETDATE()), 'Returned');

    -- Adjust availability to reflect the two active borrowings
    UPDATE dbo.Books SET AvailableCopies = CASE 
        WHEN Title = 'Clean Code' THEN CASE WHEN AvailableCopies > 0 THEN AvailableCopies - 1 ELSE 0 END
        WHEN Title = 'The Pragmatic Programmer' THEN CASE WHEN AvailableCopies > 0 THEN AvailableCopies - 1 ELSE 0 END
        ELSE AvailableCopies
    END;
END

COMMIT TRAN;
GO