-- =========================================================================
-- Buổi 5 - Tiết 3: Stored Procedure báo cáo doanh thu (Clean House)
-- Chạy trong SSMS: chọn đúng database CleanHouseDb rồi Execute (F5).
-- API cũng tự tạo các thủ tục này lúc khởi động (StoredProcedureInitializer),
-- file này để đối soát / nộp bài và chạy tay khi cần.
-- =========================================================================

USE CleanHouseDb;
GO

CREATE OR ALTER PROCEDURE sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- Bài tập 3.1: doanh thu theo khoảng ngày.
-- @ToDate là mốc loại trừ, ví dụ lấy 01/12 đến hết 04/12:
-- EXEC sp_GetRevenueByDateRange '2026-12-01', '2026-12-05';
CREATE OR ALTER PROCEDURE sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate < @ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- Bài tập 3.2: Top 5 sản phẩm bán chạy nhất.
CREATE OR ALTER PROCEDURE sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 5
        p.ProductId,
        p.ProductName,
        SUM(d.Quantity) AS TotalQuantitySold,
        SUM(d.LineTotal) AS TotalRevenue
    FROM OrderDetails d
    INNER JOIN Products p ON p.ProductId = d.ProductId
    GROUP BY p.ProductId, p.ProductName
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
END
GO

-- Kiểm thử nhanh:
-- EXEC sp_GetRevenueByCashier;
-- EXEC sp_GetTop5SellingProducts;
