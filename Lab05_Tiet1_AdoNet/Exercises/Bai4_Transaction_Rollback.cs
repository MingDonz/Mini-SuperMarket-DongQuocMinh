using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    // Tiết 4: mô phỏng ACID - trừ kho 2 sản phẩm trong một Transaction,
    // sản phẩm thứ hai cố tình gây lỗi để quan sát Rollback khôi phục sản phẩm 1.
    public static class Bai4_Transaction_Rollback
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 4: MÔ PHỎNG TRANSACTION ROLLBACK ===");
            using var connection = new MySqlConnection(connString);
            connection.Open();

            int stockBefore = GetStock(connection, 1);
            Console.WriteLine($"-> Tồn kho sản phẩm 1 trước giao dịch: {stockBefore}");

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

                // Cố tình gây lỗi: bảng không tồn tại.
                using var cmd2 = new MySqlCommand(
                    "UPDATE BangKhongTonTai SET StockQuantity = 0 WHERE ProductId = 2",
                    connection, transaction);
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch (MySqlException ex)
            {
                transaction.Rollback();
                Console.WriteLine($"-> Lỗi xảy ra: {ex.Message}");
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
