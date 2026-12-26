# 🛒 HỆ THỐNG POS THU NGÂN & QUẢN LÝ KHO — CLEAN HOUSE

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)
> **Bài thực hành:** Buổi 3 (EF Core Code-First + SQL Server) · Buổi 4 (WinForms Shell + phân quyền Admin/Cashier/Warehouse) · Buổi 5 (ADO.NET, Stored Procedure & SqlTransaction POS)
> **Đề tài:** Cửa hàng hóa phẩm tẩy rửa Clean House — namespace `CleanHouse.API` / `CleanHouse.WinForms`, database `CleanHouseDb` (bài giảng mẫu dùng tên MiniSupermarket, ở đây ánh xạ sang schema Clean House 9 bảng).

---

## 🏗️ 1. Kiến trúc

| Project | Vai trò |
|---|---|
| `MiniSupermarket.API` (`CleanHouse.API.csproj`) | ASP.NET Core Web API .NET 8: EF Core + ADO.NET thuần, JWT Bearer, Swagger UI |
| `MiniSupermarket.WinForms` | WinForms .NET 8: `FormLogin` → `FormMainShell` (Sidebar + Header + Main Content), nhúng Form con động |
| `Lab05_Tiet1_AdoNet` | Console .NET 8: 3 bài ADO.NET Tiết 1 (Scalar / NonQuery / DataReader) |

**9 bảng:** Users, Categories, Suppliers, Products, Customers, Orders, OrderDetails, GoodsReceipts, GoodsReceiptDetails. Seed nằm trong `CleanHouseDbContext.OnModelCreating` (`HasData`).

## 🗂️ 2. Chức năng theo buổi

### Buổi 3 — EF Core Code-First + SQL Server
- `CategoriesController`, `CustomersController`: CRUD + search bằng EF Core `async/await`, `AsNoTracking()`, thay hoàn toàn In-Memory.
- `ProductsController`: CRUD + search + lọc nhóm hàng + tra barcode, Eager Loading `.Include(Category/Supplier)`.
- `SuppliersController`: CRUD nhà cung cấp (cần cho ComboBox sản phẩm vì `Product.SupplierId` bắt buộc).
- `AuthController`: đăng nhập kiểm tra bảng `Users` (không còn hard-code), trả JWT + username/fullName/role.
- Chặn xóa khi còn dữ liệu liên quan, kiểm tra trùng tên nhóm hàng / SĐT / barcode.

### Buổi 4 — WinForms Shell & RBAC
- `FormMainShell`: Sidebar 230px, Header, `panelMainContent` nhúng Form con (`TopLevel=false`, `Dock=Fill`), highlight nút đang chọn, đăng xuất xóa session và quay lại `FormLogin`.
- Form con: `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement`.
- Phân quyền **hai lớp**: ẩn nút Sidebar + chặn ở sự kiện bấm nút + chặn ở API bằng `[Authorize(Roles=...)]`.

| Vai trò | Màn hình mặc định | Được mở | Bị chặn |
|---|---|---|---|
| Admin | Danh mục | Tất cả 6 màn hình | — |
| Cashier | POS | POS, Khách hàng | Danh mục, Sản phẩm, Báo cáo, Tài khoản |
| Warehouse | Sản phẩm | Danh mục, Sản phẩm | POS, Khách hàng, Báo cáo, Tài khoản |

### Buổi 5 — ADO.NET nâng cao
- **Tiết 1:** `Lab05_Tiet1_AdoNet/Exercises/` — Bài 1 `ExecuteScalar`, Bài 2 `ExecuteNonQuery` + `SqlParameter`, Bài 3 `SqlDataReader`.
- **Tiết 2:** `AdoProductController` — `GET /api/ado-products/barcode/{barcode}` (Connected), `GET /api/ado-products/disconnected-cache` (DataTable), `filter-stock`, `count-by-category`.
- **Tiết 3:** Stored Procedure `sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts` (script ở `MiniSupermarket.API/Database/StoredProcedures.sql`, API cũng tự tạo lúc khởi động) + `ReportsController`.
- **Tiết 4/5:** `CheckoutController` — `POST /api/checkout` (alias `POST /api/orders/checkout`) bọc `SqlTransaction`: tạo Orders → OrderDetails → trừ tồn kho → cộng điểm; lỗi thì Rollback. `DELETE /api/checkout/cancel/{orderId}` (Admin) hủy đơn + hoàn kho + trừ điểm.
  - Giá tính tiền lấy từ bảng `Products`, không tin `unitPrice` client gửi.
  - Không truyền khách = khách vãng lai (bản ghi SĐT `0000000000` tự tạo trong transaction, không tích điểm). Truyền `customerPhone` không tồn tại sẽ báo lỗi để tạo khách trước.
  - Điểm thưởng: cứ 10.000đ = 1 điểm.

