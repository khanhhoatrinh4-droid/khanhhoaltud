using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

public class Product
{
    [Key] public int ProductId { get; set; }
    [Required, StringLength(50), Column(TypeName = "varchar(50)")]
    [RegularExpression(@"[A-Za-z0-9_-]+")] public string Barcode { get; set; } = "";
    [Required, StringLength(150)] public string ProductName { get; set; } = "";
    [Column(TypeName = "decimal(18,2)"), Range(0, 1000000000)] public decimal Price { get; set; }
    [Range(0, 10000000)] public int StockQuantity { get; set; }
    public int CategoryId { get; set; }
    [JsonIgnore, ForeignKey(nameof(CategoryId))] public Category? Category { get; set; }
}
