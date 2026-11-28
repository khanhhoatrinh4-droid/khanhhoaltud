using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private static readonly List<Customer> Customers =
    [
        new() { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
        new() { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
        new() { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10 },
        new() { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Quận Bình Thạnh, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
        new() { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Quận Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" }
    ];

    private static readonly object SyncRoot = new();
    private static int _nextId = Customers.Max(customer => customer.CustomerId) + 1;

    [HttpGet]
    public ActionResult<List<Customer>> GetAll()
    {
        lock (SyncRoot)
        {
            return Ok(Customers.ToList());
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<Customer>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Customer> GetById(int id)
    {
        lock (SyncRoot)
        {
            var customer = Customers.FirstOrDefault(item => item.CustomerId == id);
            if (customer is null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng." });
            }

            return Ok(customer);
        }
    }

    [HttpGet("search")]
    [ProducesResponseType<List<Customer>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<List<Customer>> Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm." });
        }

        keyword = keyword.Trim();
        lock (SyncRoot)
        {
            return Ok(Customers.Where(customer =>
                customer.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || customer.PhoneNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList());
        }
    }

    [HttpPost]
    [ProducesResponseType<Customer>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Customer> Create(Customer customer)
    {
        var error = NormalizeAndValidate(customer);
        if (error is not null)
        {
            return BadRequest(new { message = error });
        }

        lock (SyncRoot)
        {
            // Kiểm tra trùng và ghi dữ liệu trong cùng một khối để tránh hai yêu cầu thêm cùng số.
            if (Customers.Any(item => item.PhoneNumber == customer.PhoneNumber))
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống." });
            }

            customer.CustomerId = _nextId++;
            Customers.Add(customer);
            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Update(int id, Customer customer)
    {
        var error = NormalizeAndValidate(customer);
        if (error is not null)
        {
            return BadRequest(new { message = error });
        }

        lock (SyncRoot)
        {
            int index = Customers.FindIndex(item => item.CustomerId == id);
            if (index < 0)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần cập nhật." });
            }

            // Khách hàng đang sửa có thể giữ nguyên số của mình.
            if (Customers.Any(item => item.CustomerId != id && item.PhoneNumber == customer.PhoneNumber))
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống." });
            }

            customer.CustomerId = id;
            Customers[index] = customer;
            return NoContent();
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        lock (SyncRoot)
        {
            int index = Customers.FindIndex(customer => customer.CustomerId == id);
            if (index < 0)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa." });
            }

            Customers.RemoveAt(index);
            return NoContent();
        }
    }

    private static string? NormalizeAndValidate(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.CustomerName) || string.IsNullOrWhiteSpace(customer.PhoneNumber))
        {
            return "Tên khách hàng và số điện thoại không được để trống.";
        }

        if (customer.RewardPoints < 0)
        {
            return "Điểm tích lũy phải là số nguyên không âm.";
        }

        customer.MembershipRank = customer.MembershipRank.Trim();
        if (customer.MembershipRank is not ("Chuẩn" or "Bạc" or "Vàng" or "Bạch Kim"))
        {
            return "Hạng thành viên phải là Chuẩn, Bạc, Vàng hoặc Bạch Kim.";
        }

        customer.CustomerName = customer.CustomerName.Trim();
        customer.PhoneNumber = customer.PhoneNumber.Trim();
        customer.Address = string.IsNullOrWhiteSpace(customer.Address) ? null : customer.Address.Trim();
        return null;
    }
}
