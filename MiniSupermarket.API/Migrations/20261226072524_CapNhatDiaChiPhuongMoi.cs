using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CleanHouse.API.Migrations
{
    /// <inheritdoc />
    public partial class CapNhatDiaChiPhuongMoi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "123 Lê Lợi, Phường Bến Thành, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "45 Điện Biên Phủ, Phường Gia Định, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "88 Nam Kỳ Khởi Nghĩa, Phường Xuân Hòa, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4,
                column: "Address",
                value: "102 Quang Trung, Phường Gò Vấp, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                column: "Address",
                value: "15 Phan Xích Long, Phường Cầu Kiệu, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                column: "Address",
                value: "234 Hoàng Văn Thụ, Phường Tân Sơn Hòa, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                column: "Address",
                value: "312 Ba Tháng Hai, Phường Hòa Hưng, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                column: "Address",
                value: "56 Nguyễn Thị Thập, Phường Tân Hưng, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                column: "Address",
                value: "79 Kinh Dương Vương, Phường An Lạc, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                column: "Address",
                value: "18 Hoàng Diệu, Phường Xóm Chiếu, TP.HCM");

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 11, "405 Lê Văn Khương, Phường Thới An, TP.HCM", "Trương Đình Trọng", "Chuẩn", "0982123456", 30 },
                    { 12, "123 Long Thuận, Phường Long Phước, TP.HCM", "Lý Mỹ Lệ", "Bạc", "0904234567", 180 },
                    { 13, "67 Lũy Bán Bích, Phường Phú Thạnh, TP.HCM", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 },
                    { 14, "142 Phạm Thế Hiển, Phường Chánh Hưng, TP.HCM", "Phan Bích Thủy", "Vàng", "0936456789", 480 },
                    { 15, "89 An Dương Vương, Phường An Đông, TP.HCM", "Dương Gia Huy", "Chuẩn", "0977567890", 0 }
                });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 1,
                column: "Address",
                value: "KCN Tây Bắc Củ Chi, Xã Tân An Hội, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 2,
                column: "Address",
                value: "KCN Đồng An, Phường Bình Hòa, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 3,
                column: "Address",
                value: "Phường Bình Tân, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 4,
                column: "Address",
                value: "Phường Tân Thới Hiệp, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 5,
                column: "Address",
                value: "KCN Amata, Phường Long Bình, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 6,
                column: "Address",
                value: "KCN Tân Tạo, Phường Tân Tạo, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 7,
                column: "Address",
                value: "Phường Gò Vấp, TP.HCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 8,
                column: "Address",
                value: "Phường Tân Bình, TP.HCM");

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "SupplierId", "Address", "ContactName", "PhoneNumber", "SupplierName" },
                values: new object[,]
                {
                    { 9, "KCN Sóng Thần, Phường Dĩ An, TP.HCM", "Chị Thảo", "02839112233", "Công ty TNHH SC Johnson Việt Nam" },
                    { 10, "Phường Chánh Hưng, TP.HCM", "Anh Dũng", "02838665544", "Công ty CP Hóa phẩm Tẩy rửa Miền Nam" },
                    { 11, "Phường Bình Thạnh, TP.HCM", "Chị Hạnh", "0909777888", "Nhà phân phối Tân Tiến" },
                    { 12, "Phường Diên Hồng, TP.HCM", "Anh Gia", "0912555666", "Công ty TNHH Thương mại Dịch vụ Hoàng Gia" },
                    { 13, "KCN Lê Minh Xuân, Xã Bình Lợi, TP.HCM", "Anh Phương", "02837559988", "Công ty TNHH Hóa chất Phương Nam" },
                    { 14, "Phường Thủ Đức, TP.HCM", "Anh Đức", "0938111222", "Nhà phân phối Đức Anh" },
                    { 15, "Phường Bình Tân, TP.HCM", "Chị Việt", "02839663322", "Công ty TNHH Sản xuất Thương mại Việt Clean" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 15);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "123 Lê Lợi, Quận 1, TPHCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "45 Điện Biên Phủ, Quận Bình Thạnh, TPHCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "88 Nam Kỳ Khởi Nghĩa, Quận 3, TPHCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4,
                column: "Address",
                value: "102 Quang Trung, Quận Gò Vấp, TPHCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                column: "Address",
                value: "15 Phan Xích Long, Quận Phú Nhuận, TPHCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                column: "Address",
                value: "234 Hoàng Văn Thụ, Quận Tân Bình, TPHCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                column: "Address",
                value: "312 Ba Tháng Hai, Quận 10, TPHCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                column: "Address",
                value: "56 Nguyễn Thị Thập, Quận 7, TPHCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                column: "Address",
                value: "79 Kinh Dương Vương, Quận Bình Tân, TPHCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                column: "Address",
                value: "18 Hoàng Diệu, Quận 4, TPHCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 1,
                column: "Address",
                value: "KCN Tây Bắc Củ Chi, TPHCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 2,
                column: "Address",
                value: "KCN Đồng An, Bình Dương");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 3,
                column: "Address",
                value: "Quận Bình Tân, TPHCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 4,
                column: "Address",
                value: "Quận 12, TPHCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 5,
                column: "Address",
                value: "KCN Amata, Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 6,
                column: "Address",
                value: "KCN Tân Tạo, TPHCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 7,
                column: "Address",
                value: "Quận Gò Vấp, TPHCM");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 8,
                column: "Address",
                value: "Quận Tân Bình, TPHCM");
        }
    }
}
