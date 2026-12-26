using Microsoft.AspNetCore.Identity;
using MiniSupermarket.API.Models;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniSupermarket.API.Filters;
using MiniSupermarket.API.Security;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Thiếu chuỗi kết nối SQL Server.");
builder.Services.AddDbContext<SupermarketDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
var jwt = builder.Configuration.GetSection("JwtSettings");
var secret = jwt["Secret"];
byte[] keyBytes;
if (string.IsNullOrEmpty(secret) && builder.Environment.IsDevelopment())
{
    // Tạo khóa riêng cho mỗi lần chạy thử mà không cần lưu khóa vào Git.
    keyBytes = RandomNumberGenerator.GetBytes(32);
}
else
{
    keyBytes = Encoding.UTF8.GetBytes(secret ?? string.Empty);
    if (keyBytes.Length < 32)
    {
        throw new InvalidOperationException("Cần cấu hình JwtSettings:Secret có ít nhất 32 byte.");
    }
}

int lifetimeMinutes = jwt.GetValue("LifetimeMinutes", 120);
if (lifetimeMinutes <= 0)
{
    throw new InvalidOperationException("JwtSettings:LifetimeMinutes phải lớn hơn 0.");
}

var tokenService = new JwtTokenService(
    jwt["Issuer"] ?? "MiniSupermarket.API",
    jwt["Audience"] ?? "MiniSupermarket.WinForms",
    TimeSpan.FromMinutes(lifetimeMinutes),
    new SymmetricSecurityKey(keyBytes));
builder.Services.AddSingleton(tokenService);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var db = context.HttpContext.RequestServices.GetRequiredService<SupermarketDbContext>();
            var username = context.Principal?.Identity?.Name;
            var role = context.Principal?.FindFirst("role")?.Value;
            if (!await db.Users.AnyAsync(x => x.Username == username && x.Role == role && x.IsActive))
                context.Fail("Tài khoản không còn hiệu lực.");
        }
    };
    options.MapInboundClaims = false;
    options.IncludeErrorDetails = false;
    options.TokenValidationParameters = tokenService.ValidationParameters;
});
builder.Services.AddAuthorization();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ExecutionTimeFilter>();
    options.Filters.Add<GlobalExceptionFilter>();
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Dán giá trị token nhận được sau khi đăng nhập."
    });
    options.OperationFilter<AuthorizeOperationFilter>();
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<SupermarketDbContext>().Database.MigrateAsync();
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (app.Configuration.GetValue("UseHttpsRedirection", true))
{
    app.UseHttpsRedirection();
}

// Xác minh danh tính trước khi kiểm tra quyền của vai trò.
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
