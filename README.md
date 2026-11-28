# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI

> **Môn học** · Lập trình Ứng dụng .NET Core (mã môn 229162)
>
> **Bài thực hành Buổi 1** · Xây dựng RESTful Web API (In-Memory) và kết nối WinForms Client

## 1. Mô hình kiến trúc Client–Server

- **`MiniSupermarket.API`** xử lý nghiệp vụ, kiểm tra dữ liệu, quản lý danh sách trong RAM và trả kết quả HTTP/JSON.
- **`MiniSupermarket.WinForms`** nhận dữ liệu nhập, gọi API bằng `HttpClient` và hiển thị danh sách trên `DataGridView`.

Phần chính quản lý nhóm hàng theo mã, tên bắt buộc và mô tả tùy chọn. Phần thực hành mở rộng quản lý khách hàng theo mã, họ tên, số điện thoại, địa chỉ tùy chọn, điểm tích lũy và hạng thẻ. Cả hai phân hệ hỗ trợ xem danh sách, lấy chi tiết theo mã, thêm, sửa, xóa và tìm kiếm. WinForms cung cấp một màn hình cho mỗi phân hệ và điền dữ liệu chi tiết khi chọn dòng trong bảng.

API cấp mã khi thêm. Khách hàng có điểm mặc định là `0` và hạng mặc định là `Chuẩn`. API kiểm tra tên, số điện thoại, điểm nguyên không âm và bốn hạng thẻ hợp lệ. Khi thêm hoặc sửa, số điện thoại đã thuộc về khách hàng khác sẽ trả về `409 Conflict`.

Dữ liệu mẫu gồm 5 nhóm hàng và 5 khách hàng, được khởi tạo trong các Controller. Các thay đổi tồn tại đến khi dừng API. Buổi 1 dùng danh sách trong RAM nên chạy được mà không cần cài SQL Server hay tạo cơ sở dữ liệu `ltud`.

## 2. Công nghệ và công cụ

- C# và SDK .NET 8 trên Windows. `global.json` chọn phiên bản .NET 8 đã cài khi máy có nhiều SDK.
- ASP.NET Core Web API dùng Controller, `List<T>`, LINQ và Swagger UI (`Swashbuckle.AspNetCore`).
- Windows Forms dùng `HttpClient`, `System.Net.Http.Json`, `async`/`await` và `DataGridView`.
- Visual Studio 2026 với hai khối lượng công việc **ASP.NET and web development** và **.NET desktop development**.

## 3. Cấu trúc Solution

```text
Mini-SuperMarket-TrinhKhanhHoa.sln        # Mở Solution trong Visual Studio
Mini-SuperMarket-TrinhKhanhHoa.slnLaunch  # Khởi chạy API và WinForms cùng lúc
global.json                              # Chọn SDK .NET 8
MiniSupermarket.API/
├── MiniSupermarket.API.csproj
├── Controllers/
│   ├── CategoriesController.cs          # CRUD và tìm theo tên nhóm hàng
│   └── CustomersController.cs           # CRUD, tìm theo tên/số điện thoại và kiểm tra trùng
├── Models/
│   ├── Category.cs                      # Dữ liệu nhóm hàng
│   └── Customer.cs                      # Dữ liệu khách hàng
├── Properties/launchSettings.json        # Cổng và hồ sơ chạy API
└── Program.cs                           # Cấu hình Controller và Swagger
MiniSupermarket.WinForms/
├── MiniSupermarket.WinForms.csproj
├── Models/
│   ├── CategoryDto.cs
│   └── CustomerDto.cs
├── ApiClient.cs                         # Địa chỉ API và các yêu cầu HTTP/JSON
├── FormMainMenu.cs                       # Chọn phân hệ
├── ManagementForm.cs                    # Bố cục, bảng, trạng thái chung
├── FormCategoryManagement.cs             # Giao diện nhóm hàng
├── FormCustomerManagement.cs             # Giao diện khách hàng
└── Program.cs                           # Mở menu khi khởi động WinForms
README.md
```

## 4. Hướng dẫn chạy và kiểm thử

### Các bước dựng lại từ đầu

1. Tạo **Blank Solution** tên `Mini-SuperMarket-TrinhKhanhHoa`.
2. Thêm project **ASP.NET Core Web API** tên `MiniSupermarket.API`, chọn **.NET 8.0**, **Use controllers** và **Enable OpenAPI support**. Khai báo `Category`, `Customer` cùng hai Controller rồi cài `Swashbuckle.AspNetCore` nếu mẫu project chưa có.
3. Chạy API trước. Dùng Swagger thử danh sách, tìm kiếm, thêm, cập nhật và xóa ở cả hai nhóm endpoint.
4. Thêm project **Windows Forms App** tên `MiniSupermarket.WinForms` dùng **.NET 8.0**. Cài `System.Net.Http.Json`, đặt địa chỉ API trong `ApiClient.cs`, rồi nối sự kiện của hai form với các yêu cầu HTTP.
5. Chạy đồng thời hai project, thực hiện các ca nghiệm thu bên dưới và lưu `README.md` cùng cấp với tệp `.sln`.

