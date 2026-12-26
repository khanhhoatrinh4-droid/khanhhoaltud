using System.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/ado-products"), Authorize]
public sealed class AdoProductsController(SupermarketDbContext db) : ControllerBase
{
    private const string Products = "SELECT ProductId, Barcode, ProductName, Price, StockQuantity FROM Products ";
    private record ProductRow(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity);
    private static ProductRow Read(SqlDataReader row) =>
        new(row.GetInt32(0), row.GetString(1), row.GetString(2), row.GetDecimal(3), row.GetInt32(4));

    [HttpGet("barcode/{barcode}"), Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Barcode([StringLength(50)] string barcode)
    {
        using var connection = new SqlConnection(db.Database.GetConnectionString());
        using var command = new SqlCommand(Products + "WHERE Barcode=@code", connection);
        command.Parameters.Add("@code", SqlDbType.VarChar, 50).Value = barcode;
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);
        return await reader.ReadAsync() ? Ok(Read(reader)) : NotFound(new { message = "Không tìm thấy mã vạch." });
    }

    [HttpGet("filter-stock"), Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> FilterStock([Range(0, 10000000)] int minStock = 50)
    {
        using var connection = new SqlConnection(db.Database.GetConnectionString());
        using var command = new SqlCommand(Products + "WHERE StockQuantity<=@min ORDER BY StockQuantity, ProductId", connection);
        command.Parameters.Add("@min", SqlDbType.Int).Value = minStock;
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        var rows = new List<ProductRow>();
        while (await reader.ReadAsync()) rows.Add(Read(reader));
        return Ok(rows);
    }

    private DataTable LoadTable(string sql)
    {
        using var connection = new SqlConnection(db.Database.GetConnectionString());
        using var adapter = new SqlDataAdapter(sql, connection);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    [HttpGet("disconnected-cache"), Authorize(Roles = "Admin,Warehouse")]
    public IActionResult DisconnectedCache()
    {
        using var table = LoadTable(Products + "ORDER BY ProductId");
        return Ok(table.AsEnumerable().Select(r => new ProductRow(
            (int)r[0], (string)r[1], (string)r[2], (decimal)r[3], (int)r[4])).ToArray());
    }

    [HttpGet("count-by-category"), Authorize(Roles = "Admin,Warehouse")]
    public IActionResult CountByCategory()
    {
        using var table = LoadTable("SELECT CategoryId, COUNT(*) FROM Products GROUP BY CategoryId ORDER BY CategoryId");
        return Ok(table.AsEnumerable().Select(r => new { categoryId = (int)r[0], total = (int)r[1] }).ToArray());
    }
}
