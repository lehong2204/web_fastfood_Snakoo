CREATE DATABASE FastFoodASM;
GO
USE FastFoodASM;
GO
CREATE TABLE Roles (
    RoleId INT IDENTITY PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL
);
GO
CREATE TABLE Users (
    UserId INT IDENTITY PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(20),
    Address NVARCHAR(255),
    Avatar NVARCHAR(255),
    RoleId INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);
GO
CREATE TABLE Categories (
    CategoryId INT IDENTITY PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255),
    IsActive BIT DEFAULT 1
);
GO
CREATE TABLE Foods (
    FoodId INT IDENTITY PRIMARY KEY,
    FoodName NVARCHAR(150) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Description NVARCHAR(500),
    Image NVARCHAR(255),
    CategoryId INT NOT NULL,
    AverageRating FLOAT DEFAULT 0,
    ReviewCount INT DEFAULT 0,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);
GO
CREATE TABLE FoodPriceHistories (
    FoodPriceHistoryId INT IDENTITY PRIMARY KEY,
    FoodId INT NOT NULL,
    OldPrice DECIMAL(10,2) NOT NULL,
    NewPrice DECIMAL(10,2) NOT NULL,
    ChangedAt DATETIME DEFAULT GETDATE(),
    ChangedBy INT,
    Note NVARCHAR(255),
    FOREIGN KEY (FoodId) REFERENCES Foods(FoodId),
    FOREIGN KEY (ChangedBy) REFERENCES Users(UserId)
);
GO
CREATE TABLE FoodReviews (
    FoodReviewId INT IDENTITY PRIMARY KEY,
    FoodId INT NOT NULL,
    UserId INT NOT NULL,
    Rating INT CHECK (Rating BETWEEN 1 AND 5),
    Comment NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (FoodId) REFERENCES Foods(FoodId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO
CREATE TABLE Combos (
    ComboId INT IDENTITY PRIMARY KEY,
    ComboName NVARCHAR(150) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Description NVARCHAR(500),
    Image NVARCHAR(255),
    AverageRating FLOAT DEFAULT 0,
    ReviewCount INT DEFAULT 0,
    IsActive BIT DEFAULT 1
);
GO
CREATE TABLE ComboDetails (
    ComboId INT NOT NULL,
    FoodId INT NOT NULL,
    Quantity INT NOT NULL,
    PRIMARY KEY (ComboId, FoodId),
    FOREIGN KEY (ComboId) REFERENCES Combos(ComboId),
    FOREIGN KEY (FoodId) REFERENCES Foods(FoodId)
);
GO
CREATE TABLE ComboPriceHistories (
    ComboPriceHistoryId INT IDENTITY PRIMARY KEY,
    ComboId INT NOT NULL,
    OldPrice DECIMAL(10,2) NOT NULL,
    NewPrice DECIMAL(10,2) NOT NULL,
    ChangedAt DATETIME DEFAULT GETDATE(),
    ChangedBy INT,
    Note NVARCHAR(255),
    FOREIGN KEY (ComboId) REFERENCES Combos(ComboId),
    FOREIGN KEY (ChangedBy) REFERENCES Users(UserId)
);
GO
CREATE TABLE ComboReviews (
    ComboReviewId INT IDENTITY PRIMARY KEY,
    ComboId INT NOT NULL,
    UserId INT NOT NULL,
    Rating INT CHECK (Rating BETWEEN 1 AND 5),
    Comment NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ComboId) REFERENCES Combos(ComboId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO
CREATE TABLE Orders (
    OrderId INT IDENTITY PRIMARY KEY,
    UserId INT NOT NULL,
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(12,2) NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO
CREATE TABLE OrderDetails (
    OrderDetailId INT IDENTITY PRIMARY KEY,
    OrderId INT NOT NULL,
    FoodId INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    FOREIGN KEY (FoodId) REFERENCES Foods(FoodId)
);
GO
CREATE TABLE FoodImages (
    FoodImageId INT IDENTITY PRIMARY KEY,
    FoodId INT NOT NULL,
    ImageUrl NVARCHAR(255) NOT NULL,
    FOREIGN KEY (FoodId) REFERENCES Foods(FoodId)
);
GO
CREATE TABLE ComboImages (
    ComboImageId INT IDENTITY PRIMARY KEY,
    ComboId INT NOT NULL,
    ImageUrl NVARCHAR(255) NOT NULL,
    FOREIGN KEY (ComboId) REFERENCES Combos(ComboId)
);
GO

INSERT INTO FoodImages (FoodId, ImageUrl)
VALUES (1, 'burgerbo.png');
GO