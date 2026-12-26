using Microsoft.Data.SqlClient;

static class Bai3_DocDanhSach_DataReader
{
    public static void Run(SqlConnection db)
    {
        using var command = new SqlCommand(
            "SELECT ProductId, Barcode, ProductName, Price, StockQuantity FROM Products ORDER BY ProductId", db);
        using var reader = command.ExecuteReader();
        while (reader.Read())
            Console.WriteLine($"{reader.GetInt32(0),3} {reader.GetString(1)} {reader.GetString(2),-45} {reader.GetDecimal(3),10:N0} đ   Tồn {reader.GetInt32(4)}");
    }
}
