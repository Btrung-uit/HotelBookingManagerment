using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Forms;
using HotelBookingManagement.Models;
using HotelBookingManagement.UI;

namespace HotelBookingManagement.Controls;

public partial class CheckInOutControl : UserControl
{
    private readonly CheckInService _service = new();
    private readonly TextBox _search = new() { Width = 156, PlaceholderText = "Tên, mã đơn, phòng…", AccessibleName = "Tìm đơn lễ tân" };
    private readonly ComboBox _filter = new() { Width = 118, DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Lọc đơn lễ tân" };
    private readonly Button _checkIn = new() { Text = "Nhận phòng", Enabled = false };
    private readonly Button _checkOut = new() { Text = "Trả phòng", Enabled = false };
    private readonly Label _summary = new()
    {
        Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(12, 0, 12, 0), TextAlign = ContentAlignment.MiddleLeft
    };
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, AutoGenerateColumns = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private List<Booking> _bookings = [];
    private bool _resettingFilter;
    private bool _stayDialogPending;
    private bool _selectionUpdatePending;
    private bool _filterUpdatePending;
    private string? _loadError;

    public CheckInOutControl()
    {
        InitializeComponent();
        _filter.Items.AddRange(["Tất cả", "Chờ nhận", "Đang lưu trú", "Quá hạn nhận"]);
        _filter.SelectedIndex = 0;
        var refresh = new Button { Text = "Tải lại" };
        var toolbar = AppToolbar.Create(_search, _filter, refresh, _checkIn, _checkOut);
        _checkIn.AutoSize = false;
        _checkIn.Size = new Size(132, 34);
        AppButtonStyler.Apply(AppButtonVariant.Secondary, refresh, _checkIn, _checkOut);
        DataGridViewStyler.ApplyStandardStyle(_grid);
        _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

        _grid.Columns.AddRange(
            Column(nameof(FrontDeskRow.Id), "Mã", 52, 48, DataGridViewContentAlignment.MiddleCenter),
            Column(nameof(FrontDeskRow.Customer), "Khách hàng", 150, 136),
            Column(nameof(FrontDeskRow.Rooms), "Phòng", 82, 76),
            Column(nameof(FrontDeskRow.Status), "Trạng thái", 120, 112),
            Column(nameof(FrontDeskRow.Arrival), "Ngày nhận", 114, 108, DataGridViewContentAlignment.MiddleCenter, "dd/MM/yyyy"),
            Column(nameof(FrontDeskRow.Departure), "Ngày trả", 114, 108, DataGridViewContentAlignment.MiddleCenter, "dd/MM/yyyy"));

        panelContainer.Controls.Add(_grid);
        panelContainer.Controls.Add(_summary);
        panelContainer.Controls.Add(toolbar);

        _search.TextChanged += (_, _) => QueueFilterUpdate();
        _filter.SelectedIndexChanged += (_, _) =>
        {
            if (!_resettingFilter)
                QueueFilterUpdate();
        };
        refresh.Click += (_, _) => Reload();
        _checkIn.Click += (_, _) =>
        {
            if (SelectedRow is { IsWaiting: true } row)
                QueueStayDialog(row.Id);
        };
        _checkOut.Click += (_, _) =>
        {
            if (SelectedRow is { Booking.Status: "CHECKED_IN" } row)
                QueueStayDialog(row.Id);
        };
        _grid.CurrentCellChanged += (_, _) => QueueSelectionUpdate();
        _grid.CellFormatting += (_, args) =>
        {
            if (args.RowIndex >= 0 && _grid.Columns[args.ColumnIndex].DataPropertyName == nameof(FrontDeskRow.Status) &&
                _grid.Rows[args.RowIndex].DataBoundItem is FrontDeskRow row)
                StatusCellStyler.ApplyBooking(args.CellStyle, row.Booking.Status, row.IsExpired);
        };
        _grid.CellDoubleClick += (_, args) =>
        {
            if (args.RowIndex >= 0 && _grid.Rows[args.RowIndex].DataBoundItem is FrontDeskRow row)
                QueueStayDialog(row.Id);
        };
    }

    private static DataGridViewTextBoxColumn Column(string property, string title, int weight, int minimumWidth,
        DataGridViewContentAlignment alignment = DataGridViewContentAlignment.MiddleLeft, string format = "") => new()
        {
            DataPropertyName = property, HeaderText = title, FillWeight = weight, MinimumWidth = minimumWidth,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = alignment, Format = format, Padding = new Padding(4, 0, 4, 0) }
        };

    public void Reload()
    {
        BeginInvoke(() =>
        {
            if (!IsDisposed && Visible)
                Reload(null);
        });
    }

    private void Reload(int? selectedId)
    {
        try
        {
            _bookings = _service.GetActiveBookingsForFrontDesk(null, "ALL");
            _loadError = null;
        }
        catch (Exception ex)
        {
            _bookings.Clear();
            _loadError = $"Không thể tải danh sách lễ tân. {ex.Message}";
            ApplyFilters(null);
            return;
        }
        ApplyFilters(selectedId);
    }

    private void QueueFilterUpdate()
    {
        if (_filterUpdatePending || !IsHandleCreated)
            return;

        _filterUpdatePending = true;
        BeginInvoke(() =>
        {
            _filterUpdatePending = false;
            if (!IsDisposed && Visible)
                ApplyFilters();
        });
    }

