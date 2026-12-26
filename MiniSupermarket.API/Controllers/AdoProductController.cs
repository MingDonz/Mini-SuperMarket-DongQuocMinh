using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CleanHouse.API.Controllers
{
    // DTO tra cứu sản phẩm cho quầy POS
    public class ProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
    }

    // Buổi 5 - Tiết 2: ADO.NET thuần.
    // Connected Mode (SqlDataReader) tra barcode siêu tốc cho POS,
    // Disconnected Mode (DataTable + SqlDataAdapter) tải danh sách lưu đệm.
    [Route("api/ado-products")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public class AdoProductController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AdoProductController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string ConnectionString =>
            _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:DefaultConnection.");

        // GET /api/ado-products/barcode/{barcode}
        [HttpGet("barcode/{barcode}")]
        public IActionResult GetProductByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return BadRequest(new { message = "Mã vạch không được để trống!" });

            const string query = @"
                SELECT ProductId, Barcode, ProductName, Unit, Price, StockQuantity, CategoryId
                FROM Products
                WHERE Barcode = @Barcode";

            try
            {
                using var connection = new SqlConnection(ConnectionString);
                using var command = new SqlCommand(query, connection);
                // SqlParameter chống SQL Injection, tuyệt đối không cộng chuỗi.
                command.Parameters.Add("@Barcode", SqlDbType.NVarChar, 50).Value = barcode.Trim();

                connection.Open();
                using var reader = command.ExecuteReader();
                if (reader.Read())
                    return Ok(ReadProduct(reader));
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }

            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }

        // GET /api/ado-products/disconnected-cache
        [HttpGet("disconnected-cache")]
        public IActionResult GetProductsDisconnected()
        {
            var productTable = new DataTable("CachedProducts");
            const string query = @"
                SELECT ProductId, Barcode, ProductName, Unit, Price, StockQuantity, CategoryId
                FROM Products
                ORDER BY ProductId ASC";

            try
            {
                using var connection = new SqlConnection(ConnectionString);
                using var command = new SqlCommand(query, connection);
                using var adapter = new SqlDataAdapter(command);
                // Fill(): tự Open -> đổ vào DataTable -> tự Close.
                adapter.Fill(productTable);
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }

            // Từ đây kết nối đã đóng, chỉ thao tác trên RAM.
            var resultList = new List<ProductLookupDto>();
            foreach (DataRow row in productTable.Rows)
            {
                resultList.Add(new ProductLookupDto
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    Barcode = row["Barcode"].ToString() ?? string.Empty,
                    ProductName = row["ProductName"].ToString() ?? string.Empty,
                    Unit = row["Unit"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(row["Price"]),
                    StockQuantity = Convert.ToInt32(row["StockQuantity"]),
                    CategoryId = Convert.ToInt32(row["CategoryId"])
                });
            }

            return Ok(new
            {
                totalLoaded = productTable.Rows.Count,
                cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = resultList
            });
        }

        // Bài tập 2.1: GET /api/ado-products/filter-stock?minStock=50
        // Sản phẩm tồn kho <= minStock để cảnh báo nhập thêm hàng.
        [HttpGet("filter-stock")]
        public IActionResult FilterByStock([FromQuery] int minStock = 50)
        {
            if (minStock < 0)
                return BadRequest(new { message = "minStock không được âm!" });

            const string query = @"
                SELECT ProductId, Barcode, ProductName, Unit, Price, StockQuantity, CategoryId
                FROM Products
                WHERE StockQuantity <= @MinStock
                ORDER BY StockQuantity ASC, ProductId ASC";

            try
            {
                using var connection = new SqlConnection(ConnectionString);
                using var command = new SqlCommand(query, connection);
                command.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock;

                connection.Open();
                using var reader = command.ExecuteReader();
                var result = new List<ProductLookupDto>();
                while (reader.Read())
                    result.Add(ReadProduct(reader));
                return Ok(result);
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }
        }

        // Bài tập 2.2: GET /api/ado-products/count-by-category
        // Đếm sản phẩm theo nhóm bằng DataTable (Disconnected Mode).
        [HttpGet("count-by-category")]
        public IActionResult CountByCategory()
        {
            var table = new DataTable("ProductCountByCategory");
            const string query = @"
                SELECT c.CategoryId, c.CategoryName, COUNT(p.ProductId) AS Total
                FROM Categories c
                LEFT JOIN Products p ON p.CategoryId = c.CategoryId
                GROUP BY c.CategoryId, c.CategoryName
                ORDER BY c.CategoryId ASC";

            try
            {
                using var connection = new SqlConnection(ConnectionString);
                using var command = new SqlCommand(query, connection);
                using var adapter = new SqlDataAdapter(command);
                adapter.Fill(table);
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }

            var result = new List<object>();
            foreach (DataRow row in table.Rows)
            {
                result.Add(new
                {
                    categoryId = Convert.ToInt32(row["CategoryId"]),
                    categoryName = row["CategoryName"].ToString() ?? string.Empty,
                    total = Convert.ToInt32(row["Total"])
                });
            }
            return Ok(result);
        }

        private static ProductLookupDto ReadProduct(SqlDataReader reader) => new()
        {
            ProductId = Convert.ToInt32(reader["ProductId"]),
            Barcode = reader["Barcode"].ToString() ?? string.Empty,
            ProductName = reader["ProductName"].ToString() ?? string.Empty,
            Unit = reader["Unit"].ToString() ?? string.Empty,
            Price = Convert.ToDecimal(reader["Price"]),
            StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
            CategoryId = Convert.ToInt32(reader["CategoryId"])
        };
    }
}
