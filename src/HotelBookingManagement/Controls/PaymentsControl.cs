using HotelBookingManagement.Business;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Forms;
using HotelBookingManagement.Models;
using HotelBookingManagement.UI;

namespace HotelBookingManagement.Controls;

public class PaymentsControl : UserControl
{
    private readonly PaymentService _service = new();
    private readonly TextBox _id = new() { Width = 120, PlaceholderText = "Mã đơn", AccessibleName = "Mã đơn đặt phòng" };
    private readonly Label _summary = new()
    {
        AutoSize = true, Dock = DockStyle.Top, Margin = new Padding(12, 4, 12, 4),
        Padding = new Padding(14, 12, 14, 12), TextAlign = ContentAlignment.MiddleLeft
    };
    private readonly Font _selectedSummaryFont = new("Segoe UI", 10F, FontStyle.Bold);
    private readonly NumericUpDown _amount = new()
    {
        ThousandsSeparator = true, DecimalPlaces = 2, Maximum = 9999999999999999.99m, Width = 175
    };
    private readonly ComboBox _method = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 155 };
    private readonly Button _collect = ActionButton("Thu tiền");
    private readonly Button _confirm = ActionButton("Xác nhận đặt phòng");
    private readonly Button _invoice = ActionButton("Xem hóa đơn");
    private readonly Button _history = ActionButton("Lịch sử giao dịch");
    private readonly DateTimePicker _from = DateFilter();
    private readonly DateTimePicker _to = DateFilter();
    private bool _showAllTransactions;
    private readonly Control _historyToolbar;
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowTemplate = { Height = 32 },
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ColumnHeadersHeight = 36
    };
    private Booking? _booking;

    public PaymentsControl()
    {
        Font = new Font("Segoe UI", 10);
        BackColor = Color.White;
        AutoScroll = true;
        _method.Items.AddRange(["Tiền mặt", "Chuyển khoản", "Thẻ"]);
        _method.SelectedIndex = 0;
        var search = ActionButton("Tra cứu");
        var all = ActionButton("Tất cả đơn");
        var filter = ActionButton("Lọc lịch sử");
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 4; i++)
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        DataGridViewStyler.ApplyStandardStyle(_grid);
        AppButtonStyler.Apply(_collect, AppButtonVariant.Primary);
        AppButtonStyler.Apply(AppButtonVariant.Success, _confirm);
        AppButtonStyler.Apply(AppButtonVariant.Secondary, search, all, _history, filter, _invoice);
        layout.Controls.Add(AppToolbar.Create(_id, search, all, _history, _confirm, _invoice), 0, 0);
        layout.Controls.Add(_summary, 0, 1);
        layout.Controls.Add(AppToolbar.Create(Caption("Số tiền (₫)"), _amount, _method, _collect), 0, 2);
        _historyToolbar = AppToolbar.Create(Caption("Từ"), _from, Caption("Đến"), _to, filter);
        layout.Controls.Add(_historyToolbar, 0, 3);
        // Giữ bảng ở hàng Percent để lấp đầy phần còn lại khi ẩn bộ lọc lịch sử.
        layout.Controls.Add(_grid, 0, 4);
        Controls.Add(layout);
        AppFormStyler.ApplyControlDefaults(this);

        search.Click += (_, _) => Reload();
        filter.Click += (_, _) => Reload();
        all.Click += (_, _) =>
        {
            _showAllTransactions = false;
            _id.Clear();
            _from.Checked = _to.Checked = false;
            Reload();
        };
        _history.Click += (_, _) =>
        {
            _showAllTransactions = true;
            _id.Clear();
            _from.Checked = _to.Checked = false;
            Reload();
        };
        _id.TextChanged += (_, _) => ClearSelection();
        _id.KeyDown += (_, args) =>
        {
            if (args.KeyCode != Keys.Enter) return;
            args.SuppressKeyPress = true;
            Reload();
        };
        _grid.CellDoubleClick += (_, args) =>
        {
            if (args.RowIndex < 0) return;
            string id = _grid.Rows[args.RowIndex].Cells["Booking"].Value?.ToString() ?? "";
            BeginInvoke(() =>
            {
                if (IsDisposed || !Visible) return;
                _id.Text = id;
                Reload();
            });
        };
        _grid.CellFormatting += (_, args) =>
        {
            if (args.RowIndex < 0 || args.ColumnIndex < 0 || _grid.Columns[args.ColumnIndex].DataPropertyName != "TrạngThái" ||
                args.Value is not string status)
                return;

            args.Value = StatusCellStyler.FormatPayment(args.CellStyle, status);
            args.FormattingApplied = true;
        };
        _confirm.Click += (_, _) =>
        {
            if (_booking == null) return;
            string prompt = $"Xác nhận đặt phòng cho đơn #{_booking.BookingId} của {_booking.Customer?.FullName}?";
            if (!AppNotification.Confirm(this, prompt, "Xác nhận đặt phòng"))
                return;
            try
            {
                _service.ConfirmBooking(_booking.BookingId);
            }
            catch (Exception ex)
            {
                AppNotification.ShowError(this, ex.Message, "Xác nhận đặt phòng");
            }
            Reload();
        };
        _collect.Click += Collect;
        _invoice.Click += (_, _) =>
        {
            if (_booking != null) FrmInvoice.Open(this, _booking.BookingId);
        };
        ClearSelection();
        ApplyPermissions();
    }

    internal void ApplyPermissions()
    {
        _history.Visible = UserSession.IsManager;
        if (!UserSession.IsManager && _showAllTransactions)
        {
            _showAllTransactions = false;
            _id.Clear();
            _grid.DataSource = null;
            ClearSelection();
            if (Visible) Reload();
        }
    }

    private static Label Caption(string text) => new() { Text = text, AutoSize = true, Padding = new Padding(0, 5, 0, 0) };

    private static Button ActionButton(string text) => new()
    {
        Text = text, AutoSize = true, FlatStyle = FlatStyle.Flat, Padding = new Padding(7, 1, 7, 1),
        BackColor = Color.FromArgb(8, 126, 139), ForeColor = Color.White, Cursor = Cursors.Hand
    };

    private static DateTimePicker DateFilter() => new()
    {
        ShowCheckBox = true, Checked = false, Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd/MM/yyyy", Width = 145
    };

    private void ClearSelection()
    {
        _confirm.Visible = false;
        _booking = null;
        _amount.Value = 0;
        _collect.Enabled = _invoice.Enabled = _amount.Enabled = _method.Enabled = false;
        _summary.Text = "Nhập mã đơn hoặc nhấp đúp vào một dòng để xem chi tiết thanh toán.";
        _summary.BackColor = AppFormStyler.BackgroundColor;
        _summary.ForeColor = AppFormStyler.TextSecondaryColor;
        _summary.Font = Font;
    }

    public void Reload()
    {
        ClearSelection();
        _grid.DataSource = null;
        _grid.Columns.Clear();
        try
        {
            bool showHistory = _showAllTransactions || !string.IsNullOrWhiteSpace(_id.Text);
            _historyToolbar.Visible = showHistory;
            if (!showHistory)
            {
                LoadBookingList();
                return;
            }

            if (!string.IsNullOrWhiteSpace(_id.Text))
            {
                if (!int.TryParse(_id.Text.Trim().TrimStart('#'), out int id) || id <= 0)
                    throw new InvalidOperationException("Mã đơn phải là số nguyên dương.");
                _booking = _service.Find(id);
                decimal paid = PaymentService.Paid(_booking);
                decimal balance = _booking.TotalAmount - paid;
                string status = balance < 0 ? "Thu dư" : balance == 0 ? "Đã thanh toán" :
                    paid > 0 ? "Thanh toán một phần" : "Chưa thanh toán";
                string bookingStatus = BookingStatusText.Format(_booking.Status);
                _summary.Text = $"#{id}   ·   {_booking.Customer?.FullName}   ·   {bookingStatus}";
                _summary.Text += _booking.Status == "CANCELLED"
                    ? $"\nĐã hoàn  {PaymentService.Refunded(_booking):N2} ₫"
                    : $"   ·   {status}\nTổng  {_booking.TotalAmount:N2} ₫     Đã thu  {paid:N2} ₫     Còn lại  {balance:N2} ₫";
                _summary.BackColor = ColorTranslator.FromHtml("#DDF3F3");
                _summary.ForeColor = ColorTranslator.FromHtml("#075D66");
                _summary.Font = _selectedSummaryFont;
                _confirm.Visible = _booking.Status == "PENDING";
                _invoice.Enabled = _booking.Status == "COMPLETED";
                _collect.Enabled = _amount.Enabled = _method.Enabled =
                    balance > 0 && _booking.Status is "CHECKED_IN" or "CONFIRMED";
                if (_booking.Payments.Count == 0)
                    _summary.Text += "\nChưa có giao dịch thanh toán.";
            }
            else
                _summary.Text = "Lịch sử giao dịch thanh toán — nhấp đúp vào một dòng để xem đơn.";

            var rows = _service.History(_booking, _from.Checked ? _from.Value : null,
                _to.Checked ? _to.Value : null);
            _grid.DataSource = rows.Select(p => new
            {
                Mã = p.PaymentId, Booking = p.BookingId, Ngày = p.PaymentDate,
                Tiền = p.Amount, HìnhThức = FrmInvoice.MethodName(p.PaymentMethod), TrạngThái = p.Status
            }).ToList();
            _grid.Columns["Ngày"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            _grid.Columns["Ngày"]!.HeaderText = "Ngày thanh toán";
            _grid.Columns["Booking"]!.HeaderText = "Mã đơn";
            _grid.Columns["Ngày"]!.FillWeight = 190;
            _grid.Columns["Tiền"]!.DefaultCellStyle.Format = "N2";
            _grid.Columns["Tiền"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            _grid.Columns["Tiền"]!.HeaderText = "Số tiền (₫)";
            _grid.Columns["Tiền"]!.FillWeight = 150;
            _grid.Columns["HìnhThức"]!.HeaderText = "Hình thức";
            _grid.Columns["TrạngThái"]!.HeaderText = "Trạng thái";
        }
        catch (Exception ex)
        {
            ClearSelection();
            _summary.Text = ex.Message;
        }
    }

    private void LoadBookingList()
    {
        var rows = _service.GetBookings().Select(booking =>
        {
            decimal paid = PaymentService.Paid(booking);
            decimal refunded = PaymentService.Refunded(booking);
            decimal balance = booking.TotalAmount - paid;
            bool cancelled = booking.Status == "CANCELLED";
            return new
            {
                Booking = booking.BookingId,
                KháchHàng = booking.Customer?.FullName ?? "—",
                TrạngTháiĐơn = BookingStatusText.Format(booking.Status, booking.CheckOutDate),
                TổngTiền = booking.TotalAmount,
                ĐãThu = paid,
                CònLại = cancelled ? 0m : balance,
                ĐãHoàn = refunded,
                TrạngThái = cancelled ? (refunded > 0 ? "REFUNDED" : "CLOSED_UNPAID")
                    : balance < 0 ? "OVERPAID" : balance == 0 ? "PAID"
                    : paid > 0 ? "PARTIALLY_PAID" : "UNPAID"
            };
        }).ToList();

        _grid.DataSource = rows;
        _grid.Columns["Booking"]!.HeaderText = "Mã đơn";
        _grid.Columns["Booking"]!.FillWeight = 60;
        _grid.Columns["KháchHàng"]!.HeaderText = "Khách hàng";
        _grid.Columns["KháchHàng"]!.FillWeight = 150;
        _grid.Columns["TrạngTháiĐơn"]!.HeaderText = "Trạng thái đơn";
        _grid.Columns["TrạngThái"]!.HeaderText = "Thanh toán";
        _grid.Columns["TrạngThái"]!.FillWeight = 130;
        FormatMoneyColumn("TổngTiền", "Tổng tiền (₫)");
        FormatMoneyColumn("ĐãThu", "Đã thu (₫)");
        FormatMoneyColumn("CònLại", "Còn lại (₫)");
        FormatMoneyColumn("ĐãHoàn", "Đã hoàn (₫)");
        _grid.CurrentCell = null;
        _summary.Text = $"{rows.Count} đơn — nhấp đúp vào một đơn để xác nhận hoặc thanh toán.";
    }

    private void FormatMoneyColumn(string name, string title)
    {
        var column = _grid.Columns[name]!;
        column.HeaderText = title;
        column.DefaultCellStyle.Format = "N2";
        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private void Collect(object? sender, EventArgs args)
    {
        if (_booking == null) return;
        string method = _method.SelectedIndex switch { 0 => "CASH", 1 => "BANK_TRANSFER", _ => "CREDIT_CARD" };
        try
        {
            PaymentService.Validate(_amount.Value, _booking.TotalAmount - PaymentService.Paid(_booking), method);
            string prompt = $"Xác nhận thu {_amount.Value:N2} ₫ bằng {_method.Text} cho đơn #{_booking.BookingId}?";
            if (!AppNotification.Confirm(this, prompt, "Xác nhận thu tiền")) return;
            using (AppButtonStyler.BeginLoading(_collect, "Đang xử lý..."))
            {
                int id = _service.Collect(_booking, _amount.Value, method);
                AppNotification.ShowSuccess(this, $"Đã ghi nhận giao dịch #{id}.");
            }
            _from.Checked = _to.Checked = false;
        }
        catch (Exception ex)
        {
            AppNotification.ShowWarning(this, $"{ex.Message}\nVui lòng kiểm tra lại số tiền và phương thức thanh toán.", "Thu tiền thất bại");
        }
        Reload();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            _selectedSummaryFont.Dispose();
    }
}
