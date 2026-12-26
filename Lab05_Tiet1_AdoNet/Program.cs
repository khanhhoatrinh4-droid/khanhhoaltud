using System.Text.Json;
using Microsoft.Data.SqlClient;

Console.OutputEncoding = System.Text.Encoding.UTF8;
using var settings = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "appsettings.json")));
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
    ?? settings.RootElement.GetProperty("ConnectionStrings").GetProperty("DefaultConnection").GetString();
Console.WriteLine("1. Đếm hàng   2. Đặt tồn kho   3. Danh sách   4. Thử rollback");
try
{
    using var db = new SqlConnection(connectionString);
    db.Open();
    switch (args.FirstOrDefault() ?? Console.ReadLine())
    {
        case "1": Bai1_DemSanPham_Scalar.Run(db); break;
        case "2": Bai2_CapNhatTonKho_NonQuery.Run(db); break;
        case "3": Bai3_DocDanhSach_DataReader.Run(db); break;
        case "4": Bai4_Rollback.Run(db); break;
        default: Console.WriteLine("Chọn từ 1 đến 4."); break;
    }
}
catch (SqlException e)
{
    Console.Error.WriteLine(e.Message);
    Environment.ExitCode = 1;
}
