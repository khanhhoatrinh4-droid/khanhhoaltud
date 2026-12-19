using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class CategoriesController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet("staff-pos"), Authorize(Roles = "Admin,Cashier")]
    public IActionResult StaffPos() => Ok(new { message = "Quầy thu ngân" });

    [HttpGet("admin-dashboard"), Authorize(Roles = "Admin")]
    public IActionResult AdminDashboard() => Ok(new { message = "Bảng điều khiển quản trị" });

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpGet]
    [HttpGet("search")]
    public async Task<List<Category>> GetAll(string? keyword)
    {
        var query = db.Categories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(x => x.CategoryName.Contains(keyword));
        }
        return await query.OrderBy(x => x.CategoryId).ToListAsync();
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var entity = await db.Categories.FindAsync(id);
        return entity is null ? NotFound() : Ok(entity);
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpPost]
    public async Task<IActionResult> Create(Category item)
    {
        item.CategoryName = item.CategoryName.Trim();
        item.CategoryId = 0;
        db.Categories.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.CategoryId }, item);
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Category item)
    {
        var entity = await db.Categories.FindAsync(id);
        if (entity is null) return NotFound();
        item.CategoryName = item.CategoryName.Trim();
        item.CategoryId = id;
        db.Entry(entity).CurrentValues.SetValues(item);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Categories.FindAsync(id);
        if (entity is null) return NotFound();
        db.Categories.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
