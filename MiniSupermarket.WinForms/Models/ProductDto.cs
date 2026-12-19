namespace MiniSupermarket.WinForms.Models;

internal record ProductDto(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity,
    int CategoryId, string? CategoryName = null);
