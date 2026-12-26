using System.Data;
using System.Security.Claims;
using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CleanHouse.API.Controllers
{
    // Buổi 5 - Tiết 4/5: thanh toán POS đa bảng bọc trong SqlTransaction (ACID).
    // 1) INSERT Orders  2) INSERT OrderDetails  3) UPDATE trừ tồn kho
    // 4) UPDATE cộng điểm khách. Lỗi bất kỳ -> Rollback sạch, không dữ liệu rác.
    // Khác bản mẫu siêu thị ở 3 điểm theo schema Clean House:
    // - Orders có thêm PaymentMethod.
    // - Giá lấy từ bảng Products, không tin UnitPrice client gửi.
    // - Khách vãng lai dùng bản ghi "Khách vãng lai" (SĐT 0000000000) tự tạo
    //   trong cùng transaction vì Orders.CustomerId là khóa ngoại bắt buộc.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CheckoutController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string ConnectionString =>
            _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:DefaultConnection.");

        // POST /api/checkout (alias tương thích mẫu Buổi 4: POST /api/orders/checkout)
        [HttpPost]
        [HttpPost("/api/orders/checkout")]
        public IActionResult ProcessCheckout([FromBody] CheckoutRequestDto request)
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

            // Gộp các dòng trùng sản phẩm để kiểm tra tồn kho một lần.
            var items = request.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new CartItemCheckoutDto
                {
                    ProductId = g.Key,
                    Quantity = g.Sum(x => x.Quantity),
                    UnitPrice = g.First().UnitPrice
                })
                .ToList();

            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                var (customerId, isGuest) = ResolveCustomer(
                    connection, transaction, request);

                // Đọc giá + tồn kho thật và khóa dòng sản phẩm trong transaction.
                var lines = new List<(int ProductId, string ProductName, int Quantity, decimal UnitPrice)>();
                foreach (var item in items)
                {
                    const string checkSql = @"
                        SELECT ProductName, Price, StockQuantity
                        FROM Products WITH (UPDLOCK, HOLDLOCK)
                        WHERE ProductId = @ProductId";
                    using var cmdCheck = new SqlCommand(checkSql, connection, transaction);
                    cmdCheck.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;

                    string productName;
                    decimal unitPrice;
                    int currentStock;
                    using (var reader = cmdCheck.ExecuteReader())
                    {
                        if (!reader.Read())
                            throw new InvalidOperationException(
                                $"Không tìm thấy sản phẩm có ID: {item.ProductId}");
                        productName = reader["ProductName"].ToString() ?? string.Empty;
                        unitPrice = Convert.ToDecimal(reader["Price"]);
                        currentStock = Convert.ToInt32(reader["StockQuantity"]);
                    }

                    if (currentStock < item.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                            $"(Tồn kho thực tế: {currentStock}, Số lượng yêu cầu mua: {item.Quantity})");
                    }

                    lines.Add((item.ProductId, productName, item.Quantity, unitPrice));
                }

                var finalAmount = lines.Sum(l => l.Quantity * l.UnitPrice);
                var totalItems = lines.Sum(l => l.Quantity);
                // Cứ 10.000đ được 1 điểm; khách vãng lai không tích điểm.
                var rewardPoints = isGuest ? 0 : (int)(finalAmount / 10000);
                var orderCode =
                    $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

                // Bước 1: tạo hóa đơn, OUTPUT INSERTED lấy OrderId tự tăng.
                const string insertOrderSql = @"
                    INSERT INTO Orders
                        (OrderCode, CreatedDate, CustomerId, CashierUsername,
                         PaymentMethod, TotalItems, FinalAmount, RewardPoints)
                    OUTPUT INSERTED.OrderId
                    VALUES
                        (@OrderCode, GETDATE(), @CustomerId, @CashierUsername,
                         @PaymentMethod, @TotalItems, @FinalAmount, @RewardPoints)";
                int orderId;
                using (var cmdOrder = new SqlCommand(insertOrderSql, connection, transaction))
                {
                    cmdOrder.Parameters.Add("@OrderCode", SqlDbType.NVarChar, 50).Value = orderCode;
                    cmdOrder.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                    cmdOrder.Parameters.Add("@CashierUsername", SqlDbType.NVarChar, 50).Value = cashierUsername;
                    cmdOrder.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 50).Value = paymentMethod;
                    cmdOrder.Parameters.Add("@TotalItems", SqlDbType.Int).Value = totalItems;
                    cmdOrder.Parameters.Add("@FinalAmount", SqlDbType.Decimal).Value = finalAmount;
                    cmdOrder.Parameters.Add("@RewardPoints", SqlDbType.Int).Value = rewardPoints;
                    orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                }

                // Bước 2 + 3: chi tiết hóa đơn và trừ tồn kho.
                foreach (var line in lines)
                {
                    const string insertDetailSql = @"
                        INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                        VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)";
                    using (var cmdDetail = new SqlCommand(insertDetailSql, connection, transaction))
                    {
                        cmdDetail.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                        cmdDetail.Parameters.Add("@ProductId", SqlDbType.Int).Value = line.ProductId;
                        cmdDetail.Parameters.Add("@Quantity", SqlDbType.Int).Value = line.Quantity;
                        cmdDetail.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = line.UnitPrice;
                        cmdDetail.Parameters.Add("@LineTotal", SqlDbType.Decimal).Value =
                            line.Quantity * line.UnitPrice;
                        cmdDetail.ExecuteNonQuery();
                    }

                    // Điều kiện StockQuantity >= @Qty là chốt chặn cuối chống tồn âm
                    // khi hai quầy POS bán cùng lúc.
                    const string updateStockSql = @"
                        UPDATE Products
                        SET StockQuantity = StockQuantity - @Qty
                        WHERE ProductId = @ProductId AND StockQuantity >= @Qty";
                    using var cmdStock = new SqlCommand(updateStockSql, connection, transaction);
                    cmdStock.Parameters.Add("@Qty", SqlDbType.Int).Value = line.Quantity;
                    cmdStock.Parameters.Add("@ProductId", SqlDbType.Int).Value = line.ProductId;
                    if (cmdStock.ExecuteNonQuery() == 0)
                    {
                        throw new InvalidOperationException(
                            $"Sản phẩm '{line.ProductName}' (ID: {line.ProductId}) không đủ tồn kho!");
                    }
                }

                // Bước 4: cộng điểm cho khách thành viên.
                if (rewardPoints > 0)
                {
                    const string updatePointsSql = @"
                        UPDATE Customers
                        SET RewardPoints = RewardPoints + @Points
                        WHERE CustomerId = @CustomerId";
                    using var cmdCustomer = new SqlCommand(updatePointsSql, connection, transaction);
                    cmdCustomer.Parameters.Add("@Points", SqlDbType.Int).Value = rewardPoints;
                    cmdCustomer.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                    cmdCustomer.ExecuteNonQuery();
                }

                // Bước 5: chốt giao dịch.
                transaction.Commit();

                return Ok(new
                {
                    success = true,
                    message = "Thanh toán hóa đơn POS thành công!",
                    orderId,
                    orderCode,
                    customerId,
                    isGuestCustomer = isGuest,
                    totalItems,
                    finalAmount,
                    rewardPointsAdded = rewardPoints
                });
            }
            catch (Exception ex)
            {
                // Bước 6: hoàn tác toàn bộ, không để lại hóa đơn/tồn kho nửa vời.
                try
                {
                    transaction.Rollback();
                }
                catch (Exception rollbackEx)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                    errorDetail = ex.Message
                });
            }
        }

        // Bài mở rộng Tiết 5: DELETE /api/checkout/cancel/{orderId}
        // Hủy hóa đơn + hoàn tồn kho + trừ lại điểm, tất cả trong 1 transaction.
        // Chỉ Admin được hủy hóa đơn đã thanh toán.
        [HttpDelete("cancel/{orderId}")]
        [Authorize(Roles = "Admin")]
        public IActionResult CancelOrder(int orderId)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                int customerId;
                int pointsToDeduct;
                const string getOrderSql =
                    "SELECT CustomerId, RewardPoints FROM Orders WITH (UPDLOCK) WHERE OrderId = @OrderId";
                using (var cmdGet = new SqlCommand(getOrderSql, connection, transaction))
                {
                    cmdGet.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    using var reader = cmdGet.ExecuteReader();
                    if (!reader.Read())
                        throw new InvalidOperationException(
                            $"Không tìm thấy hóa đơn ID = {orderId} để hủy!");
                    customerId = Convert.ToInt32(reader["CustomerId"]);
                    pointsToDeduct = Convert.ToInt32(reader["RewardPoints"]);
                }

                var itemsToRestore = new List<(int ProductId, int Quantity)>();
                const string getDetailsSql =
                    "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";
                using (var cmdDetails = new SqlCommand(getDetailsSql, connection, transaction))
                {
                    cmdDetails.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    using var reader = cmdDetails.ExecuteReader();
                    while (reader.Read())
                    {
                        itemsToRestore.Add((
                            Convert.ToInt32(reader["ProductId"]),
                            Convert.ToInt32(reader["Quantity"])));
                    }
                }

                foreach (var item in itemsToRestore)
                {
                    const string restoreSql = @"
                        UPDATE Products
                        SET StockQuantity = StockQuantity + @Qty
                        WHERE ProductId = @ProductId";
                    using var cmdRestore = new SqlCommand(restoreSql, connection, transaction);
                    cmdRestore.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;
                    cmdRestore.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                    cmdRestore.ExecuteNonQuery();
                }

                if (pointsToDeduct > 0)
                {
                    const string deductSql = @"
                        UPDATE Customers
                        SET RewardPoints = CASE
                            WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                            ELSE 0
                        END
                        WHERE CustomerId = @CustomerId";
                    using var cmdDeduct = new SqlCommand(deductSql, connection, transaction);
                    cmdDeduct.Parameters.Add("@Pts", SqlDbType.Int).Value = pointsToDeduct;
                    cmdDeduct.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                    cmdDeduct.ExecuteNonQuery();
                }

                // Xóa chi tiết trước để không vi phạm khóa ngoại.
                using (var cmdDelDetails = new SqlCommand(
                           "DELETE FROM OrderDetails WHERE OrderId = @OrderId",
                           connection, transaction))
                {
                    cmdDelDetails.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    cmdDelDetails.ExecuteNonQuery();
                }

                using (var cmdDelOrder = new SqlCommand(
                           "DELETE FROM Orders WHERE OrderId = @OrderId",
                           connection, transaction))
                {
                    cmdDelOrder.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    cmdDelOrder.ExecuteNonQuery();
                }

                transaction.Commit();
                return Ok(new
                {
                    success = true,
                    message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả toàn bộ tồn kho vào CSDL!"
                });
            }
            catch (Exception ex)
            {
                try
                {
                    transaction.Rollback();
                }
                catch (Exception rollbackEx)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                    errorDetail = ex.Message
                });
            }
        }

        private static (int CustomerId, bool IsGuest) ResolveCustomer(
            SqlConnection connection, SqlTransaction transaction, CheckoutRequestDto request)
        {
            if (request.CustomerId.HasValue && request.CustomerId.Value > 0)
            {
                using var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Customers WHERE CustomerId = @CustomerId",
                    connection, transaction);
                cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId.Value;
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    throw new InvalidOperationException(
                        $"Không tìm thấy khách hàng có ID: {request.CustomerId.Value}");
                return (request.CustomerId.Value, false);
            }

            if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
            {
                using var cmd = new SqlCommand(
                    "SELECT CustomerId FROM Customers WHERE PhoneNumber = @PhoneNumber",
                    connection, transaction);
                cmd.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 15).Value =
                    request.CustomerPhone.Trim();
                var found = cmd.ExecuteScalar();
                if (found == null || found == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        $"Không tìm thấy khách hàng có SĐT: {request.CustomerPhone.Trim()}. " +
                        "Hãy tạo khách hàng trước hoặc để trống để bán cho khách vãng lai.");
                }
                return (Convert.ToInt32(found), false);
            }

            // Khách vãng lai: tìm hoặc tạo bản ghi dùng chung trong cùng transaction.
            using (var cmdFind = new SqlCommand(
                       "SELECT CustomerId FROM Customers WHERE PhoneNumber = '0000000000'",
                       connection, transaction))
            {
                var guestId = cmdFind.ExecuteScalar();
                if (guestId != null && guestId != DBNull.Value)
                    return (Convert.ToInt32(guestId), true);
            }

            const string insertGuestSql = @"
                INSERT INTO Customers (CustomerName, PhoneNumber, Address, RewardPoints, MembershipRank)
                OUTPUT INSERTED.CustomerId
                VALUES (N'Khách vãng lai', '0000000000', NULL, 0, N'Chuẩn')";
            using var cmdInsert = new SqlCommand(insertGuestSql, connection, transaction);
            return (Convert.ToInt32(cmdInsert.ExecuteScalar()), true);
        }
    }
}
