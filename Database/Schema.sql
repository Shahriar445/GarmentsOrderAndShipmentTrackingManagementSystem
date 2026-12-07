USE GarmentsTrackingDB;
GO

-- 1. Buyers
IF OBJECT_ID('dbo.Buyers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Buyers (
        BuyerId INT IDENTITY(1,1) PRIMARY KEY,
        CompanyName NVARCHAR(150) NOT NULL,
        ContactPerson NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        Phone NVARCHAR(30) NOT NULL,
        Address NVARCHAR(300) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1
    );
END
GO

-- 2. ApplicationUsers
IF OBJECT_ID('dbo.ApplicationUsers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ApplicationUsers (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(120) NOT NULL,
        Email NVARCHAR(150) NOT NULL UNIQUE,
        UserName NVARCHAR(80) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(256) NOT NULL,
        Role NVARCHAR(30) NOT NULL CHECK (Role IN ('Admin', 'Merchandiser', 'Shipment Officer', 'Buyer')),
        BuyerId INT NULL FOREIGN KEY REFERENCES dbo.Buyers(BuyerId),
        IsActive BIT NOT NULL DEFAULT 1
    );
END
GO

-- 3. Products
IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products (
        ProductId INT IDENTITY(1,1) PRIMARY KEY,
        ProductCode NVARCHAR(50) NOT NULL UNIQUE,
        ProductName NVARCHAR(150) NOT NULL,
        Description NVARCHAR(500) NULL,
        Category NVARCHAR(80) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1
    );
END
GO

-- 4. Orders
IF OBJECT_ID('dbo.Orders', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders (
        OrderId INT IDENTITY(1,1) PRIMARY KEY,
        OrderNumber NVARCHAR(50) NOT NULL UNIQUE,
        BuyerId INT NOT NULL FOREIGN KEY REFERENCES dbo.Buyers(BuyerId),
        OrderDate DATE NOT NULL,
        ExpectedDeliveryDate DATE NOT NULL,
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        Status NVARCHAR(40) NOT NULL DEFAULT 'Pending'
            CHECK (Status IN ('Pending', 'Confirmed', 'In Production', 'Production Completed', 'Ready for Shipment', 'Cancelled')),
        CreatedBy INT NOT NULL FOREIGN KEY REFERENCES dbo.ApplicationUsers(Id)
    );
END
GO

-- 5. OrderItems
IF OBJECT_ID('dbo.OrderItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderItems (
        OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
        OrderId INT NOT NULL FOREIGN KEY REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
        ProductId INT NOT NULL FOREIGN KEY REFERENCES dbo.Products(ProductId),
        Quantity INT NOT NULL CHECK (Quantity > 0),
        UnitPrice DECIMAL(18,2) NOT NULL CHECK (UnitPrice >= 0),
        Size NVARCHAR(50) NULL,
        Color NVARCHAR(50) NULL
    );
END
GO

-- 6. OrderStatusHistories
IF OBJECT_ID('dbo.OrderStatusHistories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderStatusHistories (
        HistoryId INT IDENTITY(1,1) PRIMARY KEY,
        OrderId INT NOT NULL FOREIGN KEY REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
        Status NVARCHAR(40) NOT NULL,
        UpdatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        UpdatedBy INT NOT NULL FOREIGN KEY REFERENCES dbo.ApplicationUsers(Id),
        Remarks NVARCHAR(300) NULL
    );
END
GO

-- 7. Shipments
IF OBJECT_ID('dbo.Shipments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Shipments (
        ShipmentId INT IDENTITY(1,1) PRIMARY KEY,
        OrderId INT NOT NULL FOREIGN KEY REFERENCES dbo.Orders(OrderId),
        TrackingNumber NVARCHAR(60) NOT NULL UNIQUE,
        ShipmentDate DATE NOT NULL,
        ExpectedDeliveryDate DATE NOT NULL,
        ShippingMethod NVARCHAR(50) NOT NULL,
        Destination NVARCHAR(250) NOT NULL,
        Status NVARCHAR(30) NOT NULL DEFAULT 'Prepared'
            CHECK (Status IN ('Prepared', 'Shipped', 'In Transit', 'Delivered')),
        Remarks NVARCHAR(300) NULL
    );
END
GO

-- 8. ShipmentStatusHistories
IF OBJECT_ID('dbo.ShipmentStatusHistories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ShipmentStatusHistories (
        HistoryId INT IDENTITY(1,1) PRIMARY KEY,
        ShipmentId INT NOT NULL FOREIGN KEY REFERENCES dbo.Shipments(ShipmentId) ON DELETE CASCADE,
        Status NVARCHAR(30) NOT NULL,
        UpdatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        UpdatedBy INT NOT NULL FOREIGN KEY REFERENCES dbo.ApplicationUsers(Id),
        Remarks NVARCHAR(300) NULL
    );
END
GO

-- Helpful indexes for search/filter
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Orders_Status_OrderDate' AND object_id = OBJECT_ID('dbo.Orders'))
    CREATE INDEX IX_Orders_Status_OrderDate ON dbo.Orders(Status, OrderDate);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Shipments_Status' AND object_id = OBJECT_ID('dbo.Shipments'))
    CREATE INDEX IX_Shipments_Status ON dbo.Shipments(Status);
GO
