namespace MiniSupermarket.WinForms;

internal sealed class FormUserManagement : ManagementForm
{
    private record UserDto(int UserId, string Username, string FullName, string Role, bool IsActive)
    {
        public string Status => IsActive ? "Hoạt động" : "Đã khóa";
    }

    private UserDto? selected;
    private readonly TextBox txtUsername = new() { Name = "txtUsername", MaxLength = 50 };
    private readonly TextBox txtFullName = new() { Name = "txtFullName", MaxLength = 100 };
    private readonly TextBox txtPassword = new() { Name = "txtPassword", UseSystemPasswordChar = true, MaxLength = 128 };
    private readonly ComboBox cboRole = new() { Name = "cboRole", DropDownStyle = ComboBoxStyle.DropDownList };

    public FormUserManagement() : base("Quản trị tài khoản", "Tên hoặc tài khoản", new DataGridView { Name = "dgvUsers" })
    {
        AddColumn("Username", "Tài khoản", 24);
        AddColumn("FullName", "Họ tên", 34);
        AddColumn("Role", "Vai trò", 20);
        AddColumn("Status", "Trạng thái", 22);
        cboRole.Items.AddRange(["Cashier", "Warehouse", "Admin"]);
        AddField("Tài khoản", txtUsername);
        AddField("Họ tên", txtFullName);
        AddField("Vai trò", cboRole);
        AddField("Mật khẩu", txtPassword);
        AddField("Hướng dẫn", new Label { Text = "Chọn nhân viên rồi nhập mật khẩu mới (từ 6 ký tự) để đặt lại." }, 100);
        AddButton.Name = "btnAddUser";
        UpdateButton.Name = "btnResetPassword";
        UpdateButton.Text = "Đặt lại MK";
        DeleteButton.Name = "btnToggleLock";
        DeleteButton.Text = "Khóa";
    }

    protected override async Task<int> LoadRowsAsync(string keyword)
    {
        var users = await ApiClient.GetListAsync<UserDto>("users", keyword);
        BindRows(users);
        return users.Count;
    }

    protected override async Task AddAsync()
    {
        if (txtPassword.Text.Length < 6) { ShowError("Mật khẩu phải có ít nhất 6 ký tự."); return; }
        var data = new { username = txtUsername.Text, fullName = txtFullName.Text, password = txtPassword.Text, role = cboRole.Text };
        await SaveAsync(() => ApiClient.CreateAsync("users", data), "Đã thêm nhân viên.");
    }

    protected override async Task UpdateAsync()
    {
        if (selected is not { } user || txtPassword.Text.Length < 6)
        {
            ShowError("Chọn nhân viên và nhập mật khẩu mới từ 6 ký tự.");
            return;
        }
        if (MessageBox.Show(this, $"Đặt lại mật khẩu cho {user.Username}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            await SaveAsync(() => ApiClient.PutAsync($"users/{user.UserId}/password", new { password = txtPassword.Text }), "Đã đặt lại mật khẩu.");
    }

    protected override async Task DeleteAsync()
    {
        if (selected is not { } user) { ShowError("Chọn nhân viên."); return; }
        if (MessageBox.Show(this, $"{DeleteButton.Text} tài khoản {user.Username}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            await SaveAsync(() => ApiClient.PutAsync($"users/{user.UserId}/status", new { isActive = !user.IsActive }), "Đã đổi trạng thái.");
    }

    protected override void ShowSelectedItem(object? item)
    {
        if (item is not UserDto user) return;
        selected = user;
        txtUsername.Text = user.Username;
        txtFullName.Text = user.FullName;
        cboRole.SelectedItem = user.Role;
        txtPassword.Clear();
        DeleteButton.Text = user.IsActive ? "Khóa" : "Mở khóa";
    }

    protected override void ClearInputs()
    {
        selected = null;
        txtUsername.Clear();
        txtFullName.Clear();
        txtPassword.Clear();
        cboRole.SelectedIndex = 0;
        DeleteButton.Text = "Khóa";
    }
}
