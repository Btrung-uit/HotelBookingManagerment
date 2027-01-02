using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Models;
using HotelBookingManagement.UI;

namespace HotelBookingManagement.Forms;

internal sealed class StaffAccountDialog : Form
{
    private readonly StaffAccountService _service;
    private readonly StaffAccount? _account;
    private readonly TextBox _username = new() { Name = "txtUsername", MaxLength = 50, Dock = DockStyle.Fill };
    private readonly TextBox _fullName = new() { Name = "txtFullName", MaxLength = 100, Dock = DockStyle.Fill };
    private readonly ComboBox _role = new() { Name = "cboRole", DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly CheckBox _active = new() { Name = "chkActive", Text = "Tài khoản hoạt động", AutoSize = true, Checked = true };
    private readonly TextBox _password = new() { Name = "txtPassword", UseSystemPasswordChar = true, MaxLength = 256, Dock = DockStyle.Fill };
    private readonly TextBox _confirm = new() { Name = "txtConfirmPassword", UseSystemPasswordChar = true, MaxLength = 256, Dock = DockStyle.Fill };

    public StaffAccountDialog(StaffAccountService service, StaffAccount? account = null)
    {
        _service = service;
        _account = account;
        Name = "StaffAccountDialog";
        Text = account == null ? "Thêm tài khoản nhân viên" : "Sửa tài khoản nhân viên";
        Font = new Font("Segoe UI", 10F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(530, account == null ? 330 : 265);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;

        _role.Items.AddRange(["Receptionist", "Manager"]);
        _role.SelectedItem = string.Equals(account?.Role, "Manager", StringComparison.OrdinalIgnoreCase) ? "Manager" : "Receptionist";
        _username.Text = account?.Username ?? "";
        _fullName.Text = account?.FullName ?? "";
        _active.Checked = account?.IsActive ?? true;

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16), AutoScroll = true };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        AddRow(table, "Tên đăng nhập", _username);
        AddRow(table, "Họ và tên", _fullName);
        AddRow(table, "Vai trò", _role);
        if (account == null)
        {
            AddRow(table, "Mật khẩu (8–256 ký tự)", _password);
            AddRow(table, "Nhập lại mật khẩu", _confirm);
        }
        else
        {
            AddRow(table, "Trạng thái", _active);
        }
        var save = new Button { Name = "btnSave", Text = "Lưu", AutoSize = true, MinimumSize = new Size(90, 34) };
        var cancel = new Button { Name = "btnCancel", Text = "Hủy", AutoSize = true, MinimumSize = new Size(90, 34), DialogResult = DialogResult.Cancel };
        AppButtonStyler.Apply(save, AppButtonVariant.Primary);
        AppButtonStyler.Apply(cancel, AppButtonVariant.Secondary);
        var actions = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 8, 0, 0) };
        actions.Controls.AddRange([save, cancel]);
        table.Controls.Add(actions, 0, table.RowCount++);
        table.SetColumnSpan(actions, 2);
        Controls.Add(table);
        AcceptButton = save;
        CancelButton = cancel;
        save.Click += Save;
        AppFormStyler.ApplyFormDefaults(this, centerParent: true);
    }

    private static void AddRow(TableLayoutPanel table, string label, Control input)
    {
        int row = table.RowCount++;
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        table.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        input.Margin = new Padding(3, 7, 3, 5);
        table.Controls.Add(input, 1, row);
    }

    private void Save(object? sender, EventArgs e)
    {
        try
        {
            if (_account == null)
            {
                if (_password.Text != _confirm.Text)
                    throw new ArgumentException("Mật khẩu nhập lại không khớp.");
                _service.Create(_username.Text, _fullName.Text, _role.Text, _password.Text);
            }
            else
            {
                _service.Update(_account.UserId, _username.Text, _fullName.Text, _role.Text, _active.Checked, _account);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            AppNotification.ShowWarning(this, ex.Message, "Không thể lưu tài khoản");
        }
    }
}
