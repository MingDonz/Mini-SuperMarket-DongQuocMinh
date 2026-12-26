using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CleanHouse.API.Migrations
{
    /// <inheritdoc />
    public partial class InitCleanHouseDatabaseWithSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE TABLE `Users` (`UserId` int NOT NULL AUTO_INCREMENT, `Username` varchar(100) NOT NULL, `PasswordHash` varchar(255) NOT NULL, `FullName` varchar(150) NOT NULL, `Role` varchar(50) NOT NULL, `IsActive` tinyint(1) NOT NULL, PRIMARY KEY (`UserId`), UNIQUE KEY `IX_Users_Username` (`Username`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
CREATE TABLE `Categories` (`CategoryId` int NOT NULL AUTO_INCREMENT, `CategoryName` varchar(100) NOT NULL, `Description` varchar(255) NULL, PRIMARY KEY (`CategoryId`), UNIQUE KEY `IX_Categories_CategoryName` (`CategoryName`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
CREATE TABLE `Suppliers` (`SupplierId` int NOT NULL AUTO_INCREMENT, `SupplierName` varchar(200) NOT NULL, `ContactName` varchar(100) NULL, `PhoneNumber` varchar(20) NOT NULL, `Address` varchar(250) NULL, PRIMARY KEY (`SupplierId`), UNIQUE KEY `IX_Suppliers_PhoneNumber` (`PhoneNumber`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
CREATE TABLE `Customers` (`CustomerId` int NOT NULL AUTO_INCREMENT, `CustomerName` varchar(100) NOT NULL, `PhoneNumber` varchar(20) NOT NULL, `Address` varchar(250) NULL, `RewardPoints` int NOT NULL, `MembershipRank` varchar(50) NOT NULL, PRIMARY KEY (`CustomerId`), UNIQUE KEY `IX_Customers_PhoneNumber` (`PhoneNumber`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
CREATE TABLE `Products` (`ProductId` int NOT NULL AUTO_INCREMENT, `Barcode` varchar(50) NOT NULL, `ProductName` varchar(200) NOT NULL, `Unit` varchar(50) NOT NULL, `CostPrice` decimal(18,2) NOT NULL, `Price` decimal(18,2) NOT NULL, `StockQuantity` int NOT NULL, `MinStockQuantity` int NOT NULL, `CategoryId` int NOT NULL, `SupplierId` int NOT NULL, PRIMARY KEY (`ProductId`), UNIQUE KEY `IX_Products_Barcode` (`Barcode`), KEY `IX_Products_CategoryId` (`CategoryId`), KEY `IX_Products_SupplierId` (`SupplierId`), CONSTRAINT `FK_Products_Categories_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `Categories` (`CategoryId`) ON DELETE RESTRICT, CONSTRAINT `FK_Products_Suppliers_SupplierId` FOREIGN KEY (`SupplierId`) REFERENCES `Suppliers` (`SupplierId`) ON DELETE RESTRICT) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
CREATE TABLE `Orders` (`OrderId` int NOT NULL AUTO_INCREMENT, `OrderCode` varchar(50) NOT NULL, `CreatedDate` datetime(6) NOT NULL, `CustomerId` int NOT NULL, `CashierUsername` varchar(100) NOT NULL, `PaymentMethod` varchar(50) NOT NULL, `TotalItems` int NOT NULL, `FinalAmount` decimal(18,2) NOT NULL, `RewardPoints` int NOT NULL, PRIMARY KEY (`OrderId`), UNIQUE KEY `IX_Orders_OrderCode` (`OrderCode`), KEY `IX_Orders_CustomerId` (`CustomerId`), CONSTRAINT `FK_Orders_Customers_CustomerId` FOREIGN KEY (`CustomerId`) REFERENCES `Customers` (`CustomerId`) ON DELETE RESTRICT) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
CREATE TABLE `OrderDetails` (`OrderDetailId` int NOT NULL AUTO_INCREMENT, `OrderId` int NOT NULL, `ProductId` int NOT NULL, `Quantity` int NOT NULL, `UnitPrice` decimal(18,2) NOT NULL, `LineTotal` decimal(18,2) NOT NULL, PRIMARY KEY (`OrderDetailId`), KEY `IX_OrderDetails_OrderId` (`OrderId`), KEY `IX_OrderDetails_ProductId` (`ProductId`), CONSTRAINT `FK_OrderDetails_Orders_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `Orders` (`OrderId`) ON DELETE RESTRICT, CONSTRAINT `FK_OrderDetails_Products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `Products` (`ProductId`) ON DELETE RESTRICT) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
CREATE TABLE `GoodsReceipts` (`GoodsReceiptId` int NOT NULL AUTO_INCREMENT, `ReceiptCode` varchar(50) NOT NULL, `CreatedDate` datetime(6) NOT NULL, `SupplierId` int NOT NULL, `WarehouseUsername` varchar(100) NOT NULL, `TotalAmount` decimal(18,2) NOT NULL, `Note` varchar(255) NULL, PRIMARY KEY (`GoodsReceiptId`), UNIQUE KEY `IX_GoodsReceipts_ReceiptCode` (`ReceiptCode`), KEY `IX_GoodsReceipts_SupplierId` (`SupplierId`), CONSTRAINT `FK_GoodsReceipts_Suppliers_SupplierId` FOREIGN KEY (`SupplierId`) REFERENCES `Suppliers` (`SupplierId`) ON DELETE RESTRICT) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
CREATE TABLE `GoodsReceiptDetails` (`GoodsReceiptDetailId` int NOT NULL AUTO_INCREMENT, `GoodsReceiptId` int NOT NULL, `ProductId` int NOT NULL, `Quantity` int NOT NULL, `ImportPrice` decimal(18,2) NOT NULL, `LineTotal` decimal(18,2) NOT NULL, PRIMARY KEY (`GoodsReceiptDetailId`), KEY `IX_GoodsReceiptDetails_GoodsReceiptId` (`GoodsReceiptId`), KEY `IX_GoodsReceiptDetails_ProductId` (`ProductId`), CONSTRAINT `FK_GoodsReceiptDetails_GoodsReceipts_GoodsReceiptId` FOREIGN KEY (`GoodsReceiptId`) REFERENCES `GoodsReceipts` (`GoodsReceiptId`) ON DELETE RESTRICT, CONSTRAINT `FK_GoodsReceiptDetails_Products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `Products` (`ProductId`) ON DELETE RESTRICT) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (1, 'admin', 'admin@123', 'Nguyễn Quản Trị', 'Admin', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (2, 'manager01', 'manager@123', 'Trần Cửa Hàng Trưởng', 'Admin', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (3, 'cashier01', 'cashier@123', 'Lê Thu Ngân 1', 'Cashier', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (4, 'cashier02', 'cashier@123', 'Phạm Thu Ngân 2', 'Cashier', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (5, 'cashier03', 'cashier@123', 'Hoàng Thu Ngân 3', 'Cashier', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (6, 'warehouse01', 'wh@123', 'Đặng Thủ Kho 1', 'Warehouse', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (7, 'warehouse02', 'wh@123', 'Trương Thủ Kho 2', 'Warehouse', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (8, 'staff_lock', 'lock@123', 'Hồ Nhân Viên Nghỉ Việc', 'Cashier', 0);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (9, 'cashier04', 'cashier@123', 'Vũ Thu Ngân 4', 'Cashier', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (10, 'cashier05', 'cashier@123', 'Đỗ Thu Ngân 5', 'Cashier', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (11, 'cashier06', 'cashier@123', 'Ngô Thu Ngân 6', 'Cashier', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (12, 'cashier07', 'cashier@123', 'Bùi Thu Ngân 7', 'Cashier', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (13, 'warehouse03', 'wh@123', 'Lý Kiểm Kê', 'Warehouse', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (14, 'warehouse04', 'wh@123', 'Trịnh Thủ Kho 4', 'Warehouse', 1);
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) VALUES (15, 'manager02', 'manager@123', 'Phan Phó Quản Lý', 'Admin', 1);
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (1, 'Nước giặt & xả vải', 'Nước giặt, bột giặt, nước xả vải các loại');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (2, 'Nước rửa chén', 'Nước rửa chén bát, gel rửa chén, miếng rửa chén');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (3, 'Lau sàn & vệ sinh nhà cửa', 'Nước lau sàn, xịt vệ sinh bề mặt, khăn lau đa năng');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (4, 'Tẩy rửa nhà tắm & toilet', 'Nước tẩy toilet, tẩy cặn nhà tắm, thông tắc cống');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (5, 'Chăm sóc cá nhân', 'Xà phòng tắm, dầu gội, sữa tắm, kem đánh răng');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (6, 'Khử mùi & diệt khuẩn', 'Xịt khử mùi phòng, gel thơm, dung dịch diệt khuẩn');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (7, 'Dụng cụ vệ sinh', 'Cây lau nhà, chổi, bàn chải, găng tay cao su');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (8, 'Hóa chất tẩy công nghiệp', 'Nước Javel, bột tẩy trắng, hóa chất tẩy rửa đậm đặc');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (9, 'Giấy & khăn lau', 'Khăn giấy rút, giấy vệ sinh, khăn ướt');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (10, 'Túi rác & đóng gói', 'Túi rác sinh học, bao xốp, màng bọc thực phẩm');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (11, 'Tẩy rửa bếp & dầu mỡ', 'Tẩy dầu mỡ bếp ga, vệ sinh lò nướng, máy hút mùi');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (12, 'Chăm sóc vải & chống ẩm mốc', 'Túi chống ẩm, xịt thơm vải, bột tẩy trắng quần áo');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (13, 'Vệ sinh thú cưng', 'Cát vệ sinh mèo, sữa tắm chó mèo, xịt khử mùi chuồng');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (14, 'Hóa phẩm cho nhà hàng & quán ăn', 'Nước rửa chén can lớn, tẩy rửa công nghiệp số lượng lớn');
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES (15, 'Vật tư đóng gói POS', 'Giấy in bill nhiệt, bao xốp quầy thu ngân, tem nhãn');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (1, 'Công ty TNHH Unilever Việt Nam', 'Anh Tuấn', '02838221234', 'KCN Tây Bắc Củ Chi, Xã Tân An Hội, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (2, 'Công ty TNHH Procter & Gamble Việt Nam', 'Chị Lan', '02839101234', 'KCN Đồng An, Phường Bình Hòa, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (3, 'Công ty CP Bột giặt Lix', 'Anh Hùng', '02839601234', 'Phường Bình Tân, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (4, 'Công ty TNHH Mỹ Hảo', 'Chị Mai', '02838761234', 'Phường Tân Thới Hiệp, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (5, 'Công ty TNHH Kao Việt Nam', 'Anh Nam', '02838251234', 'KCN Amata, Phường Long Bình, TP. Đồng Nai');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (6, 'Công ty TNHH Hóa chất Đại Việt', 'Anh Sơn', '02837561234', 'KCN Tân Tạo, Phường Tân Tạo, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (7, 'Nhà phân phối An Phát', 'Chị Hương', '0903111222', 'Phường Gò Vấp, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (8, 'Công ty TNHH Thương mại Minh Khang', 'Anh Khang', '0918333444', 'Phường Tân Bình, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (9, 'Công ty TNHH SC Johnson Việt Nam', 'Chị Thảo', '02839112233', 'KCN Sóng Thần, Phường Dĩ An, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (10, 'Công ty CP Hóa phẩm Tẩy rửa Miền Nam', 'Anh Dũng', '02838665544', 'Phường Chánh Hưng, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (11, 'Nhà phân phối Tân Tiến', 'Chị Hạnh', '0909777888', 'Phường Bình Thạnh, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (12, 'Công ty TNHH Thương mại Dịch vụ Hoàng Gia', 'Anh Gia', '0912555666', 'Phường Diên Hồng, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (13, 'Công ty TNHH Hóa chất Phương Nam', 'Anh Phương', '02837559988', 'KCN Lê Minh Xuân, Xã Bình Lợi, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (14, 'Nhà phân phối Đức Anh', 'Anh Đức', '0938111222', 'Phường Thủ Đức, TP.HCM');
INSERT INTO `Suppliers` (`SupplierId`, `SupplierName`, `ContactName`, `PhoneNumber`, `Address`) VALUES (15, 'Công ty TNHH Sản xuất Thương mại Việt Clean', 'Chị Việt', '02839663322', 'Phường Bình Tân, TP.HCM');
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (1, '893600100001', 'Nước giặt OMO Matic cửa trước 2.7kg', 'Túi', 165000, 189000, 60, 10, 1, 1);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (2, '893600100002', 'Nước xả vải Comfort đậm đặc 1.8L', 'Túi', 98000, 115000, 80, 10, 1, 1);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (3, '893600100003', 'Bột giặt Lix Extra 5.5kg', 'Túi', 145000, 168000, 45, 10, 1, 3);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (4, '893600100004', 'Nước rửa chén Sunlight chanh 750g', 'Chai', 24000, 29000, 150, 20, 2, 1);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (5, '893600100005', 'Nước rửa chén Mỹ Hảo trà xanh 750g', 'Chai', 19000, 24000, 120, 20, 2, 4);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (6, '893600100006', 'Nước lau sàn Sunlight hương hoa 1L', 'Chai', 27000, 33000, 90, 15, 3, 1);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (7, '893600100007', 'Nước lau sàn Gift hương bạc hà 1L', 'Chai', 22000, 28000, 70, 15, 3, 7);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (8, '893600100008', 'Nước tẩy toilet Vim diệt khuẩn 880ml', 'Chai', 32000, 39000, 85, 15, 4, 1);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (9, '893600100009', 'Nước tẩy rửa nhà tắm Gift 600ml', 'Chai', 24000, 30000, 65, 15, 4, 7);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (10, '893600100010', 'Xà phòng tắm Lifebuoy 125g', 'Cục', 11000, 14000, 200, 30, 5, 1);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (11, '893600100011', 'Dầu gội Clear bạc hà 630g', 'Chai', 125000, 145000, 55, 10, 5, 1);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (12, '893600100012', 'Xịt khử mùi phòng Glade 280ml', 'Chai', 42000, 52000, 40, 10, 6, 8);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (13, '893600100013', 'Cây lau nhà 360 độ kèm thùng vắt', 'Bộ', 185000, 229000, 25, 5, 7, 8);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (14, '893600100014', 'Nước Javel tẩy trắng 1L', 'Chai', 13000, 18000, 110, 20, 8, 6);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (15, '893600100015', 'Túi rác sinh học tự hủy cuộn 1kg', 'Cuộn', 32000, 42000, 95, 15, 10, 7);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (16, '893600100016', 'Nước tẩy dầu mỡ bếp Gift 500ml', 'Chai', 26000, 33000, 75, 15, 11, 7);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (17, '893600100017', 'Túi chống ẩm mốc tủ quần áo hộp 3 túi', 'Hộp', 35000, 45000, 60, 10, 12, 11);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (18, '893600100018', 'Cát vệ sinh mèo Bentonite 5L', 'Túi', 55000, 69000, 40, 10, 13, 14);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (19, '893600100019', 'Nước rửa chén công nghiệp can 5L', 'Can', 95000, 118000, 30, 5, 14, 6);
INSERT INTO `Products` (`ProductId`, `Barcode`, `ProductName`, `Unit`, `CostPrice`, `Price`, `StockQuantity`, `MinStockQuantity`, `CategoryId`, `SupplierId`) VALUES (20, '893600100020', 'Giấy in bill nhiệt K80 cuộn', 'Cuộn', 8000, 12000, 200, 30, 15, 12);
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (1, 'Trần Văn Hoàng', '0903123456', '123 Lê Lợi, Phường Bến Thành, TP.HCM', 120, 'Bạc');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (2, 'Nguyễn Thị Kim Loan', '0918234567', '45 Điện Biên Phủ, Phường Gia Định, TP.HCM', 350, 'Vàng');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (3, 'Lê Minh Trí', '0977345678', '88 Nam Kỳ Khởi Nghĩa, Phường Xuân Hòa, TP.HCM', 45, 'Chuẩn');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (4, 'Phạm Hồng Nhung', '0988456789', '102 Quang Trung, Phường Gò Vấp, TP.HCM', 520, 'Bạch Kim');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (5, 'Võ Thành Nam', '0909567890', '15 Phan Xích Long, Phường Cầu Kiệu, TP.HCM', 80, 'Chuẩn');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (6, 'Đỗ Thị Mỹ Duyên', '0933678901', '234 Hoàng Văn Thụ, Phường Tân Sơn Hòa, TP.HCM', 210, 'Bạc');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (7, 'Hoàng Quốc Bảo', '0944789012', '312 Ba Tháng Hai, Phường Hòa Hưng, TP.HCM', 15, 'Chuẩn');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (8, 'Bùi Lan Hương', '0966890123', '56 Nguyễn Thị Thập, Phường Tân Hưng, TP.HCM', 410, 'Vàng');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (9, 'Đặng Tuấn Kiệt', '0922901234', '79 Kinh Dương Vương, Phường An Lạc, TP.HCM', 95, 'Chuẩn');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (10, 'Ngô Thanh Vân', '0971012345', '18 Hoàng Diệu, Phường Xóm Chiếu, TP.HCM', 650, 'Bạch Kim');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (11, 'Trương Đình Trọng', '0982123456', '405 Lê Văn Khương, Phường Thới An, TP.HCM', 30, 'Chuẩn');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (12, 'Lý Mỹ Lệ', '0904234567', '123 Long Thuận, Phường Long Phước, TP.HCM', 180, 'Bạc');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (13, 'Vũ Đức Thịnh', '0915345678', '67 Lũy Bán Bích, Phường Phú Thạnh, TP.HCM', 290, 'Bạc');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (14, 'Phan Bích Thủy', '0936456789', '142 Phạm Thế Hiển, Phường Chánh Hưng, TP.HCM', 480, 'Vàng');
INSERT INTO `Customers` (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) VALUES (15, 'Dương Gia Huy', '0977567890', '89 An Dương Vương, Phường An Đông, TP.HCM', 0, 'Chuẩn');
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (1, 'HD20261201-001', '2026-12-01 08:30:00', 1, 'cashier01', 'Tiền mặt', 3, 247000, 24);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (2, 'HD20261201-002', '2026-12-01 09:15:00', 2, 'cashier01', 'Chuyển khoản', 2, 201000, 20);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (3, 'HD20261201-003', '2026-12-01 10:05:00', 3, 'cashier02', 'Tiền mặt', 4, 60000, 6);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (4, 'HD20261202-001', '2026-12-02 08:45:00', 4, 'cashier02', 'Thẻ', 2, 281000, 28);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (5, 'HD20261202-002', '2026-12-02 11:20:00', 5, 'cashier03', 'Tiền mặt', 2, 230000, 23);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (6, 'HD20261203-001', '2026-12-03 14:10:00', 6, 'cashier03', 'Chuyển khoản', 3, 193000, 19);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (7, 'HD20261203-002', '2026-12-03 16:40:00', 7, 'cashier01', 'Tiền mặt', 5, 207000, 20);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (8, 'HD20261204-001', '2026-12-04 09:05:00', 8, 'cashier02', 'Tiền mặt', 3, 86000, 8);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (9, 'HD20261204-002', '2026-12-04 13:30:00', 9, 'cashier04', 'Chuyển khoản', 3, 57000, 5);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (10, 'HD20261205-001', '2026-12-05 10:50:00', 10, 'cashier05', 'Thẻ', 2, 121000, 12);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (11, 'HD20261205-002', '2026-12-05 17:15:00', 11, 'cashier05', 'Tiền mặt', 2, 213000, 21);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (12, 'HD20261206-001', '2026-12-06 08:20:00', 12, 'cashier06', 'Tiền mặt', 4, 120000, 12);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (13, 'HD20261206-002', '2026-12-06 15:00:00', 13, 'cashier06', 'Chuyển khoản', 3, 154000, 15);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (14, 'HD20261207-001', '2026-12-07 12:10:00', 14, 'cashier07', 'Thẻ', 2, 304000, 30);
INSERT INTO `Orders` (`OrderId`, `OrderCode`, `CreatedDate`, `CustomerId`, `CashierUsername`, `PaymentMethod`, `TotalItems`, `FinalAmount`, `RewardPoints`) VALUES (15, 'HD20261207-002', '2026-12-07 18:45:00', 15, 'cashier07', 'Tiền mặt', 3, 102000, 10);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (1, 1, 1, 1, 189000, 189000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (2, 1, 4, 2, 29000, 58000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (3, 2, 3, 1, 168000, 168000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (4, 2, 6, 1, 33000, 33000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (5, 3, 10, 3, 14000, 42000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (6, 3, 14, 1, 18000, 18000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (7, 4, 13, 1, 229000, 229000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (8, 4, 12, 1, 52000, 52000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (9, 5, 2, 2, 115000, 230000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (10, 6, 11, 1, 145000, 145000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (11, 6, 5, 2, 24000, 48000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (12, 7, 15, 4, 42000, 168000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (13, 7, 8, 1, 39000, 39000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (14, 8, 7, 1, 28000, 28000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (15, 8, 4, 2, 29000, 58000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (16, 9, 16, 1, 33000, 33000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (17, 9, 20, 2, 12000, 24000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (18, 10, 18, 1, 69000, 69000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (19, 10, 12, 1, 52000, 52000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (20, 11, 3, 1, 168000, 168000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (21, 11, 17, 1, 45000, 45000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (22, 12, 4, 3, 29000, 87000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (23, 12, 6, 1, 33000, 33000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (24, 13, 19, 1, 118000, 118000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (25, 13, 14, 2, 18000, 36000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (26, 14, 1, 1, 189000, 189000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (27, 14, 2, 1, 115000, 115000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (28, 15, 9, 2, 30000, 60000);
INSERT INTO `OrderDetails` (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`) VALUES (29, 15, 15, 1, 42000, 42000);
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (1, 'PN20261125-001', '2026-11-25 09:00:00', 1, 'warehouse01', 10650000, 'Nhập hàng Unilever đợt cuối tháng 11');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (2, 'PN20261126-001', '2026-11-26 10:30:00', 3, 'warehouse01', 5800000, 'Nhập bột giặt Lix');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (3, 'PN20261127-001', '2026-11-27 08:45:00', 4, 'warehouse02', 1900000, 'Nhập nước rửa chén Mỹ Hảo');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (4, 'PN20261128-001', '2026-11-28 13:15:00', 1, 'warehouse02', 8440000, 'Nhập bổ sung Comfort và Vim');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (5, 'PN20261129-001', '2026-11-29 09:20:00', 8, 'warehouse01', 4960000, 'Nhập dụng cụ vệ sinh và khử mùi');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (6, 'PN20261130-001', '2026-11-30 15:00:00', 7, 'warehouse02', 4860000, 'Nhập hàng Gift và túi rác');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (7, 'PN20261201-001', '2026-12-01 09:00:00', 1, 'warehouse03', 1740000, 'Nhập lau sàn và xà phòng Unilever');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (8, 'PN20261202-001', '2026-12-02 10:00:00', 7, 'warehouse04', 1300000, 'Nhập tẩy dầu mỡ bếp Gift');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (9, 'PN20261203-001', '2026-12-03 08:30:00', 11, 'warehouse03', 1400000, 'Nhập túi chống ẩm mốc');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (10, 'PN20261204-001', '2026-12-04 13:00:00', 14, 'warehouse04', 1650000, 'Nhập cát vệ sinh mèo');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (11, 'PN20261205-001', '2026-12-05 09:15:00', 6, 'warehouse01', 2680000, 'Nhập rửa chén can và Javel');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (12, 'PN20261206-001', '2026-12-06 10:45:00', 12, 'warehouse02', 1200000, 'Nhập giấy in bill K80');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (13, 'PN20261207-001', '2026-12-07 08:00:00', 1, 'warehouse03', 3750000, 'Nhập dầu gội Clear');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (14, 'PN20261208-001', '2026-12-08 14:00:00', 3, 'warehouse04', 4350000, 'Nhập bột giặt Lix đợt 2');
INSERT INTO `GoodsReceipts` (`GoodsReceiptId`, `ReceiptCode`, `CreatedDate`, `SupplierId`, `WarehouseUsername`, `TotalAmount`, `Note`) VALUES (15, 'PN20261209-001', '2026-12-09 09:30:00', 4, 'warehouse01', 1520000, 'Nhập rửa chén Mỹ Hảo đợt 2');
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (1, 1, 1, 50, 165000, 8250000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (2, 1, 4, 100, 24000, 2400000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (3, 2, 3, 40, 145000, 5800000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (4, 3, 5, 100, 19000, 1900000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (5, 4, 2, 60, 98000, 5880000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (6, 4, 8, 80, 32000, 2560000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (7, 5, 13, 20, 185000, 3700000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (8, 5, 12, 30, 42000, 1260000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (9, 6, 7, 50, 22000, 1100000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (10, 6, 9, 50, 24000, 1200000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (11, 6, 15, 80, 32000, 2560000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (12, 7, 6, 40, 27000, 1080000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (13, 7, 10, 60, 11000, 660000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (14, 8, 16, 50, 26000, 1300000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (15, 9, 17, 40, 35000, 1400000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (16, 10, 18, 30, 55000, 1650000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (17, 11, 19, 20, 95000, 1900000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (18, 11, 14, 60, 13000, 780000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (19, 12, 20, 150, 8000, 1200000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (20, 13, 11, 30, 125000, 3750000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (21, 14, 3, 30, 145000, 4350000);
INSERT INTO `GoodsReceiptDetails` (`GoodsReceiptDetailId`, `GoodsReceiptId`, `ProductId`, `Quantity`, `ImportPrice`, `LineTotal`) VALUES (22, 15, 5, 80, 19000, 1520000);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS `GoodsReceiptDetails`;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS `GoodsReceipts`;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS `OrderDetails`;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS `Orders`;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS `Customers`;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS `Products`;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS `Suppliers`;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS `Categories`;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS `Users`;");
        }
    }
}
