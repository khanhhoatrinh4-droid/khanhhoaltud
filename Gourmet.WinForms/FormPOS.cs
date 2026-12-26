using Gourmet.WinForms.Models;

namespace Gourmet.WinForms;

internal sealed class FormPOS : WorkspaceForm
{
    private record CartItemDto(int ProductId, string ProductName, decimal Price, int Quantity)
    {
        public decimal LineTotal => Quantity * Price;
    }

    private readonly List<CartItemDto> cart = [];
    private readonly DataGridView dgvCart = new() { Name = "dgvCart" };
    private readonly TextBox txtBarcode = new() { Name = "txtBarcode", PlaceholderText = "Quét mã vạch rồi nhấn Enter", Dock = DockStyle.Top };
    private readonly TextBox txtCustomerPhone = new() { Name = "txtCustomerPhone", PlaceholderText = "Số điện thoại · Enter để tìm", MaxLength = 10 };
    private readonly Label lblCustomerName = new() { Name = "lblCustomerName", Text = "Khách lẻ" };
    private readonly Label lblTotalAmount = new() { Name = "lblTotalAmount", Font = new Font("Segoe UI", 21, FontStyle.Bold), ForeColor = ManagementForm.Teal };
    private readonly TextBox txtCashReceived = new() { Name = "txtCashReceived", PlaceholderText = "Tiền khách đưa" };
    private readonly Label lblChange = new() { Name = "lblChange" };
    private decimal Total => cart.Sum(i => i.LineTotal);
    private bool checkingOut;