    private void ApplyFilters(int? selectedId = null)
    {
        string query = _search.Text.Trim();
        bool exactId = query.StartsWith('#');
        int.TryParse(query.TrimStart('#'), out int id);
        var rows = _bookings.Select(b => new FrontDeskRow(b))
            .Where(row => _filter.SelectedIndex switch
            {
                1 => row.IsWaiting && !row.IsExpired,
                2 => row.Booking.Status == "CHECKED_IN",
                3 => row.IsExpired,
                _ => true
            })
            .Where(row => exactId ? row.Id == id : query.Length == 0 || row.Id == id
                || row.Customer.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                || row.Phone.Contains(query, StringComparison.Ordinal)
                || row.Rooms.Contains(query, StringComparison.OrdinalIgnoreCase)
                || (row.Booking.Customer?.IdentityNumber?.Contains(query, StringComparison.Ordinal) ?? false))
            .ToList();
        _grid.DataSource = rows;
        int index = rows.FindIndex(row => row.Id == selectedId);
        _grid.CurrentCell = index >= 0 ? _grid.Rows[index].Cells[0] : null;
        QueueSelectionUpdate();
    }

    private FrontDeskRow? SelectedRow => _grid.CurrentRow?.DataBoundItem as FrontDeskRow;

    private void QueueSelectionUpdate()
    {
        if (_selectionUpdatePending || !IsHandleCreated)
            return;

        _selectionUpdatePending = true;
        BeginInvoke(() =>
        {
            _selectionUpdatePending = false;
            if (!IsDisposed && Visible)
                UpdateSelection();
        });
    }

    private void UpdateSelection()
    {
        var row = SelectedRow;
        _checkIn.Enabled = row?.IsWaiting == true;
        _checkOut.Enabled = row?.Booking.Status == "CHECKED_IN";

        bool outsideStay = row?.IsWaiting == true && (row.IsExpired || row.Arrival.Date > DateTime.Today);
        _checkIn.Text = outsideStay ? "Xem lịch nhận" : "Nhận phòng";
        AppButtonStyler.Apply(_checkIn, _checkIn.Enabled && !outsideStay ? AppButtonVariant.Primary : AppButtonVariant.Secondary);
        AppButtonStyler.Apply(_checkOut, _checkOut.Enabled ? AppButtonVariant.Primary : AppButtonVariant.Secondary);

        _summary.Text = _loadError ?? (row switch
        {
            { IsExpired: true } => $"Đơn #{row.Id} đã quá hạn nhận. Nếu khách đến hôm nay, hãy tạo đơn mới trong Đặt phòng.",
            { IsWaiting: true } when outsideStay => $"Đơn #{row.Id} nhận phòng từ {row.Arrival:dd/MM/yyyy}.",
            { IsWaiting: true } => $"Đơn #{row.Id} có thể trả phòng sau khi xác nhận đã nhận phòng.",
            not null => $"Đơn #{row.Id} đang lưu trú. Chọn Trả phòng để kiểm tra thanh toán.",
            _ when _grid.RowCount == 0 => "Không có đơn phù hợp.",
            _ => $"{_grid.RowCount} đơn  ·  Chọn một đơn để xem thao tác khả dụng."
        });
    }

    private void QueueStayDialog(int bookingId)
    {
        if (_stayDialogPending)
            return;

        _stayDialogPending = true;
        // Cả nút bấm lẫn nhấp đúp có thể được gọi trong khi lưới đang đổi ô hiện tại.
        BeginInvoke(() =>
        {
            bool completed = false;
            try
            {
                if (IsDisposed || !Visible || SelectedRow is not { } row || row.Id != bookingId)
                    return;

                if (row.IsWaiting)
                {
                    using var form = new FrmCheckIn(bookingId);
                    completed = form.ShowDialog(FindForm()) == DialogResult.OK || form.CheckInSucceeded;
                }
                else if (row.Booking.Status == "CHECKED_IN")
                {
                    using var form = new FrmCheckOut(bookingId);
                    completed = form.ShowDialog(FindForm()) == DialogResult.OK || form.CheckOutSucceeded;
                }
                if (completed)
                    QueueStayRefresh(bookingId, row.IsWaiting);
            }
            finally
            {
                if (!completed)
                    _stayDialogPending = false;
            }
        });
    }

    private void QueueStayRefresh(int bookingId, bool checkedIn)
    {
        // Để cửa sổ chính khôi phục focus sau khi hộp thoại đã đóng rồi mới thay dữ liệu.
        BeginInvoke(() =>
        {
            try
            {
                if (IsDisposed || !Visible)
                    return;

                if (checkedIn && _filter.SelectedIndex is 1 or 3)
                {
                    _resettingFilter = true;
                    _filter.SelectedIndex = 0;
                    _resettingFilter = false;
                }

                Reload(checkedIn ? bookingId : null);
                if (checkedIn)
                    AppNotification.ShowSuccess(this, $"Đã nhận phòng cho đơn #{bookingId}.");
            }
            finally
            {
                _stayDialogPending = false;
            }
        });
    }

    private sealed class FrontDeskRow(Booking booking)
    {
        public Booking Booking { get; } = booking;
        public int Id => Booking.BookingId;
        public string Customer => Booking.Customer?.FullName ?? $"Khách #{Booking.CustomerId}";
        public string Phone => Booking.Customer?.Phone ?? "";
        public string Rooms => Booking.BookingDetails.Count == 0 ? "Chưa gán"
            : string.Join(", ", Booking.BookingDetails.Select(d => d.Room?.RoomNumber ?? d.RoomId.ToString()));
        public DateTime Arrival => Booking.CheckInDate;
        public DateTime Departure => Booking.CheckOutDate;
        public string Status => BookingStatusText.Format(Booking.Status, Departure);
        public bool IsWaiting => Booking.Status is "PENDING" or "CONFIRMED";
        public bool IsExpired => BookingStatusText.IsExpired(Booking.Status, Departure);
    }
}
