using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class KhoVaBanHang : Migration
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
                    PhoneNumber = table.Column<string>(type: "varchar(15)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.UniqueConstraint("AK_Users_Username", x => x.Username);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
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
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                        principalColumn: "CustomerId");
                    table.ForeignKey(
                        name: "FK_Orders_Users_CashierUsername",
                        column: x => x.CashierUsername,
                        principalTable: "Users",
                        principalColumn: "Username",
                        onDelete: ReferentialAction.Cascade);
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
                    { 1, "Rửa chén", "Nước rửa chén chanh 250 ml, Nước rửa chén quế can 3,8 kg" },
                    { 2, "Giặt quần áo", "Nước giặt cửa trước 3,6 kg, Bột giặt túi 400 g" },
                    { 3, "Nước xả vải", "Nước xả hương hoa 350 ml, Nước xả vải túi 1,6 lít" },
                    { 4, "Lau sàn", "Nước lau sàn sả chanh 1,5 lít, Dung dịch lau sàn gỗ 1 lít" },
                    { 5, "Vệ sinh bếp", "Xịt tẩy dầu mỡ 500 ml, Viên rửa bát hộp 20 viên" },
                    { 6, "Tẩy rửa nhà tắm", "Gel tẩy bồn cầu 750 ml, Chai tẩy cặn vòi sen 300 ml" },
                    { 7, "Lau kính", "Nước lau kính 500 ml, Nước lau kính túi 450 ml" },
                    { 8, "Tẩy trắng", "Nước tẩy trắng Javel 1 lít, Bột tẩy oxy hộp 400 g" },
                    { 9, "Rửa tay", "Nước rửa tay trà xanh 500 ml, Nước rửa tay túi 400 ml" },
                    { 10, "Dụng cụ vệ sinh", "Miếng rửa chén 2 lớp bộ 3, Khăn lau đa năng 30 × 30 cm" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Phường Sài Gòn, Thành phố Hồ Chí Minh", "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, "Phường Xuân Hòa, Thành phố Hồ Chí Minh", "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, "Phường Gò Vấp, Thành phố Hồ Chí Minh", "Lê Văn C", "Chuẩn", "0983344556", 10 },
                    { 4, "Phường Hạnh Thông, Thành phố Hồ Chí Minh", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "Phường Phú Nhuận, Thành phố Hồ Chí Minh", "Võ Thành Nam", "Chuẩn", "0909567890", 80 },
                    { 6, "Phường Tân Bình, Thành phố Hồ Chí Minh", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 7, "Phường Hòa Hưng, Thành phố Hồ Chí Minh", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 15 },
                    { 8, "Phường Tân Mỹ, Thành phố Hồ Chí Minh", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 9, "Phường An Lạc, Thành phố Hồ Chí Minh", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 },
                    { 10, "Phường Khánh Hội, Thành phố Hồ Chí Minh", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 },
                    { 11, "Phường Thới An, Thành phố Hồ Chí Minh", "Trương Đình Trọng", "Chuẩn", "0982123456", 30 },
                    { 12, "Phường Long Phước, Thành phố Hồ Chí Minh", "Lý Mỹ Lệ", "Bạc", "0904234567", 180 },
                    { 13, "Phường Tân Phú, Thành phố Hồ Chí Minh", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 },
                    { 14, "Phường Chánh Hưng, Thành phố Hồ Chí Minh", "Phan Bích Thủy", "Vàng", "0936456789", 480 },
                    { 15, "Phường An Đông, Thành phố Hồ Chí Minh", "Dương Gia Huy", "Chuẩn", "0977567890", 4 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Trịnh Khánh Hòa", true, "AQAAAAIAAYagAAAAEJtH6O8v1EdX32GsfCo+1WMPP7OjHiQiFjUvh9mvrCZKZA20fSeeYV59LJeVBwTdzw==", "Admin", "admin01" },
                    { 2, "Trần Giám Đốc", true, "AQAAAAIAAYagAAAAELknkQpz4FBDNji5chOmW8jAYm+fOVKmfs/d1e86jKE1EdV/ST6B5PXNXSNkcxeIuQ==", "Admin", "admin02" },
                    { 3, "Lê Thu Ngân", true, "AQAAAAIAAYagAAAAEE9Y9Vp30piHrkOrEpa635fj/udnoHbsneA1RAwF1XSAHoB+by0FVK1PcVjTRFEAww==", "Cashier", "cashier01" },
                    { 4, "Phạm Bán Hàng", true, "AQAAAAIAAYagAAAAEG0B+KBLO6nX+wUdnPlrGP3qSMvzSz+aNoOJTTd45BqGrxdpJlh+R/KSsVYzC9tjxg==", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân", true, "AQAAAAIAAYagAAAAEJvp58Squ/7xupjeIonI/JZYzBSI6P76obm2dHK0UguchbnK8KHv/03GofLkaYhUUA==", "Cashier", "cashier03" },
                    { 6, "Vũ Thị Quầy", true, "AQAAAAIAAYagAAAAEDuXRvenABjEZwsnRnSMgzXP0BhNjhsAJ/YcO8ePRJ92UjyvTOC74+/D8jUoYSf48Q==", "Cashier", "cashier04" },
                    { 7, "Đỗ Bán Lẻ", true, "AQAAAAIAAYagAAAAEHs/JhpQkX+6n9SDdJDhcHBDJGWamG1AWLPeI0LVvK2BiX7hW2ebC7G1K1Egu4No7A==", "Cashier", "cashier05" },
                    { 8, "Ngô Quản Kho", true, "AQAAAAIAAYagAAAAEORob3SB3E4DJx9KqgYJHjAU5QpAr7sKfWl4xLcLSxlro8SJk9crGRb3/mtdFrnawg==", "Warehouse", "ware01" },
                    { 9, "Bùi Kiểm Kê", true, "AQAAAAIAAYagAAAAEG6Fg8hLzNSCKj3OwvZu7yPNWWNriP5ouivCDyX1Z3tiPFi5qJLMijMMELh9CYveKw==", "Warehouse", "ware02" },
                    { 10, "Dương Thủ Kho", true, "AQAAAAIAAYagAAAAEFkXROJYo+acZ7xMHkjm0n4Vd84tuybnPVShMNV9xD3BnecuU5T7A8Twnt6zvoZb8w==", "Warehouse", "ware03" },
                    { 11, "Lý Nhập Hàng", true, "AQAAAAIAAYagAAAAEArt7vtAWmVBvcCGjz+D0aIyZm3fJLOJCr3bhxr+ntRtY8J32Ms4Sq8Xde/W7MKsEw==", "Warehouse", "ware04" },
                    { 12, "Đặng Hỗ Trợ", true, "AQAAAAIAAYagAAAAENVwpfALk7/z64Jyeoa2FTfiaFSnuH16yEGlnOzWi4Gq8zn4zcQoQq6lA3e8xKbf4w==", "Admin", "admin_backup" },
                    { 13, "Hồ Ca Chiều", true, "AQAAAAIAAYagAAAAENbUZvffekXyTxh2e9nc8DKHJ20GyXoMl5GGEZSCqcT0I4cY2kJo2XUSIax7VvDTiw==", "Cashier", "cashier06" },
                    { 14, "Trương Vận Chuyển", true, "AQAAAAIAAYagAAAAEHpxQIfNSSJkZg7uxP37J0En+snq/7Ot3BuS+1zqyAD7RfMNAxA9u31SIejNqlmOGg==", "Warehouse", "ware05" },
                    { 15, "Mai Giám Sát", true, "AQAAAAIAAYagAAAAEH6DOqEMRxlhAfTlRB50C8Mbktau/hB48XXLOlRtVDIP9rNBpNUMc/+oKmpH/vb0pg==", "Admin", "supervisor" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 10, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 57000m, "HD20261001-001", 5, 3 },
                    { 2, "cashier01", new DateTime(2026, 10, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 145000m, "HD20261001-002", 14, 2 },
                    { 3, "cashier02", new DateTime(2026, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, 95000m, "HD20261001-003", 9, 10 },
                    { 4, "cashier02", new DateTime(2026, 10, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, 138000m, "HD20261002-001", 13, 4 },
                    { 5, "cashier03", new DateTime(2026, 10, 2, 11, 20, 0, 0, DateTimeKind.Unspecified), 5, 69000m, "HD20261002-002", 6, 2 },
                    { 6, "cashier03", new DateTime(2026, 10, 3, 14, 10, 0, 0, DateTimeKind.Unspecified), 6, 54000m, "HD20261003-001", 5, 1 },
                    { 7, "cashier04", new DateTime(2026, 10, 3, 16, 40, 0, 0, DateTimeKind.Unspecified), 7, 90000m, "HD20261003-002", 9, 5 },
                    { 8, "cashier04", new DateTime(2026, 10, 4, 9, 5, 0, 0, DateTimeKind.Unspecified), 8, 170000m, "HD20261004-001", 17, 2 },
                    { 9, "cashier05", new DateTime(2026, 10, 4, 13, 30, 0, 0, DateTimeKind.Unspecified), 9, 138000m, "HD20261004-002", 13, 4 },
                    { 10, "cashier05", new DateTime(2026, 10, 5, 10, 50, 0, 0, DateTimeKind.Unspecified), 10, 156000m, "HD20261005-001", 15, 4 },
                    { 11, "cashier02", new DateTime(2026, 10, 5, 17, 15, 0, 0, DateTimeKind.Unspecified), 11, 76000m, "HD20261005-002", 7, 8 },
                    { 12, "cashier02", new DateTime(2026, 10, 6, 8, 20, 0, 0, DateTimeKind.Unspecified), 12, 108000m, "HD20261006-001", 10, 2 },
                    { 13, "cashier02", new DateTime(2026, 10, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 13, 78000m, "HD20261006-002", 7, 3 },
                    { 14, "cashier02", new DateTime(2026, 10, 7, 12, 10, 0, 0, DateTimeKind.Unspecified), 14, 125000m, "HD20261007-001", 12, 1 },
                    { 15, "cashier01", new DateTime(2026, 10, 7, 18, 45, 0, 0, DateTimeKind.Unspecified), 15, 40000m, "HD20261007-002", 4, 4 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "893456789001", 1, 12500m, "Nước rửa chén chanh 250 ml", 150 },
                    { 2, "893456789002", 2, 135000m, "Nước giặt cửa trước 3,6 kg", 40 },
                    { 3, "893456789003", 3, 25000m, "Nước xả hương hoa 350 ml", 62 },
                    { 4, "893456789004", 4, 54000m, "Nước lau sàn sả chanh 1,5 lít", 35 },
                    { 5, "893456789005", 10, 10000m, "Miếng rửa chén 2 lớp bộ 3", 110 },
                    { 6, "893456789006", 2, 18000m, "Bột giặt túi 400 g", 84 },
                    { 7, "893456789007", 5, 49000m, "Xịt tẩy dầu mỡ 500 ml", 25 },
                    { 8, "893456789008", 6, 39000m, "Gel tẩy bồn cầu 750 ml", 72 },
                    { 9, "893456789009", 7, 34500m, "Nước lau kính 500 ml", 56 },
                    { 10, "893456789010", 8, 26000m, "Nước tẩy trắng Javel 1 lít", 45 },
                    { 11, "893456789011", 9, 42000m, "Nước rửa tay trà xanh 500 ml", 38 },
                    { 12, "893456789012", 1, 105000m, "Nước rửa chén quế can 3,8 kg", 28 },
                    { 13, "893456789013", 10, 9500m, "Khăn lau đa năng 30 × 30 cm", 120 },
                    { 14, "893456789014", 3, 89000m, "Nước xả vải túi 1,6 lít", 52 },
                    { 15, "893456789015", 4, 68000m, "Dung dịch lau sàn gỗ 1 lít", 48 },
                    { 16, "893456789016", 5, 125000m, "Viên rửa bát hộp 20 viên", 30 },
                    { 17, "893456789017", 6, 45000m, "Chai tẩy cặn vòi sen 300 ml", 96 },
                    { 18, "893456789018", 7, 24000m, "Nước lau kính túi 450 ml", 50 },
                    { 19, "893456789019", 8, 59000m, "Bột tẩy oxy hộp 400 g", 56 },
                    { 20, "893456789020", 9, 32000m, "Nước rửa tay túi 400 ml", 42 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 10000m, 1, 5, 1, 10000m },
                    { 2, 12500m, 1, 1, 1, 12500m },
                    { 3, 34500m, 1, 9, 1, 34500m },
                    { 4, 135000m, 2, 2, 1, 135000m },
                    { 5, 10000m, 2, 5, 1, 10000m },
                    { 6, 95000m, 3, 13, 10, 9500m },
                    { 7, 138000m, 4, 9, 4, 34500m },
                    { 8, 34500m, 5, 9, 1, 34500m },
                    { 9, 34500m, 5, 9, 1, 34500m },
                    { 10, 54000m, 6, 4, 1, 54000m },
                    { 11, 90000m, 7, 6, 5, 18000m },
                    { 12, 125000m, 8, 16, 1, 125000m },
                    { 13, 45000m, 8, 17, 1, 45000m },
                    { 14, 50000m, 9, 3, 2, 25000m },
                    { 15, 49000m, 9, 7, 1, 49000m },
                    { 16, 108000m, 10, 4, 2, 54000m },
                    { 17, 48000m, 10, 18, 2, 24000m },
                    { 18, 125000m, 14, 16, 1, 125000m },
                    { 19, 39000m, 9, 8, 1, 39000m },
                    { 20, 76000m, 11, 13, 8, 9500m },
                    { 21, 108000m, 12, 4, 2, 54000m },
                    { 22, 78000m, 13, 10, 3, 26000m },
                    { 23, 40000m, 15, 5, 4, 10000m }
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
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CashierUsername",
                table: "Orders",
                column: "CashierUsername");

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
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
