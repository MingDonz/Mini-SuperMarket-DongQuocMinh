using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    // Tiết 4: mô phỏng ACID - trừ kho 2 sản phẩm trong một Transaction,
    // mặt hàng thứ hai hết tồn kho thực tế nên giao dịch Rollback,
    // tồn kho mặt hàng thứ nhất được khôi phục nguyên vẹn.
    public static class Bai4_Transaction_Rollback
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 4: MÔ PHỎNG TRANSACTION ROLLBACK ===");
            using var connection = new MySqlConnection(connString);
            connection.Open();

            int stockBefore = GetStock(connection, 1);
            int stockProduct2 = GetStock(connection, 2);
            Console.WriteLine($"-> Tồn kho sản phẩm 1 trước giao dịch: {stockBefore}");
            Console.WriteLine($"-> Tồn kho sản phẩm 2 hiện tại: {stockProduct2}");

            using var transaction = connection.BeginTransaction();
            try
            {
                using (var cmd1 = new MySqlCommand(
                    "UPDATE Products SET StockQuantity = StockQuantity - 1 WHERE ProductId = 1",
                    connection, transaction))
                {
                    cmd1.ExecuteNonQuery();
                    Console.WriteLine("-> Đã trừ kho sản phẩm 1 (chưa Commit).");
                }

                // Khách mua sản phẩm 2 với số lượng vượt tồn kho thực tế.
                int requestedQuantity = stockProduct2 + 1;
                using var cmd2 = new MySqlCommand(@"
                    UPDATE Products
                    SET StockQuantity = StockQuantity - @Quantity
                    WHERE ProductId = 2 AND StockQuantity >= @Quantity",
                    connection, transaction);
                cmd2.Parameters.AddWithValue("@Quantity", requestedQuantity);
                int rowsAffected = cmd2.ExecuteNonQuery();
                if (rowsAffected == 0)
                    throw new InvalidOperationException(
                        "Mặt hàng thứ hai đã hết tồn kho thực tế!");

                transaction.Commit();
            }
            catch (Exception ex) when (ex is MySqlException || ex is InvalidOperationException)
            {
                transaction.Rollback();
                Console.WriteLine($"-> [PHÁT SINH LỖI]: {ex.Message}");
                Console.WriteLine("-> Đã Rollback toàn bộ giao dịch.");
            }

            int stockAfter = GetStock(connection, 1);
            Console.WriteLine($"-> Tồn kho sản phẩm 1 sau Rollback: {stockAfter}");
            Console.WriteLine(stockAfter == stockBefore
                ? "-> ACID đạt: tồn kho được khôi phục nguyên vẹn."
                : "-> Cảnh báo: tồn kho thay đổi, Transaction chưa đúng.");
        }

        private static int GetStock(MySqlConnection connection, int productId)
        {
            using var command = new MySqlCommand(
                "SELECT StockQuantity FROM Products WHERE ProductId = @Id", connection);
            command.Parameters.AddWithValue("@Id", productId);
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }
}
