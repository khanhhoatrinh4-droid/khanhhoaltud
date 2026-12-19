using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public class Customer
{
    private string customerName = string.Empty;
    private string phoneNumber = string.Empty;

    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Họ và tên khách hàng không được để trống.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ và tên phải từ 2 đến 100 ký tự.")]
    public string CustomerName
    {
        get => customerName;
        set => customerName = value?.Trim() ?? string.Empty;
    }

    // Chuẩn hóa khoảng trắng trước khi kiểm tra và vẫn giữ số 0 ở đầu.
    [Required(ErrorMessage = "Số điện thoại không được để trống.")]
    [RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Số điện thoại phải có 10 chữ số và bắt đầu bằng 0.")]
    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(15)")]
    public string PhoneNumber
    {
        get => phoneNumber;
        set => phoneNumber = value?.Trim() ?? string.Empty;
    }

    [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự.")]
    public string? Address { get; set; }

    [Range(0, 1_000_000, ErrorMessage = "Điểm tích lũy phải từ 0 đến 1.000.000.")]
    public int RewardPoints { get; set; }

    [Required, StringLength(50)]
    public string MembershipRank { get; set; } = "Chuẩn";
}
