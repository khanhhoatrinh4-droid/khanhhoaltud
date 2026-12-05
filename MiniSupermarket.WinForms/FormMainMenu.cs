namespace MiniSupermarket.WinForms;

internal sealed class FormMainMenu : Form
{
    public FormMainMenu()
    {
        SuspendLayout();
        Text = "Siêu thị mini";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(620, 280);
        MinimumSize = new Size(535, 291);
        Font = new Font("Segoe UI", 11F);
        BackColor = ManagementForm.Canvas;
        Padding = new Padding(22);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        Controls.Add(layout);

        var title = new Label
        {
            Text = "Quản lý siêu thị mini",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 8),
            Padding = new Padding(20, 0, 0, 0),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 25F, FontStyle.Bold),
            BackColor = ManagementForm.Navy,
            ForeColor = Color.White
        };
        layout.Controls.Add(title, 0, 0);
        layout.SetColumnSpan(title, 2);

        var role = new Label
        {
            Text = SessionManager.CurrentRole == "Admin" ? "Quyền Admin · Quản trị viên" : "Quyền Cashier · Thu ngân",
            Name = "lblRole",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var logout = ManagementForm.CreateButton("Đăng xuất", "btnLogout");
        logout.Anchor = AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
        logout.Width = 110;
        logout.DialogResult = DialogResult.Retry;
        layout.Controls.Add(role, 0, 1);
        layout.Controls.Add(logout, 1, 1);

        var categories = ManagementForm.CreateButton("Quản lý nhóm hàng", "btnCategories", ManagementForm.Teal);
        var customers = ManagementForm.CreateButton("Quản lý khách hàng", "btnCustomers");
        categories.Margin = new Padding(0, 6, 6, 0);
        customers.Margin = new Padding(6, 6, 0, 0);
        layout.Controls.Add(categories, 0, 2);
        layout.Controls.Add(customers, 1, 2);

        categories.Click += (_, _) => OpenManagement(new FormCategoryManagement());
        customers.Click += (_, _) => OpenManagement(new FormCustomerManagement());
        ResumeLayout(performLayout: false);
    }

    private void OpenManagement(ManagementForm form)
    {
        using (form)
        {
            if (form.ShowDialog(this) == DialogResult.Abort)
            {
                DialogResult = DialogResult.Abort;
            }
        }
    }
}
