using System.Data;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CleanHouse.API.Controllers
{
    // Buổi 5 - Tiết 3: báo cáo doanh thu bằng Stored Procedure + SqlDataReader.
    // Chỉ Admin xem dữ liệu tài chính (phân quyền hai lớp Buổi 4:
    // ẩn nút ở WinForms và chặn ở API).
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
            _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:DefaultConnection.");

        // GET /api/reports/revenue-by-cashier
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
            catch (SqlException ex)
            {
                return ProcedureError(ex);
            }
        }

        // Bài tập 3.1: GET /api/reports/revenue-by-date-range?fromDate=2026-12-01&toDate=2026-12-04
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
                    command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate.Date;
                    // +1 ngày để lấy trọn ngày cuối (thủ tục dùng CreatedDate < @ToDate).
                    command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate.Date.AddDays(1);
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
            catch (SqlException ex)
            {
                return ProcedureError(ex);
            }
        }

        // Bài tập 3.2: GET /api/reports/top5-selling-products
        [HttpGet("top5-selling-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var result = new List<TopSellingProductDto>();
            try
            {
                using var connection = new SqlConnection(ConnectionString);
                using var command = new SqlCommand("sp_GetTop5SellingProducts", connection);
                // Điểm khóa học: thiếu dòng này SQL Server hiểu nhầm tên thủ tục là SQL thường.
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
            catch (SqlException ex)
            {
                return ProcedureError(ex);
            }

            return Ok(new { success = true, data = result });
        }

        // Buổi 4 mở rộng: GET /api/reports/quick?date=2026-12-04
        // KPI cho FormQuickReport, đọc bằng ADO.NET SqlDataReader/ExecuteScalar.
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
                using var connection = new SqlConnection(ConnectionString);
                connection.Open();

                const string summarySql = @"
                    SELECT COUNT(OrderId) AS TotalOrders,
                           ISNULL(SUM(FinalAmount), 0) AS TotalRevenue
                    FROM Orders
                    WHERE CreatedDate >= @FromDate AND CreatedDate < @ToDate";
                using (var command = new SqlCommand(summarySql, connection))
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
                    SELECT TOP 1 p.ProductName, SUM(d.Quantity) AS TotalQuantity
                    FROM OrderDetails d
                    INNER JOIN Orders o ON o.OrderId = d.OrderId
                    INNER JOIN Products p ON p.ProductId = d.ProductId
                    WHERE o.CreatedDate >= @FromDate AND o.CreatedDate < @ToDate
                    GROUP BY p.ProductName
                    ORDER BY TotalQuantity DESC";
                using (var command = new SqlCommand(bestSellerSql, connection))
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
            catch (SqlException ex)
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
            string procedureName, Action<SqlCommand>? addParameters)
        {
            var result = new List<CashierRevenueDto>();
            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand(procedureName, connection);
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

        private static void AddDateRange(SqlCommand command, DateTime reportDate)
        {
            command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = reportDate;
            command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = reportDate.AddDays(1);
        }

        private IActionResult ProcedureError(SqlException ex) =>
            StatusCode(500, new
            {
                success = false,
                message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message +
                          " Kiểm tra đã chạy Update-Database và Database/StoredProcedures.sql " +
                          "trên đúng database CleanHouseDb chưa."
            });
    }
}
