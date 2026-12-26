using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/checkout"), Authorize(Roles = "Admin,Cashier")]
public sealed class CheckoutController(SupermarketDbContext db) : ControllerBase
{
    public record Item([Range(1, int.MaxValue)] int ProductId, [Range(1, 10000000)] int Quantity,
        decimal? UnitPrice, decimal? Price);
    public record CheckoutRequest(int? CustomerId, decimal? CashReceived,
        [Required, MinLength(1), MaxLength(500)] List<Item> Items, string? CashierUsername);

    private sealed class SaleException(string message) : Exception(message);

    private async Task<IActionResult> ExecuteSale(Func<SqlTransaction, Task<IActionResult>> action)
    {
        using var connection = new SqlConnection(db.Database.GetConnectionString());
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();
        try
        {
            var result = await action(transaction);
            await transaction.CommitAsync();
            return result;
        }
        catch (SaleException e)
        {
            await transaction.RollbackAsync();
            return BadRequest(new { success = false, message = e.Message, errorDetail = e.Message });
        }
        catch
        {
            if (transaction.Connection != null) await transaction.RollbackAsync();
            throw;
        }
    }

    private static SqlCommand Command(SqlTransaction tx, string sql, params SqlParameter[] args)
    {
        var command = new SqlCommand(sql, tx.Connection, tx);
        command.Parameters.AddRange(args);
        return command;
    }

    private static SqlParameter Int(string name, int? value) =>
        new(name, SqlDbType.Int) { Value = (object?)value ?? DBNull.Value };
    private static SqlParameter Money(string name, decimal value) =>
        new(name, SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = value };

    [HttpPost, HttpPost("/api/orders/checkout")]
    public Task<IActionResult> Checkout(CheckoutRequest request) => ExecuteSale(async tx =>
    {
        string cashier = User.Identity!.Name!;
        if (request.CashierUsername != null && request.CashierUsername != cashier)
            throw new SaleException("Thu ngân phải trùng với tài khoản đăng nhập.");
        if (request.Items.Any(i => i is null)) throw new SaleException("Dòng hàng không hợp lệ.");

        decimal total = 0;
        int count = 0;
        var lines = new List<(Item Item, decimal Price)>();
        // Cùng thứ tự khóa giữa các quầy. SQL Server kiểm tra và trừ kho trong một lệnh.
        foreach (var item in request.Items.OrderBy(x => x.ProductId))
        {
            using var stock = Command(tx, """
                UPDATE Products SET StockQuantity=StockQuantity-@qty
                OUTPUT INSERTED.Price
                WHERE ProductId=@id AND StockQuantity>=@qty
                """, Int("@qty", item.Quantity), Int("@id", item.ProductId));
            if (await stock.ExecuteScalarAsync() is not decimal price)
                throw new SaleException($"Sản phẩm {item.ProductId} không tồn tại hoặc không đủ tồn kho để bán {item.Quantity}.");
            if ((item.UnitPrice ?? price) != price || (item.Price ?? price) != price)
                throw new SaleException("Giá đã thay đổi. Vui lòng quét lại hàng.");
            if (count > int.MaxValue - item.Quantity) throw new SaleException("Quá nhiều sản phẩm.");
            count += item.Quantity;
            total += price * item.Quantity;
            lines.Add((item, price));
        }
        if (total > 999999999999m || request.CashReceived < total)
            throw new SaleException("Kiểm tra tổng tiền và tiền khách đưa.");

        int points = request.CustomerId.HasValue ? (int)(total / 10000m) : 0;
        if (request.CustomerId.HasValue) await AdjustPoints(tx, request.CustomerId.Value, points);
        string code = $"HD-{Guid.NewGuid():N}";
        using var order = Command(tx, """
            INSERT INTO Orders (OrderCode, CreatedDate, CustomerId, CashierUsername, TotalItems, FinalAmount, RewardPoints)
            OUTPUT INSERTED.OrderId
            VALUES (@code, SYSDATETIME(), @customer, @cashier, @count, @total, @points)
            """, new SqlParameter("@code", SqlDbType.NVarChar, 40) { Value = code },
            new SqlParameter("@cashier", SqlDbType.NVarChar, 50) { Value = cashier },
            Int("@customer", request.CustomerId), Int("@count", count), Money("@total", total), Int("@points", points));
        int id = (int)(await order.ExecuteScalarAsync())!;
        foreach (var (item, price) in lines)
        {
            using var detail = Command(tx, """
                INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                VALUES (@order, @id, @qty, @price, @amount)
                """, Int("@order", id), Int("@id", item.ProductId), Int("@qty", item.Quantity),
                Money("@price", price), Money("@amount", price * item.Quantity));
            await detail.ExecuteNonQueryAsync();
        }
        return Ok(new { success = true, orderId = id, orderCode = code, totalItems = count,
            finalAmount = total, rewardPointsAdded = points, rewardPoints = points });
    });

    private static async Task AdjustPoints(SqlTransaction tx, int customer, int points)
    {
        using var command = Command(tx, """
            UPDATE Customers SET RewardPoints=RewardPoints+@points
            WHERE CustomerId=@customer AND RewardPoints+@points BETWEEN 0 AND 1000000
            """, Int("@customer", customer), Int("@points", points));
        if (await command.ExecuteNonQueryAsync() != 1)
            throw new SaleException("Không tìm thấy khách hàng hoặc điểm sau giao dịch ngoài giới hạn.");
    }

    [HttpDelete("cancel/{orderId:int}"), Authorize(Roles = "Admin")]
    public Task<IActionResult> Cancel(int orderId) => ExecuteSale(async tx =>
    {
        using var lookup = Command(tx, """
            SELECT CustomerId, RewardPoints FROM Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderId=@id
            """, Int("@id", orderId));
        int? customer;
        int points;
        using (var reader = await lookup.ExecuteReaderAsync())
        {
            if (!await reader.ReadAsync()) throw new SaleException("Hóa đơn không tồn tại hoặc đã hủy.");
            customer = reader.IsDBNull(0) ? null : reader.GetInt32(0);
            points = reader.GetInt32(1);
        }
        using var details = Command(tx, """
            SELECT ProductId, SUM(Quantity) FROM OrderDetails WHERE OrderId=@id GROUP BY ProductId ORDER BY ProductId
            """, Int("@id", orderId));
        var quantities = new List<(int Id, int Quantity)>();
        using (var reader = await details.ExecuteReaderAsync())
            while (await reader.ReadAsync()) quantities.Add((reader.GetInt32(0), reader.GetInt32(1)));

        foreach (var (id, quantity) in quantities)
        {
            using var restore = Command(tx, """
                UPDATE Products SET StockQuantity=StockQuantity+@qty
                WHERE ProductId=@id AND StockQuantity<=10000000-@qty
                """, Int("@id", id), Int("@qty", quantity));
            if (await restore.ExecuteNonQueryAsync() != 1) throw new SaleException($"Không thể hoàn kho sản phẩm {id}.");
        }
        if (customer.HasValue) await AdjustPoints(tx, customer.Value, -points);
        using var delete = Command(tx, """
            DELETE FROM OrderDetails WHERE OrderId=@id;
            DELETE FROM Orders WHERE OrderId=@id;
            """, Int("@id", orderId));
        await delete.ExecuteNonQueryAsync();
        return Ok(new { success = true, orderId, rewardPointsDeducted = points });
    });
}
