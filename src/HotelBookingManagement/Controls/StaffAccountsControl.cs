using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Forms;
using HotelBookingManagement.Models;
using HotelBookingManagement.UI;

namespace HotelBookingManagement.Controls;

internal sealed class StaffAccountsControl : UserControl
{
    private readonly StaffAccountService _service = new();
    private readonly TextBox _search = new() { Name = "txtStaffSearch", Width = 220, PlaceholderText = "Tên đăng nhập hoặc họ tên", AccessibleName = "Tìm nhân viên" };
    private readonly Button _create = new() { Name = "btnCreateStaff", Text = "+ Thêm tài khoản" };
    private readonly Button _edit = new() { Name = "btnEditStaff", Text = "Sửa" };
    private readonly Button _status = new() { Name = "btnToggleStaff", Text = "Khóa / mở" };
    private readonly Button _reset = new() { Name = "btnResetPassword", Text = "Đặt lại mật khẩu" };
    private readonly Label _summary = new() { Dock = DockStyle.Bottom, Height = 42, Padding = new Padding(12, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft };
    private readonly DataGridView _grid = new()
    {
        Name = "dgvStaffAccounts", Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private IReadOnlyList<StaffAccount> _accounts = [];
    private StaffAccount? Selected => _grid.CurrentRow?.DataBoundItem as StaffAccount;

    public event EventHandler? AccountChanged;

    public StaffAccountsControl()
    {
        Name = "StaffAccountsControl";
        Font = new Font("Segoe UI", 10F);
        var refresh = new Button { Name = "btnRefreshStaff", Text = "Làm mới" };
        AppButtonStyler.Apply(_create, AppButtonVariant.Primary);
        AppButtonStyler.Apply(_status, AppButtonVariant.Danger);
        AppButtonStyler.Apply(AppButtonVariant.Secondary, _edit, _reset, refresh);
        DataGridViewStyler.ApplyStandardStyle(_grid);
        AddColumn(nameof(StaffAccount.UserId), "Mã", 42, 48);
        AddColumn(nameof(StaffAccount.Username), "Tên đăng nhập", 100, 110);
        AddColumn(nameof(StaffAccount.FullName), "Họ và tên", 140, 140);
        AddColumn(nameof(StaffAccount.Role), "Vai trò", 90, 96);
        AddColumn(nameof(StaffAccount.IsActive), "Trạng thái", 80, 90);
        AddColumn(nameof(StaffAccount.CreatedAt), "Ngày tạo", 110, 110, "dd/MM/yyyy");
        _grid.CellFormatting += FormatCell;
        _grid.SelectionChanged += (_, _) => UpdateActions();
        _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0 && _edit.Enabled) EditSelected(); };
        _search.TextChanged += (_, _) => ApplyFilter();
        _create.Click += (_, _) => OpenEditor(null);
        _edit.Click += (_, _) => EditSelected();
        _status.Click += (_, _) => ToggleSelected();
        _reset.Click += (_, _) => ResetSelected();
        refresh.Click += (_, _) => Reload();
        Controls.Add(_grid);
        Controls.Add(_summary);
        Controls.Add(AppToolbar.Create(_search, _create, _edit, _status, _reset, refresh));
        AppFormStyler.ApplyControlDefaults(this);
        UpdateActions();
    }

    private void AddColumn(string property, string title, int weight, int minimum, string format = "") =>
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = property, HeaderText = title, FillWeight = weight, MinimumWidth = minimum,
            DefaultCellStyle = new DataGridViewCellStyle { Format = format, Padding = new Padding(4, 0, 4, 0) }
        });

    private void FormatCell(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || _grid.Columns[e.ColumnIndex].DataPropertyName != nameof(StaffAccount.IsActive) || e.Value is not bool active)
            return;
        e.Value = active ? "Hoạt động" : "Đã khóa";
        e.CellStyle.ForeColor = active ? Color.FromArgb(33, 132, 91) : Color.FromArgb(185, 56, 56);
        e.FormattingApplied = true;
    }

    public void Reload()
    {
        try
        {
            _accounts = _service.List();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            _accounts = [];
            _grid.DataSource = null;
            _summary.Text = ex.Message;
            UpdateActions();
        }
    }

    private void ApplyFilter()
    {
        string query = _search.Text.Trim();
        var rows = _accounts.Where(account => account.Username.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            account.FullName.Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToList();
        _grid.DataSource = rows;
        _summary.Text = $"Hiển thị {rows.Count} / {_accounts.Count} tài khoản nhân viên";
        UpdateActions();
    }

    private void UpdateActions()
    {
        var account = Selected;
        _edit.Enabled = _status.Enabled = _reset.Enabled = account != null;
        _status.Text = account?.IsActive == true ? "Khóa tài khoản" : "Mở tài khoản";
    }

    private void EditSelected()
    {
        if (Selected is StaffAccount account) OpenEditor(account);
    }

    private void OpenEditor(StaffAccount? account)
    {
        using var dialog = new StaffAccountDialog(_service, account);
        if (dialog.ShowDialog(this) == DialogResult.OK && !IsDisposed)
            AfterMutation(account == null ? "Đã tạo tài khoản nhân viên." : "Đã cập nhật tài khoản nhân viên.");
    }

    private void ResetSelected()
    {
        if (Selected is not StaffAccount account) return;
        using var dialog = new StaffPasswordDialog(_service, account);
        if (dialog.ShowDialog(this) == DialogResult.OK && !IsDisposed)
            AfterMutation("Đã đặt lại mật khẩu.");
    }

    private void ToggleSelected()
    {
        if (Selected is not StaffAccount account) return;
        string action = account.IsActive ? "khóa" : "mở";
        if (!AppNotification.Confirm(this, $"Bạn có muốn {action} tài khoản '{account.Username}'?", "Xác nhận trạng thái tài khoản")) return;
        try
        {
            _service.SetActive(account.UserId, !account.IsActive);
            AfterMutation($"Đã {action} tài khoản '{account.Username}'.");
        }
        catch (Exception ex)
        {
            AppNotification.ShowWarning(this, ex.Message, "Không thể cập nhật tài khoản");
            Reload();
        }
    }

    private void AfterMutation(string message)
    {
        AccountChanged?.Invoke(this, EventArgs.Empty);
        if (IsDisposed) return;
        Reload();
        AppNotification.ShowSuccess(this, message);
    }
}