## 🔐 3. Tài khoản seed để kiểm thử

| Username | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `admin@123` | Admin |
| `manager01` | `manager@123` | Admin |
| `cashier01` / `cashier02` / `cashier03` | `cashier@123` | Cashier |
| `warehouse01` / `warehouse02` | `wh@123` | Warehouse |
| `staff_lock` | `lock@123` | Cashier (đã khóa, đăng nhập bị từ chối) |

> Bảng 15 tài khoản mẫu trong bài giảng Buổi 4 (`admin01`, `ware01`... mật khẩu `123456`) là dữ liệu kiểm thử của đề mẫu siêu thị; repo này dùng seed Clean House ở trên. Muốn có thêm tài khoản kiểu đó thì tạo bằng `FormUserManagement` hoặc `POST /api/users` (Admin).

## ▶️ 4. Cách chạy

1. Mở `Mini-SuperMarket-DongQuocMinh.slnx` bằng Visual Studio.
2. Kiểm tra chuỗi kết nối trong `MiniSupermarket.API/appsettings.json` (`Server=localhost;Database=CleanHouseDb;Trusted_Connection=True;...`). Máy phòng máy dùng `sa` thì đổi sang `Server=.;Database=CleanHouseDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True` (SQL Express: `Server=.\\SQLEXPRESS`).
3. Tạo/cập nhật database: mở **Package Manager Console**, **Default project = `CleanHouse.API`** (project trong thư mục `MiniSupermarket.API`), startup project cũng là API, chạy:
   ```
   Update-Database
   ```
   Chỉ chạy `Add-Migration <Tên>` khi đã sửa Model/seed; sửa `HasData` mà không tạo migration mới thì dữ liệu mới không vào DB.
4. (Tùy chọn, để đối soát bài) Mở SSMS, chọn database `CleanHouseDb`, chạy `MiniSupermarket.API/Database/StoredProcedures.sql`, rồi `EXEC sp_GetRevenueByCashier;`
5. Chạy API trước (profile **https**, `https://localhost:7257/swagger`), sau đó chạy WinForms. WinForms gọi API ở `https://localhost:7257/api/` — đổi port API thì sửa `ApiClientService` trong `SessionManager.cs` và các Form Category/Customer cũ.
6. Trên Swagger: `POST /api/auth/login` lấy `token`, bấm **Authorize**, dán token (không gõ chữ Bearer) để gọi các endpoint có phân quyền. `GET /api/categories` và search mở sẵn để kiểm thử Buổi 3.
7. Lab Tiết 1: chạy project `Lab05_Tiet1_AdoNet` (đặt làm startup project) hoặc `dotnet run --project Lab05_Tiet1_AdoNet`.

## 🧪 5. Kịch bản kiểm thử nhanh

- **Buổi 3:** Swagger `GET /api/categories` thấy nhóm hóa phẩm từ SQL Server → `POST` thêm nhóm mới (cần token Admin/Warehouse) → tắt API mở lại, dữ liệu còn nguyên; đối soát trong SSMS `SELECT * FROM dbo.Categories;`
- **Buổi 4:** Đăng nhập lần lượt `cashier01`, `warehouse01`, `admin`: Sidebar hiện đúng nút theo bảng RBAC, màn hình mặc định đúng vai trò, đăng xuất quay về FormLogin.
- **Buổi 5 barcode:** `GET /api/ado-products/barcode/893600100001` → 200 (Nước giặt OMO); barcode `999999999999` → 404.
- **Buổi 5 báo cáo:** Token Admin → `GET /api/reports/revenue-by-cashier`, `GET /api/reports/top5-selling-products`, `GET /api/reports/quick?date=2026-12-01`.
- **Checkout thành công** (token Cashier/Admin):
  ```json
  {
    "customerPhone": "0903123456",
    "paymentMethod": "Tiền mặt",
    "items": [
      { "productId": 4, "quantity": 2, "unitPrice": 29000 },
      { "productId": 10, "quantity": 1, "unitPrice": 14000 }
    ]
  }
  ```
  Kiểm tra Orders/OrderDetails có dòng mới, tồn kho SP 4 giảm 2, SP 10 giảm 1, điểm khách tăng.
