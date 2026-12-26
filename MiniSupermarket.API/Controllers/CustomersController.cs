using CleanHouse.API.Data;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CleanHouse.API.Controllers
{
    // Buổi 3 (bài mở rộng): phân hệ Khách hàng thân thiết bằng EF Core.
    // RBAC Buổi 4: Admin + Cashier dùng, Warehouse không; chỉ Admin xóa.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        private readonly CleanHouseDbContext _context;

        public CustomersController(CleanHouseDbContext context)
        {
            _context = context;
        }

        // GET /api/customers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Customers.AsNoTracking()
                .OrderBy(c => c.CustomerId)
                .ToListAsync();
            return Ok(list);
        }

        // GET /api/customers/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == id);
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            return Ok(customer);
        }

        // GET /api/customers/search?keyword=... (tên hoặc số điện thoại)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });

            var key = keyword.Trim();
            var result = await _context.Customers.AsNoTracking()
                .Where(c => c.CustomerName.Contains(key) || c.PhoneNumber.Contains(key))
                .OrderBy(c => c.CustomerId)
                .ToListAsync();
            return Ok(result);
        }

        // POST /api/customers
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            newCustomer.CustomerId = 0;
            Normalize(newCustomer);

            if (await _context.Customers.AnyAsync(c => c.PhoneNumber == newCustomer.PhoneNumber))
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });

            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById),
                new { id = newCustomer.CustomerId }, newCustomer);
        }

        // PUT /api/customers/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });

            Normalize(updateCustomer);
            if (await _context.Customers.AnyAsync(
                    c => c.PhoneNumber == updateCustomer.PhoneNumber && c.CustomerId != id))
                return Conflict(new { message = "Số điện thoại này đã được khách hàng khác sử dụng!" });

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/customers/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });

            if (await _context.Orders.AnyAsync(o => o.CustomerId == id))
                return Conflict(new { message = "Khách hàng đã có hóa đơn, không thể xóa!" });

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static void Normalize(Customer customer)
        {
            customer.CustomerName = customer.CustomerName.Trim();
            customer.PhoneNumber = customer.PhoneNumber.Trim();
            customer.Address = string.IsNullOrWhiteSpace(customer.Address)
                ? null : customer.Address.Trim();
            customer.MembershipRank = string.IsNullOrWhiteSpace(customer.MembershipRank)
                ? "Chuẩn" : customer.MembershipRank.Trim();
            customer.Orders = new List<Order>();
        }
    }
}
