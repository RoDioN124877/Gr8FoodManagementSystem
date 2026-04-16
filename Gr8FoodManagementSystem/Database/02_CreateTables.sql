IF OBJECT_ID(N'Roles', N'U') IS NULL
BEGIN
    CREATE TABLE Roles
    (
        RoleId INT IDENTITY(1,1) PRIMARY KEY,
        RoleName NVARCHAR(50) NOT NULL UNIQUE
    );
END;

IF OBJECT_ID(N'Users', N'U') IS NULL
BEGIN
    CREATE TABLE Users
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        RoleId INT NOT NULL,
        LoginId NVARCHAR(50) NOT NULL UNIQUE,
        [Password] NVARCHAR(100) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
    );
END;

IF OBJECT_ID(N'UserProfiles', N'U') IS NULL
BEGIN
    CREATE TABLE UserProfiles
    (
        UserId INT PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NULL,
        Phone NVARCHAR(30) NULL,
        Address NVARCHAR(200) NULL,
        WalletBalance DECIMAL(10,2) NOT NULL DEFAULT 0,
        CONSTRAINT FK_UserProfiles_Users FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
    );
END;

IF OBJECT_ID(N'Categories', N'U') IS NULL
BEGIN
    CREATE TABLE Categories
    (
        CategoryId INT IDENTITY(1,1) PRIMARY KEY,
        CategoryName NVARCHAR(50) NOT NULL UNIQUE
    );
END;

IF OBJECT_ID(N'MenuItems', N'U') IS NULL
BEGIN
    CREATE TABLE MenuItems
    (
        MenuItemId INT IDENTITY(1,1) PRIMARY KEY,
        CategoryId INT NOT NULL,
        ItemName NVARCHAR(100) NOT NULL,
        [Description] NVARCHAR(250) NULL,
        Price DECIMAL(10,2) NOT NULL,
        IsAvailable BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_MenuItems_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
    );
END;

IF OBJECT_ID(N'Orders', N'U') IS NULL
BEGIN
    CREATE TABLE Orders
    (
        OrderId INT IDENTITY(1,1) PRIMARY KEY,
        CustomerUserId INT NOT NULL,
        AssignedChefUserId INT NULL,
        Status NVARCHAR(30) NOT NULL,
        TotalAmount DECIMAL(10,2) NOT NULL,
        OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
        LastUpdated DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Orders_Customer FOREIGN KEY (CustomerUserId) REFERENCES Users(UserId),
        CONSTRAINT FK_Orders_Chef FOREIGN KEY (AssignedChefUserId) REFERENCES Users(UserId)
    );
END;

IF OBJECT_ID(N'OrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE OrderItems
    (
        OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
        OrderId INT NOT NULL,
        MenuItemId INT NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(10,2) NOT NULL,
        LineTotal DECIMAL(10,2) NOT NULL,
        CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId) ON DELETE CASCADE,
        CONSTRAINT FK_OrderItems_MenuItems FOREIGN KEY (MenuItemId) REFERENCES MenuItems(MenuItemId)
    );
END;

IF OBJECT_ID(N'WalletTransactions', N'U') IS NULL
BEGIN
    CREATE TABLE WalletTransactions
    (
        WalletTransactionId INT IDENTITY(1,1) PRIMARY KEY,
        CustomerUserId INT NOT NULL,
        TransactionType NVARCHAR(20) NOT NULL,
        Amount DECIMAL(10,2) NOT NULL,
        BalanceAfter DECIMAL(10,2) NOT NULL,
        ReferenceOrderId INT NULL,
        Notes NVARCHAR(200) NULL,
        TransactionDate DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_WalletTransactions_Users FOREIGN KEY (CustomerUserId) REFERENCES Users(UserId),
        CONSTRAINT FK_WalletTransactions_Orders FOREIGN KEY (ReferenceOrderId) REFERENCES Orders(OrderId)
    );
END;

IF OBJECT_ID(N'Feedback', N'U') IS NULL
BEGIN
    CREATE TABLE Feedback
    (
        FeedbackId INT IDENTITY(1,1) PRIMARY KEY,
        OrderId INT NOT NULL UNIQUE,
        CustomerUserId INT NOT NULL,
        Comments NVARCHAR(500) NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Feedback_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
        CONSTRAINT FK_Feedback_Users FOREIGN KEY (CustomerUserId) REFERENCES Users(UserId)
    );
END;

IF OBJECT_ID(N'FeedbackResponses', N'U') IS NULL
BEGIN
    CREATE TABLE FeedbackResponses
    (
        FeedbackResponseId INT IDENTITY(1,1) PRIMARY KEY,
        FeedbackId INT NOT NULL UNIQUE,
        ManagerUserId INT NOT NULL,
        ResponseText NVARCHAR(500) NOT NULL,
        ResponseDate DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_FeedbackResponses_Feedback FOREIGN KEY (FeedbackId) REFERENCES Feedback(FeedbackId) ON DELETE CASCADE,
        CONSTRAINT FK_FeedbackResponses_Users FOREIGN KEY (ManagerUserId) REFERENCES Users(UserId)
    );
END;
