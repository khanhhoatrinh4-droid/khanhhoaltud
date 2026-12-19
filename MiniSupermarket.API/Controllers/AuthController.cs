using Microsoft.AspNetCore.Identity;
using MiniSupermarket.API.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(SupermarketDbContext db, JwtTokenService tokens, IPasswordHasher<User> passwords) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto request)
    {
        string username = request.Username.Trim();
        var account = await db.Users.SingleOrDefaultAsync(x => x.Username == username && x.IsActive);
        if (account is null || passwords.VerifyHashedPassword(account, account.PasswordHash, request.Password)
            == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Sai tài khoản, mật khẩu hoặc tài khoản đã bị khóa." });

        return Ok(new LoginResponseDto(true, tokens.CreateToken(account.Username, account.Role),
            account.Role, account.FullName, account.Username));
    }
}
