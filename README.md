# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI

> **Môn học** · Lập trình Ứng dụng .NET Core (mã môn 229162)
>
> **Buổi 1** · RESTful Web API và WinForms quản lý nhóm hàng, khách hàng
>
> **Buổi 2** · Đăng nhập JWT, phân quyền và kiểm tra dữ liệu đầu vào

## 1. Mô hình kiến trúc Client–Server

- **`MiniSupermarket.API`** quản lý dữ liệu trong RAM, kiểm tra đầu vào, cấp token và bảo vệ API bằng vai trò.
- **`MiniSupermarket.WinForms`** mở `FormLogin` trước. Khi đăng nhập thành công, `SessionManager` giữ token và vai trò trong RAM, còn `ApiClient` gắn Bearer token vào từng yêu cầu nghiệp vụ.

Buổi 2 tiếp tục hai phân hệ CRUD và tìm kiếm từ Buổi 1. API khởi tạo 5 nhóm hàng và 5 khách hàng mẫu. Các thay đổi tồn tại đến khi dừng API.

JWT được ký bằng HS256 và có thời hạn mặc định 120 phút. API kiểm tra chữ ký, đơn vị phát hành, đối tượng sử dụng và thời hạn. Khi token bị từ chối với `401`, WinForms quay lại màn hình đăng nhập. **Đăng xuất** cũng xóa phiên phía WinForms.

| Chức năng | Admin | Cashier |
| --- | --- | --- |
| Xem, tìm, thêm và sửa nhóm hàng | Có | Có |
| Xem, tìm, thêm và sửa khách hàng | Có | Có |
| Xóa nhóm hàng và khách hàng | Có | Khóa nút Xóa và trả `403` khi gọi API |
| `GET /api/categories/staff-pos` | `200` | `200` |
| `GET /api/categories/admin-dashboard` | `200` | `403` |

## 2. Công nghệ và công cụ

- C# và SDK .NET 8 trên Windows. `global.json` chọn SDK .NET 8 khi máy có nhiều SDK.
- ASP.NET Core Web API, LINQ, Data Annotations, `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt` và Swagger UI.
- `ExecutionTimeFilter` ghi thời gian xử lý Action. `GlobalExceptionFilter` ghi lỗi nội bộ và trả `500` kèm thông báo cho người dùng.
- Windows Forms, `HttpClient`, `System.Net.Http.Json`, `async`/`await` và `DataGridView`.
- Visual Studio 2026 với hai workload **ASP.NET and web development** và **.NET desktop development**.

## 3. Cấu trúc Solution

```text
Mini-SuperMarket-TrinhKhanhHoa.sln
Mini-SuperMarket-TrinhKhanhHoa.slnLaunch
global.json
MiniSupermarket.API/
├── Controllers/
│   ├── AuthController.cs            # Cấp JWT khi đăng nhập
│   ├── CategoriesController.cs      # CRUD nhóm hàng và kiểm tra vai trò
│   └── CustomersController.cs       # CRUD khách hàng, chỉ Admin được xóa
├── Models/
│   ├── Category.cs
│   ├── Customer.cs                 # Ràng buộc Data Annotations
│   └── LoginRequestDto.cs
├── Filters/                        # Đo thời gian và xử lý ngoại lệ
├── Security/                       # Ký, kiểm tra JWT và cấu hình Swagger
├── Properties/launchSettings.json
├── appsettings.json                # Issuer, Audience và thời hạn token
└── Program.cs
MiniSupermarket.WinForms/
├── Models/
├── ApiClient.cs                    # Đăng nhập và gửi Bearer token
├── SessionManager.cs               # Giữ token và vai trò trong RAM
├── FormLogin.cs
├── FormMainMenu.cs
├── ManagementForm.cs
├── FormCategoryManagement.cs
├── FormCustomerManagement.cs
├── Properties/launchSettings.json
└── Program.cs
README.md
```

## 4. Hướng dẫn chạy và kiểm thử

### Chạy bằng Visual Studio 2026

