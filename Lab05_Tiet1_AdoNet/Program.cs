using System.Text;
using Lab05_Tiet1_AdoNet.Exercises;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Buổi 5 - Tiết 1: ADO.NET căn bản trên CleanHouseDb.
// Đổi Server nếu máy dùng SQL Express: Server=.\\SQLEXPRESS
// Có thể truyền chuỗi kết nối qua biến môi trường CLEANHOUSE_CONNECTION_STRING.
string connString = Environment.GetEnvironmentVariable("CLEANHOUSE_CONNECTION_STRING")
    ?? "Server=localhost;Database=CleanHouseDb;Trusted_Connection=True;TrustServerCertificate=True;";

while (true)
{
    Console.WriteLine("\n--- THỰC HÀNH ADO.NET - TIẾT 1 ---");
    Console.WriteLine("1. Bài 1: Đếm sản phẩm (ExecuteScalar)");
    Console.WriteLine("2. Bài 2: Cập nhật tồn kho (ExecuteNonQuery + SqlParameter)");
    Console.WriteLine("3. Bài 3: Đọc danh sách (SqlDataReader)");
    Console.WriteLine("4. Bài 4: Mô phỏng Transaction Rollback (Tiết 4)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn bài: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": Bai1_DemSanPham_Scalar.Run(connString); break;
        case "2": Bai2_CapNhatTonKho_NonQuery.Run(connString); break;
        case "3": Bai3_DocDanhSach_DataReader.Run(connString); break;
        case "4": Bai4_Transaction_Rollback.Run(connString); break;
        case "0": return;
        default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
    }
}
