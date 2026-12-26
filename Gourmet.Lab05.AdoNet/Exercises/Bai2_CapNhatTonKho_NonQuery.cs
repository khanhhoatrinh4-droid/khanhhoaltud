using Microsoft.Data.SqlClient;
using System.Data;

static class Bai2_CapNhatTonKho_NonQuery
{
    public static void Run(SqlConnection db)
    {
        Console.Write("Mã sản phẩm: ");
        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0) return;
        Console.Write("Tồn kho mới: ");
        if (!int.TryParse(Console.ReadLine(), out int stock) || stock is < 0 or > 10000000) return;
        using var command = new SqlCommand("UPDATE Products SET StockQuantity=@stock WHERE ProductId=@id", db);
        command.Parameters.Add("@stock", SqlDbType.Int).Value = stock;
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
        Console.WriteLine(command.ExecuteNonQuery() == 1 ? "Đã cập nhật." : "Không tìm thấy sản phẩm.");
    }
}
