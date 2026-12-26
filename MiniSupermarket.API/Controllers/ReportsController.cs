using CleanHouse.API.Data;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CleanHouse.API.Controllers
{
    // Báo cáo doanh thu bằng EF Core LINQ (chạy được trên MySQL/SQL Server).
    // Chỉ Admin xem dữ liệu tài chính.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly CleanHouseDbContext _context;

        public ReportsController(CleanHouseDbContext context)
        {
            _context = context;
        }

        private async Task<List<CashierRevenueDto>> RevenueByCashierAsync(
            DateTime? fromDate = null, DateTime? toDateExclusive = null)
        {
            var query = _context.Orders.AsNoTracking().AsQueryable();
            if (fromDate.HasValue)
                query = query.Where(o => o.CreatedDate >= fromDate.Value);
            if (toDateExclusive.HasValue)
                query = query.Where(o => o.CreatedDate < toDateExclusive.Value);

            var orders = await query.ToListAsync();
            return orders
                .GroupBy(o => o.CashierUsername)
                .Select(g => new CashierRevenueDto
                {
                    CashierUsername = g.Key,
                    TotalOrders = g.Count(),
                    TotalRevenue = g.Sum(o => o.FinalAmount),
                    TotalPointsAwarded = g.Sum(o => o.RewardPoints)
                })
                .OrderByDescending(x => x.TotalRevenue)
                .ToList();
        }

        [HttpGet("revenue-by-cashier")]
        public async Task<IActionResult> GetRevenueByCashier()
        {
            var data = await RevenueByCashierAsync();
            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = data.Count,
                grandTotalRevenue = data.Sum(x => x.TotalRevenue),
                data
            });
        }

        [HttpGet("revenue-by-date-range")]
        public async Task<IActionResult> GetRevenueByDateRange(
            [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            if (toDate.Date < fromDate.Date)
                return BadRequest(new { message = "toDate phải lớn hơn hoặc bằng fromDate!" });

            var data = await RevenueByCashierAsync(
                fromDate.Date, toDate.Date.AddDays(1));
            return Ok(new
            {
                success = true,
                fromDate = fromDate.ToString("yyyy-MM-dd"),
                toDate = toDate.ToString("yyyy-MM-dd"),
                totalCashiers = data.Count,
                grandTotalRevenue = data.Sum(x => x.TotalRevenue),
                data
            });
        }

        [HttpGet("top5-selling-products")]
        public async Task<IActionResult> GetTop5SellingProducts()
        {
            var details = await _context.OrderDetails.AsNoTracking()
                .Include(d => d.Product)
                .ToListAsync();
            var result = details
                .GroupBy(d => new { d.ProductId, ProductName = d.Product!.ProductName })
                .Select(g => new TopSellingProductDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    TotalQuantitySold = g.Sum(d => d.Quantity),
                    TotalRevenue = g.Sum(d => d.LineTotal)
                })
                .OrderByDescending(x => x.TotalQuantitySold)
                .Take(5)
                .ToList();
            return Ok(new { success = true, data = result });
        }

        [HttpGet("quick")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date)
        {
            var reportDate = (date ?? DateTime.Today).Date;
            var nextDate = reportDate.AddDays(1);

            var orders = await _context.Orders.AsNoTracking()
                .Where(o => o.CreatedDate >= reportDate && o.CreatedDate < nextDate)
                .ToListAsync();

            var details = await _context.OrderDetails.AsNoTracking()
                .Include(d => d.Product)
                .Include(d => d.Order)
                .Where(d => d.Order!.CreatedDate >= reportDate &&
                            d.Order.CreatedDate < nextDate)
                .ToListAsync();

            var best = details
                .GroupBy(d => d.Product!.ProductName)
                .Select(g => new { Name = g.Key, Quantity = g.Sum(d => d.Quantity) })
                .OrderByDescending(x => x.Quantity)
                .FirstOrDefault();

            return Ok(new QuickReportDto
            {
                ReportDate = reportDate.ToString("yyyy-MM-dd"),
                TotalOrders = orders.Count,
                TotalRevenue = orders.Sum(o => o.FinalAmount),
                BestSeller = best?.Name ?? "Chưa có dữ liệu",
                BestSellerQuantity = best?.Quantity ?? 0
            });
        }
    }
}
