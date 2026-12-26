using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Gourmet.API.Controllers;

public sealed partial class ReportsController
{
    [HttpGet("revenue-by-cashier"), Authorize(Roles = "Admin")]
    public Task<IActionResult> RevenueByCashier() => Report("dbo.sp_GetRevenueByCashier");

    [HttpGet("revenue-by-date-range"), Authorize(Roles = "Admin")]
    public Task<IActionResult> RevenueByDateRange(DateOnly fromDate, DateOnly toDate)
    {
        if (fromDate.Year < 1753 || fromDate > toDate || toDate == DateOnly.MaxValue)
            return Task.FromResult<IActionResult>(BadRequest(new { message = "Khoảng ngày không hợp lệ." }));
        return Report("dbo.sp_GetRevenueByDateRange",
            new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = fromDate.ToDateTime(TimeOnly.MinValue) },
            new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = toDate.ToDateTime(TimeOnly.MinValue) });
    }

    [HttpGet("top5-selling-products"), Authorize(Roles = "Admin")]
    public Task<IActionResult> TopSelling() => Report("dbo.sp_GetTop5SellingProducts");

    private async Task<IActionResult> Report(string procedure, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(db.Database.GetConnectionString());
        using var command = new SqlCommand(procedure, connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.AddRange(parameters);
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        var rows = new List<Dictionary<string, object>>();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
                row[System.Text.Json.JsonNamingPolicy.CamelCase.ConvertName(reader.GetName(i))] = reader.GetValue(i);
            rows.Add(row);
        }
        return Ok(rows);
    }
}
