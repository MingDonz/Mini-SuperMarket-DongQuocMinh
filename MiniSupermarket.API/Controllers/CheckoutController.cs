using CleanHouse.API.Data;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CleanHouse.API.Controllers
{
    // Thanh toán POS bằng EF Core transaction (chạy được trên MySQL/SQL Server):
    // tạo hóa đơn, trừ tồn kho, cộng điểm thưởng trong cùng một giao dịch.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CheckoutController : ControllerBase
    {
        private readonly CleanHouseDbContext _context;

        public CheckoutController(CleanHouseDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [HttpPost("/api/orders/checkout")]
        public async Task<IActionResult> Checkout(
            [FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });

            var cashierUsername = !string.IsNullOrWhiteSpace(request.CashierUsername)
                ? request.CashierUsername.Trim()
                : User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrWhiteSpace(cashierUsername))
                return BadRequest(new { message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });

            var paymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod)
                ? "Tiền mặt" : request.PaymentMethod.Trim();

            var items = request.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new CartItemCheckoutDto
                {
                    ProductId = g.Key,
                    Quantity = g.Sum(i => i.Quantity)
                })
                .ToList();

            await using var transaction =
                await _context.Database.BeginTransactionAsync();
            try
            {
                Customer? customer = null;
                bool isGuest = false;
                if (request.CustomerId.HasValue)
                {
                    customer = await _context.Customers
                        .FirstOrDefaultAsync(c => c.CustomerId == request.CustomerId.Value);
                    if (customer == null)
                        return BadRequest(new { message = "Khách hàng không tồn tại." });
                }
                else if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    customer = await _context.Customers
                        .FirstOrDefaultAsync(c => c.PhoneNumber == request.CustomerPhone.Trim());
                    if (customer == null)
                        return BadRequest(new { message = "Không tìm thấy khách hàng với số điện thoại này." });
                }
                else
                {
                    isGuest = true;
                    customer = await _context.Customers
                        .FirstOrDefaultAsync(c => c.PhoneNumber == "0000000000");
                    if (customer == null)
                    {
                        customer = new Customer
                        {
                            CustomerName = "Khách vãng lai",
                            PhoneNumber = "0000000000",
                            Address = "Tại quầy",
                            RewardPoints = 0,
                            MembershipRank = "Chuẩn"
                        };
                        _context.Customers.Add(customer);
                        await _context.SaveChangesAsync();
                    }
                }

                var productIds = items.Select(i => i.ProductId).ToList();
                var products = await _context.Products
                    .Where(p => productIds.Contains(p.ProductId))
                    .ToDictionaryAsync(p => p.ProductId);

                decimal finalAmount = 0;
                int totalItems = 0;
                foreach (var item in items)
                {
                    if (!products.TryGetValue(item.ProductId, out var product))
                        return BadRequest(new { message = $"Sản phẩm {item.ProductId} không tồn tại." });
                    if (product.StockQuantity < item.Quantity)
                        return BadRequest(new
                        {
                            message = $"Sản phẩm {product.ProductName} chỉ còn {product.StockQuantity} trong kho."
                        });
                    finalAmount += product.Price * item.Quantity;
                    totalItems += item.Quantity;
                }

                int rewardPoints = isGuest ? 0 : (int)(finalAmount / 10000);
                var now = DateTime.Now;
                var order = new Order
                {
                    OrderCode = $"HD{now:yyyyMMdd-HHmmss}",
                    CreatedDate = now,
                    CustomerId = customer.CustomerId,
                    CashierUsername = cashierUsername,
                    PaymentMethod = paymentMethod,
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = rewardPoints
                };
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                foreach (var item in items)
                {
                    var product = products[item.ProductId];
                    _context.OrderDetails.Add(new OrderDetail
                    {
                        OrderId = order.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        LineTotal = product.Price * item.Quantity
                    });
                    product.StockQuantity -= item.Quantity;
                }

                if (!isGuest)
                    customer.RewardPoints += rewardPoints;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    message = "Thanh toán hóa đơn POS thành công!",
                    orderId = order.OrderId,
                    orderCode = order.OrderCode,
                    customerId = customer.CustomerId,
                    isGuestCustomer = isGuest,
                    totalItems,
                    finalAmount,
                    rewardPointsAdded = rewardPoints
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new
                {
                    success = false,
                    message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                    errorDetail = ex.Message
                });
            }
        }

        [HttpDelete("cancel/{orderId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderDetails)
                    .Include(o => o.Customer)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);
                if (order == null)
                    return NotFound(new { message = "Không tìm thấy hóa đơn." });

                foreach (var detail in order.OrderDetails)
                {
                    var product = await _context.Products
                        .FirstOrDefaultAsync(p => p.ProductId == detail.ProductId);
                    if (product != null)
                        product.StockQuantity += detail.Quantity;
                }

                if (order.Customer != null)
                    order.Customer.RewardPoints =
                        Math.Max(0, order.Customer.RewardPoints - order.RewardPoints);

                _context.OrderDetails.RemoveRange(order.OrderDetails);
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả toàn bộ tồn kho vào CSDL!"
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new
                {
                    success = false,
                    message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                    errorDetail = ex.Message
                });
            }
        }
    }
}
