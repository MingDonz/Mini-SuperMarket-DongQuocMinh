using CleanHouse.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

    // Tra cứu sản phẩm cho POS bằng EF Core (chạy được trên MySQL/SQL Server).
    [Route("api/ado-products")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public class AdoProductController : ControllerBase
    {
        private readonly CleanHouseDbContext _context;

        public AdoProductController(CleanHouseDbContext context)
        {
            _context = context;
        }

        private static ProductLookupDto ToDto(Models.Product p) => new()
        {
            ProductId = p.ProductId,
            Barcode = p.Barcode,
            ProductName = p.ProductName,
            Unit = p.Unit,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            CategoryId = p.CategoryId
        };

        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return BadRequest(new { message = "Mã vạch không được để trống!" });

            var product = await _context.Products.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Barcode == barcode.Trim());
            if (product == null)
                return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });

            return Ok(ToDto(product));
        }

        [HttpGet("disconnected-cache")]
        public async Task<IActionResult> GetProductsDisconnected()
        {
            var products = await _context.Products.AsNoTracking()
                .OrderBy(p => p.ProductId)
                .ToListAsync();
            var resultList = products.Select(ToDto).ToList();
            return Ok(new
            {
                totalLoaded = resultList.Count,
                cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = resultList
            });
        }

        [HttpGet("filter-stock")]
        public async Task<IActionResult> FilterStock([FromQuery] int minStock = 10)
        {
            if (minStock < 0)
                return BadRequest(new { message = "minStock không được âm!" });

            var products = await _context.Products.AsNoTracking()
                .Where(p => p.StockQuantity <= minStock)
                .OrderBy(p => p.StockQuantity).ThenBy(p => p.ProductId)
                .ToListAsync();
            return Ok(products.Select(ToDto).ToList());
        }

        [HttpGet("count-by-category")]
        public async Task<IActionResult> CountByCategory()
        {
            var result = await _context.Products.AsNoTracking()
                .GroupBy(p => new { p.CategoryId, p.Category!.CategoryName })
                .Select(g => new
                {
                    categoryId = g.Key.CategoryId,
                    categoryName = g.Key.CategoryName,
                    totalProducts = g.Count(),
                    totalStock = g.Sum(p => p.StockQuantity)
                })
                .OrderBy(x => x.categoryId)
                .ToListAsync();
            return Ok(result);
        }
    }
}
