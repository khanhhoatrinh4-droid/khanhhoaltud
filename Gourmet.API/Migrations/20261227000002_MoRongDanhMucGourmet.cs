using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Gourmet.API.Migrations
{
    /// <inheritdoc />
    public partial class MoRongDanhMucGourmet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 11, "Trái cây tươi", "Táo Envy New Zealand túi 1 kg, Nho xanh không hạt Úc hộp 500 g" },
                    { 12, "Thịt bò nhập khẩu", "Thăn ngoại bò Úc 300 g, Ba chỉ bò Mỹ cuộn 500 g" },
                    { 13, "Hải sản đông lạnh", "Phi lê cá hồi Na Uy 250 g, Sò điệp Nhật Bản 300 g" },
                    { 14, "Thịt nguội và xúc xích", "Thịt nguội Parma Ý 80 g, Xúc xích Bratwurst Đức 300 g" },
                    { 15, "Ngũ cốc ăn sáng", "Yến mạch cán dẹt Úc 500 g, Ngũ cốc granola trái cây Đức 375 g" },
                    { 16, "Mật ong và mứt", "Mật ong Manuka New Zealand 250 g, Mứt dâu tây Pháp 370 g" },
                    { 17, "Gạo và ngũ cốc nguyên hạt", "Gạo Japonica Nhật Bản 2 kg, Hạt diêm mạch Peru 500 g" },
                    { 18, "Rong biển và tảo", "Rong biển cuộn cơm Hàn Quốc 10 lá, Tảo bẹ kombu Nhật Bản 100 g" },
                    { 19, "Kem lạnh", "Kem vani Pháp 460 ml, Kem trà xanh Nhật Bản 100 ml" },
                    { 20, "Trái cây sấy", "Nam việt quất sấy Mỹ 200 g, Mơ sấy Thổ Nhĩ Kỳ 250 g" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 21, "893456789021", 11, 159000m, "Táo Envy New Zealand túi 1 kg", 32 },
                    { 22, "893456789022", 11, 129000m, "Nho xanh không hạt Úc hộp 500 g", 24 },
                    { 23, "893456789023", 12, 195000m, "Thăn ngoại bò Úc 300 g", 18 },
                    { 24, "893456789024", 12, 149000m, "Ba chỉ bò Mỹ cuộn 500 g", 25 },
                    { 25, "893456789025", 13, 165000m, "Phi lê cá hồi Na Uy 250 g", 22 },
                    { 26, "893456789026", 13, 235000m, "Sò điệp Nhật Bản 300 g", 16 },
                    { 27, "893456789027", 14, 139000m, "Thịt nguội Parma Ý 80 g", 20 },
                    { 28, "893456789028", 14, 115000m, "Xúc xích Bratwurst Đức 300 g", 30 },
                    { 29, "893456789029", 15, 79000m, "Yến mạch cán dẹt Úc 500 g", 50 },
                    { 30, "893456789030", 15, 125000m, "Ngũ cốc granola trái cây Đức 375 g", 36 },
                    { 31, "893456789031", 16, 449000m, "Mật ong Manuka New Zealand 250 g", 12 },
                    { 32, "893456789032", 16, 109000m, "Mứt dâu tây Pháp 370 g", 28 },
                    { 33, "893456789033", 17, 219000m, "Gạo Japonica Nhật Bản 2 kg", 35 },
                    { 34, "893456789034", 17, 145000m, "Hạt diêm mạch Peru 500 g", 27 },
                    { 35, "893456789035", 18, 45000m, "Rong biển cuộn cơm Hàn Quốc 10 lá", 75 },
                    { 36, "893456789036", 18, 119000m, "Tảo bẹ kombu Nhật Bản 100 g", 33 },
                    { 37, "893456789037", 19, 199000m, "Kem vani Pháp 460 ml", 17 },
                    { 38, "893456789038", 19, 49000m, "Kem trà xanh Nhật Bản 100 ml", 46 },
                    { 39, "893456789039", 20, 95000m, "Nam việt quất sấy Mỹ 200 g", 38 },
                    { 40, "893456789040", 20, 115000m, "Mơ sấy Thổ Nhĩ Kỳ 250 g", 26 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 20);
        }
    }
}
