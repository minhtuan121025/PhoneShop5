-- =============================================
-- DATABASE: PhoneShop - Web Ban Dien Thoai
-- =============================================
USE master;
GO
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'PhoneShop')
    DROP DATABASE PhoneShop;
GO
CREATE DATABASE PhoneShop;
GO
USE PhoneShop;
GO

CREATE TABLE ProductType (
    ProductTypeID INT PRIMARY KEY IDENTITY(1,1),
    TypeName      NVARCHAR(100) NOT NULL,
    Description   NVARCHAR(500),
    CreateDate    DATETIME DEFAULT GETDATE(),
    UpdateDate    DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE Product (
    ProductID   INT PRIMARY KEY IDENTITY(1,1),
    ProductName NVARCHAR(200) NOT NULL,
    PathImage   NVARCHAR(500),
    ProductType INT REFERENCES ProductType(ProductTypeID),
    Quantity    INT DEFAULT 0,
    Unit        NVARCHAR(50),
    Price       DECIMAL(18,2) DEFAULT 0,
    Description NVARCHAR(MAX),
    CreateDate  DATETIME DEFAULT GETDATE(),
    UpdateDate  DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE Users (
    UserID     INT PRIMARY KEY IDENTITY(1,1),
    Username   NVARCHAR(100) NOT NULL UNIQUE,
    Password   NVARCHAR(256) NOT NULL,
    FullName   NVARCHAR(200),
    Email      NVARCHAR(200),
    Phone      NVARCHAR(20),
    Role       NVARCHAR(20) DEFAULT 'User',
    CreateDate DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE Orders (
    OrderID    INT PRIMARY KEY IDENTITY(1,1),
    UserID     INT REFERENCES Users(UserID),
    TotalPrice DECIMAL(18,2) DEFAULT 0,
    Status     NVARCHAR(50) DEFAULT N'Cho xu ly',
    Note       NVARCHAR(500),
    CreateDate DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE OrderDetail (
    OrderDetailID INT PRIMARY KEY IDENTITY(1,1),
    OrderID       INT REFERENCES Orders(OrderID),
    ProductID     INT REFERENCES Product(ProductID),
    Quantity      INT DEFAULT 1,
    Price         DECIMAL(18,2) DEFAULT 0
);
GO

-- =============================================
-- LOAI SAN PHAM
-- =============================================
INSERT INTO ProductType (TypeName, Description) VALUES
(N'iPhone',   N'Dien thoai Apple iPhone cao cap'),
(N'Samsung',  N'Dien thoai Samsung Galaxy'),
(N'Xiaomi',   N'Dien thoai Xiaomi gia tot'),
(N'OPPO',     N'Dien thoai OPPO chup anh dep'),
(N'Vivo',     N'Dien thoai Vivo thoi trang'),
(N'Realme',   N'Dien thoai Realme hieu nang cao');
GO

-- =============================================
-- SAN PHAM (su dung anh tu internet)
-- =============================================
INSERT INTO Product (ProductName, PathImage, ProductType, Quantity, Unit, Price, Description) VALUES
(N'iPhone 15 Pro Max 256GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/i/p/iphone-15-pro-max_1.png',
 1, 50, N'Chiec', 34990000,
 N'iPhone 15 Pro Max voi chip A17 Pro, camera 48MP, man hinh Super Retina XDR 6.7 inch, khung titan cao cap'),

(N'iPhone 15 Pro 128GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/i/p/iphone-15-pro_1.png',
 1, 80, N'Chiec', 27990000,
 N'iPhone 15 Pro chip A17 Pro, camera 48MP, man hinh 6.1 inch, USB-C, khung titan'),

(N'iPhone 15 128GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/i/p/iphone-15_1_1.png',
 1, 120, N'Chiec', 22990000,
 N'iPhone 15 Dynamic Island, USB-C, camera 48MP, chip A16 Bionic'),

(N'iPhone 14 128GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/i/p/iphone-14_2.png',
 1, 100, N'Chiec', 17990000,
 N'iPhone 14 chip A15 Bionic, camera 12MP Dual, man hinh 6.1 inch Super Retina XDR'),

(N'Samsung Galaxy S24 Ultra 256GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/s/2/s24-ultra_1.png',
 2, 60, N'Chiec', 31990000,
 N'Samsung S24 Ultra but S Pen, camera 200MP, AI Galaxy, Snapdragon 8 Gen 3'),

(N'Samsung Galaxy S24+ 256GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/s/2/s24-plus_1.png',
 2, 70, N'Chiec', 23990000,
 N'Samsung Galaxy S24+ man hinh 6.7 inch, chip Snapdragon 8 Gen 3, pin 4900mAh'),

(N'Samsung Galaxy A55 5G 128GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/s/a/samsung-galaxy-a55-5g_1.png',
 2, 150, N'Chiec', 8990000,
 N'Samsung Galaxy A55 5G, RAM 8GB, bo nho 128GB, camera 50MP'),

(N'Samsung Galaxy Z Fold 5',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/s/a/samsung-galaxy-z-fold-5_3.png',
 2, 30, N'Chiec', 41990000,
 N'Samsung Galaxy Z Fold 5 man hinh gap, Snapdragon 8 Gen 2, RAM 12GB'),

(N'Xiaomi 14 Ultra 512GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/x/i/xiaomi-14-ultra_2.png',
 3, 40, N'Chiec', 22990000,
 N'Xiaomi 14 Ultra camera Leica, chip Snapdragon 8 Gen 3, sac nhanh 90W'),

(N'Xiaomi Redmi Note 13 Pro 256GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/r/e/redmi-note-13-pro_2.png',
 3, 200, N'Chiec', 6490000,
 N'Xiaomi Redmi Note 13 Pro camera 200MP, pin 5000mAh, sac nhanh 67W'),

(N'OPPO Find X7 Ultra 256GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/o/p/oppo-find-x7-ultra_1.png',
 4, 35, N'Chiec', 23990000,
 N'OPPO Find X7 Ultra camera Hasselblad, Dimensity 9300, sac nhanh 100W'),

(N'OPPO Reno 11 5G 256GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/o/p/oppo-reno11_1.png',
 4, 100, N'Chiec', 9990000,
 N'OPPO Reno 11 5G camera 50MP, sac nhanh 67W, man hinh AMOLED 120Hz'),

(N'Vivo V30 Pro 256GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/v/i/vivo-v30-pro_1.png',
 5, 90, N'Chiec', 10490000,
 N'Vivo V30 Pro camera portrait Zeiss, Dimensity 8200, sac nhanh 80W'),

(N'Realme GT 5 Pro 256GB',
 'https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/r/e/realme-gt-5-pro_1.png',
 6, 45, N'Chiec', 14990000,
 N'Realme GT 5 Pro Snapdragon 8 Gen 3, sac nhanh 240W nhanh nhat, pin 5400mAh');
GO

-- =============================================
-- USERS (mat khau: admin123 / user123)
-- =============================================
INSERT INTO Users (Username, Password, FullName, Email, Phone, Role) VALUES
('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9',
 N'Quan Tri Vien', 'admin@phoneshop.vn', '0900000001', 'Admin'),
('user1', '0a041b9462caa4a31bac3567e0b6e6fd9100787db2ab433d96f6d178cabfce90',
 N'Nguyen Van An', 'an@gmail.com', '0901234567', 'User');
GO

-- =============================================
-- STORED PROCEDURE phan trang
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetProductsPaged
    @PageNumber   INT = 1,
    @PageSize     INT = 10,
    @SearchTerm   NVARCHAR(200) = NULL,
    @ProductType  INT = NULL,
    @TotalRecords INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT @TotalRecords = COUNT(*)
    FROM Product p
    WHERE (@SearchTerm IS NULL OR p.ProductName LIKE '%'+@SearchTerm+'%' OR p.Description LIKE '%'+@SearchTerm+'%')
      AND (@ProductType IS NULL OR p.ProductType = @ProductType);

    SELECT p.*, pt.TypeName
    FROM Product p
    LEFT JOIN ProductType pt ON p.ProductType = pt.ProductTypeID
    WHERE (@SearchTerm IS NULL OR p.ProductName LIKE '%'+@SearchTerm+'%' OR p.Description LIKE '%'+@SearchTerm+'%')
      AND (@ProductType IS NULL OR p.ProductType = @ProductType)
    ORDER BY p.ProductID DESC
    OFFSET (@PageNumber-1)*@PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END;
GO

PRINT N'Database PhoneShop tao thanh cong!';
PRINT N'Admin: admin / admin123';
PRINT N'User:  user1 / user123';
GO
