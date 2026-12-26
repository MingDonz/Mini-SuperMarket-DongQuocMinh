using System;
using Microsoft.EntityFrameworkCore;
using CleanHouse.API.Models;

namespace CleanHouse.API.Data
{
    /// <summary>
    /// Ngữ cảnh cơ sở dữ liệu của hệ thống POS thu ngân tích hợp quản lý kho
    /// cửa hàng hóa phẩm tẩy rửa Clean House.
    /// Quản lý 9 thực thể và nạp dữ liệu mẫu (mỗi bảng tối đa 15 dòng).
    /// </summary>
    public class CleanHouseDbContext : DbContext
    {
        public CleanHouseDbContext(DbContextOptions<CleanHouseDbContext> options) : base(options) { }

        // Khai báo 9 bảng dữ liệu của hệ thống
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<GoodsReceipt> GoodsReceipts { get; set; }
        public DbSet<GoodsReceiptDetail> GoodsReceiptDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =================================================================
            // A. RÀNG BUỘC CHỈ MỤC DUY NHẤT (UNIQUE INDEX)
            // =================================================================
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Supplier>().HasIndex(s => s.PhoneNumber).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();
            modelBuilder.Entity<GoodsReceipt>().HasIndex(r => r.ReceiptCode).IsUnique();

