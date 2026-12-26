namespace Gourmet.WinForms;

internal sealed class FormQuickReport : WorkspaceForm
{
    private record Report(int TotalOrders, decimal TotalRevenue, string? BestSeller);
    private readonly DateTimePicker dtpReportDate = new() { Name = "dtpReportDate", Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 155 };
    private readonly Label lblTotalOrders;
    private readonly Label lblTotalRevenue;
    private readonly Label lblBestSeller;

    public FormQuickReport()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = SessionManager.CurrentRole == "Cashier" ? "Doanh thu của tôi theo ngày" : "Báo cáo doanh thu theo ngày";
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 64 };
        var run = ManagementForm.CreateButton("Xem báo cáo", "btnRunReport", ManagementForm.Navy);
        run.Dock = DockStyle.None;
        run.Size = new Size(150, 36);
        bar.Controls.AddRange([dtpReportDate, run]);
        var cards = new TableLayoutPanel { Dock = DockStyle.Top, Height = 205, ColumnCount = 3, RowCount = 1 };
        Controls.Add(cards);
        Controls.Add(bar);
        lblTotalOrders = Card("lblTotalOrders", "Tổng số hóa đơn", Color.FromArgb(41, 100, 180));
        lblTotalRevenue = Card("lblTotalRevenue", "Tổng doanh thu", ManagementForm.Teal);
        lblBestSeller = Card("lblBestSeller", "Bán chạy nhất", ManagementForm.Navy);
        Shown += async (_, _) => await RunAsync(LoadReport);
        run.Click += async (_, _) => await RunAsync(LoadReport);
        dtpReportDate.ValueChanged += (_, _) => lblTotalOrders.Text = lblTotalRevenue.Text = lblBestSeller.Text = "—";

        Label Card(string name, string title, Color color)
        {
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18), BackColor = color, ForeColor = Color.White };
            var value = new Label { Name = name, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoEllipsis = true, Text = "—" };
            panel.Controls.Add(value);
            panel.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 42, Font = new Font("Segoe UI", 12) });
            cards.Controls.Add(panel);
            return value;
        }
        ResumeLayout(false);
    }

    private async Task LoadReport()
    {
        var date = dtpReportDate.Value.Date;
        var report = await ApiClient.GetAsync<Report>($"reports/quick?date={date:yyyy-MM-dd}");
        if (IsDisposed || date != dtpReportDate.Value.Date) return;
        lblTotalOrders.Text = report.TotalOrders.ToString();
        lblTotalRevenue.Text = $"{report.TotalRevenue:N0} ₫";
        lblBestSeller.Text = report.BestSeller ?? "Chưa có giao dịch";
    }
}