- **Checkout Rollback:** đặt `quantity: 9999` cho một sản phẩm → 400 kèm `errorDetail` không đủ tồn kho; kiểm tra SSMS không có hóa đơn mới và tồn kho các sản phẩm còn lại trong giỏ không đổi.

## 🎨 6. Giao diện Client WinForms (docs UI/UX)

Chỉ áp lớp giao diện, giữ nguyên cấu trúc/endpoint/logic Buổi 3-5. Hệ thống màu/font/bảng/nút dùng chung ở `MiniSupermarket.WinForms/UiTheme.cs`:

- **MainForm/Shell:** Sidebar tối màu + logo + thông tin nhân viên ở đáy, Header có breadcrumb `Trang chủ > phân hệ` và đồng hồ thời gian thực, nút phân hệ đang mở được tô sáng, phím tắt điều hướng F1-F6 theo vai trò.
- **POS (F1):** bố cục 7:3 `GIỎ HÀNG` / `THANH TOÁN`, tổng cộng nổi bật, phương thức thanh toán nhanh Tiền mặt F8 / Chuyển khoản F9 / Thẻ F10, thanh toán & in hóa đơn F12, menu chuột phải xóa dòng/hủy giỏ.
- **Danh mục & Sản phẩm:** bảng + vùng `CHI TIẾT & SỬA ĐỔI`, thêm mới F2, cập nhật/xóa trong vùng chi tiết và menu chuột phải. Sản phẩm có KPI tổng mặt hàng/sắp hết/hết hàng, dòng cam nhạt khi sắp hết và đỏ nhạt khi hết hàng.
- **Khách hàng:** tìm theo tên/SĐT, thêm mới F6, dòng tím nhạt cho hạng Vàng/Bạch Kim, menu chuột phải cập nhật/xóa, thanh trạng thái đếm dòng.
- **Tài khoản:** bảng đúng sáu cột UserId/Username/Password (dấu hoa thị)/Full Name/Role/IsActive (checkbox), menu chuột phải xem chi tiết/sửa/reset mật khẩu/vô hiệu hóa.
- **Báo cáo:** filter Từ-Đến + Hôm nay/Hôm qua/Tuần này/Tháng này, KPI hóa đơn/doanh thu/bán chạy, bảng doanh thu theo thu ngân, Top sản phẩm bán chạy và biểu đồ cột doanh thu theo thu ngân vẽ từ dữ liệu Stored Procedure thật.

Các mục trong ảnh minh họa chưa có dữ liệu trong schema hiện tại nên không bịa giao diện giả: hạn sử dụng/vị trí kệ, giá bán sỉ, email/tổng chi tiêu khách, đổi quà/voucher, import/export Excel, biểu đồ doanh thu theo giờ/tỉ trọng ngành hàng và nút cài đặt cửa hàng/POS/lịch sử. Muốn có các mục này cần bổ sung cột/bảng và API tương ứng trước.

## 🧾 7. Hóa đơn cho thu ngân

- API `GET /api/orders?date=yyyy-MM-dd&keyword=...` và `GET /api/orders/{id}`: **Admin xem tất cả hóa đơn, Cashier chỉ xem hóa đơn do chính mình lập** (lọc theo `CashierUsername` khớp tên đăng nhập trong JWT), Warehouse không có quyền.
- WinForms thêm màn hình **Hóa đơn (F7)** cho Admin/Cashier: lọc theo ngày hoặc tất cả ngày, tìm theo mã hóa đơn/tên/SĐT khách, xem chi tiết từng mặt hàng, menu chuột phải Xem chi tiết/In/Xuất.
- **In hóa đơn:** xem trước khổ giấy nhiệt 80mm rồi in bằng máy in mặc định.
- **Xuất hóa đơn:** lưu file `.html` (mở bằng trình duyệt, in ra PDF được) hoặc `.txt`.
- Sau khi thanh toán thành công ở POS, hệ thống hỏi **In hóa đơn ngay?** và mở xem trước hóa đơn vừa tạo.

## 👨‍💻 8. Tác giả
Họ tên sinh viên: Đồng Quốc Minh
Mã sinh viên: 2124110316
Lớp học phần: CCQ2411G
