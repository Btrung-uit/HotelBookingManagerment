using HotelBookingManagement.Business.Interfaces;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Forms;
using HotelBookingManagement.Models;
using HotelBookingManagement.UI;

namespace HotelBookingManagement.Controls;

public partial class BookingsControl : UserControl
{
    private readonly IBookingService _bookingService = new BookingService();
    private readonly TextBox _search = new() { Width = 210, PlaceholderText = "Mã đơn, tên khách, số phòng", AccessibleName = "Tìm đơn đặt phòng" };
    private readonly Button _cancel = new() { Text = "Hủy đơn", Enabled = false };
    private readonly Label _summary = new() { Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(12, 0, 12, 0), TextAlign = ContentAlignment.MiddleLeft };
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, AutoGenerateColumns = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private List<Booking> _bookings = [];

    public BookingsControl()
    {
        InitializeComponent();
        var create = new Button { Text = "+ Tạo đặt phòng" };
        var refresh = new Button { Text = "Làm mới" };
        var actions = AppToolbar.Create(create, _search, refresh, _cancel);
        AppButtonStyler.Apply(create, AppButtonVariant.Primary);
        AppButtonStyler.Apply(refresh, AppButtonVariant.Secondary);
        AppButtonStyler.Apply(_cancel, AppButtonVariant.Danger);
        DataGridViewStyler.ApplyStandardStyle(_grid);
        _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

        AddColumn(nameof(BookingRow.Id), "Mã", 52, 48, DataGridViewContentAlignment.MiddleCenter);
        AddColumn(nameof(BookingRow.Customer), "Khách hàng", 150, 136);
        AddColumn(nameof(BookingRow.Rooms), "Phòng", 82, 76);
        AddColumn(nameof(BookingRow.Status), "Trạng thái", 120, 112);
        AddColumn(nameof(BookingRow.Arrival), "Ngày nhận", 114, 108, DataGridViewContentAlignment.MiddleCenter, "dd/MM/yyyy");
        AddColumn(nameof(BookingRow.Departure), "Ngày trả", 114, 108, DataGridViewContentAlignment.MiddleCenter, "dd/MM/yyyy");
        AddColumn(nameof(BookingRow.Total), "Tổng (₫)", 100, 90, DataGridViewContentAlignment.MiddleRight, "N0");

        panelContainer.Controls.Add(_grid);
        panelContainer.Controls.Add(_summary);
        panelContainer.Controls.Add(actions);

        create.Click += (_, _) =>
        {
            using var form = new FrmBooking { StartPosition = FormStartPosition.CenterParent };
            form.ShowDialog(this);
            Reload();
        };
        refresh.Click += (_, _) => Reload();
        _search.TextChanged += (_, _) => ApplySearch();
        _grid.CurrentCellChanged += (_, _) => UpdateSelection();
        _grid.CellFormatting += (_, args) =>
        {
            if (args.RowIndex >= 0 && _grid.Columns[args.ColumnIndex].DataPropertyName == nameof(BookingRow.Status) &&
                _grid.Rows[args.RowIndex].DataBoundItem is BookingRow row)
                StatusCellStyler.ApplyBooking(args.CellStyle, row.Booking.Status, BookingStatusText.IsExpired(row.Booking.Status, row.Departure));
        };
        _cancel.Click += CancelSelected;
    }

