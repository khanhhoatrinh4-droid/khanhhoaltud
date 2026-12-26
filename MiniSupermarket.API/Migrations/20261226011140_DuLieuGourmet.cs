using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class DuLieuGourmet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Mì và pasta", "Mì ramen vị miso Nhật Bản 100 g, Mì spaghetti số 5 Ý 500 g" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Dầu ăn và giấm", "Dầu ô liu nguyên chất Tây Ban Nha 500 ml, Giấm balsamic Modena Ý 250 ml" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Bánh quy", "Bánh quy bơ Đan Mạch 454 g, Bánh quy lúa mì Anh 250 g" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sữa và phô mai", "Sữa tươi nguyên kem Úc 1 lít, Phô mai cheddar New Zealand 200 g" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Gia vị và nước sốt", "Sốt cà chua basil Ý 350 g, Nước tương Nhật Bản 250 ml" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đồ hộp", "Cá ngừ ngâm dầu Thái Lan 185 g, Đào ngâm Hy Lạp 820 g" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Cà phê và trà", "Cà phê hạt Arabica Colombia 250 g, Trà Earl Grey Anh hộp 25 túi" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Hạt dinh dưỡng", "Hạnh nhân rang Mỹ 200 g, Hạt mắc ca Úc 150 g" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sô cô la", "Sô cô la đen 70% Bỉ 100 g, Sô cô la sữa Thụy Sĩ 100 g" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nước trái cây", "Nước ép táo New Zealand 1 lít, Nước ép nho đỏ Tây Ban Nha 1 lít" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "RewardPoints",
                value: 65);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                column: "RewardPoints",
                value: 21);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11,
                column: "RewardPoints",
                value: 52);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15,
                column: "RewardPoints",
                value: 31);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 79000m, 79000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 35000m, 35000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 89000m, 89000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 245000m, 245000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 79000m, 79000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 650000m, 65000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 356000m, 89000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 89000m, 89000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 89000m, 89000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 48000m, 48000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 210000m, 42000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 99000m, 99000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 125000m, 125000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 290000m, 145000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 210000m, 210000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 96000m, 48000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 17,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 338000m, 169000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 18,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 99000m, 99000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 19,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 139000m, 139000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 20,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 520000m, 65000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 21,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 96000m, 48000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 22,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 285000m, 95000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 23,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 316000m, 79000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 203000m, 20 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 324000m, 32 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 650000m, 65 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 356000m, 35 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 178000m, 17 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 48000m, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 210000m, 21 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 224000m, 22 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 639000m, 63 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 434000m, 43 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 520000m, 52 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 96000m, 9 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 285000m, 28 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 99000m, 9 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 316000m, 31 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 35000m, "Mì ramen vị miso Nhật Bản 100 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 245000m, "Dầu ô liu nguyên chất Tây Ban Nha 500 ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 145000m, "Bánh quy bơ Đan Mạch 454 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 48000m, "Sữa tươi nguyên kem Úc 1 lít" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 5, 79000m, "Sốt cà chua basil Ý 350 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 6, 42000m, "Cá ngừ ngâm dầu Thái Lan 185 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 7, 210000m, "Cà phê hạt Arabica Colombia 250 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 8, 139000m, "Hạnh nhân rang Mỹ 200 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 9, 89000m, "Sô cô la đen 70% Bỉ 100 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 10, 95000m, "Nước ép táo New Zealand 1 lít" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 1, 59000m, "Mì spaghetti số 5 Ý 500 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 2, 129000m, "Giấm balsamic Modena Ý 250 ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 3, 65000m, "Bánh quy lúa mì Anh 250 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 4, 115000m, "Phô mai cheddar New Zealand 200 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 5, 72000m, "Nước tương Nhật Bản 250 ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 6, 99000m, "Đào ngâm Hy Lạp 820 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 7, 125000m, "Trà Earl Grey Anh hộp 25 túi" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 8, 169000m, "Hạt mắc ca Úc 150 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 9, 85000m, "Sô cô la sữa Thụy Sĩ 100 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 10, 105000m, "Nước ép nho đỏ Tây Ban Nha 1 lít" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rửa chén", "Nước rửa chén chanh 250 ml, Nước rửa chén quế can 3,8 kg" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Giặt quần áo", "Nước giặt cửa trước 3,6 kg, Bột giặt túi 400 g" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nước xả vải", "Nước xả hương hoa 350 ml, Nước xả vải túi 1,6 lít" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Lau sàn", "Nước lau sàn sả chanh 1,5 lít, Dung dịch lau sàn gỗ 1 lít" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Vệ sinh bếp", "Xịt tẩy dầu mỡ 500 ml, Viên rửa bát hộp 20 viên" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Tẩy rửa nhà tắm", "Gel tẩy bồn cầu 750 ml, Chai tẩy cặn vòi sen 300 ml" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Lau kính", "Nước lau kính 500 ml, Nước lau kính túi 450 ml" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Tẩy trắng", "Nước tẩy trắng Javel 1 lít, Bột tẩy oxy hộp 400 g" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rửa tay", "Nước rửa tay trà xanh 500 ml, Nước rửa tay túi 400 ml" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Dụng cụ vệ sinh", "Miếng rửa chén 2 lớp bộ 3, Khăn lau đa năng 30 × 30 cm" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "RewardPoints",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                column: "RewardPoints",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11,
                column: "RewardPoints",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15,
                column: "RewardPoints",
                value: 4);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 10000m, 10000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 12500m, 12500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 34500m, 34500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 135000m, 135000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 10000m, 10000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 95000m, 9500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 138000m, 34500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 34500m, 34500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 34500m, 34500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 54000m, 54000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 90000m, 18000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 125000m, 125000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 45000m, 45000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 50000m, 25000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 49000m, 49000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 108000m, 54000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 17,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 48000m, 24000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 18,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 125000m, 125000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 19,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 39000m, 39000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 20,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 76000m, 9500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 21,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 108000m, 54000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 22,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 78000m, 26000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 23,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 40000m, 10000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 57000m, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 145000m, 14 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 95000m, 9 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 138000m, 13 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 69000m, 6 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 54000m, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 90000m, 9 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 170000m, 17 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 138000m, 13 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 156000m, 15 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 76000m, 7 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 108000m, 10 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 78000m, 7 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 125000m, 12 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 40000m, 4 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 12500m, "Nước rửa chén chanh 250 ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 135000m, "Nước giặt cửa trước 3,6 kg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 25000m, "Nước xả hương hoa 350 ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 54000m, "Nước lau sàn sả chanh 1,5 lít" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 10, 10000m, "Miếng rửa chén 2 lớp bộ 3" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 2, 18000m, "Bột giặt túi 400 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 5, 49000m, "Xịt tẩy dầu mỡ 500 ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 6, 39000m, "Gel tẩy bồn cầu 750 ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 7, 34500m, "Nước lau kính 500 ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 8, 26000m, "Nước tẩy trắng Javel 1 lít" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 9, 42000m, "Nước rửa tay trà xanh 500 ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 1, 105000m, "Nước rửa chén quế can 3,8 kg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 10, 9500m, "Khăn lau đa năng 30 × 30 cm" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 3, 89000m, "Nước xả vải túi 1,6 lít" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 4, 68000m, "Dung dịch lau sàn gỗ 1 lít" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 5, 125000m, "Viên rửa bát hộp 20 viên" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 6, 45000m, "Chai tẩy cặn vòi sen 300 ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 7, 24000m, "Nước lau kính túi 450 ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 8, 59000m, "Bột tẩy oxy hộp 400 g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 9, 32000m, "Nước rửa tay túi 400 ml" });
        }
    }
}
