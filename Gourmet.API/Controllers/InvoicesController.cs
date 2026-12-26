using System.ComponentModel.DataAnnotations;
using Gourmet.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gourmet.API.Controllers;

[ApiController, Route("api/invoices"), Authorize(Roles = "Admin,Cashier")]
public sealed class InvoicesController(GourmetDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([StringLength(150)] string? keyword,
        [Range(1, 10000000)] int page = 1, CancellationToken cancellationToken = default)
    {
        const int size = 20;
        var orders = db.Orders.AsNoTracking();
        if (!User.IsInRole("Admin"))
            orders = orders.Where(o => o.CashierUsername == User.Identity!.Name);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            int.TryParse(term.TrimStart('#'), out var id);
            orders = orders.Where(o => o.OrderId == id || o.OrderCode.Contains(term)
                || o.CashierUsername.Contains(term)
                || (o.Customer != null && o.Customer.CustomerName.Contains(term))
                || o.OrderDetails.Any(d => d.ProductId == id || d.Product!.Barcode == term
                    || d.Product.ProductName.Contains(term)));
        }

        var total = await orders.CountAsync(cancellationToken);
        var rows = await orders.OrderByDescending(o => o.CreatedDate).ThenByDescending(o => o.OrderId)
            .Skip((page - 1) * size).Take(size)
            .Select(o => new
            {
                o.OrderId, o.OrderCode, o.CreatedDate, o.CashierUsername,
                CustomerName = o.Customer == null ? "Khách lẻ" : o.Customer.CustomerName,
                o.TotalItems, o.FinalAmount, o.RewardPoints,
                Items = o.OrderDetails.OrderBy(d => d.OrderDetailId).Select(d => new
                {
                    d.ProductId, d.Product!.Barcode, d.Product.ProductName,
                    d.Quantity, d.UnitPrice, d.LineTotal
                }).ToList()
            }).ToListAsync(cancellationToken);
        return Ok(new { total, pageCount = (total + size - 1) / size, rows });
    }
}
