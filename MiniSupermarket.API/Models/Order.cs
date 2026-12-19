using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

public class Order
{
    [Key] public int OrderId { get; set; }
    [StringLength(40)] public string OrderCode { get; set; } = "";
    public DateTime CreatedDate { get; set; }
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    [StringLength(50)] public string CashierUsername { get; set; } = "";
    public int TotalItems { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal FinalAmount { get; set; }
    public int RewardPoints { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = [];
}
