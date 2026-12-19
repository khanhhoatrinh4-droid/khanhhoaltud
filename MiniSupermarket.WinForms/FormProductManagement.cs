using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms;

internal sealed class FormProductManagement : ManagementForm
{
    private readonly TextBox txtId = new() { Name = "txtId", ReadOnly = true };
    private readonly TextBox txtBarcode = new() { Name = "txtBarcode", MaxLength = 50 };
    private readonly TextBox txtProductName = new() { Name = "txtProductName", MaxLength = 150 };
    private readonly NumericUpDown nudPrice = new() { Name = "nudPrice", Maximum = 1000000000, ThousandsSeparator = true, DecimalPlaces = 2 };
    private readonly NumericUpDown nudStock = new() { Name = "nudStock", Maximum = 10000000 };
    private readonly ComboBox cboCategory = CategoryBox("cboCategory");
    private readonly ComboBox cboFilterCategory = CategoryBox("cboFilterCategory");

    private static ComboBox CategoryBox(string name) => new()
    {
        Name = name, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "CategoryName",
        ValueMember = "CategoryId", Anchor = AnchorStyles.Left | AnchorStyles.Right
    };

    public FormProductManagement() : base("Sản phẩm và tồn kho", "Nhóm hàng", new DataGridView { Name = "dgvProducts" })
    {
        SearchPanel.GetControlFromPosition(0, 0)?.Dispose();
        SearchPanel.Controls.Add(cboFilterCategory, 0, 0);
        var search = (TextBox)SearchPanel.GetControlFromPosition(1, 0)!;
        search.Name = "txtSearchBarcode";
        search.PlaceholderText = search.AccessibleName = "Mã vạch hoặc tên sản phẩm";
        AddColumn("ProductId", "Mã", 8);
        AddColumn("Barcode", "Mã vạch", 21);
        AddColumn("ProductName", "Sản phẩm", 28);
        AddColumn("Price", "Đơn giá", 15);
        AddColumn("StockQuantity", "Tồn", 9);
        AddColumn("CategoryName", "Nhóm", 19);
        AddField("Mã SP", txtId);
        AddField("Mã vạch", txtBarcode);
        AddField("Tên hàng", txtProductName);
        AddField("Giá bán", nudPrice);
        AddField("Tồn kho", nudStock);
        AddField("Nhóm", cboCategory);
    }

    protected override void ResetFilter() => cboFilterCategory.SelectedIndex = cboFilterCategory.Items.Count > 0 ? 0 : -1;

    protected override async Task<int> LoadRowsAsync(string keyword)
    {
        int filter = cboFilterCategory.SelectedValue as int? ?? 0;
        var categories = await ApiClient.GetListAsync<CategoryDto>("categories", "");
        if (IsDisposed) return 0;
        cboCategory.DataSource = categories;
        cboFilterCategory.DataSource = new List<CategoryDto> { new() { CategoryName = "Tất cả nhóm hàng" } }.Concat(categories).ToList();
        if (!categories.Any(c => c.CategoryId == filter)) filter = 0;
        cboFilterCategory.SelectedValue = filter;
        string path = "products?keyword=" + Uri.EscapeDataString(keyword);
        if (filter > 0) path += $"&categoryId={filter}";
        var items = await ApiClient.GetAsync<List<ProductDto>>(path);
        var names = categories.ToDictionary(c => c.CategoryId, c => c.CategoryName);
        BindRows(items.Select(p => p with { CategoryName = names.GetValueOrDefault(p.CategoryId) }).ToList());
        return items.Count;
    }

    protected override Task AddAsync() => SaveProduct(false);
    protected override Task UpdateAsync() => SaveProduct(true);

    private async Task SaveProduct(bool update)
    {
        int.TryParse(txtId.Text, out int id);
        if (update && id == 0) { ShowError("Chọn sản phẩm cần sửa."); return; }
        if (cboCategory.SelectedValue is not int category || txtBarcode.Text.Trim() == "" || txtProductName.Text.Trim() == "")
        {
            ShowError("Nhập mã vạch, tên hàng và chọn nhóm.");
            return;
        }
        var p = new ProductDto(update ? id : 0, txtBarcode.Text.Trim(), txtProductName.Text.Trim(), nudPrice.Value, (int)nudStock.Value, category);
        await SaveAsync(() => update ? ApiClient.UpdateAsync("products", id, p) : ApiClient.CreateAsync("products", p),
            update ? "Đã cập nhật sản phẩm." : "Đã thêm sản phẩm.");
    }

    protected override async Task DeleteAsync()
    {
        if (!int.TryParse(txtId.Text, out int id)) ShowError("Chọn sản phẩm cần xóa.");
        else if (ConfirmDelete("sản phẩm", id))
            await SaveAsync(() => ApiClient.DeleteAsync("products", id), "Đã xóa sản phẩm.");
    }

    protected override void ShowSelectedItem(object? item)
    {
        if (item is not ProductDto p) return;
        txtId.Text = p.ProductId.ToString();
        txtBarcode.Text = p.Barcode;
        txtProductName.Text = p.ProductName;
        nudPrice.Value = p.Price;
        nudStock.Value = p.StockQuantity;
        cboCategory.SelectedValue = p.CategoryId;
    }

    protected override void ClearInputs()
    {
        txtId.Clear();
        txtBarcode.Clear();
        txtProductName.Clear();
        nudPrice.Value = nudStock.Value = 0;
        cboCategory.SelectedIndex = -1;
    }
}
