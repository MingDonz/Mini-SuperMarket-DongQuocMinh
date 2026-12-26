using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace CleanHouse.API.Controllers
{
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

    // Buổi 5 - Tiết 2: ADO.NET thuần trên MySQL.
    // Connected Mode (MySqlDataReader) tra barcode cho POS,
    // Disconnected Mode (DataTable + MySqlDataAdapter) tải danh sách lưu đệm.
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
            _configuration.GetConnectionString("MySqlConnection")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:MySqlConnection.");

        private static ProductLookupDto ReadProduct(MySqlDataReader reader) => new()
        {
            ProductId = Convert.ToInt32(reader["ProductId"]),
            Barcode = reader["Barcode"].ToString() ?? string.Empty,
            ProductName = reader["ProductName"].ToString() ?? string.Empty,
            Unit = reader["Unit"].ToString() ?? string.Empty,
            Price = Convert.ToDecimal(reader["Price"]),
            StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
            CategoryId = Convert.ToInt32(reader["CategoryId"])
        };

        private const string ProductColumns =
            "SELECT ProductId, Barcode, ProductName, Unit, Price, StockQuantity, CategoryId FROM Products ";

        [HttpGet("barcode/{barcode}")]
        public IActionResult GetByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return BadRequest(new { message = "Mã vạch không được để trống!" });

            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                using var command = new MySqlCommand(
                    ProductColumns + "WHERE Barcode = @Barcode", connection);
                command.Parameters.AddWithValue("@Barcode", barcode.Trim());
                connection.Open();
                using var reader = command.ExecuteReader();
                if (reader.Read())
                    return Ok(ReadProduct(reader));
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }

            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }

        [HttpGet("disconnected-cache")]
        public IActionResult GetProductsDisconnected()
        {
            var productTable = new DataTable();
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                using var adapter = new MySqlDataAdapter(
                    ProductColumns + "ORDER BY ProductId ASC", connection);
                adapter.Fill(productTable);
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }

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

        // Bài tập 2.1: sản phẩm tồn kho thấp để cảnh báo nhập hàng.
        [HttpGet("filter-stock")]
        public IActionResult FilterStock([FromQuery] int minStock = 10)
        {
            if (minStock < 0)
                return BadRequest(new { message = "minStock không được âm!" });

            var result = new List<ProductLookupDto>();
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                using var command = new MySqlCommand(
                    ProductColumns + "WHERE StockQuantity <= @MinStock ORDER BY StockQuantity ASC, ProductId ASC",
                    connection);
                command.Parameters.AddWithValue("@MinStock", minStock);
                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                    result.Add(ReadProduct(reader));
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }

            return Ok(result);
        }

        // Bài tập 2.2: đếm sản phẩm theo danh mục bằng DataTable.
        [HttpGet("count-by-category")]
        public IActionResult CountByCategory()
        {
            var table = new DataTable();
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                using var adapter = new MySqlDataAdapter(@"
                    SELECT c.CategoryId, c.CategoryName,
                           COUNT(p.ProductId) AS TotalProducts,
                           COALESCE(SUM(p.StockQuantity), 0) AS TotalStock
                    FROM Categories c
                    LEFT JOIN Products p ON p.CategoryId = c.CategoryId
                    GROUP BY c.CategoryId, c.CategoryName
                    ORDER BY c.CategoryId ASC", connection);
                adapter.Fill(table);
            }
            catch (MySqlException ex)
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
                    totalProducts = Convert.ToInt32(row["TotalProducts"]),
                    totalStock = Convert.ToInt32(row["TotalStock"])
                });
            }
            return Ok(result);
        }
    }
}
