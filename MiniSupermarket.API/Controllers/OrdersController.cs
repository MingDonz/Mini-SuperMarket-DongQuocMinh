using CleanHouse.API.Data;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CleanHouse.API.Controllers
{
    // Xem hóa đơn cho thu ngân: Admin xem tất cả, Cashier chỉ xem hóa đơn
    // do chính mình lập (CashierUsername khớp tên đăng nhập trong JWT).
    // Warehouse không có quyền xem hóa đơn bán hàng.
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly CleanHouseDbContext _context;

        public OrdersController(CleanHouseDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin => User.IsInRole("Admin");
        private string CurrentUsername =>
            User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

        // GET: api/orders?date=2026-12-26&keyword=HD20261226
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderListItemDto>>> GetOrders(
            [FromQuery] DateTime? date = null,
            [FromQuery] string? keyword = null)
        {
            var query = _context.Orders
                .Include(o => o.Customer)
                .AsQueryable();

            if (!IsAdmin)
                query = query.Where(o => o.CashierUsername == CurrentUsername);

            if (date.HasValue)
            {
                var from = date.Value.Date;
                var to = from.AddDays(1);
                query = query.Where(o => o.CreatedDate >= from && o.CreatedDate < to);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var key = keyword.Trim();
                query = query.Where(o =>
                    o.OrderCode.Contains(key) ||
                    (o.Customer != null &&
                     (o.Customer.CustomerName.Contains(key) ||
                      o.Customer.PhoneNumber.Contains(key))));
            }

            var orders = await query
                .OrderByDescending(o => o.CreatedDate)
                .ThenByDescending(o => o.OrderId)
                .Take(200)
                .ToListAsync();

            return Ok(orders.Select(ToListItem));
        }

        // GET: api/orders/5  (chi tiết đầy đủ để xem/in/xuất hóa đơn)
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderInvoiceDto>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound(new { message = $"Không tìm thấy hóa đơn #{id}!" });

            if (!IsAdmin && order.CashierUsername != CurrentUsername)
                return Forbid();

            return Ok(new OrderInvoiceDto
            {
                OrderId = order.OrderId,
                OrderCode = order.OrderCode,
                CreatedDate = order.CreatedDate,
                CustomerName = order.Customer?.CustomerName ?? "Khách lẻ",
                CustomerPhone = order.Customer?.PhoneNumber ?? string.Empty,
                CustomerAddress = order.Customer?.Address ?? string.Empty,
                MembershipRank = order.Customer?.MembershipRank ?? string.Empty,
                CashierUsername = order.CashierUsername,
                PaymentMethod = order.PaymentMethod,
                TotalItems = order.TotalItems,
                FinalAmount = order.FinalAmount,
                RewardPoints = order.RewardPoints,
                Items = order.OrderDetails
                    .OrderBy(d => d.OrderDetailId)
                    .Select(d => new OrderDetailItemDto
                    {
                        ProductId = d.ProductId,
                        Barcode = d.Product?.Barcode ?? string.Empty,
                        ProductName = d.Product?.ProductName ?? $"Sản phẩm #{d.ProductId}",
                        Unit = d.Product?.Unit ?? string.Empty,
                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice,
                        LineTotal = d.LineTotal
                    })
                    .ToList()
            });
        }

        private static OrderListItemDto ToListItem(Order order) => new()
        {
            OrderId = order.OrderId,
            OrderCode = order.OrderCode,
            CreatedDate = order.CreatedDate,
            CustomerName = order.Customer?.CustomerName ?? "Khách lẻ",
            CustomerPhone = order.Customer?.PhoneNumber ?? string.Empty,
            CashierUsername = order.CashierUsername,
            PaymentMethod = order.PaymentMethod,
            TotalItems = order.TotalItems,
            FinalAmount = order.FinalAmount,
            RewardPoints = order.RewardPoints
        };
    }
}
