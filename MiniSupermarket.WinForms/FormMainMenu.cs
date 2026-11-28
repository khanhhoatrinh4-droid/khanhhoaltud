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
        ClientSize = new Size(620, 265);
        MinimumSize = new Size(535, 276);
        Font = new Font("Segoe UI", 11F);
        BackColor = ManagementForm.Canvas;
        Padding = new Padding(22);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        Controls.Add(layout);

        var title = new Label
        {
            Text = "Quản lý siêu thị mini",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 12),
            Padding = new Padding(20, 0, 0, 0),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 25F, FontStyle.Bold),
            BackColor = ManagementForm.Navy,
            ForeColor = Color.White
        };
        layout.Controls.Add(title, 0, 0);
        layout.SetColumnSpan(title, 2);

        var categories = ManagementForm.CreateButton("Quản lý nhóm hàng", "btnCategories", ManagementForm.Teal);
        var customers = ManagementForm.CreateButton("Quản lý khách hàng", "btnCustomers");
        categories.Margin = new Padding(0, 0, 6, 0);
        customers.Margin = new Padding(6, 0, 0, 0);
        layout.Controls.Add(categories, 0, 1);
        layout.Controls.Add(customers, 1, 1);

        categories.Click += (_, _) =>
        {
            using var form = new FormCategoryManagement();
            form.ShowDialog(this);
        };
        customers.Click += (_, _) =>
        {
            using var form = new FormCustomerManagement();
            form.ShowDialog(this);
        };
        ResumeLayout(performLayout: false);
    }
}
