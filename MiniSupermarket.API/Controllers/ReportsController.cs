using System.Data;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace CleanHouse.API.Controllers
{
    // Buổi 5 - Tiết 3: báo cáo doanh thu bằng Stored Procedure MySQL
    // + MySqlDataReader. Chỉ Admin xem dữ liệu tài chính.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string ConnectionString =>
            _configuration.GetConnectionString("MySqlConnection")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:MySqlConnection.");

        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            try
            {
                var data = ExecuteRevenueProcedure("sp_GetRevenueByCashier", null);
                return Ok(new
                {
                    success = true,
                    generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    totalCashiers = data.Count,
                    grandTotalRevenue = data.Sum(x => x.TotalRevenue),
                    data
                });
            }
            catch (MySqlException ex)
            {
                return ProcedureError(ex);
            }
        }

        // Bài tập 3.1: doanh thu theo khoảng ngày.
        [HttpGet("revenue-by-date-range")]
        public IActionResult GetRevenueByDateRange(
            [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            if (toDate.Date < fromDate.Date)
                return BadRequest(new { message = "toDate phải lớn hơn hoặc bằng fromDate!" });

            try
            {
                var data = ExecuteRevenueProcedure("sp_GetRevenueByDateRange", command =>
                {
                    command.Parameters.AddWithValue("p_FromDate", fromDate.Date);
                    // +1 ngày để lấy trọn ngày cuối (thủ tục dùng CreatedDate < p_ToDate).
                    command.Parameters.AddWithValue("p_ToDate", toDate.Date.AddDays(1));
                });
                return Ok(new
                {
                    success = true,
                    fromDate = fromDate.ToString("yyyy-MM-dd"),
                    toDate = toDate.ToString("yyyy-MM-dd"),
                    totalCashiers = data.Count,
                    grandTotalRevenue = data.Sum(x => x.TotalRevenue),
                    data
                });
            }
            catch (MySqlException ex)
            {
                return ProcedureError(ex);
            }
        }

        // Bài tập 3.2: Top 5 sản phẩm bán chạy.
        [HttpGet("top5-selling-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var result = new List<TopSellingProductDto>();
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                using var command = new MySqlCommand("sp_GetTop5SellingProducts", connection);
                // Điểm khóa học: thiếu dòng này MySQL hiểu nhầm tên thủ tục là SQL thường.
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new TopSellingProductDto
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        ProductName = reader["ProductName"].ToString() ?? string.Empty,
                        TotalQuantitySold = reader["TotalQuantitySold"] == DBNull.Value
                            ? 0 : Convert.ToInt32(reader["TotalQuantitySold"]),
                        TotalRevenue = reader["TotalRevenue"] == DBNull.Value
                            ? 0m : Convert.ToDecimal(reader["TotalRevenue"])
                    });
                }
            }
            catch (MySqlException ex)
            {
                return ProcedureError(ex);
            }

            return Ok(new { success = true, data = result });
        }

        // Buổi 4 mở rộng: KPI cho FormQuickReport bằng ADO.NET.
        [HttpGet("quick")]
        public IActionResult GetQuickReport([FromQuery] DateTime? date)
        {
            var reportDate = (date ?? DateTime.Today).Date;
            var dto = new QuickReportDto
            {
                ReportDate = reportDate.ToString("yyyy-MM-dd")
            };

            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();

                const string summarySql = @"
                    SELECT COUNT(OrderId) AS TotalOrders,
                           COALESCE(SUM(FinalAmount), 0) AS TotalRevenue
                    FROM Orders
                    WHERE CreatedDate >= @FromDate AND CreatedDate < @ToDate";
                using (var command = new MySqlCommand(summarySql, connection))
                {
                    AddDateRange(command, reportDate);
                    using var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        dto.TotalOrders = Convert.ToInt32(reader["TotalOrders"]);
                        dto.TotalRevenue = Convert.ToDecimal(reader["TotalRevenue"]);
                    }
                }

                const string bestSellerSql = @"
                    SELECT p.ProductName, SUM(d.Quantity) AS TotalQuantity
                    FROM OrderDetails d
                    INNER JOIN Orders o ON o.OrderId = d.OrderId
                    INNER JOIN Products p ON p.ProductId = d.ProductId
                    WHERE o.CreatedDate >= @FromDate AND o.CreatedDate < @ToDate
                    GROUP BY p.ProductName
                    ORDER BY TotalQuantity DESC
                    LIMIT 1";
                using (var command = new MySqlCommand(bestSellerSql, connection))
                {
                    AddDateRange(command, reportDate);
                    using var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        dto.BestSeller = reader["ProductName"].ToString() ?? dto.BestSeller;
                        dto.BestSellerQuantity = Convert.ToInt32(reader["TotalQuantity"]);
                    }
                }
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi truy vấn báo cáo: " + ex.Message
                });
            }

            return Ok(dto);
        }

        private List<CashierRevenueDto> ExecuteRevenueProcedure(
            string procedureName, Action<MySqlCommand>? addParameters)
        {
            var result = new List<CashierRevenueDto>();
            using var connection = new MySqlConnection(ConnectionString);
            using var command = new MySqlCommand(procedureName, connection);
            command.CommandType = CommandType.StoredProcedure;
            addParameters?.Invoke(command);

            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new CashierRevenueDto
                {
                    CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                    TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                    TotalRevenue = reader["TotalRevenue"] == DBNull.Value
                        ? 0m : Convert.ToDecimal(reader["TotalRevenue"]),
                    TotalPointsAwarded = reader["TotalPointsAwarded"] == DBNull.Value
                        ? 0 : Convert.ToInt32(reader["TotalPointsAwarded"])
                });
            }
            return result;
        }

        private static void AddDateRange(MySqlCommand command, DateTime reportDate)
        {
            command.Parameters.AddWithValue("@FromDate", reportDate);
            command.Parameters.AddWithValue("@ToDate", reportDate.AddDays(1));
        }

        private IActionResult ProcedureError(MySqlException ex) =>
            StatusCode(500, new
            {
                success = false,
                message = "Lỗi thực thi Stored Procedure trên MySQL: " + ex.Message +
                          " Kiểm tra đã chạy Update-Database và khởi động lại API để tạo thủ tục, " +
                          "hoặc chạy Database/StoredProceduresMySql.sql trên CleanHouseDb."
            });
    }
}
