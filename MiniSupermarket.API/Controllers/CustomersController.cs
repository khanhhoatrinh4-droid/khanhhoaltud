using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier")]
public sealed class CustomersController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    [HttpGet("search")]
    public async Task<List<Customer>> GetAll(string? keyword)
    {
        var query = db.Customers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(x => x.CustomerName.Contains(keyword) || x.PhoneNumber.Contains(keyword));
        }
        return await query.OrderBy(x => x.CustomerId).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var entity = await db.Customers.FindAsync(id);
        return entity is null ? NotFound() : Ok(entity);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Customer item)
    {
        if (item.MembershipRank is not ("Chuẩn" or "Bạc" or "Vàng" or "Bạch Kim"))
            return BadRequest(new { message = "Hạng thẻ không hợp lệ." });
        item.CustomerId = 0;
        db.Customers.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.CustomerId }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Customer item)
    {
        var entity = await db.Customers.FindAsync(id);
        if (entity is null) return NotFound();
        if (item.MembershipRank is not ("Chuẩn" or "Bạc" or "Vàng" or "Bạch Kim"))
            return BadRequest(new { message = "Hạng thẻ không hợp lệ." });
        item.CustomerId = id;
        db.Entry(entity).CurrentValues.SetValues(item);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Customers.FindAsync(id);
        if (entity is null) return NotFound();
        db.Customers.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
