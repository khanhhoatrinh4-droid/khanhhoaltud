# Gourmet · Cửa hàng Thực phẩm Nhập khẩu

**Phát triển Ứng dụng Thu ngân và Quản lý Hàng hóa cho Mô hình Bán lẻ**

Trịnh Khánh Hòa · MSSV 2124110293 · CCQ2411E · [STT 29 trong bảng phân đề](https://docs.google.com/spreadsheets/d/1HCN51-9OrV4MHhpuGZLtveuIqJHIPecAB8v0eE_GFiw/edit?gid=838882447#gid=838882447&range=A30:F30)

[Thực hành Buổi 5](https://docs.google.com/document/d/1jWc6C4iiIe8E0eUlpd777ZnLTKRZRAVVU9vXfIS8seI/edit) · ADO.NET, Stored Procedure và giao dịch POS

## Chạy trên Windows

1. Cài .NET 8 SDK, Visual Studio có ASP.NET và .NET desktop development, SQL Server Express LocalDB với instance `MSSQLLocalDB`.
2. Mở `Gourmet-TrinhKhanhHoa.sln`, chọn **Gourmet (HTTP localhost)** rồi nhấn F5. Lần đầu chờ API tạo bảng và thủ tục trong `Gourmet_Buoi5` trước khi đăng nhập. Swagger ở [localhost:5123/swagger](http://localhost:5123/swagger).
3. Để chạy bằng terminal, mở hai cửa sổ tại thư mục dự án. Chạy từng lệnh trong một cửa sổ theo thứ tự dưới đây.

```powershell
dotnet run --project Gourmet.API --launch-profile http
dotnet run --project Gourmet.WinForms --launch-profile http
```

API dùng EF Core cho quản lý dữ liệu và ADO.NET cho POS, cùng kết nối SQL Server. Ở chế độ Development API tự áp dụng migration. Muốn dùng SQL Server khác, đặt biến môi trường `ConnectionStrings__DefaultConnection` tới một CSDL thực hành mới. Bản Buổi 5 không cần XAMPP và không chuyển dữ liệu cá nhân từ MySQL. [Migration MySQL cũ](docs/MySqlMigrations) chỉ để đối chiếu các buổi trước.

| Đăng nhập mẫu | Quyền |
| --- | --- |
| admin01 · Trịnh Khánh Hòa | Quản trị, bán hàng, báo cáo và hủy đơn |
| cashier01 đến cashier06 | POS, tra cứu sản phẩm, khách hàng, hóa đơn và doanh thu cá nhân |
| ware01 đến ware05 | Sản phẩm, nhóm hàng và tra cứu tồn |

Mật khẩu thực hành là `123456`. Chỉ dùng trên máy cục bộ. Trong Swagger, gọi `POST /api/auth/login` với `{"username":"admin01","password":"123456"}`, dán trường `token` vào **Authorize**.

## Xem dữ liệu trong SQL Server Management Studio

Kết nối đến `(localdb)\MSSQLLocalDB` bằng Windows Authentication. Mở [Gourmet.sql](docs/Gourmet.sql) rồi nhấn F5 để xem 6 bảng của `Gourmet_Buoi5`. Sau khi bán hàng hoặc hủy đơn trên POS, nhấn F5 trong SSMS để cập nhật kết quả.

## Thử bán hàng Gourmet

Có 20 nhóm với 40 sản phẩm ghi xuất xứ và quy cách, 15 khách hàng, 15 tài khoản, 15 hóa đơn và 23 dòng hàng. Giá, mã vạch và địa chỉ đều là dữ liệu mô phỏng. Tên phường dùng theo [danh sách TP.HCM từ 01/07/2025](https://tphcm.chinhphu.vn/dia-chi-tru-so-168-phuong-xa-moi-o-tphcm-tu-ngay-1-7-101250626094828113.htm). Địa chỉ mẫu có số nhà, tên đường, phường và thành phố. Số nhà được đặt để minh họa, không phải địa chỉ thật của khách hàng.

Đăng nhập **cashier01**, quét `893456789001` hai lần (mì ramen Nhật Bản), nhập điện thoại `0901122334`, nhập tiền khách đưa `100000` rồi bấm F9. Tổng 70.000 đồng, trả 30.000 đồng và cộng 7 điểm. Ghi lại ID trên thông báo để thử hủy đơn bằng tài khoản Admin.

Trong Swagger, dùng token của **cashier01** để gọi `POST /api/checkout` với giỏ gồm mì ramen và sốt cà chua Ý.

```json
{
  "customerId": 1,
  "cashierUsername": "cashier01",
  "cashReceived": 310000,
  "items": [
    { "productId": 1, "quantity": 2, "unitPrice": 35000 },
    { "productId": 5, "quantity": 3, "unitPrice": 79000 }
  ]
}
```

Tổng 307.000 đồng, 5 sản phẩm, cộng 30 điểm. Có thể bỏ `customerId` khi bán cho khách lẻ và bỏ `cashierUsername` vì API lấy thu ngân từ JWT. API lấy giá từ SQL Server và từ chối giá gửi lên đã cũ. Admin gọi `DELETE /api/checkout/cancel/{orderId}` bằng ID vừa nhận để trả hàng về kho, thu hồi đúng điểm đã cộng và xóa chi tiết trước khi xóa đơn.

Để thử rollback, đổi dòng thứ hai thành `{"productId":2,"quantity":999}`. API trả 400, sản phẩm 1 giữ nguyên tồn, không thêm đơn, chi tiết hay điểm.

## Xem hóa đơn và tra mã sản phẩm

- Thu ngân chọn **Xem sản phẩm** trên thanh bên để đối chiếu mã SP, mã vạch, tên hàng, giá và tồn kho. Nhấn **Tải lại** để cập nhật dữ liệu hoặc **Esc** để trở lại hóa đơn hay giỏ hàng đang mở. Thu ngân không có quyền thêm, sửa, xóa sản phẩm.
- Tại **Bán hàng (POS)**, nhấn **F2** để tra mã SP, mã vạch, tên hàng, giá và tồn. Chọn một dòng rồi nhấn Enter hoặc nhấp đúp để thêm vào giỏ. Nhấn Esc để quay lại.
- Trong **Xem hóa đơn**, chọn một đơn ở bảng trên để xem mã SP, mã vạch, tên, số lượng, đơn giá lúc bán và thành tiền ở bảng dưới. Tìm theo mã hóa đơn, tên khách, thu ngân, tên sản phẩm hoặc mã vạch. Bấm **Tải lại** để bỏ bộ lọc.
- Admin xem toàn bộ đơn, thu ngân xem đơn do mình lập. Đơn đã hủy được xóa theo quy trình hoàn kho. API `GET /api/invoices?keyword=893456789001&page=1` trả tối đa 20 hóa đơn mỗi trang. Tên và mã vạch lấy từ danh mục hiện tại.

## Bài tập và báo cáo

Chạy `dotnet run --project Gourmet.Lab05.AdoNet` sau khi tạo CSDL. Chọn 1 để đếm hàng bằng ExecuteScalar, 2 để đặt lại tồn thực bằng ExecuteNonQuery, 3 để đọc từng dòng bằng SqlDataReader, 4 để trừ thử 5 đơn vị rồi gây lỗi và rollback. Bài 2 ghi dữ liệu thật trong CSDL thực hành.

| GET trong Swagger | Kết quả |
| --- | --- |
| `/api/ado-products/barcode/893456789001` | Đọc một sản phẩm bằng SqlDataReader |
| `/api/ado-products/disconnected-cache` | SqlDataAdapter.Fill mở và đóng kết nối, sau đó duyệt DataTable trong bộ nhớ |
| `/api/ado-products/filter-stock?minStock=50` | Hàng có tồn nhỏ hơn hoặc bằng 50 |
| `/api/ado-products/count-by-category` | Đếm theo nhóm bằng DataTable |
| `/api/reports/revenue-by-cashier` | sp_GetRevenueByCashier, 5 thu ngân phát sinh 15 đơn mẫu |
| `/api/reports/revenue-by-date-range?fromDate=2026-10-01&toDate=2026-10-01` | sp_GetRevenueByDateRange, tính cả ngày cuối |
| `/api/reports/top5-selling-products` | sp_GetTop5SellingProducts, xếp theo tổng số lượng bán |
| `/api/reports/quick?date=2026-10-01` | Admin xem cả cửa hàng (3 hóa đơn, 1.177.000 đồng). Thu ngân chỉ xem đơn mình lập. |

Đăng nhập **cashier01**, mở **Doanh thu của tôi**, chọn **01/10/2026** rồi bấm **Xem báo cáo**. Dữ liệu mẫu có 2 hóa đơn, tổng cộng 527.000 đồng. Sốt cà chua basil Ý 350 g bán chạy nhất.

[Xem ba thủ tục SQL](Gourmet.API/Migrations/20261227000000_BaoCao.cs) · [Mã giao dịch](Gourmet.API/Controllers/CheckoutController.cs)

## ACID và kiểm thử

- **Nguyên tử** — BeginTransaction mở một giao dịch chung cho các lệnh. Commit chỉ chạy sau khi hoàn tất mọi bước. Rollback hoàn tác cả những dòng đã trừ kho trước lỗi.
- **Nhất quán** — Khóa ngoại bảo vệ liên kết. API kiểm tra số lượng, giá và điểm. OUTPUT INSERTED.OrderId trả ID của đúng dòng vừa thêm trong cùng lệnh.
- **Cô lập** — UPDATE kiểm tra đủ tồn và trừ kho trong một lệnh. Các quầy xử lý theo thứ tự mã sản phẩm. Khi hủy, khóa cập nhật trên hóa đơn ngăn hai lần hoàn kho.
- **Bền vững** — SQL Server ghi nhật ký giao dịch để khôi phục dữ liệu đã commit khi khởi động lại.

Từ thư mục gốc, chạy trong PowerShell 7.2 trở lên với cổng 51875 trống.

```powershell
dotnet build
./docs/Test-Buoi5.ps1
```

Script chạy API riêng, tạo LocalDB có tên ngẫu nhiên rồi xóa đúng CSDL thử nghiệm khi kết thúc. Script đối chiếu SQL trước và sau giao dịch, kiểm tra phân quyền, báo cáo, hủy hai lần và hai thu ngân cùng mua hết kho. Thời gian tra mã là trung vị 11 lượt HTTP sau lần gọi đầu, mục tiêu dưới 100 ms trên máy thực hành.