    public FormPOS()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Bán hàng tại quầy (POS)";
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        Controls.Add(layout);
        var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0) };
        layout.Controls.Add(left, 0, 0);
        ManagementForm.ConfigureGrid(dgvCart);
        foreach (var (field, title, width) in new[] { ("ProductId", "Mã SP", 13), ("ProductName", "Sản phẩm", 36),
            ("Price", "Đơn giá", 17), ("Quantity", "SL", 9), ("LineTotal", "Thành tiền", 25) })
        {
            var column = new DataGridViewTextBoxColumn { HeaderText = title, DataPropertyName = field, FillWeight = width };
            if (field is "Price" or "LineTotal") column.DefaultCellStyle.Format = "N0";
            dgvCart.Columns.Add(column);
        }
        var remove = ManagementForm.CreateButton("Bớt 1 sản phẩm đang chọn", "btnRemove");
        remove.Dock = DockStyle.Bottom;
        remove.Height = 44;
        txtBarcode.Font = new Font("Segoe UI", 14);
        left.Controls.Add(dgvCart);
        left.Controls.Add(remove);
        var lookup = ManagementForm.CreateButton("Tra mã SP (F2)", "btnLookupProduct", ManagementForm.Teal);
        var scanBar = new TableLayoutPanel { Dock = DockStyle.Top, Height = 44, ColumnCount = 2, RowCount = 1 };
        scanBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        scanBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
        scanBar.Controls.Add(txtBarcode, 0, 0);
        scanBar.Controls.Add(lookup, 1, 0);
        left.Controls.Add(scanBar);
        lookup.Click += async (_, _) => await RunAsync(async () =>
        {
            var products = await ApiClient.GetAsync<List<ProductDto>>("products");
            if (IsDisposed) return;
            using var dialog = new FormProductLookup(products);
            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.SelectedProduct is { } item)
            {
                txtBarcode.Text = item.Barcode;
                await ScanAsync();
            }
            if (!IsDisposed) txtBarcode.Focus();
        });
        left.Controls.Add(new Label { Dock = DockStyle.Top, Height = 30, Text = "MÃ VẠCH   ·   Nhấn Enter để thêm vào giỏ" });
        var payment = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, BackColor = Color.White, Padding = new Padding(16), AutoScroll = true
        };
        payment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.Controls.Add(payment, 1, 0);
        var checkout = ManagementForm.CreateButton("THANH TOÁN (F9)", "btnCheckout", ManagementForm.Teal);
        var clear = ManagementForm.CreateButton("Hủy giỏ hàng", "btnClearCart", Color.FromArgb(166, 41, 46));
        Add(new Label { Text = "SỐ ĐIỆN THOẠI KHÁCH", Font = new Font("Segoe UI", 11, FontStyle.Bold) }, 36);
        Add(txtCustomerPhone, 38);
        Add(lblCustomerName, 55);
        Add(new Label { Text = "TỔNG CỘNG" }, 28);
        Add(lblTotalAmount, 64);
        Add(new Label { Text = "TIỀN KHÁCH ĐƯA" }, 28);
        Add(txtCashReceived, 40);
        Add(lblChange, 50);
        Add(checkout, 58);
        Add(clear, 48);
        payment.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        payment.RowCount++;
        void Add(Control control, int height)
        {
            control.Dock = DockStyle.Fill;
            payment.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            payment.Controls.Add(control, 0, payment.RowCount++);
        }

        Shown += (_, _) => txtBarcode.Focus();
        txtBarcode.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await RunAsync(ScanAsync);
        };
        txtCustomerPhone.TextChanged += (_, _) => lblCustomerName.Text = txtCustomerPhone.Text == "" ? "Khách lẻ" : "Nhấn Enter để tra cứu";
        txtCustomerPhone.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await RunAsync(async () => await FindCustomerAsync());
        };
        txtCashReceived.TextChanged += (_, _) => CalculateChange();
        remove.Click += (_, _) =>
        {
            if (Busy || dgvCart.CurrentRow?.DataBoundItem is not CartItemDto item) return;
            if (item.Quantity == 1) cart.Remove(item);
            else cart[cart.IndexOf(item)] = item with { Quantity = item.Quantity - 1 };
            RefreshCart();
        };
        clear.Click += (_, _) => { if (!Busy && CanLeave()) ClearCart(); };
        checkout.Click += async (_, _) => await RunAsync(CheckoutAsync);
        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F2) { e.SuppressKeyPress = true; lookup.PerformClick(); }
            if (e.KeyCode == Keys.F9) { e.SuppressKeyPress = true; checkout.PerformClick(); }
        };
        RefreshCart();
        ResumeLayout(false);
    }

    public bool CanLeave() => !checkingOut && (cart.Count == 0 ||
        MessageBox.Show(this, "Hủy giỏ hàng hiện tại?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes);

    private async Task ScanAsync()
    {
        string code = txtBarcode.Text.Trim();
        if (code.Length == 0) return;
        txtBarcode.ReadOnly = true;
        try
        {
            var p = await ApiClient.GetAsync<ProductDto>("ado-products/barcode/" + Uri.EscapeDataString(code));
            if (IsDisposed) return;
            int index = cart.FindIndex(i => i.ProductId == p.ProductId);
            int quantity = index < 0 ? 1 : cart[index].Quantity + 1;
            if (quantity > p.StockQuantity) throw new ApiException("Không đủ tồn kho.");
            var line = new CartItemDto(p.ProductId, p.ProductName, p.Price, quantity);
            if (index < 0) cart.Add(line);
            else cart[index] = line;
            txtBarcode.Clear();
            RefreshCart();
        }
        finally
        {
            if (!IsDisposed) { txtBarcode.ReadOnly = false; txtBarcode.SelectAll(); }
        }
    }

    private async Task<int?> FindCustomerAsync()
    {
        string phone = txtCustomerPhone.Text.Trim();
        if (phone.Length == 0) return null;
        var customers = await ApiClient.GetListAsync<CustomerDto>("customers", phone);
        if (IsDisposed || phone != txtCustomerPhone.Text.Trim()) return null;
        var customer = customers.FirstOrDefault(c => c.PhoneNumber == phone);
        if (customer == null) throw new ApiException("Không tìm thấy khách hàng. Để trống số điện thoại nếu bán cho khách lẻ.");
        lblCustomerName.Text = $"{customer.CustomerName} · {customer.MembershipRank}";
        return customer.CustomerId;
    }

    private void RefreshCart()
    {
        dgvCart.DataSource = cart.ToList();
        lblTotalAmount.Text = $"{Total:N0} ₫";
        CalculateChange();
    }

    private void CalculateChange()
    {
        lblChange.Text = decimal.TryParse(txtCashReceived.Text, out decimal cash)
            ? cash >= Total ? $"Tiền thừa  {cash - Total:N0} ₫" : $"Còn thiếu  {Total - cash:N0} ₫"
            : "Tiền thừa  —";
    }

    private async Task CheckoutAsync()
    {
        if (cart.Count == 0) throw new ApiException("Giỏ hàng đang trống.");
        if (!decimal.TryParse(txtCashReceived.Text, out decimal cash) || cash < Total)
            throw new ApiException("Vui lòng nhập đủ tiền khách đưa.");
        checkingOut = true;
        txtCustomerPhone.ReadOnly = txtCashReceived.ReadOnly = true;
        try
        {
            int? customerId = await FindCustomerAsync();
            var order = await ApiClient.CheckoutAsync(new { customerId, cashReceived = cash, items = cart });
            if (IsDisposed) return;
            string receipt = $"Gourmet · Hóa đơn #{order.OrderId}\n{order.OrderCode}\nThanh toán {order.FinalAmount:N0} ₫ · Trả khách {cash - order.FinalAmount:N0} ₫\nĐiểm cộng thêm {order.RewardPointsAdded}";
            ClearCart();
            MessageBox.Show(this, receipt, "Thanh toán thành công");
        }
        finally
        {
            checkingOut = false;
            if (!IsDisposed) txtCustomerPhone.ReadOnly = txtCashReceived.ReadOnly = false;
        }
    }

    private void ClearCart()
    {
        cart.Clear();
        txtCustomerPhone.Clear();
        txtCashReceived.Clear();
        txtBarcode.Clear();
        RefreshCart();
        txtBarcode.Focus();
    }
}
