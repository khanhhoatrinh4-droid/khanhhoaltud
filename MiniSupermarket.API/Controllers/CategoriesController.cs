using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController : ControllerBase
{
    // Danh sách dùng chung giữa các yêu cầu, tồn tại trong RAM của API.
    private static readonly List<Category> Categories =
    [
        new() { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
        new() { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
        new() { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
        new() { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
        new() { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" }
    ];

    private static readonly object SyncRoot = new();
    private static int _nextId = Categories.Max(category => category.CategoryId) + 1;

    [HttpGet]
    public ActionResult<List<Category>> GetAll()
    {
        lock (SyncRoot)
        {
            // Chụp danh sách để quá trình trả JSON không đọc dữ liệu đang thay đổi.
            return Ok(Categories.ToList());
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<Category>(StatusCodes.Status200OK)]
    public ActionResult<Category> GetById(int id)
    {
        lock (SyncRoot)
        {
            var category = Categories.FirstOrDefault(item => item.CategoryId == id);
            if (category is null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng." });
            }

            return Ok(category);
        }
    }

    [HttpGet("search")]
    [ProducesResponseType<List<Category>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<List<Category>> Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm." });
        }

        keyword = keyword.Trim();
        lock (SyncRoot)
        {
            return Ok(Categories.Where(category =>
                category.CategoryName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList());
        }
    }

    [HttpPost]
    [ProducesResponseType<Category>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Category> Create(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.CategoryName))
        {
            return BadRequest(new { message = "Tên nhóm hàng không được để trống." });
        }

        Normalize(category);
        lock (SyncRoot)
        {
            category.CategoryId = _nextId++;
            Categories.Add(category);
            return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, Category category)
    {
        if (string.IsNullOrWhiteSpace(category.CategoryName))
        {
            return BadRequest(new { message = "Tên nhóm hàng không được để trống." });
        }

        Normalize(category);
        lock (SyncRoot)
        {
            int index = Categories.FindIndex(item => item.CategoryId == id);
            if (index < 0)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần cập nhật." });
            }

            // ID lấy từ URL và bản ghi mới thay thế bản ghi đang lưu.
            category.CategoryId = id;
            Categories[index] = category;
            return NoContent();
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        lock (SyncRoot)
        {
            int index = Categories.FindIndex(category => category.CategoryId == id);
            if (index < 0)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa." });
            }

            Categories.RemoveAt(index);
            return NoContent();
        }
    }

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard()
    {
        return Ok(new { message = "Chào mừng Admin đến khu vực quản trị siêu thị mini." });
    }

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos()
    {
        return Ok(new { message = "Màn hình POS thu ngân sẵn sàng phục vụ bán hàng." });
    }

    private static void Normalize(Category category)
    {
        category.CategoryName = category.CategoryName.Trim();
        category.Description = string.IsNullOrWhiteSpace(category.Description) ? null : category.Description.Trim();
    }
}
