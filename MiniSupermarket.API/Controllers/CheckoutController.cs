using CleanHouse.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using System.Security.Claims;

namespace CleanHouse.API.Controllers
{
    // Buổi 5 - Tiết 4+5: thanh toán POS bọc trong MySqlTransaction (ACID).
    // Tạo hóa đơn, trừ tồn kho, cộng điểm thưởng cùng Commit hoặc cùng Rollback.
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
            _configuration.GetConnectionString("MySqlConnection")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:MySqlConnection.");

        [HttpPost]
        [HttpPost("/api/orders/checkout")]
        public IActionResult Checkout([FromBody] CheckoutRequestDto request)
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

            using var connection = new MySqlConnection(ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                int customerId;
                bool isGuest = false;
                if (request.CustomerId.HasValue)
                {
                    customerId = request.CustomerId.Value;
                    if (!CustomerExists(connection, transaction, customerId))
                        throw new InvalidOperationException("Khách hàng không tồn tại.");
                }
                else if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    var found = FindCustomerByPhone(
                        connection, transaction, request.CustomerPhone.Trim());
                    if (found == null)
                        throw new InvalidOperationException(
                            "Không tìm thấy khách hàng với số điện thoại này.");
                    customerId = found.Value;
                }
                else
                {
                    isGuest = true;
                    var guest = FindCustomerByPhone(connection, transaction, "0000000000");
                    if (guest.HasValue)
                    {
                        customerId = guest.Value;
                    }
                    else
                    {
                        using var insertGuest = new MySqlCommand(@"
                            INSERT INTO Customers
                                (CustomerName, PhoneNumber, Address, RewardPoints, MembershipRank)
                            VALUES ('Khách vãng lai', '0000000000', 'Tại quầy', 0, 'Chuẩn');
                            SELECT LAST_INSERT_ID();", connection, transaction);
                        customerId = Convert.ToInt32(insertGuest.ExecuteScalar());
                    }
                }

                decimal finalAmount = 0;
                int totalItems = 0;
                var lines = new List<(int ProductId, int Quantity, decimal Price)>();
                foreach (var item in items)
                {
                    using var select = new MySqlCommand(
                        "SELECT ProductName, Price, StockQuantity FROM Products " +
                        "WHERE ProductId = @Id FOR UPDATE", connection, transaction);
                    select.Parameters.AddWithValue("@Id", item.ProductId);
                    using var reader = select.ExecuteReader();
                    if (!reader.Read())
                        throw new InvalidOperationException(
                            $"Sản phẩm {item.ProductId} không tồn tại.");
                    var productName = reader["ProductName"].ToString();
                    var price = Convert.ToDecimal(reader["Price"]);
                    var stock = Convert.ToInt32(reader["StockQuantity"]);
                    reader.Close();

                    if (stock < item.Quantity)
                        throw new InvalidOperationException(
                            $"Sản phẩm {productName} chỉ còn {stock} trong kho.");

                    lines.Add((item.ProductId, item.Quantity, price));
                    finalAmount += price * item.Quantity;
                    totalItems += item.Quantity;
                }

                int rewardPoints = isGuest ? 0 : (int)(finalAmount / 10000);
                var now = DateTime.Now;
                var orderCode = $"HD{now:yyyyMMdd-HHmmss}";

                int orderId;
                using (var insertOrder = new MySqlCommand(@"
                    INSERT INTO Orders
                        (OrderCode, CreatedDate, CustomerId, CashierUsername,
                         PaymentMethod, TotalItems, FinalAmount, RewardPoints)
                    VALUES (@Code, @Created, @CustomerId, @Cashier,
                            @Payment, @TotalItems, @FinalAmount, @Points);
                    SELECT LAST_INSERT_ID();", connection, transaction))
                {
                    insertOrder.Parameters.AddWithValue("@Code", orderCode);
                    insertOrder.Parameters.AddWithValue("@Created", now);
                    insertOrder.Parameters.AddWithValue("@CustomerId", customerId);
                    insertOrder.Parameters.AddWithValue("@Cashier", cashierUsername);
                    insertOrder.Parameters.AddWithValue("@Payment", paymentMethod);
                    insertOrder.Parameters.AddWithValue("@TotalItems", totalItems);
                    insertOrder.Parameters.AddWithValue("@FinalAmount", finalAmount);
                    insertOrder.Parameters.AddWithValue("@Points", rewardPoints);
                    orderId = Convert.ToInt32(insertOrder.ExecuteScalar());
                }

                foreach (var line in lines)
                {
                    using var insertDetail = new MySqlCommand(@"
                        INSERT INTO OrderDetails
                            (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                        VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)",
                        connection, transaction);
                    insertDetail.Parameters.AddWithValue("@OrderId", orderId);
                    insertDetail.Parameters.AddWithValue("@ProductId", line.ProductId);
                    insertDetail.Parameters.AddWithValue("@Quantity", line.Quantity);
                    insertDetail.Parameters.AddWithValue("@UnitPrice", line.Price);
                    insertDetail.Parameters.AddWithValue("@LineTotal", line.Price * line.Quantity);
                    insertDetail.ExecuteNonQuery();

                    using var updateStock = new MySqlCommand(@"
                        UPDATE Products
                        SET StockQuantity = StockQuantity - @Quantity
                        WHERE ProductId = @ProductId AND StockQuantity >= @Quantity",
                        connection, transaction);
                    updateStock.Parameters.AddWithValue("@Quantity", line.Quantity);
                    updateStock.Parameters.AddWithValue("@ProductId", line.ProductId);
                    if (updateStock.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException(
                            $"Sản phẩm {line.ProductId} không đủ tồn kho.");
                }

                if (!isGuest && rewardPoints > 0)
                {
                    using var addPoints = new MySqlCommand(
                        "UPDATE Customers SET RewardPoints = RewardPoints + @Points " +
                        "WHERE CustomerId = @CustomerId", connection, transaction);
                    addPoints.Parameters.AddWithValue("@Points", rewardPoints);
                    addPoints.Parameters.AddWithValue("@CustomerId", customerId);
                    addPoints.ExecuteNonQuery();
                }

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
                transaction.Rollback();
                return BadRequest(new
                {
                    success = false,
                    message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                    errorDetail = ex.Message
                });
            }
        }

        // Bài tập mở rộng Tiết 5: hủy hóa đơn, hoàn tồn kho, trừ điểm thưởng.
        [HttpDelete("cancel/{orderId}")]
        [Authorize(Roles = "Admin")]
        public IActionResult CancelOrder(int orderId)
        {
            using var connection = new MySqlConnection(ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                int customerId;
                int rewardPoints;
                using (var selectOrder = new MySqlCommand(
                    "SELECT CustomerId, RewardPoints FROM Orders " +
                    "WHERE OrderId = @Id FOR UPDATE", connection, transaction))
                {
                    selectOrder.Parameters.AddWithValue("@Id", orderId);
                    using var reader = selectOrder.ExecuteReader();
                    if (!reader.Read())
                    {
                        transaction.Rollback();
                        return NotFound(new { message = "Không tìm thấy hóa đơn." });
                    }
                    customerId = Convert.ToInt32(reader["CustomerId"]);
                    rewardPoints = Convert.ToInt32(reader["RewardPoints"]);
                }

                var details = new List<(int ProductId, int Quantity)>();
                using (var selectDetails = new MySqlCommand(
                    "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @Id",
                    connection, transaction))
                {
                    selectDetails.Parameters.AddWithValue("@Id", orderId);
                    using var reader = selectDetails.ExecuteReader();
                    while (reader.Read())
                    {
                        details.Add((
                            Convert.ToInt32(reader["ProductId"]),
                            Convert.ToInt32(reader["Quantity"])));
                    }
                }

                foreach (var detail in details)
                {
                    using var restore = new MySqlCommand(
                        "UPDATE Products SET StockQuantity = StockQuantity + @Quantity " +
                        "WHERE ProductId = @ProductId", connection, transaction);
                    restore.Parameters.AddWithValue("@Quantity", detail.Quantity);
                    restore.Parameters.AddWithValue("@ProductId", detail.ProductId);
                    restore.ExecuteNonQuery();
                }

                using (var deductPoints = new MySqlCommand(
                    "UPDATE Customers SET RewardPoints = GREATEST(0, RewardPoints - @Points) " +
                    "WHERE CustomerId = @CustomerId", connection, transaction))
                {
                    deductPoints.Parameters.AddWithValue("@Points", rewardPoints);
                    deductPoints.Parameters.AddWithValue("@CustomerId", customerId);
                    deductPoints.ExecuteNonQuery();
                }

                using (var deleteDetails = new MySqlCommand(
                    "DELETE FROM OrderDetails WHERE OrderId = @Id", connection, transaction))
                {
                    deleteDetails.Parameters.AddWithValue("@Id", orderId);
                    deleteDetails.ExecuteNonQuery();
                }

                using (var deleteOrder = new MySqlCommand(
                    "DELETE FROM Orders WHERE OrderId = @Id", connection, transaction))
                {
                    deleteOrder.Parameters.AddWithValue("@Id", orderId);
                    deleteOrder.ExecuteNonQuery();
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
                transaction.Rollback();
                return BadRequest(new
                {
                    success = false,
                    message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                    errorDetail = ex.Message
                });
            }
        }

        private static bool CustomerExists(
            MySqlConnection connection, MySqlTransaction transaction, int customerId)
        {
            using var command = new MySqlCommand(
                "SELECT COUNT(*) FROM Customers WHERE CustomerId = @Id",
                connection, transaction);
            command.Parameters.AddWithValue("@Id", customerId);
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        private static int? FindCustomerByPhone(
            MySqlConnection connection, MySqlTransaction transaction, string phone)
        {
            using var command = new MySqlCommand(
                "SELECT CustomerId FROM Customers WHERE PhoneNumber = @Phone",
                connection, transaction);
            command.Parameters.AddWithValue("@Phone", phone);
            var result = command.ExecuteScalar();
            return result == null || result == DBNull.Value
                ? null : Convert.ToInt32(result);
        }
    }
}