            // =================================================================
            // B. CHẶN XÓA DÂY CHUYỀN (RESTRICT) ĐỂ GIỮ LỊCH SỬ BÁN / NHẬP KHO
            // =================================================================
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category).WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Supplier).WithMany(s => s.Products)
                .HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer).WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrderDetail>()
                .HasOne(d => d.Product).WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<GoodsReceipt>()
                .HasOne(r => r.Supplier).WithMany(s => s.GoodsReceipts)
                .HasForeignKey(r => r.SupplierId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<GoodsReceiptDetail>()
                .HasOne(d => d.Product).WithMany(p => p.GoodsReceiptDetails)
                .HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);

            // =================================================================
            // C. DATA SEEDING (MỖI BẢNG TỐI THIỂU 15 DÒNG, ĐỊA CHỈ PHƯỜNG/XÃ HIỆN HÀNH)
            // =================================================================

            // 1. USERS (15 nhân viên: Admin, Cashier thu ngân, Warehouse thủ kho)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "admin@123", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "manager01", PasswordHash = "manager@123", FullName = "Trần Cửa Hàng Trưởng", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier01", PasswordHash = "cashier@123", FullName = "Lê Thu Ngân 1", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", PasswordHash = "cashier@123", FullName = "Phạm Thu Ngân 2", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", PasswordHash = "cashier@123", FullName = "Hoàng Thu Ngân 3", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "warehouse01", PasswordHash = "wh@123", FullName = "Đặng Thủ Kho 1", Role = "Warehouse", IsActive = true },
                new User { UserId = 7, Username = "warehouse02", PasswordHash = "wh@123", FullName = "Trương Thủ Kho 2", Role = "Warehouse", IsActive = true },
                new User { UserId = 8, Username = "staff_lock", PasswordHash = "lock@123", FullName = "Hồ Nhân Viên Nghỉ Việc", Role = "Cashier", IsActive = false },
                new User { UserId = 9, Username = "cashier04", PasswordHash = "cashier@123", FullName = "Vũ Thu Ngân 4", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "cashier05", PasswordHash = "cashier@123", FullName = "Đỗ Thu Ngân 5", Role = "Cashier", IsActive = true },
                new User { UserId = 11, Username = "cashier06", PasswordHash = "cashier@123", FullName = "Ngô Thu Ngân 6", Role = "Cashier", IsActive = true },
                new User { UserId = 12, Username = "cashier07", PasswordHash = "cashier@123", FullName = "Bùi Thu Ngân 7", Role = "Cashier", IsActive = true },
                new User { UserId = 13, Username = "warehouse03", PasswordHash = "wh@123", FullName = "Lý Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { UserId = 14, Username = "warehouse04", PasswordHash = "wh@123", FullName = "Trịnh Thủ Kho 4", Role = "Warehouse", IsActive = true },
                new User { UserId = 15, Username = "manager02", PasswordHash = "manager@123", FullName = "Phan Phó Quản Lý", Role = "Admin", IsActive = true }
            );

            // 2. CATEGORIES (15 nhóm hóa phẩm tẩy rửa)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Nước giặt & xả vải", Description = "Nước giặt, bột giặt, nước xả vải các loại" },
                new Category { CategoryId = 2, CategoryName = "Nước rửa chén", Description = "Nước rửa chén bát, gel rửa chén, miếng rửa chén" },
                new Category { CategoryId = 3, CategoryName = "Lau sàn & vệ sinh nhà cửa", Description = "Nước lau sàn, xịt vệ sinh bề mặt, khăn lau đa năng" },
                new Category { CategoryId = 4, CategoryName = "Tẩy rửa nhà tắm & toilet", Description = "Nước tẩy toilet, tẩy cặn nhà tắm, thông tắc cống" },
                new Category { CategoryId = 5, CategoryName = "Chăm sóc cá nhân", Description = "Xà phòng tắm, dầu gội, sữa tắm, kem đánh răng" },
                new Category { CategoryId = 6, CategoryName = "Khử mùi & diệt khuẩn", Description = "Xịt khử mùi phòng, gel thơm, dung dịch diệt khuẩn" },
                new Category { CategoryId = 7, CategoryName = "Dụng cụ vệ sinh", Description = "Cây lau nhà, chổi, bàn chải, găng tay cao su" },
                new Category { CategoryId = 8, CategoryName = "Hóa chất tẩy công nghiệp", Description = "Nước Javel, bột tẩy trắng, hóa chất tẩy rửa đậm đặc" },
                new Category { CategoryId = 9, CategoryName = "Giấy & khăn lau", Description = "Khăn giấy rút, giấy vệ sinh, khăn ướt" },
                new Category { CategoryId = 10, CategoryName = "Túi rác & đóng gói", Description = "Túi rác sinh học, bao xốp, màng bọc thực phẩm" },
                new Category { CategoryId = 11, CategoryName = "Tẩy rửa bếp & dầu mỡ", Description = "Tẩy dầu mỡ bếp ga, vệ sinh lò nướng, máy hút mùi" },
                new Category { CategoryId = 12, CategoryName = "Chăm sóc vải & chống ẩm mốc", Description = "Túi chống ẩm, xịt thơm vải, bột tẩy trắng quần áo" },
                new Category { CategoryId = 13, CategoryName = "Vệ sinh thú cưng", Description = "Cát vệ sinh mèo, sữa tắm chó mèo, xịt khử mùi chuồng" },
                new Category { CategoryId = 14, CategoryName = "Hóa phẩm cho nhà hàng & quán ăn", Description = "Nước rửa chén can lớn, tẩy rửa công nghiệp số lượng lớn" },
                new Category { CategoryId = 15, CategoryName = "Vật tư đóng gói POS", Description = "Giấy in bill nhiệt, bao xốp quầy thu ngân, tem nhãn" }
            );

            // 3. SUPPLIERS (15 nhà cung cấp hóa phẩm, địa chỉ phường/xã hiện hành sau sắp xếp hành chính 2025)
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { SupplierId = 1, SupplierName = "Công ty TNHH Unilever Việt Nam", ContactName = "Anh Tuấn", PhoneNumber = "02838221234", Address = "KCN Tây Bắc Củ Chi, Xã Tân An Hội, TP.HCM" },
                new Supplier { SupplierId = 2, SupplierName = "Công ty TNHH Procter & Gamble Việt Nam", ContactName = "Chị Lan", PhoneNumber = "02839101234", Address = "KCN Đồng An, Phường Bình Hòa, TP.HCM" },
                new Supplier { SupplierId = 3, SupplierName = "Công ty CP Bột giặt Lix", ContactName = "Anh Hùng", PhoneNumber = "02839601234", Address = "Phường Bình Tân, TP.HCM" },
                new Supplier { SupplierId = 4, SupplierName = "Công ty TNHH Mỹ Hảo", ContactName = "Chị Mai", PhoneNumber = "02838761234", Address = "Phường Tân Thới Hiệp, TP.HCM" },
                new Supplier { SupplierId = 5, SupplierName = "Công ty TNHH Kao Việt Nam", ContactName = "Anh Nam", PhoneNumber = "02838251234", Address = "KCN Amata, Phường Long Bình, TP. Đồng Nai" },
                new Supplier { SupplierId = 6, SupplierName = "Công ty TNHH Hóa chất Đại Việt", ContactName = "Anh Sơn", PhoneNumber = "02837561234", Address = "KCN Tân Tạo, Phường Tân Tạo, TP.HCM" },
                new Supplier { SupplierId = 7, SupplierName = "Nhà phân phối An Phát", ContactName = "Chị Hương", PhoneNumber = "0903111222", Address = "Phường Gò Vấp, TP.HCM" },
                new Supplier { SupplierId = 8, SupplierName = "Công ty TNHH Thương mại Minh Khang", ContactName = "Anh Khang", PhoneNumber = "0918333444", Address = "Phường Tân Bình, TP.HCM" },
                new Supplier { SupplierId = 9, SupplierName = "Công ty TNHH SC Johnson Việt Nam", ContactName = "Chị Thảo", PhoneNumber = "02839112233", Address = "KCN Sóng Thần, Phường Dĩ An, TP.HCM" },
                new Supplier { SupplierId = 10, SupplierName = "Công ty CP Hóa phẩm Tẩy rửa Miền Nam", ContactName = "Anh Dũng", PhoneNumber = "02838665544", Address = "Phường Chánh Hưng, TP.HCM" },
                new Supplier { SupplierId = 11, SupplierName = "Nhà phân phối Tân Tiến", ContactName = "Chị Hạnh", PhoneNumber = "0909777888", Address = "Phường Bình Thạnh, TP.HCM" },
                new Supplier { SupplierId = 12, SupplierName = "Công ty TNHH Thương mại Dịch vụ Hoàng Gia", ContactName = "Anh Gia", PhoneNumber = "0912555666", Address = "Phường Diên Hồng, TP.HCM" },
                new Supplier { SupplierId = 13, SupplierName = "Công ty TNHH Hóa chất Phương Nam", ContactName = "Anh Phương", PhoneNumber = "02837559988", Address = "KCN Lê Minh Xuân, Xã Bình Lợi, TP.HCM" },
                new Supplier { SupplierId = 14, SupplierName = "Nhà phân phối Đức Anh", ContactName = "Anh Đức", PhoneNumber = "0938111222", Address = "Phường Thủ Đức, TP.HCM" },
                new Supplier { SupplierId = 15, SupplierName = "Công ty TNHH Sản xuất Thương mại Việt Clean", ContactName = "Chị Việt", PhoneNumber = "02839663322", Address = "Phường Bình Tân, TP.HCM" }
            );

            // 4. PRODUCTS (20 mặt hàng hóa phẩm, kèm giá nhập / giá bán / tồn kho)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "893600100001", ProductName = "Nước giặt OMO Matic cửa trước 2.7kg", Unit = "Túi", CostPrice = 165000m, Price = 189000m, StockQuantity = 60, MinStockQuantity = 10, CategoryId = 1, SupplierId = 1 },
                new Product { ProductId = 2, Barcode = "893600100002", ProductName = "Nước xả vải Comfort đậm đặc 1.8L", Unit = "Túi", CostPrice = 98000m, Price = 115000m, StockQuantity = 80, MinStockQuantity = 10, CategoryId = 1, SupplierId = 1 },
                new Product { ProductId = 3, Barcode = "893600100003", ProductName = "Bột giặt Lix Extra 5.5kg", Unit = "Túi", CostPrice = 145000m, Price = 168000m, StockQuantity = 45, MinStockQuantity = 10, CategoryId = 1, SupplierId = 3 },
                new Product { ProductId = 4, Barcode = "893600100004", ProductName = "Nước rửa chén Sunlight chanh 750g", Unit = "Chai", CostPrice = 24000m, Price = 29000m, StockQuantity = 150, MinStockQuantity = 20, CategoryId = 2, SupplierId = 1 },
                new Product { ProductId = 5, Barcode = "893600100005", ProductName = "Nước rửa chén Mỹ Hảo trà xanh 750g", Unit = "Chai", CostPrice = 19000m, Price = 24000m, StockQuantity = 120, MinStockQuantity = 20, CategoryId = 2, SupplierId = 4 },
                new Product { ProductId = 6, Barcode = "893600100006", ProductName = "Nước lau sàn Sunlight hương hoa 1L", Unit = "Chai", CostPrice = 27000m, Price = 33000m, StockQuantity = 90, MinStockQuantity = 15, CategoryId = 3, SupplierId = 1 },
                new Product { ProductId = 7, Barcode = "893600100007", ProductName = "Nước lau sàn Gift hương bạc hà 1L", Unit = "Chai", CostPrice = 22000m, Price = 28000m, StockQuantity = 70, MinStockQuantity = 15, CategoryId = 3, SupplierId = 7 },
                new Product { ProductId = 8, Barcode = "893600100008", ProductName = "Nước tẩy toilet Vim diệt khuẩn 880ml", Unit = "Chai", CostPrice = 32000m, Price = 39000m, StockQuantity = 85, MinStockQuantity = 15, CategoryId = 4, SupplierId = 1 },
                new Product { ProductId = 9, Barcode = "893600100009", ProductName = "Nước tẩy rửa nhà tắm Gift 600ml", Unit = "Chai", CostPrice = 24000m, Price = 30000m, StockQuantity = 65, MinStockQuantity = 15, CategoryId = 4, SupplierId = 7 },
                new Product { ProductId = 10, Barcode = "893600100010", ProductName = "Xà phòng tắm Lifebuoy 125g", Unit = "Cục", CostPrice = 11000m, Price = 14000m, StockQuantity = 200, MinStockQuantity = 30, CategoryId = 5, SupplierId = 1 },
                new Product { ProductId = 11, Barcode = "893600100011", ProductName = "Dầu gội Clear bạc hà 630g", Unit = "Chai", CostPrice = 125000m, Price = 145000m, StockQuantity = 55, MinStockQuantity = 10, CategoryId = 5, SupplierId = 1 },
                new Product { ProductId = 12, Barcode = "893600100012", ProductName = "Xịt khử mùi phòng Glade 280ml", Unit = "Chai", CostPrice = 42000m, Price = 52000m, StockQuantity = 40, MinStockQuantity = 10, CategoryId = 6, SupplierId = 8 },
                new Product { ProductId = 13, Barcode = "893600100013", ProductName = "Cây lau nhà 360 độ kèm thùng vắt", Unit = "Bộ", CostPrice = 185000m, Price = 229000m, StockQuantity = 25, MinStockQuantity = 5, CategoryId = 7, SupplierId = 8 },
                new Product { ProductId = 14, Barcode = "893600100014", ProductName = "Nước Javel tẩy trắng 1L", Unit = "Chai", CostPrice = 13000m, Price = 18000m, StockQuantity = 110, MinStockQuantity = 20, CategoryId = 8, SupplierId = 6 },
                new Product { ProductId = 15, Barcode = "893600100015", ProductName = "Túi rác sinh học tự hủy cuộn 1kg", Unit = "Cuộn", CostPrice = 32000m, Price = 42000m, StockQuantity = 95, MinStockQuantity = 15, CategoryId = 10, SupplierId = 7 },
                new Product { ProductId = 16, Barcode = "893600100016", ProductName = "Nước tẩy dầu mỡ bếp Gift 500ml", Unit = "Chai", CostPrice = 26000m, Price = 33000m, StockQuantity = 75, MinStockQuantity = 15, CategoryId = 11, SupplierId = 7 },
                new Product { ProductId = 17, Barcode = "893600100017", ProductName = "Túi chống ẩm mốc tủ quần áo hộp 3 túi", Unit = "Hộp", CostPrice = 35000m, Price = 45000m, StockQuantity = 60, MinStockQuantity = 10, CategoryId = 12, SupplierId = 11 },
                new Product { ProductId = 18, Barcode = "893600100018", ProductName = "Cát vệ sinh mèo Bentonite 5L", Unit = "Túi", CostPrice = 55000m, Price = 69000m, StockQuantity = 40, MinStockQuantity = 10, CategoryId = 13, SupplierId = 14 },
                new Product { ProductId = 19, Barcode = "893600100019", ProductName = "Nước rửa chén công nghiệp can 5L", Unit = "Can", CostPrice = 95000m, Price = 118000m, StockQuantity = 30, MinStockQuantity = 5, CategoryId = 14, SupplierId = 6 },
                new Product { ProductId = 20, Barcode = "893600100020", ProductName = "Giấy in bill nhiệt K80 cuộn", Unit = "Cuộn", CostPrice = 8000m, Price = 12000m, StockQuantity = 200, MinStockQuantity = 30, CategoryId = 15, SupplierId = 12 }
            );

            // 5. CUSTOMERS (15 khách hàng thân thiết, địa chỉ phường hiện hành sau sắp xếp hành chính 2025)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Trần Văn Hoàng", PhoneNumber = "0903123456", Address = "123 Lê Lợi, Phường Bến Thành, TP.HCM", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 2, CustomerName = "Nguyễn Thị Kim Loan", PhoneNumber = "0918234567", Address = "45 Điện Biên Phủ, Phường Gia Định, TP.HCM", RewardPoints = 350, MembershipRank = "Vàng" },
                new Customer { CustomerId = 3, CustomerName = "Lê Minh Trí", PhoneNumber = "0977345678", Address = "88 Nam Kỳ Khởi Nghĩa, Phường Xuân Hòa, TP.HCM", RewardPoints = 45, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Phường Gò Vấp, TP.HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Phường Cầu Kiệu, TP.HCM", RewardPoints = 80, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Phường Tân Sơn Hòa, TP.HCM", RewardPoints = 210, MembershipRank = "Bạc" },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Phường Hòa Hưng, TP.HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Phường Tân Hưng, TP.HCM", RewardPoints = 410, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Phường An Lạc, TP.HCM", RewardPoints = 95, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Phường Xóm Chiếu, TP.HCM", RewardPoints = 650, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Phường Thới An, TP.HCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "123 Long Thuận, Phường Long Phước, TP.HCM", RewardPoints = 180, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Phường Phú Thạnh, TP.HCM", RewardPoints = 290, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Phường Chánh Hưng, TP.HCM", RewardPoints = 480, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Phường An Đông, TP.HCM", RewardPoints = 0, MembershipRank = "Chuẩn" }
            );

            // 6. ORDERS (15 hóa đơn POS, tổng tiền khớp với chi tiết bên dưới)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD20261201-001", CreatedDate = new DateTime(2026, 12, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier01", PaymentMethod = "Tiền mặt", TotalItems = 3, FinalAmount = 247000m, RewardPoints = 24 },
                new Order { OrderId = 2, OrderCode = "HD20261201-002", CreatedDate = new DateTime(2026, 12, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", PaymentMethod = "Chuyển khoản", TotalItems = 2, FinalAmount = 201000m, RewardPoints = 20 },
                new Order { OrderId = 3, OrderCode = "HD20261201-003", CreatedDate = new DateTime(2026, 12, 1, 10, 5, 0), CustomerId = 3, CashierUsername = "cashier02", PaymentMethod = "Tiền mặt", TotalItems = 4, FinalAmount = 60000m, RewardPoints = 6 },
                new Order { OrderId = 4, OrderCode = "HD20261202-001", CreatedDate = new DateTime(2026, 12, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", PaymentMethod = "Thẻ", TotalItems = 2, FinalAmount = 281000m, RewardPoints = 28 },
                new Order { OrderId = 5, OrderCode = "HD20261202-002", CreatedDate = new DateTime(2026, 12, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier03", PaymentMethod = "Tiền mặt", TotalItems = 2, FinalAmount = 230000m, RewardPoints = 23 },
                new Order { OrderId = 6, OrderCode = "HD20261203-001", CreatedDate = new DateTime(2026, 12, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", PaymentMethod = "Chuyển khoản", TotalItems = 3, FinalAmount = 193000m, RewardPoints = 19 },
                new Order { OrderId = 7, OrderCode = "HD20261203-002", CreatedDate = new DateTime(2026, 12, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier01", PaymentMethod = "Tiền mặt", TotalItems = 5, FinalAmount = 207000m, RewardPoints = 20 },
                new Order { OrderId = 8, OrderCode = "HD20261204-001", CreatedDate = new DateTime(2026, 12, 4, 9, 5, 0), CustomerId = 8, CashierUsername = "cashier02", PaymentMethod = "Tiền mặt", TotalItems = 3, FinalAmount = 86000m, RewardPoints = 8 },
                new Order { OrderId = 9, OrderCode = "HD20261204-002", CreatedDate = new DateTime(2026, 12, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier04", PaymentMethod = "Chuyển khoản", TotalItems = 3, FinalAmount = 57000m, RewardPoints = 5 },
                new Order { OrderId = 10, OrderCode = "HD20261205-001", CreatedDate = new DateTime(2026, 12, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", PaymentMethod = "Thẻ", TotalItems = 2, FinalAmount = 121000m, RewardPoints = 12 },
                new Order { OrderId = 11, OrderCode = "HD20261205-002", CreatedDate = new DateTime(2026, 12, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier05", PaymentMethod = "Tiền mặt", TotalItems = 2, FinalAmount = 213000m, RewardPoints = 21 },
                new Order { OrderId = 12, OrderCode = "HD20261206-001", CreatedDate = new DateTime(2026, 12, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier06", PaymentMethod = "Tiền mặt", TotalItems = 4, FinalAmount = 120000m, RewardPoints = 12 },
                new Order { OrderId = 13, OrderCode = "HD20261206-002", CreatedDate = new DateTime(2026, 12, 6, 15, 0, 0), CustomerId = 13, CashierUsername = "cashier06", PaymentMethod = "Chuyển khoản", TotalItems = 3, FinalAmount = 154000m, RewardPoints = 15 },
                new Order { OrderId = 14, OrderCode = "HD20261207-001", CreatedDate = new DateTime(2026, 12, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier07", PaymentMethod = "Thẻ", TotalItems = 2, FinalAmount = 304000m, RewardPoints = 30 },
                new Order { OrderId = 15, OrderCode = "HD20261207-002", CreatedDate = new DateTime(2026, 12, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier07", PaymentMethod = "Tiền mặt", TotalItems = 3, FinalAmount = 102000m, RewardPoints = 10 }
            );

            // 7. ORDERDETAILS (29 dòng, khớp từng hóa đơn ở trên)
            modelBuilder.Entity<OrderDetail>().HasData(
                // Hóa đơn 1: 1 OMO 189k + 2 Sunlight rửa chén 29k = 247k
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 189000m, LineTotal = 189000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 4, Quantity = 2, UnitPrice = 29000m, LineTotal = 58000m },
                // Hóa đơn 2: 1 bột giặt Lix 168k + 1 lau sàn Sunlight 33k = 201k
                new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 3, Quantity = 1, UnitPrice = 168000m, LineTotal = 168000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 6, Quantity = 1, UnitPrice = 33000m, LineTotal = 33000m },
                // Hóa đơn 3: 3 xà phòng Lifebuoy 14k + 1 Javel 18k = 60k
                new OrderDetail { OrderDetailId = 5, OrderId = 3, ProductId = 10, Quantity = 3, UnitPrice = 14000m, LineTotal = 42000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 3, ProductId = 14, Quantity = 1, UnitPrice = 18000m, LineTotal = 18000m },
                // Hóa đơn 4: 1 cây lau nhà 229k + 1 xịt Glade 52k = 281k
                new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 13, Quantity = 1, UnitPrice = 229000m, LineTotal = 229000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 4, ProductId = 12, Quantity = 1, UnitPrice = 52000m, LineTotal = 52000m },
                // Hóa đơn 5: 2 nước xả Comfort 115k = 230k
                new OrderDetail { OrderDetailId = 9, OrderId = 5, ProductId = 2, Quantity = 2, UnitPrice = 115000m, LineTotal = 230000m },
                // Hóa đơn 6: 1 dầu gội Clear 145k + 2 rửa chén Mỹ Hảo 24k = 193k
                new OrderDetail { OrderDetailId = 10, OrderId = 6, ProductId = 11, Quantity = 1, UnitPrice = 145000m, LineTotal = 145000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 6, ProductId = 5, Quantity = 2, UnitPrice = 24000m, LineTotal = 48000m },
                // Hóa đơn 7: 4 cuộn túi rác 42k + 1 Vim 39k = 207k
                new OrderDetail { OrderDetailId = 12, OrderId = 7, ProductId = 15, Quantity = 4, UnitPrice = 42000m, LineTotal = 168000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 7, ProductId = 8, Quantity = 1, UnitPrice = 39000m, LineTotal = 39000m },
                // Hóa đơn 8: 1 lau sàn Gift 28k + 2 Sunlight rửa chén 29k = 86k
                new OrderDetail { OrderDetailId = 14, OrderId = 8, ProductId = 7, Quantity = 1, UnitPrice = 28000m, LineTotal = 28000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 8, ProductId = 4, Quantity = 2, UnitPrice = 29000m, LineTotal = 58000m },
                new OrderDetail { OrderDetailId = 16, OrderId = 9, ProductId = 16, Quantity = 1, UnitPrice = 33000m, LineTotal = 33000m },
                new OrderDetail { OrderDetailId = 17, OrderId = 9, ProductId = 20, Quantity = 2, UnitPrice = 12000m, LineTotal = 24000m },
                new OrderDetail { OrderDetailId = 18, OrderId = 10, ProductId = 18, Quantity = 1, UnitPrice = 69000m, LineTotal = 69000m },
                new OrderDetail { OrderDetailId = 19, OrderId = 10, ProductId = 12, Quantity = 1, UnitPrice = 52000m, LineTotal = 52000m },
                new OrderDetail { OrderDetailId = 20, OrderId = 11, ProductId = 3, Quantity = 1, UnitPrice = 168000m, LineTotal = 168000m },
                new OrderDetail { OrderDetailId = 21, OrderId = 11, ProductId = 17, Quantity = 1, UnitPrice = 45000m, LineTotal = 45000m },
                new OrderDetail { OrderDetailId = 22, OrderId = 12, ProductId = 4, Quantity = 3, UnitPrice = 29000m, LineTotal = 87000m },
                new OrderDetail { OrderDetailId = 23, OrderId = 12, ProductId = 6, Quantity = 1, UnitPrice = 33000m, LineTotal = 33000m },
                new OrderDetail { OrderDetailId = 24, OrderId = 13, ProductId = 19, Quantity = 1, UnitPrice = 118000m, LineTotal = 118000m },
                new OrderDetail { OrderDetailId = 25, OrderId = 13, ProductId = 14, Quantity = 2, UnitPrice = 18000m, LineTotal = 36000m },
                new OrderDetail { OrderDetailId = 26, OrderId = 14, ProductId = 1, Quantity = 1, UnitPrice = 189000m, LineTotal = 189000m },
                new OrderDetail { OrderDetailId = 27, OrderId = 14, ProductId = 2, Quantity = 1, UnitPrice = 115000m, LineTotal = 115000m },
                new OrderDetail { OrderDetailId = 28, OrderId = 15, ProductId = 9, Quantity = 2, UnitPrice = 30000m, LineTotal = 60000m },
                new OrderDetail { OrderDetailId = 29, OrderId = 15, ProductId = 15, Quantity = 1, UnitPrice = 42000m, LineTotal = 42000m }
            );

            // 8. GOODSRECEIPTS (15 phiếu nhập kho, tổng tiền khớp chi tiết bên dưới)
            modelBuilder.Entity<GoodsReceipt>().HasData(
                new GoodsReceipt { GoodsReceiptId = 1, ReceiptCode = "PN20261125-001", CreatedDate = new DateTime(2026, 11, 25, 9, 0, 0), SupplierId = 1, WarehouseUsername = "warehouse01", TotalAmount = 10650000m, Note = "Nhập hàng Unilever đợt cuối tháng 11" },
                new GoodsReceipt { GoodsReceiptId = 2, ReceiptCode = "PN20261126-001", CreatedDate = new DateTime(2026, 11, 26, 10, 30, 0), SupplierId = 3, WarehouseUsername = "warehouse01", TotalAmount = 5800000m, Note = "Nhập bột giặt Lix" },
                new GoodsReceipt { GoodsReceiptId = 3, ReceiptCode = "PN20261127-001", CreatedDate = new DateTime(2026, 11, 27, 8, 45, 0), SupplierId = 4, WarehouseUsername = "warehouse02", TotalAmount = 1900000m, Note = "Nhập nước rửa chén Mỹ Hảo" },
                new GoodsReceipt { GoodsReceiptId = 4, ReceiptCode = "PN20261128-001", CreatedDate = new DateTime(2026, 11, 28, 13, 15, 0), SupplierId = 1, WarehouseUsername = "warehouse02", TotalAmount = 8440000m, Note = "Nhập bổ sung Comfort và Vim" },
                new GoodsReceipt { GoodsReceiptId = 5, ReceiptCode = "PN20261129-001", CreatedDate = new DateTime(2026, 11, 29, 9, 20, 0), SupplierId = 8, WarehouseUsername = "warehouse01", TotalAmount = 4960000m, Note = "Nhập dụng cụ vệ sinh và khử mùi" },
                new GoodsReceipt { GoodsReceiptId = 6, ReceiptCode = "PN20261130-001", CreatedDate = new DateTime(2026, 11, 30, 15, 0, 0), SupplierId = 7, WarehouseUsername = "warehouse02", TotalAmount = 4860000m, Note = "Nhập hàng Gift và túi rác" },
                new GoodsReceipt { GoodsReceiptId = 7, ReceiptCode = "PN20261201-001", CreatedDate = new DateTime(2026, 12, 1, 9, 0, 0), SupplierId = 1, WarehouseUsername = "warehouse03", TotalAmount = 1740000m, Note = "Nhập lau sàn và xà phòng Unilever" },
                new GoodsReceipt { GoodsReceiptId = 8, ReceiptCode = "PN20261202-001", CreatedDate = new DateTime(2026, 12, 2, 10, 0, 0), SupplierId = 7, WarehouseUsername = "warehouse04", TotalAmount = 1300000m, Note = "Nhập tẩy dầu mỡ bếp Gift" },
                new GoodsReceipt { GoodsReceiptId = 9, ReceiptCode = "PN20261203-001", CreatedDate = new DateTime(2026, 12, 3, 8, 30, 0), SupplierId = 11, WarehouseUsername = "warehouse03", TotalAmount = 1400000m, Note = "Nhập túi chống ẩm mốc" },
                new GoodsReceipt { GoodsReceiptId = 10, ReceiptCode = "PN20261204-001", CreatedDate = new DateTime(2026, 12, 4, 13, 0, 0), SupplierId = 14, WarehouseUsername = "warehouse04", TotalAmount = 1650000m, Note = "Nhập cát vệ sinh mèo" },
                new GoodsReceipt { GoodsReceiptId = 11, ReceiptCode = "PN20261205-001", CreatedDate = new DateTime(2026, 12, 5, 9, 15, 0), SupplierId = 6, WarehouseUsername = "warehouse01", TotalAmount = 2680000m, Note = "Nhập rửa chén can và Javel" },
                new GoodsReceipt { GoodsReceiptId = 12, ReceiptCode = "PN20261206-001", CreatedDate = new DateTime(2026, 12, 6, 10, 45, 0), SupplierId = 12, WarehouseUsername = "warehouse02", TotalAmount = 1200000m, Note = "Nhập giấy in bill K80" },
                new GoodsReceipt { GoodsReceiptId = 13, ReceiptCode = "PN20261207-001", CreatedDate = new DateTime(2026, 12, 7, 8, 0, 0), SupplierId = 1, WarehouseUsername = "warehouse03", TotalAmount = 3750000m, Note = "Nhập dầu gội Clear" },
                new GoodsReceipt { GoodsReceiptId = 14, ReceiptCode = "PN20261208-001", CreatedDate = new DateTime(2026, 12, 8, 14, 0, 0), SupplierId = 3, WarehouseUsername = "warehouse04", TotalAmount = 4350000m, Note = "Nhập bột giặt Lix đợt 2" },
                new GoodsReceipt { GoodsReceiptId = 15, ReceiptCode = "PN20261209-001", CreatedDate = new DateTime(2026, 12, 9, 9, 30, 0), SupplierId = 4, WarehouseUsername = "warehouse01", TotalAmount = 1520000m, Note = "Nhập rửa chén Mỹ Hảo đợt 2" }
            );

            // 9. GOODSRECEIPTDETAILS (22 dòng, giá nhập khớp CostPrice của sản phẩm)
            modelBuilder.Entity<GoodsReceiptDetail>().HasData(
                // Phiếu 1 (Unilever): 50 OMO x 165k + 100 Sunlight rửa chén x 24k = 10.650k
                new GoodsReceiptDetail { GoodsReceiptDetailId = 1, GoodsReceiptId = 1, ProductId = 1, Quantity = 50, ImportPrice = 165000m, LineTotal = 8250000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 2, GoodsReceiptId = 1, ProductId = 4, Quantity = 100, ImportPrice = 24000m, LineTotal = 2400000m },
                // Phiếu 2 (Lix): 40 bột giặt x 145k = 5.800k
                new GoodsReceiptDetail { GoodsReceiptDetailId = 3, GoodsReceiptId = 2, ProductId = 3, Quantity = 40, ImportPrice = 145000m, LineTotal = 5800000m },
                // Phiếu 3 (Mỹ Hảo): 100 rửa chén x 19k = 1.900k
                new GoodsReceiptDetail { GoodsReceiptDetailId = 4, GoodsReceiptId = 3, ProductId = 5, Quantity = 100, ImportPrice = 19000m, LineTotal = 1900000m },
                // Phiếu 4 (Unilever): 60 Comfort x 98k + 80 Vim x 32k = 8.440k
                new GoodsReceiptDetail { GoodsReceiptDetailId = 5, GoodsReceiptId = 4, ProductId = 2, Quantity = 60, ImportPrice = 98000m, LineTotal = 5880000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 6, GoodsReceiptId = 4, ProductId = 8, Quantity = 80, ImportPrice = 32000m, LineTotal = 2560000m },
                // Phiếu 5 (Minh Khang): 20 cây lau nhà x 185k + 30 Glade x 42k = 4.960k
                new GoodsReceiptDetail { GoodsReceiptDetailId = 7, GoodsReceiptId = 5, ProductId = 13, Quantity = 20, ImportPrice = 185000m, LineTotal = 3700000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 8, GoodsReceiptId = 5, ProductId = 12, Quantity = 30, ImportPrice = 42000m, LineTotal = 1260000m },
                // Phiếu 6 (An Phát): 50 lau sàn Gift x 22k + 50 tẩy nhà tắm Gift x 24k + 80 túi rác x 32k = 4.860k
                new GoodsReceiptDetail { GoodsReceiptDetailId = 9, GoodsReceiptId = 6, ProductId = 7, Quantity = 50, ImportPrice = 22000m, LineTotal = 1100000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 10, GoodsReceiptId = 6, ProductId = 9, Quantity = 50, ImportPrice = 24000m, LineTotal = 1200000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 11, GoodsReceiptId = 6, ProductId = 15, Quantity = 80, ImportPrice = 32000m, LineTotal = 2560000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 12, GoodsReceiptId = 7, ProductId = 6, Quantity = 40, ImportPrice = 27000m, LineTotal = 1080000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 13, GoodsReceiptId = 7, ProductId = 10, Quantity = 60, ImportPrice = 11000m, LineTotal = 660000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 14, GoodsReceiptId = 8, ProductId = 16, Quantity = 50, ImportPrice = 26000m, LineTotal = 1300000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 15, GoodsReceiptId = 9, ProductId = 17, Quantity = 40, ImportPrice = 35000m, LineTotal = 1400000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 16, GoodsReceiptId = 10, ProductId = 18, Quantity = 30, ImportPrice = 55000m, LineTotal = 1650000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 17, GoodsReceiptId = 11, ProductId = 19, Quantity = 20, ImportPrice = 95000m, LineTotal = 1900000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 18, GoodsReceiptId = 11, ProductId = 14, Quantity = 60, ImportPrice = 13000m, LineTotal = 780000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 19, GoodsReceiptId = 12, ProductId = 20, Quantity = 150, ImportPrice = 8000m, LineTotal = 1200000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 20, GoodsReceiptId = 13, ProductId = 11, Quantity = 30, ImportPrice = 125000m, LineTotal = 3750000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 21, GoodsReceiptId = 14, ProductId = 3, Quantity = 30, ImportPrice = 145000m, LineTotal = 4350000m },
                new GoodsReceiptDetail { GoodsReceiptDetailId = 22, GoodsReceiptId = 15, ProductId = 5, Quantity = 80, ImportPrice = 19000m, LineTotal = 1520000m }
            );
        }
    }
}
