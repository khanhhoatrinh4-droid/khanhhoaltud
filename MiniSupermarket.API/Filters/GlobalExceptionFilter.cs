using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MiniSupermarket.API.Filters;

public sealed class GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 or 547 } sql })
        {
            var message = sql.Number == 547
                ? "Dữ liệu đang liên kết với bản ghi khác."
                : context.RouteData.Values["controller"] switch
                {
                    "Customers" => "Số điện thoại đã tồn tại.",
                    "Products" => "Mã vạch đã tồn tại.",
                    "Users" => "Tên đăng nhập đã tồn tại.",
                    _ => "Dữ liệu đã tồn tại."
                };
            context.Result = new ConflictObjectResult(new { message });
            context.ExceptionHandled = true;
            return;
        }
        logger.LogError(context.Exception, "Lỗi nội bộ khi chạy {Action}.", context.ActionDescriptor.DisplayName);
        context.Result = new ObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Hệ thống đang gặp sự cố. Vui lòng thử lại sau."
        })
        {
            StatusCode = StatusCodes.Status500InternalServerError
        };
        context.ExceptionHandled = true;
    }
}
