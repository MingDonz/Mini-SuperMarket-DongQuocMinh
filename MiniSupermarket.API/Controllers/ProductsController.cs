using System.ComponentModel.DataAnnotations;
using CleanHouse.API.Data;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CleanHouse.API.Controllers
{
    // Buổi 4 (nền Buổi 3): quản lý Sản phẩm & Kho, liên kết Category + Supplier.
    // Đọc: Admin/Cashier/Warehouse (POS cần tra cứu). Ghi: Admin/Warehouse. Xóa: Admin.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public class ProductsController : ControllerBase
    {
        private readonly CleanHouseDbContext _context;

        public ProductsController(CleanHouseDbContext context)
        {
            _context = context;
        }

        // GET /api/products - Eager Loading Include Category/Supplier, chiếu DTO
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var entities = await _context.Products.AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .OrderBy(p => p.ProductId)
                .ToListAsync();
            return Ok(entities.Select(ToDto).ToList());
        }

        // GET /api/products/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products.AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            return Ok(ToDto(product));
        }

        // GET /api/products/barcode/{barcode} (bản EF; bản ADO.NET ở AdoProductController)
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await _context.Products.AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.Barcode == barcode.Trim());
            if (product == null)
                return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
            return Ok(ToDto(product));
        }

        // GET /api/products/search?keyword=...&categoryId=...
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? keyword, [FromQuery] int? categoryId)
        {
            var query = _context.Products.AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var key = keyword.Trim();
                query = query.Where(p =>
                    p.ProductName.Contains(key) || p.Barcode.Contains(key));
            }
            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            var entities = await query.OrderBy(p => p.ProductId).ToListAsync();
            return Ok(entities.Select(ToDto).ToList());
        }

        // POST /api/products
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] ProductUpsertDto dto)
        {
            var error = await ValidateAsync(dto, null);
            if (error != null) return error;

            var product = new Product();
            Apply(dto, product);
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            await _context.Entry(product).Reference(p => p.Category).LoadAsync();
            await _context.Entry(product).Reference(p => p.Supplier).LoadAsync();
            return CreatedAtAction(nameof(GetById),
                new { id = product.ProductId }, ToDto(product));
        }

        // PUT /api/products/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductUpsertDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });

            var error = await ValidateAsync(dto, id);
            if (error != null) return error;

            Apply(dto, product);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/products/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });

            if (await _context.OrderDetails.AnyAsync(d => d.ProductId == id) ||
                await _context.GoodsReceiptDetails.AnyAsync(d => d.ProductId == id))
                return Conflict(new { message = "Sản phẩm đã có lịch sử bán/nhập kho, không thể xóa!" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private async Task<IActionResult?> ValidateAsync(ProductUpsertDto dto, int? currentId)
        {
            dto.Barcode = dto.Barcode.Trim();
            dto.ProductName = dto.ProductName.Trim();
            dto.Unit = dto.Unit.Trim();

            if (await _context.Products.AnyAsync(p =>
                    p.Barcode == dto.Barcode &&
                    (!currentId.HasValue || p.ProductId != currentId.Value)))
                return Conflict(new { message = "Mã vạch đã tồn tại!" });

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == dto.CategoryId))
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });

            if (!await _context.Suppliers.AnyAsync(s => s.SupplierId == dto.SupplierId))
                return BadRequest(new { message = "Nhà cung cấp không tồn tại!" });

            return null;
        }

        private static void Apply(ProductUpsertDto dto, Product product)
        {
            product.Barcode = dto.Barcode;
            product.ProductName = dto.ProductName;
            product.Unit = dto.Unit;
            product.CostPrice = dto.CostPrice;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.MinStockQuantity = dto.MinStockQuantity;
            product.CategoryId = dto.CategoryId;
            product.SupplierId = dto.SupplierId;
        }

        private static ProductResponseDto ToDto(Product p) => new()
        {
            ProductId = p.ProductId,
            Barcode = p.Barcode,
            ProductName = p.ProductName,
            Unit = p.Unit,
            CostPrice = p.CostPrice,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            MinStockQuantity = p.MinStockQuantity,
            IsLowStock = p.IsLowStock,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.CategoryName ?? string.Empty,
            SupplierId = p.SupplierId,
            SupplierName = p.Supplier?.SupplierName ?? string.Empty
        };
    }

    public class ProductUpsertDto
    {
        [Required(ErrorMessage = "Mã vạch không được để trống!")]
        [StringLength(50)]
        public string Barcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Đơn vị tính không được để trống!")]
        [StringLength(20)]
        public string Unit { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Giá nhập phải lớn hơn hoặc bằng 0!")]
        public decimal CostPrice { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0!")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm!")]
        public int StockQuantity { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Mức tồn tối thiểu không được âm!")]
        public int MinStockQuantity { get; set; } = 10;

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int SupplierId { get; set; }
    }

    public class ProductResponseDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal CostPrice { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int MinStockQuantity { get; set; }
        public bool IsLowStock { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
    }
}
