# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI

> **Môn học** · Lập trình Ứng dụng .NET Core (229162)
>
> **Buổi 1 và 2** · Web API, WinForms, JWT, phân quyền và kiểm tra đầu vào
>
> **Buổi 3** · MySQL, EF Core Code-First, migrations và quản lý khách hàng
>
> **Buổi 4** · FormMainShell, sáu form con và phân quyền Admin, Cashier, Warehouse

## 1. Chạy bài trên Windows

1. Mở **XAMPP Control Panel**, bấm **Start** ở dòng **MySQL** nếu chưa chạy. Cổng mặc định là 3306. Không cần Apache trừ khi dùng phpMyAdmin.
2. Mở `Mini-SuperMarket-TrinhKhanhHoa.sln` trong Visual Studio 2026 có SDK .NET 8, ASP.NET và .NET desktop development. Chờ NuGet khôi phục các gói.
3. Trên máy đã có `MiniSupermarketDb` và đủ ba migration, chuyển thẳng sang bước 4. Khi chạy trên máy mới, vào **Tools → NuGet Package Manager → Package Manager Console** và chạy lệnh dưới đây.
4. Chọn **Sieu thi mini (HTTP localhost)** rồi nhấn **F5**. Chờ [Swagger](http://localhost:5123/swagger) mở, sau đó đăng nhập WinForms.

```powershell
Update-Database -Project MiniSupermarket.API -StartupProject MiniSupermarket.API
```

Có thể chạy bằng hai cửa sổ PowerShell tại thư mục Solution sau khi tạo cơ sở dữ liệu.

```powershell
# Cửa sổ 1
dotnet run --project .\MiniSupermarket.API --launch-profile http

# Cửa sổ 2
dotnet run --project .\MiniSupermarket.WinForms --launch-profile http
```

**Cấu hình CSDL.** Bài dùng Pomelo.EntityFrameworkCore.MySql với EF Core 8. XAMPP trên máy thực hành cung cấp MariaDB 10.4.32 ở mục MySQL. API tự nhận diện phiên bản MySQL hoặc MariaDB. Cấu hình trong [appsettings.json](MiniSupermarket.API/appsettings.json) dùng `127.0.0.1:3306`, tài khoản `root` không mật khẩu theo thiết lập XAMPP cục bộ. Nếu máy khác có mật khẩu, đặt biến môi trường `ConnectionStrings__DefaultConnection` với chuỗi kết nối riêng trước khi mở Visual Studio. Chỉ dùng cấu hình và tài khoản mẫu trong môi trường thực hành.

## 2. Buổi 3 · EF Core Code-First

WinForms gửi yêu cầu HTTP kèm JWT đến ASP.NET Core. Các controller nhận [SupermarketDbContext](MiniSupermarket.API/Data/SupermarketDbContext.cs) qua constructor, dùng LINQ bất đồng bộ và lưu thay đổi bằng EF Core. WinForms không giữ thông tin kết nối MySQL.

| Migration | Nội dung |
| --- | --- |
| InitialCreateDatabase | Tạo Categories và Products, quan hệ một nhóm có nhiều sản phẩm, nạp 5 nhóm hàng |
| AddCustomersTable | Tạo Customers, đặt chỉ mục duy nhất cho số điện thoại và nạp 3 khách hàng theo đề |
| AddUsersAndSales | Bổ sung Users, Orders, OrderDetails và dữ liệu mẫu theo phụ lục và đề buổi 4 |

Sau khi chạy đủ migration, CSDL có 15 nhóm hàng, 20 sản phẩm, 15 khách hàng, 15 tài khoản, 15 hóa đơn và 23 dòng chi tiết. Dữ liệu mẫu đã bổ sung các dòng chi tiết còn thiếu trong phụ lục để khớp tổng hóa đơn.

**Kiểm thử Swagger**

1. Gọi `POST /api/auth/login` với `{"username":"admin01","password":"123456"}`. Sao chép `token` vào **Authorize**. Swagger tự thêm Bearer.
2. Thử GET, POST, PUT và DELETE với `/api/categories`, `/api/customers` và `/api/products`. Dùng `/{id}` khi xem chi tiết, sửa, xóa. Tìm khách qua `GET /api/customers/search?keyword=0901122334`.
3. Nhập điện thoại sai định dạng để kiểm tra lỗi 400. Số điện thoại trùng hoặc xóa nhóm có sản phẩm trả 409. Dùng bản ghi mới chưa liên kết để thử xóa thành công.
4. Thêm khách trên WinForms, khởi động lại API, đăng nhập lại và tìm theo số điện thoại. Đối chiếu trong MySQL bằng truy vấn bên dưới.

```sql
USE MiniSupermarketDb;
SELECT * FROM __EFMigrationsHistory;
SELECT * FROM Categories ORDER BY CategoryId;
SELECT * FROM Customers ORDER BY CustomerId DESC;
```

## 3. Buổi 4 · Điều hướng và phân quyền

[FormMainShell](MiniSupermarket.WinForms/FormMainShell.cs) có thanh bên rộng 230, thanh tiêu đề cao 60 và vùng làm việc ở giữa. Mỗi lần chuyển chức năng, form cũ được giải phóng. Form mới đặt `TopLevel = false`, `FormBorderStyle = None` và `Dock = Fill`. Nút đang chọn đổi màu xanh. Đăng xuất xóa SessionManager và quay về FormLogin.

**Mật khẩu mẫu ban đầu là `123456`**. API lưu mật khẩu đã băm, kiểm tra tài khoản đang hoạt động và cấp JWT có thời hạn 120 phút.

| Vai trò | Tài khoản | Mở mặc định | Chức năng |
| --- | --- | --- | --- |
| Admin | admin01, admin02, admin_backup, supervisor | Nhóm hàng | Tất cả 6 form |
| Cashier | cashier01 đến cashier06 | POS | Bán hàng, khách hàng |
| Warehouse | ware01 đến ware05 | Sản phẩm | Sản phẩm, nhóm hàng |

Chỉ Admin được xóa dữ liệu. Thanh bên ẩn các mục ngoài quyền, sự kiện bấm nút kiểm tra lại vai trò và API kiểm tra JWT. Cashier được tra mã vạch khi bán hàng. Cashier và Warehouse gọi `GET /api/reports/quick?date=2026-10-01` đều nhận 403.

| Form con | Thao tác thực hành |
| --- | --- |
| FormCategoryManagement | Thêm, sửa, xóa và tìm theo tên nhóm hàng |
| FormCustomerManagement | Tìm tên hoặc số điện thoại, cập nhật địa chỉ, điểm và hạng thành viên |
| FormProductManagement | Lọc theo nhóm, tìm tên hoặc mã vạch, quản lý giá và tồn kho |
| FormUserManagement | Thêm nhân viên, chọn vai trò khi tạo, đặt lại mật khẩu, khóa hoặc mở khóa |
| FormPOS | Quét mã, quản lý giỏ hàng, tính tiền thừa và thanh toán bằng F9 |
| FormQuickReport | Chọn ngày và xem số hóa đơn, doanh thu, mặt hàng bán chạy nhất |

### Thử bán hàng

Đăng nhập `cashier01`, nhập `893456789001` rồi nhấn Enter hai lần. Với dữ liệu gốc, tổng tiền là 25.000 đồng. Nhập `0901122334` để tìm thành viên, nhập tiền khách đưa `30000` và nhấn F9. Tiền thừa là 5.000 đồng. API dùng giao dịch EF Core để lưu hóa đơn, trừ 2 sản phẩm và cộng 2 điểm. Quy ước mẫu là 1 điểm cho mỗi 10.000 đồng. Chưa tích hợp máy in hóa đơn.

![Quầy bán hàng](docs/POS.png)

### Bài tập mở rộng · Báo cáo doanh thu nhanh

Đăng nhập `admin01`, chọn **Báo cáo doanh thu**, đặt ngày **01/10/2026** rồi bấm **Xem báo cáo**. Với dữ liệu mẫu có 3 hóa đơn, tổng cộng 247.000 đồng. Sản phẩm bán chạy nhất theo số lượng là Mì Tôm Hảo Hảo Chua Cay Gói 75g.

![Báo cáo doanh thu](docs/BaoCao.png)

## 4. Tài liệu và tác giả

- [Bài thực hành buổi 3](https://docs.google.com/document/d/1BLnAMTjeSj4NIg84KWx2-Wf_hdriX_yXAWT17gy_meg/edit) · [Bài thực hành buổi 4](https://docs.google.com/document/d/1vapPeDNkpH4cMzYoMBTOl_pyNV9usHlUwo_W1-PuKkw/edit) · [Slide và phụ lục](https://drive.google.com/drive/folders/1q_2o_Yzav1CGKMG94iYkHjja2TrI2KEW)
- Họ tên sinh viên · Trịnh Khánh Hòa
- Mã sinh viên · 2124110293
- Lớp học phần · ccq2411E
