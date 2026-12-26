using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CleanHouse.API.Data;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CleanHouse.API.Controllers
{
    // Buổi 4: quản trị tài khoản & phân quyền, chỉ Admin.
    // Không bao giờ trả PasswordHash ra ngoài API.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private static readonly string[] ValidRoles = { "Admin", "Cashier", "Warehouse" };
        private readonly CleanHouseDbContext _context;

        public UsersController(CleanHouseDbContext context)
        {
            _context = context;
        }

        // GET /api/users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var entities = await _context.Users.AsNoTracking()
                .OrderBy(u => u.UserId)
                .ToListAsync();
            return Ok(entities.Select(ToDto).ToList());
        }

        // GET /api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            return Ok(ToDto(user));
        }

        // POST /api/users
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
        {
            dto.Username = dto.Username.Trim();
            dto.FullName = dto.FullName.Trim();
            if (!ValidRoles.Contains(dto.Role))
                return BadRequest(new { message = "Vai trò phải là Admin, Cashier hoặc Warehouse!" });

            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });

            var user = new User
            {
                Username = dto.Username,
                // Seed thực hành lưu mật khẩu gốc; làm thật phải băm trước khi lưu.
                PasswordHash = dto.Password,
                FullName = dto.FullName,
                Role = dto.Role,
                IsActive = true
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = user.UserId }, ToDto(user));
        }

        // PUT /api/users/{id} - sửa họ tên / vai trò / trạng thái
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserUpdateDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản cần sửa!" });
            if (!ValidRoles.Contains(dto.Role))
                return BadRequest(new { message = "Vai trò phải là Admin, Cashier hoặc Warehouse!" });
            if (IsSelf(user) && (dto.Role != "Admin" || !dto.IsActive))
                return BadRequest(new { message = "Không thể tự hạ quyền hoặc tự khóa tài khoản đang đăng nhập!" });

            user.FullName = dto.FullName.Trim();
            user.Role = dto.Role;
            user.IsActive = dto.IsActive;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST /api/users/{id}/reset-password
        [HttpPost("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(
            int id, [FromBody] ResetPasswordDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản!" });

            user.PasswordHash = dto.NewPassword;
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = $"Đã đặt lại mật khẩu cho {user.Username}." });
        }

        // PUT /api/users/{id}/toggle-lock - khóa / mở khóa
        [HttpPut("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            if (IsSelf(user))
                return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập!" });

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(ToDto(user));
        }

        // DELETE /api/users/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản cần xóa!" });
            if (IsSelf(user))
                return BadRequest(new { message = "Không thể tự xóa tài khoản đang đăng nhập!" });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool IsSelf(User user) =>
            string.Equals(user.Username,
                User.FindFirstValue(ClaimTypes.Name),
                StringComparison.OrdinalIgnoreCase);

        private static UserResponseDto ToDto(User u) => new()
        {
            Id = u.UserId,
            UserId = u.UserId,
            Username = u.Username,
            FullName = u.FullName,
            Role = u.Role,
            IsActive = u.IsActive
        };
    }

    public class UserCreateDto
    {
        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 6,
            ErrorMessage = "Mật khẩu phải từ 6 đến 100 ký tự!")]
        public string Password { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Cashier";
    }

    public class UserUpdateDto
    {
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Cashier";

        public bool IsActive { get; set; } = true;
    }

    public class ResetPasswordDto
    {
        [Required, StringLength(100, MinimumLength = 6,
            ErrorMessage = "Mật khẩu mới phải từ 6 đến 100 ký tự!")]
        public string NewPassword { get; set; } = string.Empty;
    }

    public class UserResponseDto
    {
        // Id giữ tương thích DTO mẫu Buổi 4, UserId khớp schema Clean House.
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
