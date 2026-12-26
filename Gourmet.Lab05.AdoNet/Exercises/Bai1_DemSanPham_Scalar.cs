using Microsoft.Data.SqlClient;

static class Bai1_DemSanPham_Scalar
{
    public static void Run(SqlConnection db)
    {
        using var command = new SqlCommand("SELECT COUNT(*) FROM Products", db);
        Console.WriteLine($"Số mặt hàng: {command.ExecuteScalar()}");
    }
}