    private void AddColumn(string property, string title, int weight, int minimumWidth,
        DataGridViewContentAlignment alignment = DataGridViewContentAlignment.MiddleLeft, string format = "")
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = property, HeaderText = title, MinimumWidth = minimumWidth, FillWeight = weight,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = alignment, Format = format, Padding = new Padding(4, 0, 4, 0) }
        });
    }

    public void Reload()
    {
        try
        {
            _bookings = _bookingService.GetAll().ToList();
            ApplySearch();
        }
        catch (Exception ex)
        {
            _bookings.Clear();
            _grid.DataSource = null;
            _cancel.Enabled = false;
            _summary.Text = $"Không thể tải danh sách đặt phòng. {ex.Message}";
        }
    }

    private void ApplySearch()
    {
        string query = _search.Text.Trim();
        bool exactId = query.StartsWith('#');
        int.TryParse(query.TrimStart('#'), out int id);
        var rows = _bookings.Select(b => new BookingRow(b))
            .Where(row => exactId ? row.Id == id : query.Length == 0 || row.Id == id
                || row.Customer.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                || row.Rooms.Contains(query, StringComparison.OrdinalIgnoreCase)
                || row.Phone.Contains(query, StringComparison.Ordinal))
            .ToList();
        _grid.DataSource = rows;
        _grid.CurrentCell = null;
        UpdateSelection();
    }

    private Booking? SelectedBooking => (_grid.CurrentRow?.DataBoundItem as BookingRow)?.Booking;

    private void UpdateSelection()
    {
        var booking = SelectedBooking;
        _cancel.Enabled = booking?.Status is "PENDING" or "CONFIRMED";
        _summary.Text = _grid.RowCount == 0 ? "Không có đơn đặt phòng phù hợp."
            : booking == null ? $"{_grid.RowCount} đơn đặt phòng"
            : $"Đơn #{booking.BookingId}  ·  {BookingStatusText.Format(booking.Status)}  ·  Tạo lúc {booking.BookingDate:dd/MM/yyyy HH:mm}\n"
                + $"Điện thoại {booking.Customer?.Phone ?? "—"}   ·   "
                + (booking.Status == "CANCELLED"
                    ? $"Đã hoàn {PaymentService.Refunded(booking):N2} ₫"
                    : $"Đã thu {PaymentService.Paid(booking):N2} ₫");
    }

    private void CancelSelected(object? sender, EventArgs e)
    {
        if (SelectedBooking is not { } booking || !_cancel.Enabled)
            return;

        try
        {
            booking = new PaymentService().Find(booking.BookingId);
        }
        catch (Exception ex)
        {
            AppNotification.ShowWarning(this, ex.Message, "Không thể tải thông tin đơn");
            Reload();
            return;
        }

        if (booking.Status is not ("PENDING" or "CONFIRMED"))
        {
            AppNotification.ShowWarning(this, "Đơn không còn đủ điều kiện hủy.");
            Reload();
            return;
        }

        decimal refund = PaymentService.Paid(booking);
        string prompt = $"Hủy đơn #{booking.BookingId} của {booking.Customer?.FullName}?"
            + $"\n\nTổng tiền đơn: {booking.TotalAmount:N2} ₫"
            + $"\nĐã thu: {refund:N2} ₫\nCần hoàn: {refund:N2} ₫"
            + "\n\nCác phòng đủ điều kiện sẽ được giải phóng.";
        if (refund > 0)
        {
            var payments = booking.Payments.Where(p => p.Status == "COMPLETED" && p.Amount > 0)
                .Select(p => $"• #{p.PaymentId}  ·  {FrmInvoice.MethodName(p.PaymentMethod)}  ·  {p.Amount:N2} ₫");
            prompt += $"\n\nGiao dịch cần hoàn:\n{string.Join("\n", payments)}"
                + "\n\nChỉ xác nhận sau khi đã hoàn đủ tiền cho khách. Thao tác sẽ ghi nhận hoàn tiền và hủy đơn trong hệ thống.";
        }
        else
            prompt += "\nĐơn chưa thu tiền, không phát sinh hoàn tiền.";

        if (!AppNotification.ConfirmDanger(this, prompt, refund > 0 ? "Xác nhận đã hoàn tiền và hủy đơn" : "Xác nhận hủy đơn"))
            return;

        try
        {
            if (_bookingService.CancelBooking(booking.BookingId, out string error, refund))
                AppNotification.ShowSuccess(this, $"Đã hủy đơn #{booking.BookingId}. Đã hoàn {refund:N2} ₫.");
            else
                AppNotification.ShowWarning(this, error, "Không thể hủy đơn");
        }
        catch (Exception ex)
        {
            AppNotification.ShowWarning(this, ex.Message, "Không thể hủy đơn");
        }

        Reload();
    }

    private sealed class BookingRow(Booking booking)
    {
        public Booking Booking { get; } = booking;
        public int Id => Booking.BookingId;
        public string Customer => Booking.Customer?.FullName ?? $"Khách #{Booking.CustomerId}";
        public string Phone => Booking.Customer?.Phone ?? "";
        public string Rooms => Booking.BookingDetails.Count == 0 ? "Chưa gán"
            : string.Join(", ", Booking.BookingDetails.Select(d => d.Room?.RoomNumber ?? d.RoomId.ToString()));
        public DateTime Arrival => Booking.CheckInDate;
        public DateTime Departure => Booking.CheckOutDate;
        public decimal Total => Booking.TotalAmount;
        public string Status => BookingStatusText.Format(Booking.Status, Booking.CheckOutDate);
    }
}
