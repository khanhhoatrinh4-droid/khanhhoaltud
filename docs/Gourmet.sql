USE [Gourmet_Buoi5];
SET NOCOUNT ON;

-- 1. Hàng hóa
SELECT ProductId, Barcode, ProductName, Price, StockQuantity, CategoryId
FROM dbo.Products ORDER BY ProductId;

-- 2. Nhóm hàng
SELECT CategoryId, CategoryName, Description FROM dbo.Categories ORDER BY CategoryId;

-- 3. Khách hàng
SELECT CustomerId, CustomerName, PhoneNumber, Address, RewardPoints, MembershipRank
FROM dbo.Customers ORDER BY CustomerId;

-- 4. Hóa đơn mới nhất
SELECT OrderId, OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints
FROM dbo.Orders ORDER BY OrderId DESC;

-- 5. Chi tiết hóa đơn
SELECT OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, LineTotal
FROM dbo.OrderDetails ORDER BY OrderId DESC, OrderDetailId;

-- 6. Tài khoản nhân viên
SELECT UserId, Username, FullName, Role, IsActive FROM dbo.Users ORDER BY UserId;
