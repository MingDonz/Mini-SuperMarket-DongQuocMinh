using Microsoft.Data.SqlClient;

namespace CleanHouse.API.Data
{
    // Buổi 5 - Tiết 3: Stored Procedure báo cáo.
    // Script tương đương để chạy tay trong SSMS: Database/StoredProcedures.sql
    // API gọi EnsureCreated lúc khởi động để máy chưa chạy script vẫn dùng được;
    // CREATE OR ALTER nên chạy lại nhiều lần không lỗi, không mất dữ liệu.
    public static class StoredProcedureInitializer
    {
        private static readonly string[] Procedures =
        {
            @"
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
END",
            @"
CREATE OR ALTER PROCEDURE sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    -- @ToDate là mốc loại trừ: API truyền ngày cuối + 1 ngày
    -- để lấy trọn ngày cuối bất kể giờ thanh toán.
    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate < @ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END",
            @"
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
END"
        };

        public static void EnsureCreated(string connectionString)
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            foreach (var sql in Procedures)
            {
                using var command = new SqlCommand(sql, connection);
                command.ExecuteNonQuery();
            }
        }
    }
}
