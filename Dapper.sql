IF DB_ID(N'LibraryLabDb') IS NULL
    CREATE DATABASE LibraryLabDb;
GO

USE LibraryLabDb;
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
CREATE TABLE dbo.Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

IF OBJECT_ID(N'dbo.Authors', N'U') IS NULL
CREATE TABLE dbo.Authors (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL
);

IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
CREATE TABLE dbo.Books (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    ReleaseDate DATETIME2 NOT NULL,
    AuthorId INT NOT NULL REFERENCES dbo.Authors(Id) ON DELETE CASCADE,
    CategoryId INT NOT NULL REFERENCES dbo.Categories(Id) ON DELETE CASCADE
);

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
CREATE TABLE dbo.Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NOT NULL
);

IF OBJECT_ID(N'dbo.Ratings', N'U') IS NULL
CREATE TABLE dbo.Ratings (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL REFERENCES dbo.Customers(Id) ON DELETE CASCADE,
    BookId INT NOT NULL REFERENCES dbo.Books(Id) ON DELETE CASCADE,
    Score INT NOT NULL CHECK (Score BETWEEN 1 AND 5),
    CONSTRAINT UQ_Ratings_Customer_Book UNIQUE (CustomerId, BookId)
);

IF OBJECT_ID(N'dbo.Tasks', N'U') IS NULL
CREATE TABLE dbo.Tasks (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    DueDate DATETIME2 NOT NULL,
    IsCompleted BIT NOT NULL DEFAULT 0
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
BEGIN
    INSERT INTO dbo.Categories (Name) VALUES (N'Fantasy'), (N'Programming'), (N'Sci-Fi');
    INSERT INTO dbo.Authors (Name) VALUES (N'Robert Martin'), (N'Frank Herbert'), (N'Brandon Sanderson');

    INSERT INTO dbo.Books (Title, Price, ReleaseDate, AuthorId, CategoryId) VALUES
        (N'Clean Code', 65.00, '2008-08-01', 1, 2),
        (N'Clean Architecture', 85.00, '2017-09-20', 1, 2),
        (N'Dune', 55.00, '1965-08-01', 2, 3),
        (N'Dune Messiah', 45.00, '1969-10-15', 2, 3),
        (N'Mistborn', 70.00, '2006-07-17', 3, 1),
        (N'The Way of Kings', 120.00, '2010-08-31', 3, 1);

    INSERT INTO dbo.Customers (FullName, Email) VALUES
        (N'Олена Коваль', N'olena@example.com'),
        (N'Іван Корчак', N'ivan@example.com'),
        (N'Марія Ткач', N'maria@example.com');

    INSERT INTO dbo.Ratings (CustomerId, BookId, Score) VALUES
        (1, 1, 5), (2, 1, 5), (3, 1, 4),
        (1, 3, 5), (2, 3, 4),
        (1, 5, 4), (3, 5, 5),
        (2, 2, 4), (3, 6, 5);
END
GO