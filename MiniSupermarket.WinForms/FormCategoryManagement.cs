using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms;

internal sealed class FormCategoryManagement : ManagementForm
{
    private const string Resource = "categories";
    private readonly TextBox txtId = new() { Name = "txtId", ReadOnly = true, TabStop = false };
    private readonly TextBox txtCategoryName = new() { Name = "txtCategoryName" };
    private readonly TextBox txtDescription = new() { Name = "txtDescription", Multiline = true, ScrollBars = ScrollBars.Vertical };

    public FormCategoryManagement()
        : base("Quản lý nhóm hàng", "Tìm theo tên nhóm hàng", new DataGridView { Name = "dgvCategories", AccessibleName = "Danh sách nhóm hàng" })
    {
        AddColumn(nameof(CategoryDto.CategoryId), "Mã", 12);
        AddColumn(nameof(CategoryDto.CategoryName), "Tên nhóm hàng", 38);
        AddColumn(nameof(CategoryDto.Description), "Mô tả", 50);

        AddField("Mã nhóm", txtId);
        AddField("Tên nhóm", txtCategoryName);
        AddField("Mô tả", txtDescription, 82);
    }

    protected override async Task<int> LoadRowsAsync(string keyword)
    {
        var items = await ApiClient.GetListAsync<CategoryDto>(Resource, keyword);
        BindRows(items);
        return items.Count;
    }

    protected override async Task AddAsync()
    {
        if (ReadInput() is { } category)
        {
            await SaveAsync(() => ApiClient.CreateAsync(Resource, category), "Đã thêm nhóm hàng.");
        }
    }

    protected override async Task UpdateAsync()
    {
        if (!int.TryParse(txtId.Text, out int id))
        {
            ShowError("Chọn nhóm hàng trong bảng để cập nhật.");
            return;
        }

        if (ReadInput() is { } category)
        {
            await SaveAsync(() => ApiClient.UpdateAsync(Resource, id, category), "Đã cập nhật nhóm hàng.");
        }
    }

    protected override async Task DeleteAsync()
    {
        if (!int.TryParse(txtId.Text, out int id))
        {
            ShowError("Chọn nhóm hàng trong bảng để xóa.");
            return;
        }

        if (ConfirmDelete("nhóm hàng", id))
        {
            await SaveAsync(() => ApiClient.DeleteAsync(Resource, id), "Đã xóa nhóm hàng.");
        }
    }

    protected override void ShowSelectedItem(object? item)
    {
        if (item is CategoryDto category)
        {
            // Lấy đối tượng đã gắn vào dòng để ô mô tả rỗng vẫn được xử lý đúng.
            txtId.Text = category.CategoryId.ToString();
            txtCategoryName.Text = category.CategoryName;
            txtDescription.Text = category.Description ?? string.Empty;
        }
    }

    protected override void ClearInputs()
    {
        txtId.Clear();
        txtCategoryName.Clear();
        txtDescription.Clear();
    }

    private CategoryDto? ReadInput()
    {
        if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
        {
            ShowError("Nhập tên nhóm hàng.");
            txtCategoryName.Focus();
            return null;
        }

        return new CategoryDto { CategoryName = txtCategoryName.Text.Trim(), Description = txtDescription.Text.Trim() };
    }
}
