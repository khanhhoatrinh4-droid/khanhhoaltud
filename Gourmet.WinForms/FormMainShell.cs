namespace Gourmet.WinForms;

internal sealed class FormMainShell : Form
{
    private readonly Panel panelMainContent = new()
    {
        Name = "panelMainContent", Dock = DockStyle.Fill, BackColor = Color.FromArgb(244, 245, 247)
    };
    private readonly Label lblTitle = new()
    {
        Name = "lblTitle", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Segoe UI", 14, FontStyle.Bold), AutoEllipsis = true
    };
    private Form? activeForm;
    private Button? activeButton;

    public FormMainShell()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Cửa hàng Thực phẩm Nhập khẩu Gourmet · Trịnh Khánh Hòa";
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        ForeColor = ManagementForm.Navy;
        Size = new Size(1280, 720);
        MinimumSize = new Size(1080, 620);
        var sidebar = new Panel
        {
            Name = "panelSidebar", Dock = DockStyle.Left, Width = 230, BackColor = Color.FromArgb(24, 30, 48)
        };
        var header = new Panel
        {
            Name = "panelTopHeader", Dock = DockStyle.Top, Height = 60,
            BackColor = Color.White, Padding = new Padding(22, 0, 22, 0)
        };
        header.Controls.Add(lblTitle);
        header.Controls.Add(new Label
        {
            Name = "lblUserInfo", Dock = DockStyle.Right, Width = 320, TextAlign = ContentAlignment.MiddleRight,
            Text = $"Xin chào, {SessionManager.FullName}  ·  {SessionManager.CurrentRole}"
        });
        Controls.Add(panelMainContent);
        Controls.Add(header);
        Controls.Add(sidebar);

        // Thêm từ dưới lên theo thứ tự DockStyle.Top.
        AddMenu("btnUserManage", "🛡   Quản trị tài khoản", () => new FormUserManagement());
        AddMenu("btnReports", SessionManager.CurrentRole == "Cashier" ? "📊   Doanh thu của tôi" : "📊   Báo cáo doanh thu",
            () => new FormQuickReport(), "Cashier");
        AddMenu("btnCustomer", "👥   Quản lý khách hàng", () => new FormCustomerManagement(), "Cashier");
        var products = AddMenu("btnProduct", "📦   Quản lý sản phẩm", () => new FormProductManagement(), "Warehouse");
        var categories = AddMenu("btnCategory", "📁   Quản lý danh mục", () => new FormCategoryManagement(), "Warehouse");
        AddMenu("btnInvoices", "🧾   Xem hóa đơn", () => new FormInvoices(), "Cashier");
        if (SessionManager.CurrentRole == "Cashier")
        {
            var viewProducts = SidebarButton("btnViewProducts", "📦   Xem sản phẩm");
            viewProducts.Click += (_, _) =>
            {
                // Giữ nguyên giỏ hàng hoặc hóa đơn đang đối chiếu khi đóng cửa sổ tra cứu.
                if (SessionManager.CurrentRole != "Cashier" || activeForm is WorkspaceForm { Busy: true }) return;
                using var catalog = new FormProductLookup();
                if (catalog.ShowDialog(this) == DialogResult.Abort) DialogResult = DialogResult.Abort;
            };
        }
        var pos = AddMenu("btnPOS", "🛒   Bán hàng (POS)", () => new FormPOS(), "Cashier");
        sidebar.Controls.Add(new Label
        {
            Dock = DockStyle.Top, Height = 82, Text = "🛒  Gourmet", ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 15, FontStyle.Bold)
        });
        var logout = ManagementForm.CreateButton("Đăng xuất", "btnLogout", ManagementForm.Teal);
        logout.Dock = DockStyle.Bottom;
        logout.Height = 56;
        logout.Click += (_, _) => DialogResult = DialogResult.Retry;
        sidebar.Controls.Add(logout);
        Shown += (_, _) =>
        {
            var first = SessionManager.CurrentRole switch { "Admin" => categories, "Warehouse" => products, _ => pos };
            first.PerformClick();
        };
        FormClosing += (_, e) =>
        {
            if (DialogResult != DialogResult.Abort && !CanLeave()) e.Cancel = true;
        };

        Button SidebarButton(string name, string text)
        {
            var button = ManagementForm.CreateButton(text, name, sidebar.BackColor);
            button.Dock = DockStyle.Top;
            button.Height = 45;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(14, 0, 0, 0);
            sidebar.Controls.Add(button);
            return button;
        }

        Button AddMenu(string name, string text, Func<Form> create, string? extraRole = null)
        {
            var button = SidebarButton(name, text);
            bool Allowed() => SessionManager.CurrentRole == "Admin" ||
                (extraRole != null && SessionManager.CurrentRole == extraRole);
            button.Visible = Allowed();
            button.Click += (_, _) =>
            {
                // Kiểm tra lại tại Action, kể cả khi nút bị hiện ngoài ý muốn.
                if (!Allowed())
                {
                    MessageBox.Show(this, "Bạn không có quyền mở chức năng này.", "Từ chối");
                    return;
                }
                if (button != activeButton && CanLeave()) OpenChildForm(create(), button);
            };
            return button;
        }
        ResumeLayout(false);
    }

    private bool CanLeave() => activeForm is not FormPOS pos || pos.CanLeave();

    private void OpenChildForm(Form child, Button button)
    {
        activeForm?.Dispose();
        activeForm = child;
        child.TopLevel = false;
        child.FormBorderStyle = FormBorderStyle.None;
        child.MinimumSize = Size.Empty;
        child.Dock = DockStyle.Fill;
        panelMainContent.Controls.Add(child);
        lblTitle.Text = child.Text.ToUpperInvariant();
        HighlightActiveButton(button);
        child.Show();
    }

    private void HighlightActiveButton(Button button)
    {
        if (activeButton != null) activeButton.BackColor = button.Parent!.BackColor;
        activeButton = button;
        button.BackColor = Color.FromArgb(41, 100, 180);
    }
}
