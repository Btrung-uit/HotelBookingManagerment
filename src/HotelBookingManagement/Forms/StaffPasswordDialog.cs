using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Models;
using HotelBookingManagement.UI;

namespace HotelBookingManagement.Forms;

internal sealed class StaffPasswordDialog : Form
{
    private readonly StaffAccountService _service;
    private readonly StaffAccount? _target;
    private readonly TextBox _current = PasswordBox("txtCurrentPassword");
    private readonly TextBox _password = PasswordBox("txtNewPassword");
    private readonly TextBox _confirm = PasswordBox("txtConfirmPassword");

    public StaffPasswordDialog(StaffAccountService service, StaffAccount? target = null)
    {
        _service = service;
        _target = target;
        _current.MaxLength = 32767;
        Name = "StaffPasswordDialog";
        Text = target == null ? "Đổi mật khẩu" : $"Đặt lại mật khẩu: {target.Username}";
        Font = new Font("Segoe UI", 10F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(520, target == null ? 235 : 195);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16) };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        if (target == null) AddRow(table, "Mật khẩu hiện tại", _current);
        AddRow(table, "Mật khẩu mới (8–256 ký tự)", _password);
        AddRow(table, "Nhập lại mật khẩu mới", _confirm);
        var save = new Button { Name = "btnSave", Text = "Xác nhận", AutoSize = true, MinimumSize = new Size(100, 34) };
        var cancel = new Button { Name = "btnCancel", Text = "Hủy", AutoSize = true, MinimumSize = new Size(90, 34), DialogResult = DialogResult.Cancel };
        AppButtonStyler.Apply(save, AppButtonVariant.Primary);
        AppButtonStyler.Apply(cancel, AppButtonVariant.Secondary);
        var actions = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, AutoSize = true };
        actions.Controls.AddRange([save, cancel]);
        table.Controls.Add(actions, 0, table.RowCount++);
        table.SetColumnSpan(actions, 2);
        Controls.Add(table);
        AcceptButton = save;
        CancelButton = cancel;
        save.Click += Save;
        AppFormStyler.ApplyFormDefaults(this, centerParent: true);
    }

    private static TextBox PasswordBox(string name) => new() { Name = name, Dock = DockStyle.Fill, UseSystemPasswordChar = true, MaxLength = 256 };

    private static void AddRow(TableLayoutPanel table, string caption, TextBox input)
    {
        int row = table.RowCount++;
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        table.Controls.Add(new Label { Text = caption, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, row);
        input.Margin = new Padding(3, 7, 3, 5);
        table.Controls.Add(input, 1, row);
    }

    private void Save(object? sender, EventArgs e)
    {
        try
        {
            if (_password.Text != _confirm.Text)
                throw new ArgumentException("Mật khẩu nhập lại không khớp.");
            if (_target == null)
                _service.ChangePassword(_current.Text, _password.Text);
            else
                _service.ResetPassword(_target.UserId, _password.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            AppNotification.ShowWarning(this, ex.Message, "Không thể cập nhật mật khẩu");
        }
    }
}
