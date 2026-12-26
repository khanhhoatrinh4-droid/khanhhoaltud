namespace Gourmet.WinForms;

internal sealed class FormInvoices : WorkspaceForm
{
    private record Line(int ProductId, string Barcode, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);
    private record Invoice(int OrderId, string OrderCode, DateTime CreatedDate, string CustomerName,
        string CashierUsername, int TotalItems, decimal FinalAmount, int RewardPoints, List<Line> Items);
    private record InvoicePage(int Total, int PageCount, List<Invoice> Rows);

    private readonly DataGridView orders = new() { Name = "dgvInvoices" };
    private readonly DataGridView lines = new() { Name = "dgvInvoiceItems" };
    private readonly TextBox search = new()
    {
        PlaceholderText = "Số hoặc mã hóa đơn, khách, thu ngân, mã SP, mã vạch, tên hàng",
        MaxLength = 150, Anchor = AnchorStyles.Left | AnchorStyles.Right
    };
    private readonly Label summary = new()
    {
        Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
        ForeColor = ManagementForm.Teal, AutoEllipsis = true
    };
    private readonly Label count = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Button previous = ManagementForm.CreateButton("‹ Trước", "btnPrevious");
    private readonly Button next = ManagementForm.CreateButton("Sau ›", "btnNext");
    private int page = 1;
    private string keyword = "";

    public FormInvoices()
    {
        Text = SessionManager.CurrentRole == "Admin" ? "Hóa đơn bán hàng" : "Hóa đơn của tôi";
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        Controls.Add(layout);

        var find = ManagementForm.CreateButton("Tìm kiếm", "btnFindInvoice", ManagementForm.Teal);
        var reload = ManagementForm.CreateButton("Tải lại", "btnReloadInvoices");
        layout.Controls.Add(Bar(search, find, reload), 0, 0);
        layout.Controls.Add(orders, 0, 1);
        layout.Controls.Add(summary, 0, 2);
        layout.Controls.Add(lines, 0, 3);
        layout.Controls.Add(Bar(count, previous, next), 0, 4);
        ManagementForm.ConfigureGrid(orders);
        ManagementForm.ConfigureGrid(lines);
        Column(orders, "OrderId", "Số HĐ", 9);
        Column(orders, "OrderCode", "Mã hóa đơn", 23);
        Column(orders, "CreatedDate", "Ngày bán", 20, "dd/MM/yyyy HH:mm");
        Column(orders, "CustomerName", "Khách hàng", 20);
        Column(orders, "CashierUsername", "Thu ngân", 13);
        Column(orders, "FinalAmount", "Tổng (đ)", 15, "N0");
        Column(lines, "ProductId", "Mã SP", 9);
        Column(lines, "Barcode", "Mã vạch", 19);
        Column(lines, "ProductName", "Sản phẩm", 34);
        Column(lines, "Quantity", "SL", 7);
        Column(lines, "UnitPrice", "Đơn giá (đ)", 14, "N0");
        Column(lines, "LineTotal", "Thành tiền (đ)", 17, "N0");

        orders.SelectionChanged += (_, _) => ShowDetails();
        find.Click += async (_, _) => await LoadPage(1, search.Text.Trim());
        reload.Click += async (_, _) => { search.Clear(); await LoadPage(1, ""); };
        previous.Click += async (_, _) => await LoadPage(page - 1, keyword);
        next.Click += async (_, _) => await LoadPage(page + 1, keyword);
        search.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; find.PerformClick(); }
        };
        Shown += async (_, _) => await LoadPage(1, "");
    }

    private static TableLayoutPanel Bar(Control main, Button first, Button second)
    {
        var bar = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = 3, RowCount = 1 };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        bar.Controls.Add(main, 0, 0);
        bar.Controls.Add(first, 1, 0);
        bar.Controls.Add(second, 2, 0);
        return bar;
    }

    private static void Column(DataGridView grid, string field, string label, int weight, string format = "")
    {
        var column = new DataGridViewTextBoxColumn { DataPropertyName = field, HeaderText = label, FillWeight = weight };
        column.DefaultCellStyle.Format = format;
        if (format == "N0") column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.Columns.Add(column);
    }

    private Task LoadPage(int number, string term) => RunAsync(async () =>
    {
        var result = await ApiClient.GetAsync<InvoicePage>($"invoices?page={number}&keyword={Uri.EscapeDataString(term)}");
        if (IsDisposed) return;
        page = number;
        keyword = term;
        orders.DataSource = result.Rows;
        count.Text = $"{result.Total} hóa đơn   ·   Trang {page}/{Math.Max(1, result.PageCount)}";
        previous.Enabled = page > 1;
        next.Enabled = page < result.PageCount;
        ShowDetails();
    });

    private void ShowDetails()
    {
        if (IsDisposed || Disposing) return;
        var order = orders.CurrentRow?.DataBoundItem as Invoice;
        lines.DataSource = order?.Items;
        summary.Text = order == null ? "Không tìm thấy hóa đơn."
            : $"#{order.OrderId}  ·  {order.OrderCode}  ·  {order.TotalItems} sản phẩm  ·  {order.FinalAmount:N0} đ  ·  +{order.RewardPoints} điểm";
    }
}
