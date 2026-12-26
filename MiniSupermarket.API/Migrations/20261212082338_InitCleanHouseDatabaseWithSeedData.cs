using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CleanHouse.API.Migrations
{
    /// <inheritdoc />
    public partial class InitCleanHouseDatabaseWithSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    SupplierId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ContactName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.SupplierId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceipts",
                columns: table => new
                {
                    GoodsReceiptId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceiptCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    WarehouseUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceipts", x => x.GoodsReceiptId);
                    table.ForeignKey(
                        name: "FK_GoodsReceipts_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    MinStockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceiptDetails",
                columns: table => new
                {
                    GoodsReceiptDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoodsReceiptId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    ImportPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceiptDetails", x => x.GoodsReceiptDetailId);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptDetails_GoodsReceipts_GoodsReceiptId",
                        column: x => x.GoodsReceiptId,
                        principalTable: "GoodsReceipts",
                        principalColumn: "GoodsReceiptId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Nước giặt & xả vải", "Nước giặt, bột giặt, nước xả vải các loại" },
                    { 2, "Nước rửa chén", "Nước rửa chén bát, gel rửa chén, miếng rửa chén" },
                    { 3, "Lau sàn & vệ sinh nhà cửa", "Nước lau sàn, xịt vệ sinh bề mặt, khăn lau đa năng" },
                    { 4, "Tẩy rửa nhà tắm & toilet", "Nước tẩy toilet, tẩy cặn nhà tắm, thông tắc cống" },
                    { 5, "Chăm sóc cá nhân", "Xà phòng tắm, dầu gội, sữa tắm, kem đánh răng" },
                    { 6, "Khử mùi & diệt khuẩn", "Xịt khử mùi phòng, gel thơm, dung dịch diệt khuẩn" },
                    { 7, "Dụng cụ vệ sinh", "Cây lau nhà, chổi, bàn chải, găng tay cao su" },
                    { 8, "Hóa chất tẩy công nghiệp", "Nước Javel, bột tẩy trắng, hóa chất tẩy rửa đậm đặc" },
                    { 9, "Giấy & khăn lau", "Khăn giấy rút, giấy vệ sinh, khăn ướt" },
                    { 10, "Túi rác & đóng gói", "Túi rác sinh học, bao xốp, màng bọc thực phẩm" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "123 Lê Lợi, Quận 1, TPHCM", "Trần Văn Hoàng", "Bạc", "0903123456", 120 },
                    { 2, "45 Điện Biên Phủ, Quận Bình Thạnh, TPHCM", "Nguyễn Thị Kim Loan", "Vàng", "0918234567", 350 },
                    { 3, "88 Nam Kỳ Khởi Nghĩa, Quận 3, TPHCM", "Lê Minh Trí", "Chuẩn", "0977345678", 45 },
                    { 4, "102 Quang Trung, Quận Gò Vấp, TPHCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "15 Phan Xích Long, Quận Phú Nhuận, TPHCM", "Võ Thành Nam", "Chuẩn", "0909567890", 80 },
                    { 6, "234 Hoàng Văn Thụ, Quận Tân Bình, TPHCM", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 7, "312 Ba Tháng Hai, Quận 10, TPHCM", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 15 },
                    { 8, "56 Nguyễn Thị Thập, Quận 7, TPHCM", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 9, "79 Kinh Dương Vương, Quận Bình Tân, TPHCM", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 },
                    { 10, "18 Hoàng Diệu, Quận 4, TPHCM", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "SupplierId", "Address", "ContactName", "PhoneNumber", "SupplierName" },
                values: new object[,]
                {
                    { 1, "KCN Tây Bắc Củ Chi, TPHCM", "Anh Tuấn", "02838221234", "Công ty TNHH Unilever Việt Nam" },
                    { 2, "KCN Đồng An, Bình Dương", "Chị Lan", "02839101234", "Công ty TNHH Procter & Gamble Việt Nam" },
                    { 3, "Quận Bình Tân, TPHCM", "Anh Hùng", "02839601234", "Công ty CP Bột giặt Lix" },
                    { 4, "Quận 12, TPHCM", "Chị Mai", "02838761234", "Công ty TNHH Mỹ Hảo" },
                    { 5, "KCN Amata, Đồng Nai", "Anh Nam", "02838251234", "Công ty TNHH Kao Việt Nam" },
                    { 6, "KCN Tân Tạo, TPHCM", "Anh Sơn", "02837561234", "Công ty TNHH Hóa chất Đại Việt" },
                    { 7, "Quận Gò Vấp, TPHCM", "Chị Hương", "0903111222", "Nhà phân phối An Phát" },
                    { 8, "Quận Tân Bình, TPHCM", "Anh Khang", "0918333444", "Công ty TNHH Thương mại Minh Khang" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "admin@123", "Admin", "admin" },
                    { 2, "Trần Cửa Hàng Trưởng", true, "manager@123", "Admin", "manager01" },
                    { 3, "Lê Thu Ngân 1", true, "cashier@123", "Cashier", "cashier01" },
                    { 4, "Phạm Thu Ngân 2", true, "cashier@123", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân 3", true, "cashier@123", "Cashier", "cashier03" },
                    { 6, "Đặng Thủ Kho 1", true, "wh@123", "Warehouse", "warehouse01" },
                    { 7, "Trương Thủ Kho 2", true, "wh@123", "Warehouse", "warehouse02" },
                    { 8, "Hồ Nhân Viên Nghỉ Việc", false, "lock@123", "Cashier", "staff_lock" }
                });

            migrationBuilder.InsertData(
                table: "GoodsReceipts",
                columns: new[] { "GoodsReceiptId", "CreatedDate", "Note", "ReceiptCode", "SupplierId", "TotalAmount", "WarehouseUsername" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 25, 9, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng Unilever đợt cuối tháng 11", "PN20261125-001", 1, 10650000m, "warehouse01" },
                    { 2, new DateTime(2026, 11, 26, 10, 30, 0, 0, DateTimeKind.Unspecified), "Nhập bột giặt Lix", "PN20261126-001", 3, 5800000m, "warehouse01" },
                    { 3, new DateTime(2026, 11, 27, 8, 45, 0, 0, DateTimeKind.Unspecified), "Nhập nước rửa chén Mỹ Hảo", "PN20261127-001", 4, 1900000m, "warehouse02" },
                    { 4, new DateTime(2026, 11, 28, 13, 15, 0, 0, DateTimeKind.Unspecified), "Nhập bổ sung Comfort và Vim", "PN20261128-001", 1, 8440000m, "warehouse02" },
                    { 5, new DateTime(2026, 11, 29, 9, 20, 0, 0, DateTimeKind.Unspecified), "Nhập dụng cụ vệ sinh và khử mùi", "PN20261129-001", 8, 4960000m, "warehouse01" },
                    { 6, new DateTime(2026, 11, 30, 15, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng Gift và túi rác", "PN20261130-001", 7, 4860000m, "warehouse02" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "PaymentMethod", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 12, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 247000m, "HD20261201-001", "Tiền mặt", 24, 3 },
                    { 2, "cashier01", new DateTime(2026, 12, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 201000m, "HD20261201-002", "Chuyển khoản", 20, 2 },
                    { 3, "cashier02", new DateTime(2026, 12, 1, 10, 5, 0, 0, DateTimeKind.Unspecified), 3, 60000m, "HD20261201-003", "Tiền mặt", 6, 4 },
                    { 4, "cashier02", new DateTime(2026, 12, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, 281000m, "HD20261202-001", "Thẻ", 28, 2 },
                    { 5, "cashier03", new DateTime(2026, 12, 2, 11, 20, 0, 0, DateTimeKind.Unspecified), 5, 230000m, "HD20261202-002", "Tiền mặt", 23, 2 },
                    { 6, "cashier03", new DateTime(2026, 12, 3, 14, 10, 0, 0, DateTimeKind.Unspecified), 6, 193000m, "HD20261203-001", "Chuyển khoản", 19, 3 },
                    { 7, "cashier01", new DateTime(2026, 12, 3, 16, 40, 0, 0, DateTimeKind.Unspecified), 7, 207000m, "HD20261203-002", "Tiền mặt", 20, 5 },
                    { 8, "cashier02", new DateTime(2026, 12, 4, 9, 5, 0, 0, DateTimeKind.Unspecified), 8, 86000m, "HD20261204-001", "Tiền mặt", 8, 3 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "MinStockQuantity", "Price", "ProductName", "StockQuantity", "SupplierId", "Unit" },
                values: new object[,]
                {
                    { 1, "893600100001", 1, 165000m, 10, 189000m, "Nước giặt OMO Matic cửa trước 2.7kg", 60, 1, "Túi" },
                    { 2, "893600100002", 1, 98000m, 10, 115000m, "Nước xả vải Comfort đậm đặc 1.8L", 80, 1, "Túi" },
                    { 3, "893600100003", 1, 145000m, 10, 168000m, "Bột giặt Lix Extra 5.5kg", 45, 3, "Túi" },
                    { 4, "893600100004", 2, 24000m, 20, 29000m, "Nước rửa chén Sunlight chanh 750g", 150, 1, "Chai" },
                    { 5, "893600100005", 2, 19000m, 20, 24000m, "Nước rửa chén Mỹ Hảo trà xanh 750g", 120, 4, "Chai" },
                    { 6, "893600100006", 3, 27000m, 15, 33000m, "Nước lau sàn Sunlight hương hoa 1L", 90, 1, "Chai" },
                    { 7, "893600100007", 3, 22000m, 15, 28000m, "Nước lau sàn Gift hương bạc hà 1L", 70, 7, "Chai" },
                    { 8, "893600100008", 4, 32000m, 15, 39000m, "Nước tẩy toilet Vim diệt khuẩn 880ml", 85, 1, "Chai" },
                    { 9, "893600100009", 4, 24000m, 15, 30000m, "Nước tẩy rửa nhà tắm Gift 600ml", 65, 7, "Chai" },
                    { 10, "893600100010", 5, 11000m, 30, 14000m, "Xà phòng tắm Lifebuoy 125g", 200, 1, "Cục" },
                    { 11, "893600100011", 5, 125000m, 10, 145000m, "Dầu gội Clear bạc hà 630g", 55, 1, "Chai" },
                    { 12, "893600100012", 6, 42000m, 10, 52000m, "Xịt khử mùi phòng Glade 280ml", 40, 8, "Chai" },
                    { 13, "893600100013", 7, 185000m, 5, 229000m, "Cây lau nhà 360 độ kèm thùng vắt", 25, 8, "Bộ" },
                    { 14, "893600100014", 8, 13000m, 20, 18000m, "Nước Javel tẩy trắng 1L", 110, 6, "Chai" },
                    { 15, "893600100015", 10, 32000m, 15, 42000m, "Túi rác sinh học tự hủy cuộn 1kg", 95, 7, "Cuộn" }
                });

            migrationBuilder.InsertData(
                table: "GoodsReceiptDetails",
                columns: new[] { "GoodsReceiptDetailId", "GoodsReceiptId", "ImportPrice", "LineTotal", "ProductId", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 165000m, 8250000m, 1, 50 },
                    { 2, 1, 24000m, 2400000m, 4, 100 },
                    { 3, 2, 145000m, 5800000m, 3, 40 },
                    { 4, 3, 19000m, 1900000m, 5, 100 },
                    { 5, 4, 98000m, 5880000m, 2, 60 },
                    { 6, 4, 32000m, 2560000m, 8, 80 },
                    { 7, 5, 185000m, 3700000m, 13, 20 },
                    { 8, 5, 42000m, 1260000m, 12, 30 },
                    { 9, 6, 22000m, 1100000m, 7, 50 },
                    { 10, 6, 24000m, 1200000m, 9, 50 },
                    { 11, 6, 32000m, 2560000m, 15, 80 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 189000m, 1, 1, 1, 189000m },
                    { 2, 58000m, 1, 4, 2, 29000m },
                    { 3, 168000m, 2, 3, 1, 168000m },
                    { 4, 33000m, 2, 6, 1, 33000m },
                    { 5, 42000m, 3, 10, 3, 14000m },
                    { 6, 18000m, 3, 14, 1, 18000m },
                    { 7, 229000m, 4, 13, 1, 229000m },
                    { 8, 52000m, 4, 12, 1, 52000m },
                    { 9, 230000m, 5, 2, 2, 115000m },
                    { 10, 145000m, 6, 11, 1, 145000m },
                    { 11, 48000m, 6, 5, 2, 24000m },
                    { 12, 168000m, 7, 15, 4, 42000m },
                    { 13, 39000m, 7, 8, 1, 39000m },
                    { 14, 28000m, 8, 7, 1, 28000m },
                    { 15, 58000m, 8, 4, 2, 29000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptDetails_GoodsReceiptId",
                table: "GoodsReceiptDetails",
                column: "GoodsReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptDetails_ProductId",
                table: "GoodsReceiptDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipts_ReceiptCode",
                table: "GoodsReceipts",
                column: "ReceiptCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipts_SupplierId",
                table: "GoodsReceipts",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SupplierId",
                table: "Products",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_PhoneNumber",
                table: "Suppliers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GoodsReceiptDetails");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "GoodsReceipts");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Suppliers");
        }
    }
}
