using MySqlConnector;

namespace CleanHouse.API.Data
{
    // Buổi 5 - Tiết 3: tạo Stored Procedure báo cáo trên MySQL khi API khởi động.
    // Script tương đương để chạy tay ở Database/StoredProceduresMySql.sql.
    public static class MySqlStoredProcedureInitializer
    {
        private static readonly string[] Scripts =
        {
            "DROP PROCEDURE IF EXISTS sp_GetRevenueByCashier",
            @"CREATE PROCEDURE sp_GetRevenueByCashier()
              BEGIN
                  SELECT CashierUsername,
                         COUNT(OrderId) AS TotalOrders,
                         COALESCE(SUM(FinalAmount), 0) AS TotalRevenue,
                         COALESCE(SUM(RewardPoints), 0) AS TotalPointsAwarded
                  FROM Orders
                  GROUP BY CashierUsername
                  ORDER BY TotalRevenue DESC;
              END",
            "DROP PROCEDURE IF EXISTS sp_GetRevenueByDateRange",
            @"CREATE PROCEDURE sp_GetRevenueByDateRange(IN p_FromDate DATETIME, IN p_ToDate DATETIME)
              BEGIN
                  SELECT CashierUsername,
                         COUNT(OrderId) AS TotalOrders,
                         COALESCE(SUM(FinalAmount), 0) AS TotalRevenue,
                         COALESCE(SUM(RewardPoints), 0) AS TotalPointsAwarded
                  FROM Orders
                  WHERE CreatedDate >= p_FromDate AND CreatedDate < p_ToDate
                  GROUP BY CashierUsername
                  ORDER BY TotalRevenue DESC;
              END",
            "DROP PROCEDURE IF EXISTS sp_GetTop5SellingProducts",
            @"CREATE PROCEDURE sp_GetTop5SellingProducts()
              BEGIN
                  SELECT p.ProductId, p.ProductName,
                         SUM(d.Quantity) AS TotalQuantitySold,
                         SUM(d.LineTotal) AS TotalRevenue
                  FROM OrderDetails d
                  INNER JOIN Products p ON p.ProductId = d.ProductId
                  GROUP BY p.ProductId, p.ProductName
                  ORDER BY TotalQuantitySold DESC
                  LIMIT 5;
              END"
        };

        public static void EnsureCreated(string connectionString)
        {
            using var connection = new MySqlConnection(connectionString);
            connection.Open();
            foreach (var script in Scripts)
            {
                using var command = new MySqlCommand(script, connection);
                command.ExecuteNonQuery();
            }
        }
    }
}
