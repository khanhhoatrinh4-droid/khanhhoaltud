using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gourmet.API.Data;
using Gourmet.API.Models;

namespace Gourmet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier")]
public sealed partial class ReportsController(GourmetDbContext db) : ControllerBase
{
    [HttpGet("quick")]
    public async Task<IActionResult> Quick([FromQuery] DateOnly date)
    {
        if (date == default || date == DateOnly.MaxValue) return BadRequest();
        var start = date.ToDateTime(TimeOnly.MinValue);
        var end = start.AddDays(1);
        var orders = db.Orders.Where(o => o.CreatedDate >= start && o.CreatedDate < end);
        if (!User.IsInRole("Admin"))
            orders = orders.Where(o => o.CashierUsername == User.Identity!.Name);
        var totals = await orders.GroupBy(o => 1)
            .Select(g => new { Count = g.Count(), Revenue = g.Sum(o => o.FinalAmount) })
            .SingleOrDefaultAsync();
        var bestSeller = await orders.SelectMany(o => o.OrderDetails)
            .GroupBy(d => new { d.ProductId, d.Product!.ProductName })
            .OrderByDescending(g => g.Sum(d => d.Quantity)).ThenBy(g => g.Key.ProductId)
            .Select(g => g.Key.ProductName).FirstOrDefaultAsync();
        return Ok(new { totalOrders = totals?.Count ?? 0, totalRevenue = totals?.Revenue ?? 0, bestSeller });
    }
}
