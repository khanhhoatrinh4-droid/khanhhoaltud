using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

public class User
{
    [Key] public int UserId { get; set; }
    [Required, StringLength(50)] public string Username { get; set; } = "";
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Required, RegularExpression("Admin|Cashier|Warehouse"), StringLength(20)]
    public string Role { get; set; } = "";
    [JsonIgnore, StringLength(255)] public string PasswordHash { get; set; } = "";
    public bool IsActive { get; set; } = true;
}
