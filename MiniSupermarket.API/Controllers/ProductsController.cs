using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ProductsController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet("barcode/{barcode}"), Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> ByBarcode(string barcode)
    {
        var product = await db.Products.AsNoTracking().SingleOrDefaultAsync(x => x.Barcode == barcode);
        return product is null ? NotFound(new { message = "Không tìm thấy mã vạch." }) : Ok(product);
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpGet]
    [HttpGet("search")]
    public async Task<List<Product>> GetAll(string? keyword, int? categoryId)
    {
        var query = db.Products.AsNoTracking();
        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(x => x.Barcode.Contains(keyword) || x.ProductName.Contains(keyword));
        }
        return await query.OrderBy(x => x.ProductId).ToListAsync();
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var entity = await db.Products.FindAsync(id);
        return entity is null ? NotFound() : Ok(entity);
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpPost]
    public async Task<IActionResult> Create(Product item)
    {
        item.ProductName = item.ProductName.Trim();
        if (!await db.Categories.AnyAsync(x => x.CategoryId == item.CategoryId))
            return BadRequest(new { message = "Nhóm hàng không tồn tại." });
        item.ProductId = 0;
        db.Products.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.ProductId }, item);
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Product item)
    {
        var entity = await db.Products.FindAsync(id);
        if (entity is null) return NotFound();
        item.ProductName = item.ProductName.Trim();
        if (!await db.Categories.AnyAsync(x => x.CategoryId == item.CategoryId))
            return BadRequest(new { message = "Nhóm hàng không tồn tại." });
        item.ProductId = id;
        db.Entry(entity).CurrentValues.SetValues(item);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Products.FindAsync(id);
        if (entity is null) return NotFound();
        db.Products.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