### Chạy bằng Visual Studio 2026

1. Kiểm tra `dotnet --list-sdks` có phiên bản `8.0.*`. Mở `Mini-SuperMarket-TrinhKhanhHoa.sln` và chờ Visual Studio khôi phục các gói NuGet.
2. Nếu Windows chưa tin cậy chứng chỉ HTTPS phát triển, mở PowerShell, chạy `dotnet dev-certs https --trust` và xác nhận chứng chỉ `localhost`.
3. Chọn cấu hình **Sieu thi mini (API va WinForms)** trên thanh công cụ, rồi nhấn **F5**. Nếu cấu hình chưa hiện, vào **Solution Properties → Startup Project → Multiple startup projects**, đặt cả hai project là **Start** và chọn hồ sơ `https` cho API.
4. Kiểm thử API trong [Swagger UI](https://localhost:7123/swagger). Trong cửa sổ WinForms, chọn **Quản lý nhóm hàng** hoặc **Quản lý khách hàng**. Dùng **Tải lại** nếu mở form khi API đang khởi động.

### Chạy bằng PowerShell

Chạy lần lượt ở thư mục gốc. Mở hai cửa sổ PowerShell để API tiếp tục chạy trong lúc mở WinForms.

```powershell
dotnet build .\Mini-SuperMarket-TrinhKhanhHoa.sln
dotnet run --project .\MiniSupermarket.API --launch-profile https
```

```powershell
dotnet run --project .\MiniSupermarket.WinForms
```

Hồ sơ `https` dùng địa chỉ `https://localhost:7123/api/`. Để chạy HTTP trên máy phát triển, khởi động lại API với `--launch-profile http` và mở WinForms bằng các lệnh dưới đây. Swagger ở `http://localhost:5123/swagger`.

```powershell
$env:MINISUPERMARKET_API_URL = 'http://localhost:5123/api/'
dotnet run --project .\MiniSupermarket.WinForms
```

| Lỗi thường gặp | Cách xử lý |
| --- | --- |
| Không tìm thấy SDK hoặc project WinForms | Cài SDK .NET 8 và các workload ở mục 2 qua Visual Studio Installer. |
| Không kết nối được API | Mở Swagger để kiểm tra API đang chạy. So khớp cổng của API và WinForms. |
| Lỗi chứng chỉ localhost | Chạy `dotnet dev-certs https --trust`, sau đó khởi động lại hai project. Có thể dùng hồ sơ `http` khi demo nội bộ. |
| Cổng `7123` hoặc `5123` đang bận | Dừng bản chạy cũ của project. Nếu đổi cổng trong `launchSettings.json`, đặt lại `MINISUPERMARKET_API_URL` với cổng tương ứng và giữ đường dẫn `/api/`. |
| Build báo tệp thực thi đang được sử dụng | Dừng phiên chạy hoặc gỡ lỗi hiện tại trước khi build lại. |

### Các thao tác trên Swagger

Thay `{resource}` bằng `categories` hoặc `customers`. Lấy mã từ kết quả `POST` để thử `GET`, `PUT` và `DELETE` theo mã.

| Phương thức | Đường dẫn | Kết quả |
| --- | --- | --- |
| `GET` | `/api/{resource}` | `200` và danh sách |
| `GET` | `/api/{resource}/{id}` | `200` và bản ghi hoặc `404` nếu mã không tồn tại |
| `GET` | `/api/{resource}/search?keyword=…` | `200` và kết quả, `400` nếu thiếu từ khóa |
| `POST` | `/api/{resource}` | `201` và mã mới, `400` nếu dữ liệu sai, `409` nếu trùng số điện thoại |
| `PUT` | `/api/{resource}/{id}` | `204` nếu cập nhật được, `400`, `404` hoặc `409` tương ứng với lỗi |
| `DELETE` | `/api/{resource}/{id}` | `204` nếu xóa được hoặc `404` nếu mã không tồn tại |

Dữ liệu mẫu để thử `POST /api/categories` và `POST /api/customers` theo thứ tự.

```json
{ "categoryName": "Trái cây", "description": "Cam, táo, chuối" }
```

```json
{ "customerName": "Nguyễn Minh An", "phoneNumber": "0900000042", "address": "TP. HCM", "rewardPoints": 10, "membershipRank": "Chuẩn" }
```

### Ca kiểm thử nghiệm thu

| Ca kiểm thử | Kết quả mong đợi |
| --- | --- |
| Mở từng form sau khi khởi động API | Mỗi bảng hiển thị 5 bản ghi mẫu. |
| Tìm `BÁNH KẸO &` trong nhóm hàng | Tìm được nhóm `Bánh kẹo & Đồ ăn vặt`. |
| Tìm `TRẦN THỊ` rồi tìm `098334` trong khách hàng | Kết quả tương ứng là `Trần Thị B` và `Lê Văn C`. |
| Tìm từ khóa bất kỳ không khớp rồi bấm **Tải lại** | Bảng báo không có kết quả, sau đó hiện lại toàn bộ danh sách. |
| Thêm một bản ghi ở mỗi form, chọn dòng vừa thêm rồi sửa | Bảng cập nhật sau mỗi thao tác, mã bản ghi giữ nguyên khi sửa. Có thể kiểm tra lại bằng `GET` trên Swagger. |
| Chọn bản ghi thử, bấm **Xóa**, chọn **Giữ lại**, rồi mở hộp thoại và xác nhận **Xóa** | Lần đầu giữ bản ghi, lần sau xóa bản ghi khỏi API và bảng. |
| Để trống tên nhóm, họ tên hoặc số điện thoại | Giao diện báo trường bắt buộc. Gửi thẳng dữ liệu tương ứng lên API nhận `400`. |
| Nhập `-1` hoặc `abc` vào ô điểm tích lũy | Giao diện yêu cầu điểm là số nguyên không âm. |
| Thêm hoặc đổi số điện thoại thành `0901122334` đang thuộc khách khác | API trả `409`. WinForms hiển thị thông báo số điện thoại đã tồn tại. |
| Tắt API và bấm **Tải lại** | WinForms báo lỗi kết nối và cho phép tải lại sau khi API chạy. |
| Dừng rồi chạy lại API | Các bản ghi phát sinh biến mất và dữ liệu mẫu được tạo lại. |

## 5. Tác giả

- Họ tên sinh viên · Trịnh Khánh Hòa
- Mã sinh viên · 2124110293
- Lớp học phần · [Bổ sung lớp học phần]

## 6. Chuẩn bị bảo vệ

**Một lượt thêm mới diễn ra như thế nào?** Form đọc và kiểm tra ô nhập, `ApiClient` gửi `POST` dạng JSON, Controller kiểm tra lại và cấp mã. Khi API trả `201`, form tải danh sách mới và hiển thị thông báo. `PUT` và `DELETE` gửi mã trong URL. Hai thao tác dùng `204` để báo thành công khi không cần nội dung phản hồi.

**Tìm kiếm hoạt động như thế nào?** WinForms mã hóa từ khóa bằng `Uri.EscapeDataString`. Controller dùng `Where` và `Contains` với `StringComparison.OrdinalIgnoreCase`. Nhóm hàng so khớp theo tên. Khách hàng so khớp theo tên hoặc số điện thoại. Từ khóa có dấu vẫn cần khớp dấu tiếng Việt trong dữ liệu.

**Vì sao dùng DTO và `async`/`await`?** DTO mô tả dữ liệu JSON mà WinForms nhận và hiển thị. Hai project giao tiếp qua HTTP nên có thể chạy độc lập. `await` cho phép giao diện tiếp tục xử lý sự kiện trong khi đợi mạng. Các nút thao tác tạm khóa để hạn chế gửi trùng yêu cầu.

**Vì sao API kiểm tra cả khi form đã kiểm tra?** Swagger và các ứng dụng khác có thể gọi API trực tiếp. Controller bảo vệ nghiệp vụ tại nơi ghi dữ liệu. Khi sửa số điện thoại, phép kiểm tra loại bản ghi của khách hàng đang sửa để họ có thể giữ số cũ.

**Vì sao có `lock` và bộ đếm mã?** Nhiều yêu cầu HTTP có thể đến cùng lúc. `lock` giữ thao tác kiểm tra trùng, cấp mã và ghi dữ liệu liền nhau. Bộ đếm tăng sau mỗi lần thêm nên không cấp lại mã vừa xóa trong cùng một phiên API.

**Vì sao dữ liệu thay đổi mất sau khi dừng API?** Bài thực hành lưu danh sách trong bộ nhớ tiến trình để tập trung vào REST, Swagger và WinForms. Khi API chạy lại, các Controller khởi tạo danh sách mẫu mới.

## Tài liệu tham khảo

- [Đề bài thực hành Buổi 1 và phân hệ mở rộng](https://docs.google.com/document/d/13xtL_BrXlX12ja-NXPcbfRLUNQ9cvpPWGsKD-ao6tI4/edit?tab=t.0)
- [Mẫu README và hướng dẫn đẩy Solution lên GitHub](https://docs.google.com/document/d/18xAdV6vFjyqK32KYRF5zrncXPrwrLdZhBWdFWIynKxM/edit?tab=t.0#heading=h.ibdr1gbn39ve)
- [Microsoft Learn về cấu hình chạy nhiều project trong Visual Studio](https://learn.microsoft.com/en-us/visualstudio/ide/how-to-set-multiple-startup-projects?view=visualstudio)
