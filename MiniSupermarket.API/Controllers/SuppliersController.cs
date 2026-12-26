using CleanHouse.API.Data;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CleanHouse.API.Controllers
{
    // Nhà cung cấp: cần cho ComboBox ở FormProductManagement
    // vì Product.SupplierId là khóa ngoại bắt buộc trong schema Clean House.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Warehouse")]
    public class SuppliersController : ControllerBase
    {
        private readonly CleanHouseDbContext _context;

        public SuppliersController(CleanHouseDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Suppliers.AsNoTracking()
                .OrderBy(s => s.SupplierId)
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var supplier = await _context.Suppliers.AsNoTracking()
                .FirstOrDefaultAsync(s => s.SupplierId == id);
            if (supplier == null)
                return NotFound(new { message = "Không tìm thấy nhà cung cấp!" });
            return Ok(supplier);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });

            var key = keyword.Trim();
            var result = await _context.Suppliers.AsNoTracking()
                .Where(s => s.SupplierName.Contains(key) || s.PhoneNumber.Contains(key))
                .OrderBy(s => s.SupplierId)
                .ToListAsync();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Supplier supplier)
        {
            supplier.SupplierId = 0;
            Normalize(supplier);
            if (await _context.Suppliers.AnyAsync(s => s.PhoneNumber == supplier.PhoneNumber))
                return Conflict(new { message = "Số điện thoại nhà cung cấp đã tồn tại!" });

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById),
                new { id = supplier.SupplierId }, supplier);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Supplier update)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null)
                return NotFound(new { message = "Không tìm thấy nhà cung cấp cần sửa!" });

            Normalize(update);
            if (await _context.Suppliers.AnyAsync(
                    s => s.PhoneNumber == update.PhoneNumber && s.SupplierId != id))
                return Conflict(new { message = "Số điện thoại nhà cung cấp đã tồn tại!" });

            supplier.SupplierName = update.SupplierName;
            supplier.ContactName = update.ContactName;
            supplier.PhoneNumber = update.PhoneNumber;
            supplier.Address = update.Address;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null)
                return NotFound(new { message = "Không tìm thấy nhà cung cấp cần xóa!" });

            if (await _context.Products.AnyAsync(p => p.SupplierId == id) ||
                await _context.GoodsReceipts.AnyAsync(r => r.SupplierId == id))
                return Conflict(new { message = "Nhà cung cấp đang có sản phẩm/phiếu nhập, không thể xóa!" });

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static void Normalize(Supplier supplier)
        {
            supplier.SupplierName = supplier.SupplierName.Trim();
            supplier.ContactName = string.IsNullOrWhiteSpace(supplier.ContactName)
                ? null : supplier.ContactName.Trim();
            supplier.PhoneNumber = supplier.PhoneNumber.Trim();
            supplier.Address = string.IsNullOrWhiteSpace(supplier.Address)
                ? null : supplier.Address.Trim();
            supplier.Products = new List<Product>();
            supplier.GoodsReceipts = new List<GoodsReceipt>();
        }
    }
}
