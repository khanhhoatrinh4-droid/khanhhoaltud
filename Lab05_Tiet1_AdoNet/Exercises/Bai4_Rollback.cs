using Microsoft.Data.SqlClient;

static class Bai4_Rollback
{
    public static void Run(SqlConnection db)
    {
        using var check = new SqlCommand("SELECT StockQuantity FROM Products WHERE ProductId=1", db);
        int before = (int)check.ExecuteScalar();
        using var transaction = db.BeginTransaction();
        try
        {
            using var command = new SqlCommand(
                "UPDATE Products SET StockQuantity=StockQuantity-5 WHERE ProductId=1 AND StockQuantity>=5", db, transaction);
            if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Cần ít nhất 5 sản phẩm.");
            throw new ApplicationException("Giả lập lỗi sau khi trừ 5 sản phẩm.");
        }
        catch (ApplicationException e)
        {
            transaction.Rollback();
            Console.WriteLine(e.Message);
        }
        int after = (int)check.ExecuteScalar();
        Console.WriteLine($"Trước: {before}, sau rollback: {after}");
        if (after != before) throw new InvalidOperationException("Tồn kho đã thay đổi.");
    }
}
