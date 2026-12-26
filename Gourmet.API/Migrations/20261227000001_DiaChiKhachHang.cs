using Microsoft.EntityFrameworkCore.Migrations;

namespace Gourmet.API.Migrations;

public partial class DiaChiKhachHang : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => UpdateAddresses(migrationBuilder, false);
    protected override void Down(MigrationBuilder migrationBuilder) => UpdateAddresses(migrationBuilder, true);

    private static void UpdateAddresses(MigrationBuilder migrationBuilder, bool reverse)
    {
        // Chỉ thay địa chỉ mẫu chưa bị sửa, kể cả khi hoàn tác migration.
        var source = reverse ? "FullAddress" : "OldAddress";
        var target = reverse ? "OldAddress" : "FullAddress";
        migrationBuilder.Sql($"""
            UPDATE c SET Address = a.{target}
            FROM dbo.Customers c
            JOIN (VALUES
                (1, N'Phường Sài Gòn, Thành phố Hồ Chí Minh', N'32 Lê Duẩn, phường Sài Gòn, Thành phố Hồ Chí Minh'),
                (2, N'Phường Xuân Hòa, Thành phố Hồ Chí Minh', N'91A Trần Quốc Thảo, phường Xuân Hòa, Thành phố Hồ Chí Minh'),
                (3, N'Phường Gò Vấp, Thành phố Hồ Chí Minh', N'318/6 Quang Trung, phường Gò Vấp, Thành phố Hồ Chí Minh'),
                (4, N'Phường Hạnh Thông, Thành phố Hồ Chí Minh', N'35 Nguyễn Thái Sơn, phường Hạnh Thông, Thành phố Hồ Chí Minh'),
                (5, N'Phường Phú Nhuận, Thành phố Hồ Chí Minh', N'147 Nguyễn Văn Trỗi, phường Phú Nhuận, Thành phố Hồ Chí Minh'),
                (6, N'Phường Tân Bình, Thành phố Hồ Chí Minh', N'40/12 Ấp Bắc, phường Tân Bình, Thành phố Hồ Chí Minh'),
                (7, N'Phường Hòa Hưng, Thành phố Hồ Chí Minh', N'26 Tam Đảo, phường Hòa Hưng, Thành phố Hồ Chí Minh'),
                (8, N'Phường Tân Mỹ, Thành phố Hồ Chí Minh', N'15 Tân Phú, phường Tân Mỹ, Thành phố Hồ Chí Minh'),
                (9, N'Phường An Lạc, Thành phố Hồ Chí Minh', N'509/3 Kinh Dương Vương, phường An Lạc, Thành phố Hồ Chí Minh'),
                (10, N'Phường Khánh Hội, Thành phố Hồ Chí Minh', N'73 Tân Vĩnh, phường Khánh Hội, Thành phố Hồ Chí Minh'),
                (11, N'Phường Thới An, Thành phố Hồ Chí Minh', N'328B Lê Văn Khương, phường Thới An, Thành phố Hồ Chí Minh'),
                (12, N'Phường Long Phước, Thành phố Hồ Chí Minh', N'225 Long Thuận, phường Long Phước, Thành phố Hồ Chí Minh'),
                (13, N'Phường Tân Phú, Thành phố Hồ Chí Minh', N'62/5 Thoại Ngọc Hầu, phường Tân Phú, Thành phố Hồ Chí Minh'),
                (14, N'Phường Chánh Hưng, Thành phố Hồ Chí Minh', N'18 Dương Quang Đông, phường Chánh Hưng, Thành phố Hồ Chí Minh'),
                (15, N'Phường An Đông, Thành phố Hồ Chí Minh', N'768 Trần Hưng Đạo, phường An Đông, Thành phố Hồ Chí Minh')
            ) a(CustomerId, OldAddress, FullAddress) ON a.CustomerId = c.CustomerId
            WHERE c.Address COLLATE Latin1_General_100_BIN2 = a.{source};
            """);
    }
}
