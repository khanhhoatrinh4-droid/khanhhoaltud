using System.Text.Json;

namespace MiniSupermarket.WinForms;

internal sealed class FormLogin : Form
{
    private readonly TextBox txtUser = new() { Name = "txtUser", MaxLength = 100, AccessibleName = "Tài khoản" };
    private readonly TextBox txtPass = new()
    {
        Name = "txtPass",
        MaxLength = 128,
        UseSystemPasswordChar = true,
        AccessibleName = "Mật khẩu"
    };
    private readonly Button btnLogin = ManagementForm.CreateButton("Đăng nhập hệ thống", "btnLogin", ManagementForm.Teal);
    private readonly Label status = new() { Name = "lblLoginStatus", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };

    public FormLogin()
    {
        SuspendLayout();
        Text = "Clean House · Đăng nhập";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(460, 290);
        Font = new Font("Segoe UI", 10F);
        BackColor = ManagementForm.Canvas;
        Padding = new Padding(18);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 41));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 41));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var title = new Label
        {
            Text = "Clean House · Đăng nhập",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 10),
            Padding = new Padding(14, 0, 0, 0),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = ManagementForm.Navy
        };
        layout.Controls.Add(title, 0, 0);
        layout.SetColumnSpan(title, 2);
        AddField("Tài khoản", txtUser, 1);
        AddField("Mật khẩu", txtPass, 2);
        layout.Controls.Add(btnLogin, 0, 3);
        layout.SetColumnSpan(btnLogin, 2);
        layout.Controls.Add(status, 0, 4);
        layout.SetColumnSpan(status, 2);
        Controls.Add(layout);

        AcceptButton = btnLogin;
        ActiveControl = txtUser;
        btnLogin.Click += async (_, _) => await LoginAsync();
        ResumeLayout(performLayout: false);

        void AddField(string label, TextBox input, int row)
        {
            layout.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
            input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layout.Controls.Add(input, 1, row);
        }
    }

    private async Task LoginAsync()
    {
        string username = txtUser.Text.Trim();
        string password = txtPass.Text;
        if (username.Length == 0 || string.IsNullOrWhiteSpace(password))
        {
            SetStatus("Vui lòng nhập tài khoản và mật khẩu.", isError: true);
            return;
        }

        btnLogin.Enabled = txtUser.Enabled = txtPass.Enabled = false;
        SetStatus("Đang kiểm tra tài khoản…");
        LoginSession? session = null;
        try
        {
            session = await ApiClient.LoginAsync(username, password);
        }
        catch (ApiException ex)
        {
            SetStatus(ex.Message, isError: true);
        }
        catch (HttpRequestException)
        {
            SetStatus("Không kết nối được API. Kiểm tra API, cổng và chứng chỉ HTTPS.", isError: true);
        }
        catch (OperationCanceledException)
        {
            SetStatus("API phản hồi quá chậm. Vui lòng thử lại.", isError: true);
        }
        catch (JsonException)
        {
            SetStatus("API trả về dữ liệu đăng nhập không đúng định dạng.", isError: true);
        }
        finally
        {
            if (!IsDisposed)
            {
                txtPass.Clear();
                btnLogin.Enabled = txtUser.Enabled = txtPass.Enabled = true;
            }
        }

        if (session is not null && !IsDisposed)
        {
            OpenMainShell(session);
        }
    }

    private void OpenMainShell(LoginSession session)
    {
        SessionManager.Start(session);
        Hide();
        using var menu = new FormMainShell();
        DialogResult result;
        try
        {
            result = menu.ShowDialog();
        }
        finally
        {
            SessionManager.Clear();
        }

        if (result is not (DialogResult.Retry or DialogResult.Abort))
        {
            Close();
            return;
        }

        bool expired = result == DialogResult.Abort;
        SetStatus(expired ? "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại." : "Đã đăng xuất.", isError: expired);
        Show();
        Activate();
        txtUser.SelectAll();
        txtUser.Focus();
    }

    private void SetStatus(string message, bool isError = false)
    {
        if (!IsDisposed)
        {
            status.ForeColor = isError ? Color.FromArgb(166, 41, 46) : ManagementForm.Navy;
            status.Text = message;
        }
    }
}
