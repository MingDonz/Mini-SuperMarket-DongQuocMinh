using CleanHouse.API.Data;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CleanHouse.API.Controllers
{
    // Nhập kho cho Warehouse/Admin (Buổi 4: thủ kho quản lý nhập xuất kho).
    // Tạo phiếu nhập tăng tồn kho trong cùng một transaction.
    [ApiController]
    [Route("api/goods-receipts")]
    [Authorize(Roles = "Admin,Warehouse")]
    public class GoodsReceiptsController : ControllerBase
    {
        private readonly CleanHouseDbContext _context;

        public GoodsReceiptsController(CleanHouseDbContext context)
        {
            _context = context;
        }

        private string CurrentUsername =>
            User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

        // GET: api/goods-receipts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GoodsReceiptListItemDto>>> GetReceipts()
        {
            var receipts = await _context.GoodsReceipts
                .Include(r => r.Supplier)
                .Include(r => r.GoodsReceiptDetails)
                .OrderByDescending(r => r.CreatedDate)
                .Take(200)
                .ToListAsync();

            return receipts.Select(r => new GoodsReceiptListItemDto
            {
                GoodsReceiptId = r.GoodsReceiptId,
                ReceiptCode = r.ReceiptCode,
                CreatedDate = r.CreatedDate,
                SupplierId = r.SupplierId,
                SupplierName = r.Supplier?.SupplierName ?? string.Empty,
                WarehouseUsername = r.WarehouseUsername,
                TotalAmount = r.TotalAmount,
                Note = r.Note,
                TotalItems = r.GoodsReceiptDetails.Sum(d => d.Quantity)
            }).ToList();
        }

        // GET: api/goods-receipts/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GoodsReceiptDto>> GetReceipt(int id)
        {
            var receipt = await _context.GoodsReceipts
                .Include(r => r.Supplier)
                .Include(r => r.GoodsReceiptDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(r => r.GoodsReceiptId == id);

            if (receipt == null)
                return NotFound(new { message = "Không tìm thấy phiếu nhập kho." });

            return new GoodsReceiptDto
            {
                GoodsReceiptId = receipt.GoodsReceiptId,
                ReceiptCode = receipt.ReceiptCode,
                CreatedDate = receipt.CreatedDate,
                SupplierId = receipt.SupplierId,
                SupplierName = receipt.Supplier?.SupplierName ?? string.Empty,
                WarehouseUsername = receipt.WarehouseUsername,
                TotalAmount = receipt.TotalAmount,
                Note = receipt.Note,
                Items = receipt.GoodsReceiptDetails.Select(d =>
                    new GoodsReceiptDetailItemDto
                    {
                        ProductId = d.ProductId,
                        Barcode = d.Product?.Barcode ?? string.Empty,
                        ProductName = d.Product?.ProductName ?? string.Empty,
                        Unit = d.Product?.Unit ?? string.Empty,
                        Quantity = d.Quantity,
                        ImportPrice = d.ImportPrice,
                        LineTotal = d.LineTotal
                    }).ToList()
            };
        }

        // POST: api/goods-receipts
        [HttpPost]
        public async Task<ActionResult<GoodsReceiptDto>> CreateReceipt(
            [FromBody] CreateGoodsReceiptDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Phiếu nhập phải có ít nhất một sản phẩm." });

            if (request.Items.Any(i => i.Quantity <= 0 || i.ImportPrice < 0))
                return BadRequest(new { message = "Số lượng phải lớn hơn 0 và giá nhập không được âm." });

            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == request.SupplierId);
            if (supplier == null)
                return BadRequest(new { message = "Nhà cung cấp không tồn tại." });

            var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToDictionaryAsync(p => p.ProductId);
            if (products.Count != productIds.Count)
                return BadRequest(new { message = "Có sản phẩm không tồn tại trong phiếu nhập." });

            await using var transaction =
                await _context.Database.BeginTransactionAsync();
            try
            {
                var now = DateTime.Now;
                var receipt = new GoodsReceipt
                {
                    ReceiptCode = $"PN{now:yyyyMMdd-HHmmss}",
                    CreatedDate = now,
                    SupplierId = request.SupplierId,
                    WarehouseUsername = CurrentUsername,
                    Note = request.Note,
                    TotalAmount = request.Items.Sum(i => i.Quantity * i.ImportPrice)
                };
                _context.GoodsReceipts.Add(receipt);
                await _context.SaveChangesAsync();

                foreach (var item in request.Items)
                {
                    _context.GoodsReceiptDetails.Add(new GoodsReceiptDetail
                    {
                        GoodsReceiptId = receipt.GoodsReceiptId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        ImportPrice = item.ImportPrice,
                        LineTotal = item.Quantity * item.ImportPrice
                    });

                    // Nhập kho làm tăng tồn kho sản phẩm tương ứng.
                    products[item.ProductId].StockQuantity += item.Quantity;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetReceipt(receipt.GoodsReceiptId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
