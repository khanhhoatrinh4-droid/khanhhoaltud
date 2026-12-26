using Gourmet.WinForms.Models;

namespace Gourmet.WinForms;

internal sealed class FormProductLookup : WorkspaceForm
{
    public ProductDto? SelectedProduct { get; private set; }

    // POS truyền danh sách để chọn hàng. Mở từ thanh bên chỉ cho phép tra cứu.
    public FormProductLookup(List<ProductDto>? selectionSource = null)
    {
        var products = selectionSource ?? [];
        Text = selectionSource == null ? "Gourmet · Xem sản phẩm (chỉ đọc)" : "Gourmet · Tra mã sản phẩm";
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96, 96);
        Size = new Size(900, 520);
        MinimumSize = new Size(730, 400);
        Padding = new Padding(14);
        BackColor = ManagementForm.Canvas;
        var search = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Nhập mã SP, mã vạch hoặc tên hàng" };
        var grid = new DataGridView { Name = "dgvProductCodes" };
        ManagementForm.ConfigureGrid(grid);
        foreach (var (field, title, width) in new[] {
            ("ProductId", "Mã SP", 10), ("Barcode", "Mã vạch", 21), ("ProductName", "Sản phẩm", 42),
            ("Price", "Đơn giá (đ)", 17), ("StockQuantity", "Tồn", 10) })
        {
            var column = new DataGridViewTextBoxColumn { HeaderText = title, DataPropertyName = field, FillWeight = width };
            if (field == "Price") column.DefaultCellStyle.Format = "N0";
            grid.Columns.Add(column);
        }
        Controls.Add(grid);
        Controls.Add(search);
        var status = new Label { Dock = DockStyle.Bottom, Height = 38, TextAlign = ContentAlignment.MiddleLeft };
        Controls.Add(status);
        void Filter()
        {
            var term = search.Text.Trim();
            int.TryParse(term, out int id);
            var matches = products.Where(p => p.ProductId == id ||
                    p.ProductName.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                    p.Barcode.Contains(term, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(p => p.ProductId == id || p.Barcode == term).ToList();
            grid.DataSource = matches;
            status.Text = matches.Count == 0 ? "Không tìm thấy sản phẩm."
                : $"{matches.Count} sản phẩm   ·   Esc để đóng";
        }
        search.TextChanged += (_, _) => Filter();
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel; };
        Shown += (_, _) => search.Focus();

        if (selectionSource == null)
        {
            var reload = ManagementForm.CreateButton("Tải lại", "btnReloadProducts", ManagementForm.Teal);
            reload.Dock = DockStyle.Bottom;
            reload.Height = 42;
            Controls.Add(reload);
            Task LoadProducts() => RunAsync(async () =>
            {
                var result = await ApiClient.GetAsync<List<ProductDto>>("products");
                if (IsDisposed) return;
                products = result;
                Filter();
                search.Focus();
            });
            Shown += async (_, _) => await LoadProducts();
            reload.Click += async (_, _) => await LoadProducts();
            return;
        }

        Filter();
        var choose = ManagementForm.CreateButton("Thêm sản phẩm đã chọn vào giỏ (Enter)", "btnChoose", ManagementForm.Teal);
        choose.Dock = DockStyle.Bottom;
        choose.Height = 44;
        Controls.Add(choose);
        choose.Click += (_, _) =>
        {
            if (grid.CurrentRow?.DataBoundItem is not ProductDto item) return;
            SelectedProduct = item;
            DialogResult = DialogResult.OK;
        };
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) choose.PerformClick(); };
        grid.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; choose.PerformClick(); }
        };
        AcceptButton = choose;
    }
}
