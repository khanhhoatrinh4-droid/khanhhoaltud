using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261227000000_BaoCao")]
public class BaoCao : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByCashier
            AS
            BEGIN
                SET NOCOUNT ON;
                SELECT CashierUsername, COUNT(*) AS TotalOrders, SUM(FinalAmount) AS TotalRevenue,
                       SUM(CAST(RewardPoints AS bigint)) AS TotalPointsAwarded
                FROM Orders
                GROUP BY CashierUsername
                ORDER BY TotalRevenue DESC, CashierUsername;
            END
            """);
        migrationBuilder.Sql("""
            CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByDateRange @FromDate DATETIME, @ToDate DATETIME
            AS
            BEGIN
                SET NOCOUNT ON;
                SELECT CashierUsername, COUNT(*) AS TotalOrders, SUM(FinalAmount) AS TotalRevenue,
                       SUM(CAST(RewardPoints AS bigint)) AS TotalPointsAwarded
                FROM Orders
                WHERE CreatedDate >= @FromDate AND CreatedDate < DATEADD(day,1,CAST(@ToDate AS date))
                GROUP BY CashierUsername
                ORDER BY TotalRevenue DESC, CashierUsername;
            END
            """);
        migrationBuilder.Sql("""
            CREATE OR ALTER PROCEDURE dbo.sp_GetTop5SellingProducts
            AS
            BEGIN
                SET NOCOUNT ON;
                SELECT TOP (5) p.ProductId, p.ProductName, SUM(CAST(d.Quantity AS bigint)) AS TotalSold
                FROM OrderDetails d JOIN Products p ON p.ProductId=d.ProductId
                GROUP BY p.ProductId, p.ProductName
                ORDER BY TotalSold DESC, p.ProductId;
            END
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_GetRevenueByCashier");
        migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_GetRevenueByDateRange");
        migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_GetTop5SellingProducts");
    }
}
