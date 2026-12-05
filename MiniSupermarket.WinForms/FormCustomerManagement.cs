using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms;

internal sealed class FormCustomerManagement : ManagementForm
{
    private const string Resource = "customers";
    private readonly TextBox txtCustomerId = new() { Name = "txtCustomerId", ReadOnly = true, TabStop = false };
    private readonly TextBox txtCustomerName = new() { Name = "txtCustomerName" };
    private readonly TextBox txtPhoneNumber = new() { Name = "txtPhoneNumber" };
    private readonly TextBox txtAddress = new() { Name = "txtAddress" };
    private readonly TextBox txtRewardPoints = new() { Name = "txtRewardPoints", Text = "0" };
    private readonly ComboBox cboMembershipRank = new() { Name = "cboMembershipRank", DropDownStyle = ComboBoxStyle.DropDownList };

    public FormCustomerManagement()
        : base("Quản lý khách hàng", "Tìm theo tên hoặc số điện thoại", new DataGridView { Name = "dgvCustomers", AccessibleName = "Danh sách khách hàng" }, SessionManager.CurrentRole == "Admin")
    {
        Text = $"Quản lý khách hàng - {SessionManager.CurrentRole}";
        AddColumn(nameof(CustomerDto.CustomerId), "Mã", 7);
        AddColumn(nameof(CustomerDto.CustomerName), "Họ và tên", 24);
        AddColumn(nameof(CustomerDto.PhoneNumber), "Điện thoại", 17);
        AddColumn(nameof(CustomerDto.Address), "Địa chỉ", 28);
        AddColumn(nameof(CustomerDto.RewardPoints), "Điểm", 9);
        AddColumn(nameof(CustomerDto.MembershipRank), "Hạng", 15);

        cboMembershipRank.Items.AddRange(["Chuẩn", "Bạc", "Vàng", "Bạch Kim"]);
        cboMembershipRank.SelectedIndex = 0;
        AddField("Mã khách", txtCustomerId, 36);
        AddField("Họ và tên", txtCustomerName, 36);
        AddField("Điện thoại", txtPhoneNumber, 36);
        AddField("Địa chỉ", txtAddress, 36);
        AddField("Điểm tích lũy", txtRewardPoints, 36);
        AddField("Hạng thẻ", cboMembershipRank, 36);
    }

    protected override async Task<int> LoadRowsAsync(string keyword)
    {
        var items = await ApiClient.GetListAsync<CustomerDto>(Resource, keyword);
        BindRows(items);
        return items.Count;
    }

    protected override async Task AddAsync()
    {
        if (ReadInput() is { } customer)
        {
            await SaveAsync(() => ApiClient.CreateAsync(Resource, customer), "Đã thêm khách hàng.");
        }
    }

    protected override async Task UpdateAsync()
    {
        if (!int.TryParse(txtCustomerId.Text, out int id))
        {
            ShowError("Chọn khách hàng trong bảng để cập nhật.");
            return;
        }

        if (ReadInput() is { } customer)
        {
            await SaveAsync(() => ApiClient.UpdateAsync(Resource, id, customer), "Đã cập nhật khách hàng.");
        }
    }

    protected override async Task DeleteAsync()
    {
        if (!int.TryParse(txtCustomerId.Text, out int id))
        {
            ShowError("Chọn khách hàng trong bảng để xóa.");
            return;
        }

        if (ConfirmDelete("khách hàng", id))
        {
            await SaveAsync(() => ApiClient.DeleteAsync(Resource, id), "Đã xóa khách hàng.");
        }
    }

    protected override void ShowSelectedItem(object? item)
    {
        if (item is CustomerDto customer)
        {
            txtCustomerId.Text = customer.CustomerId.ToString();
            txtCustomerName.Text = customer.CustomerName;
            txtPhoneNumber.Text = customer.PhoneNumber;
            txtAddress.Text = customer.Address ?? string.Empty;
            txtRewardPoints.Text = customer.RewardPoints.ToString();
            cboMembershipRank.SelectedItem = customer.MembershipRank;
        }
    }

    protected override void ClearInputs()
    {
        txtCustomerId.Clear();
        txtCustomerName.Clear();
        txtPhoneNumber.Clear();
        txtAddress.Clear();
        txtRewardPoints.Text = "0";
        cboMembershipRank.SelectedIndex = 0;
    }

    private CustomerDto? ReadInput()
    {
        string name = txtCustomerName.Text.Trim();
        string phone = txtPhoneNumber.Text.Trim();
        string address = txtAddress.Text.Trim();

        if (name.Length is < 2 or > 100)
        {
            ShowError("Họ và tên phải từ 2 đến 100 ký tự.");
            txtCustomerName.Focus();
            return null;
        }

        if (phone.Length != 10 || phone[0] != '0' || phone.Any(character => character is < '0' or > '9'))
        {
            ShowError("Số điện thoại phải có 10 chữ số và bắt đầu bằng 0.");
            txtPhoneNumber.Focus();
            return null;
        }

        if (address.Length > 250)
        {
            ShowError("Địa chỉ không được vượt quá 250 ký tự.");
            txtAddress.Focus();
            return null;
        }

        if (!int.TryParse(txtRewardPoints.Text, out int points) || points is < 0 or > 1_000_000)
        {
            ShowError("Điểm tích lũy phải là số nguyên từ 0 đến 1.000.000.");
            txtRewardPoints.Focus();
            return null;
        }

        return new CustomerDto
        {
            CustomerName = name,
            PhoneNumber = phone,
            Address = address,
            RewardPoints = points,
            MembershipRank = cboMembershipRank.Text
        };
    }
}