1. Kiểm tra `dotnet --list-sdks` có SDK `8.0.*`. Mở `Mini-SuperMarket-TrinhKhanhHoa.sln` và chờ khôi phục NuGet.
2. Chọn hồ sơ **Sieu thi mini (HTTP localhost)** ở danh sách cấu hình khởi chạy rồi nhấn **F5**. Visual Studio mở Swagger tại `http://localhost:5123/swagger` và mở cửa sổ đăng nhập WinForms.
3. Đăng nhập bằng tài khoản mẫu, chọn **Quản lý nhóm hàng** hoặc **Quản lý khách hàng**. Dùng **Đăng xuất** trên menu để đổi tài khoản.

Chọn **Sieu thi mini (HTTPS)** nếu đã tin cậy chứng chỉ phát triển bằng `dotnet dev-certs https --trust`. Swagger của hồ sơ đó ở `https://localhost:7123/swagger`.

| Tài khoản mẫu | Mật khẩu | Vai trò |
| --- | --- | --- |
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |

Hai tài khoản mẫu dùng trong môi trường `Development`. Khi chưa đặt `JwtSettings__Secret`, API tạo khóa ký riêng cho mỗi lần chạy Development. Đăng nhập lại sau khi khởi động lại API.

### Chạy bằng PowerShell

Mở hai cửa sổ PowerShell tại thư mục Solution. Chạy API ở cửa sổ thứ nhất.

```powershell
dotnet run --project .\MiniSupermarket.API --launch-profile http
```

Chạy WinForms ở cửa sổ còn lại.

```powershell
dotnet run --project .\MiniSupermarket.WinForms --launch-profile http
```

Nếu đổi cổng, cập nhật `launchSettings.json` của cả hai project để địa chỉ API trong WinForms trùng cổng và kết thúc bằng `/api/`. Nếu cổng đang bận hoặc tệp thực thi đang được sử dụng, dừng phiên chạy cũ trước khi build lại.

### Kiểm thử trên Swagger

1. Gọi `GET /api/categories` và `GET /api/customers` khi chưa **Authorize**. Cả hai trả `401`.
2. Gọi `POST /api/auth/login` với JSON bên dưới. Sao chép giá trị `token`, bấm **Authorize** và dán token. Swagger tự thêm tiền tố `Bearer`.
3. Với Cashier, gọi `GET /api/categories/staff-pos` để nhận `200` và `GET /api/categories/admin-dashboard` để nhận `403`.
4. Đặt `phoneNumber` thành `12345` hoặc `rewardPoints` thành `-10` khi gửi `POST /api/customers`. API trả `400` và trường `errors`. Dữ liệu hợp lệ tạo bản ghi mới với `201`.
5. Tạo một nhóm hàng thử qua `POST /api/categories` với dữ liệu `{"categoryName":"Nhóm hàng kiểm thử"}`. Dùng mã nhóm hàng và mã khách hàng vừa tạo để gọi `DELETE /api/categories/{id}` và `DELETE /api/customers/{id}`. Cashier nhận `403` ở cả hai API. Đổi token sang Admin để thử lại và nhận `204`.

```json
{ "username": "cashier", "password": "123456" }
```

```json
{ "customerName": "Nguyễn Minh An", "phoneNumber": "0900000042", "address": "TP. HCM", "rewardPoints": 10, "membershipRank": "Chuẩn" }
```

### Kiểm thử trên WinForms

| Ca kiểm thử | Kết quả mong đợi |
| --- | --- |
| Đăng nhập thiếu thông tin hoặc sai mật khẩu | Form hiển thị lỗi và cho nhập lại. |
| Đăng nhập bằng `cashier` rồi mở từng phân hệ | Tải được danh sách, tìm kiếm, thêm và sửa được. Nút Xóa của cả hai phân hệ vẫn khóa sau khi tải lại. |
| Nhập số điện thoại sai, điểm ngoài khoảng hoặc số điện thoại đã tồn tại | Form hiển thị lỗi tương ứng. API trả `409` khi số điện thoại đã thuộc khách khác. |
| Đăng xuất, đăng nhập lại bằng `admin` và xóa bản ghi thử | Nút Xóa khả dụng và bảng cập nhật sau khi xác nhận. |
| Khởi động lại API trong khi WinForms còn giữ phiên mặc định, rồi bấm **Tải lại** | API trả `401` cho token cũ và WinForms quay lại đăng nhập. |

## 5. Tác giả

- Họ tên sinh viên · Trịnh Khánh Hòa
- Mã sinh viên · 2124110293
- Lớp học phần · ccq2411E
