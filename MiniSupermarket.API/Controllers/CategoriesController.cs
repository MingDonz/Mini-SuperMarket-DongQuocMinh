using CleanHouse.API.Data;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CleanHouse.API.Controllers
{
    // Buổi 3: CRUD nhóm hàng bằng EF Core async/await trên SQL Server,
    // thay hoàn toàn danh sách In-Memory ở Buổi 1/2.
    // Đọc/tìm kiếm mở cho Swagger kiểm thử; ghi dữ liệu theo RBAC Buổi 4:
    // Admin + Warehouse thêm/sửa, chỉ Admin xóa.
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly CleanHouseDbContext _context;

        public CategoriesController(CleanHouseDbContext context)
        {
            _context = context;
        }

        // GET /api/categories
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Categories.AsNoTracking()
                .OrderBy(c => c.CategoryId)
                .ToListAsync();
            return Ok(list);
        }

        // GET /api/categories/{id}
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == id);
            if (category == null)
                return NotFound(new { message = "Không tìm thấy nhóm hàng trong CSDL!" });
            return Ok(category);
        }

        // GET /api/categories/search?keyword=...
        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });

            var result = await _context.Categories.AsNoTracking()
                .Where(c => c.CategoryName.Contains(keyword.Trim()))
                .OrderBy(c => c.CategoryId)
                .ToListAsync();
            return Ok(result);
        }

        // POST /api/categories
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Category newCat)
        {
            newCat.CategoryId = 0;
            newCat.CategoryName = newCat.CategoryName.Trim();
            newCat.Description = string.IsNullOrWhiteSpace(newCat.Description)
                ? null : newCat.Description.Trim();
            newCat.Products = new List<Product>();

            if (await _context.Categories.AnyAsync(c => c.CategoryName == newCat.CategoryName))
                return Conflict(new { message = "Tên nhóm hàng đã tồn tại!" });

            _context.Categories.Add(newCat);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newCat.CategoryId }, newCat);
        }

        // PUT /api/categories/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Category updateCat)
        {
            var cat = await _context.Categories.FindAsync(id);
            if (cat == null)
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });

            var name = updateCat.CategoryName.Trim();
            if (await _context.Categories.AnyAsync(
                    c => c.CategoryName == name && c.CategoryId != id))
                return Conflict(new { message = "Tên nhóm hàng đã tồn tại!" });

            cat.CategoryName = name;
            cat.Description = string.IsNullOrWhiteSpace(updateCat.Description)
                ? null : updateCat.Description.Trim();
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/categories/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await _context.Categories.FindAsync(id);
            if (cat == null)
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });

            if (await _context.Products.AnyAsync(p => p.CategoryId == id))
                return Conflict(new { message = "Nhóm hàng đang có sản phẩm, không thể xóa!" });

            _context.Categories.Remove(cat);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
