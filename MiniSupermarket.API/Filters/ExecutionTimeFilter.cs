using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace MiniSupermarket.API.Filters;

public sealed class ExecutionTimeFilter(ILogger<ExecutionTimeFilter> logger) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var timer = Stopwatch.StartNew();
        try
        {
            await next();
        }
        finally
        {
            // Log tên action và thời gian xử lý, tránh ghi dữ liệu đăng nhập hay token.
            logger.LogInformation("{Action} xử lý trong {ElapsedMilliseconds} ms.",
                context.ActionDescriptor.DisplayName, timer.ElapsedMilliseconds);
        }
    }
}
