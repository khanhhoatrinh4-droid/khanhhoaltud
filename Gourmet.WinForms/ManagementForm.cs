using System.Net;
using System.Text.Json;

namespace Gourmet.WinForms;

internal abstract class ManagementForm : Form
{
    internal static readonly Color Navy = Color.FromArgb(22, 38, 64);
    internal static readonly Color Teal = Color.FromArgb(15, 109, 102);
    internal static readonly Color Canvas = Color.FromArgb(240, 244, 248);
    private static readonly Color Muted = Color.FromArgb(70, 86, 106);
    private static readonly Color Error = Color.FromArgb(166, 41, 46);

    private readonly TextBox txtKeyword = new() { Dock = DockStyle.Fill, Name = "txtKeyword" };
    private readonly Button btnLoad = CreateButton("Tải lại", "btnLoad");
    private readonly Button btnSearch = CreateButton("Tìm kiếm", "btnSearch", Teal);
    private readonly Button btnAdd = CreateButton("Thêm", "btnAdd", Teal);
    private readonly Button btnUpdate = CreateButton("Cập nhật", "btnUpdate");
    private readonly Button btnDelete = CreateButton("Xóa", "btnDelete", Error);
    private readonly Label status = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true, Name = "lblStatus" };
    private readonly TableLayoutPanel fields = new() { Dock = DockStyle.Fill, ColumnCount = 2, GrowStyle = TableLayoutPanelGrowStyle.AddRows };
    private readonly DataGridView grid;
    private readonly bool canDelete = SessionManager.CurrentRole == "Admin";
    private bool busy;
    private bool bindingRows;

    protected ManagementForm(string title, string searchHint, DataGridView grid)
    {
        SuspendLayout();
        this.grid = grid;
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1000, 550);
        MinimumSize = new Size(900, 565);
        BackColor = Canvas;
        ForeColor = Navy;
        Font = new Font("Segoe UI", 10F);
        Padding = new Padding(20, 18, 20, 12);

        var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        Controls.Add(page);

        fields.AutoScroll = true;

        var search = SearchPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, Padding = new Padding(0, 8, 0, 6), Margin = Padding.Empty };
        search.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 218));
        search.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        search.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106));
        search.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        search.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        txtKeyword.AccessibleName = searchHint;
        txtKeyword.Dock = DockStyle.None;
        txtKeyword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtKeyword.Margin = new Padding(0, 0, 6, 0);
        search.Controls.Add(new Label { Text = searchHint, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        search.Controls.Add(txtKeyword, 1, 0);
        search.Controls.Add(btnSearch, 2, 0);
        search.Controls.Add(btnLoad, 3, 0);
        page.Controls.Add(search, 0, 0);

        var content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        ConfigureGrid(grid);
        content.Controls.Add(grid, 0, 0);

        var editor = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.White,
            Padding = new Padding(14, 10, 14, 14),
            Margin = new Padding(10, 0, 0, 0)
        };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        editor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        editor.Controls.Add(new Label { Text = "Thông tin chi tiết", Font = new Font("Segoe UI", 13F, FontStyle.Bold), Dock = DockStyle.Fill }, 0, 0);

        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        editor.Controls.Add(fields, 0, 1);

        var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Margin = Padding.Empty };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        actions.Controls.Add(btnAdd, 0, 0);
        actions.Controls.Add(btnUpdate, 1, 0);
        btnDelete.Enabled = canDelete;
        if (!canDelete)
        {
            btnDelete.Text = "Chỉ Admin";
            btnDelete.BackColor = Color.FromArgb(224, 229, 235);
            btnDelete.Cursor = Cursors.Default;
            btnDelete.AccessibleDescription = "Chỉ quản trị viên được xóa bản ghi.";
        }

        actions.Controls.Add(btnDelete, 2, 0);
        editor.Controls.Add(actions, 0, 2);
        content.Controls.Add(editor, 1, 0);
        page.Controls.Add(content, 0, 1);
        page.Controls.Add(status, 0, 2);

        Shown += async (_, _) => await LoadAsync();
        btnLoad.Click += async (_, _) => { ResetFilter(); txtKeyword.Clear(); await LoadAsync(); };
        btnSearch.Click += async (_, _) => await LoadAsync(txtKeyword.Text.Trim());
        txtKeyword.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch.PerformClick();
            }
        };
        btnAdd.Click += async (_, _) => await AddAsync();
        btnUpdate.Click += async (_, _) => await UpdateAsync();
        btnDelete.Click += async (_, _) => await DeleteAsync();
        grid.SelectionChanged += (_, _) =>
        {
            if (bindingRows)
            {
                return;
            }

            if (grid.SelectedRows.Count == 1)
            {
                ShowSelectedItem(grid.SelectedRows[0].DataBoundItem);
            }
            else
            {
                ClearInputs();
            }
        };
        ResumeLayout(performLayout: false);
    }

    protected TableLayoutPanel SearchPanel { get; }
    protected Button AddButton => btnAdd;
    protected Button UpdateButton => btnUpdate;
    protected Button DeleteButton => btnDelete;

    protected abstract Task<int> LoadRowsAsync(string keyword);
    protected abstract Task AddAsync();
    protected abstract Task UpdateAsync();
    protected abstract Task DeleteAsync();
    protected abstract void ShowSelectedItem(object? item);
    protected virtual void ResetFilter() { }
    protected abstract void ClearInputs();

    protected void AddField(string label, Control control, int height = 42)
    {
        int row = fields.RowCount++;
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        fields.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 7, 0, 0) }, 0, row);
        control.AccessibleName = label;
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(1, 3, 0, 6);
        fields.Controls.Add(control, 1, row);
    }

    protected void AddColumn(string property, string label, float width, bool wrap = false)
    {
        if (wrap) grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = property,
            DataPropertyName = property,
            HeaderText = label,
            FillWeight = width,
            DefaultCellStyle = { WrapMode = wrap ? DataGridViewTriState.True : DataGridViewTriState.NotSet },
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    protected void BindRows<T>(List<T> items)
    {
        if (IsDisposed)
        {
            return;
        }

        bindingRows = true;
        try
        {
            grid.DataSource = items;
            grid.ClearSelection();
            grid.CurrentCell = null;
        }
        finally
        {
            bindingRows = false;
        }
    }

    protected async Task SaveAsync(Func<Task> send, string successMessage)
    {
        if (await RunAsync(send))
        {
            // API đã ghi thành công. Nếu tải lại lỗi, giữ thông báo đã ghi để tránh gửi lại.
            grid.DataSource = null;
            txtKeyword.Clear();
            ClearInputs();
            await LoadAsync(successMessage: successMessage);
        }
    }

    protected void ShowError(string message) => SetStatus(message, isError: true);

    protected bool ConfirmDelete(string entity, int id)
    {
        using var dialog = new Form();
        dialog.SuspendLayout();
        dialog.Text = "Xác nhận xóa";
        dialog.StartPosition = FormStartPosition.CenterParent;
        dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
        dialog.AutoScaleDimensions = new SizeF(96F, 96F);
        dialog.AutoScaleMode = AutoScaleMode.Dpi;
        dialog.ClientSize = new Size(380, 126);
        dialog.Font = Font;
        dialog.BackColor = Canvas;
        dialog.MaximizeBox = dialog.MinimizeBox = dialog.ShowInTaskbar = false;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        var prompt = new Label { Text = $"Bạn có chắc muốn xóa {entity} có mã {id}?", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        layout.Controls.Add(prompt, 0, 0);
        layout.SetColumnSpan(prompt, 2);

        var keep = CreateButton("Giữ lại", "btnKeep");
        var remove = CreateButton("Xóa", "btnConfirmDelete", Error);
        keep.DialogResult = DialogResult.No;
        remove.DialogResult = DialogResult.Yes;
        layout.Controls.Add(keep, 0, 1);
        layout.Controls.Add(remove, 1, 1);
        dialog.Controls.Add(layout);

        // Đặt lựa chọn giữ lại làm mặc định cho cả Enter và Esc.
        dialog.AcceptButton = dialog.CancelButton = keep;
        dialog.ActiveControl = keep;
        dialog.ResumeLayout(performLayout: false);
        return dialog.ShowDialog(this) == DialogResult.Yes;
    }

    internal static Button CreateButton(string text, string name, Color? background = null)
    {
        var button = new Button
        {
            Name = name,
            Text = text,
            Dock = DockStyle.Fill,
            Margin = new Padding(3, 3, 3, 3),
            FlatStyle = FlatStyle.Flat,
            BackColor = background ?? Color.FromArgb(224, 233, 242),
            ForeColor = background is null ? Navy : Color.White,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private async Task LoadAsync(string keyword = "", string? successMessage = null)
    {
        await RunAsync(async () =>
        {
            int count = await LoadRowsAsync(keyword);
            if (IsDisposed)
            {
                return;
            }

            ClearInputs();
            string summary = count == 0 ? "Không có kết quả." : $"Đang hiển thị {count} bản ghi.";
            SetStatus(successMessage is null ? summary : $"{successMessage} {summary}");
        }, successMessage);
    }

    private async Task<bool> RunAsync(Func<Task> operation, string? successMessage = null)
    {
        if (busy || IsDisposed)
        {
            return false;
        }

        // Khóa các điều khiển trong lúc gửi yêu cầu để tránh gửi lặp khi bấm liên tiếp.
        SetBusy(true);
        SetStatus("Đang kết nối với API…");
        try
        {
            await operation();
            return !IsDisposed;
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            if (!IsDisposed)
            {
                // Kết thúc màn hình hiện tại để menu có thể mở lại form đăng nhập.
                if (TopLevelControl is FormMainShell shell) shell.DialogResult = DialogResult.Abort;
            }
        }
        catch (ApiException ex)
        {
            ShowRequestError(ex.Message);
        }
        catch (HttpRequestException)
        {
            ShowRequestError($"Không kết nối được API tại {ApiClient.BaseUrl}. Kiểm tra cổng và chứng chỉ HTTPS.");
        }
        catch (OperationCanceledException)
        {
            ShowRequestError("API phản hồi quá chậm. Kiểm tra API và tải lại danh sách.");
        }
        catch (JsonException)
        {
            ShowRequestError("API trả về dữ liệu không đúng định dạng.");
        }
        finally
        {
            if (!IsDisposed)
            {
                SetBusy(false);
            }
        }

        return false;

        void ShowRequestError(string message)
        {
            ShowError(successMessage is null ? message : $"{successMessage} Tải lại thất bại. {message}");
        }
    }

    private void SetStatus(string message, bool isError = false)
    {
        if (!IsDisposed)
        {
            status.ForeColor = isError ? Error : Muted;
            status.Text = message;
        }
    }

    private void SetBusy(bool value)
    {
        busy = value;
        btnLoad.Enabled = btnSearch.Enabled = btnAdd.Enabled = btnUpdate.Enabled = !value;
        btnDelete.Enabled = canDelete && !value;
        txtKeyword.Enabled = fields.Enabled = grid.Enabled = !value;
        UseWaitCursor = value;
    }

    internal static void ConfigureGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.Margin = Padding.Empty;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.Height = grid.LogicalToDeviceUnits(36);
        grid.ColumnHeadersHeight = grid.LogicalToDeviceUnits(34);
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoGenerateColumns = false;
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(228, 234, 241);
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(224, 233, 242);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Navy;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(201, 232, 228);
        grid.DefaultCellStyle.SelectionForeColor = Navy;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 252);
    }
}
