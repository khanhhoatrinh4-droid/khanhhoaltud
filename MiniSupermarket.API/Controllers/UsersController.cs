using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public sealed class UsersController(SupermarketDbContext db, IPasswordHasher<User> passwords) : ControllerBase
{
    [HttpGet]
    [HttpGet("search")]
    public async Task<List<User>> GetAll(string? keyword)
    {
        var users = db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
            users = users.Where(x => x.Username.Contains(keyword) || x.FullName.Contains(keyword));
        return await users.OrderBy(x => x.UserId).ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> Create(NewUser request)
    {
        var account = new User
        {
            Username = request.Username.Trim(), FullName = request.FullName.Trim(), Role = request.Role
        };
        account.PasswordHash = passwords.HashPassword(account, request.Password);
        db.Users.Add(account);
        await db.SaveChangesAsync();
        return StatusCode(201, account);
    }

    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> ResetPassword(int id, PasswordRequest request)
    {
        var account = await db.Users.FindAsync(id);
        if (account is null) return NotFound();
        account.PasswordHash = passwords.HashPassword(account, request.Password);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> SetStatus(int id, StatusRequest request)
    {
        var account = await db.Users.FindAsync(id);
        if (account is null) return NotFound();
        if (account.Username == User.Identity?.Name)
            return BadRequest(new { message = "Không thể tự khóa tài khoản đang dùng." });
        account.IsActive = request.IsActive!.Value;
        await db.SaveChangesAsync();
        return NoContent();
    }

    public record NewUser([Required, StringLength(50)] string Username, [Required, StringLength(100)] string FullName,
        [Required, RegularExpression("Admin|Cashier|Warehouse")] string Role,
        [Required, StringLength(128, MinimumLength = 6)] string Password);
    public record PasswordRequest([Required, StringLength(128, MinimumLength = 6)] string Password);
    public record StatusRequest([Required] bool? IsActive);
}
