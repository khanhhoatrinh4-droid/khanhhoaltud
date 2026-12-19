using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier")]
public sealed class OrdersController(SupermarketDbContext db) : ControllerBase
{
    public record Item([Range(1, int.MaxValue)] int ProductId, [Range(1, 10000000)] int Quantity, decimal Price);
    public record CheckoutRequest(int? CustomerId, decimal CashReceived, [Required, MinLength(1)] List<Item> Items);

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(CheckoutRequest request)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var order = new Order
        {
            CreatedDate = DateTime.Now, OrderCode = $"HD{Guid.NewGuid():N}",
            CashierUsername = User.Identity!.Name!, CustomerId = request.CustomerId
        };

        // Chỉ trừ kho khi giá chưa đổi và vẫn đủ hàng. Mọi lỗi đều hủy cả hóa đơn.
        foreach (var item in request.Items.OrderBy(i => i.ProductId))
        {
            int affected = await db.Products
                .Where(p => p.ProductId == item.ProductId && p.StockQuantity >= item.Quantity && p.Price == item.Price)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.StockQuantity, p => p.StockQuantity - item.Quantity));
            if (affected == 0)
                return Conflict(new { message = "Giá hoặc tồn kho đã thay đổi. Vui lòng quét lại hàng." });

            decimal amount = item.Quantity * item.Price;
            order.OrderDetails.Add(new OrderDetail
            {
                ProductId = item.ProductId, Quantity = item.Quantity, UnitPrice = item.Price, LineTotal = amount
            });
            order.TotalItems += item.Quantity;
            order.FinalAmount += amount;
        }

        if (request.CashReceived < order.FinalAmount || order.FinalAmount > 999999999999m)
            return BadRequest(new { message = "Kiểm tra lại tổng tiền và tiền khách đưa." });
        if (order.CustomerId.HasValue)
        {
            order.RewardPoints = (int)(order.FinalAmount / 10000);
            int affected = await db.Customers.Where(c => c.CustomerId == order.CustomerId && c.RewardPoints + order.RewardPoints <= 1000000)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.RewardPoints, c => c.RewardPoints + order.RewardPoints));
            if (affected == 0)
                return Conflict(new { message = "Khách hàng không tồn tại hoặc vượt giới hạn điểm." });
        }
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { order.OrderCode, order.FinalAmount, order.RewardPoints });
    }
}
