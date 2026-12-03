using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Models;
using Font = System.Drawing.Font;

namespace HotelBookingManagement.Forms
{
    public partial class FrmCheckIn : Form
    {
        private readonly CheckInService _checkInService;
        private readonly int? _initialBookingId;
        private Booking? _currentBooking;
        private bool _isBindingDropdown;

        public bool CheckInSucceeded { get; private set; }

        public FrmCheckIn(int? bookingId = null)
        {
            InitializeComponent();
            _checkInService = new CheckInService();
            _initialBookingId = bookingId;

            StyleGrid();
            WireEvents();
        }

        private void StyleGrid()
        {
            dgvRooms.EnableHeadersVisualStyles = false;
            dgvRooms.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#EAF0F4");
            dgvRooms.ColumnHeadersDefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#263B4A");
            dgvRooms.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dgvRooms.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvRooms.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DDF3F3");
            dgvRooms.DefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#172B3A");
            dgvRooms.RowTemplate.Height = 36;
        }

        private void WireEvents()
        {
            Load += FrmCheckIn_Load;
            btnSearch.Click += (s, e) => ExecuteSearch();
            txtSearchKeyword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ExecuteSearch();
                }
            };
            cmbMatchingBookings.SelectedIndexChanged += CmbMatchingBookings_SelectedIndexChanged;
            dtpActualCheckIn.ValueChanged += (s, e) => ValidateCurrentSelection();
            btnConfirmCheckIn.Click += BtnConfirmCheckIn_Click;
            btnCancel.Click += (s, e) => Close();
        }

        private void FrmCheckIn_Load(object? sender, EventArgs e)
        {
            dtpActualCheckIn.Value = DateTime.Now;
            SetConfirmButtonEnabled(false);

            if (_initialBookingId.HasValue && _initialBookingId.Value > 0)
            {
                txtSearchKeyword.Text = _initialBookingId.Value.ToString();
                LoadSpecificBooking(_initialBookingId.Value);
            }
            else
            {
                ExecuteSearch(showEmptyAlert: false);
            }
        }

        // [TASK CI02] Tìm booking theo từ khóa hoặc mã đơn
        private void ExecuteSearch(bool showEmptyAlert = true)
        {
            try
            {
                string kw = txtSearchKeyword.Text.Trim();
                var matches = _checkInService.SearchBookingsForCheckIn(kw);

                // Nếu người dùng nhập đúng 1 BookingId cụ thể (kể cả đã check-in/hủy), tải trực tiếp để hiển thị lý do validate
                string idCandidate = kw.TrimStart('#');
                if (idCandidate.StartsWith("BK", StringComparison.OrdinalIgnoreCase))
                {
                    idCandidate = idCandidate.Substring(2);
                }
                if (matches.Count == 0 && int.TryParse(idCandidate, out int exactId) && exactId > 0)
                {
                    LoadSpecificBooking(exactId);
                    return;
                }

                BindMatchingDropdown(matches);

                if (matches.Count == 0)
                {
                    ClearBookingDisplay();
                    if (showEmptyAlert)
                    {
                        MessageBox.Show("Không tìm thấy đơn đặt phòng chờ nhận phòng nào khớp từ khóa!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    return;
                }

                DisplayBooking(matches[0]);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm đơn đặt phòng: {ex.Message}",
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSpecificBooking(int bookingId)
        {
            try
            {
                var booking = _checkInService.GetBookingForCheckIn(bookingId);
                BindMatchingDropdown(new List<Booking> { booking });
                DisplayBooking(booking);
            }
            catch (Exception ex)
            {
                ClearBookingDisplay();
                SetValidationBanner(false, ex.Message);
            }
        }

        private void BindMatchingDropdown(List<Booking> bookings)
        {
            _isBindingDropdown = true;
            try
            {
                var items = bookings.Select(b => new BookingComboItem(
                    b.BookingId,
                    $"#{b.BookingId} - {b.Customer?.FullName ?? "Khách"} ({b.CheckInDate:dd/MM} → {b.CheckOutDate:dd/MM})"
                )).ToList();

                cmbMatchingBookings.DataSource = items;
                cmbMatchingBookings.DisplayMember = nameof(BookingComboItem.DisplayText);
                cmbMatchingBookings.ValueMember = nameof(BookingComboItem.BookingId);
                if (items.Count > 0)
                {
                    cmbMatchingBookings.SelectedIndex = 0;
                }
            }
            finally
            {
                _isBindingDropdown = false;
            }
        }

        private void CmbMatchingBookings_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isBindingDropdown || cmbMatchingBookings.SelectedItem is not BookingComboItem item)
                return;

            LoadSpecificBooking(item.BookingId);
        }

        private void DisplayBooking(Booking booking)
        {
            _currentBooking = booking;

            lblBookingCodeValue.Text = $"#{booking.BookingId}";
            ApplyBookingStatusBadge(booking.Status);

            lblCustomerValue.Text = booking.Customer?.FullName ?? $"Khách hàng #{booking.CustomerId}";
            string phone = string.IsNullOrWhiteSpace(booking.Customer?.Phone) ? "Chưa có" : booking.Customer!.Phone;
            string cccd = string.IsNullOrWhiteSpace(booking.Customer?.IdentityNumber) ? "Chưa có" : booking.Customer!.IdentityNumber;
            lblPhoneCccdValue.Text = $"{phone}  |  CCCD: {cccd}";

            int nights = Math.Max(1, (booking.CheckOutDate.Date - booking.CheckInDate.Date).Days);
            lblPlannedDatesValue.Text = $"{booking.CheckInDate:dd/MM/yyyy} → {booking.CheckOutDate:dd/MM/yyyy} ({nights} đêm)";

            decimal paid = _checkInService.GetTotalPaid(booking.BookingId);
            lblPaymentValue.Text = $"{booking.TotalAmount:N0} ₫  /  Đã cọc: {paid:N0} ₫";

            var details = booking.BookingDetails ?? new List<BookingDetail>();
            var roomRows = details.Select(d => new
            {
                RoomNumber = d.Room?.RoomNumber ?? $"#{d.RoomId}",
                RoomType = d.Room?.RoomType?.Name ?? "Tiêu chuẩn",
                Floor = d.Room != null ? $"Tầng {d.Room.Floor}" : "---",
                RoomStatusText = FormatRoomStatusVietnamese(d.Room?.Status),
                PricePerNight = d.PricePerNight,
                Subtotal = d.Subtotal
            }).ToList();

            dgvRooms.DataSource = roomRows;

            if (dgvRooms.Columns["RoomNumber"] != null) dgvRooms.Columns["RoomNumber"]!.HeaderText = "Số phòng";
            if (dgvRooms.Columns["RoomType"] != null) dgvRooms.Columns["RoomType"]!.HeaderText = "Loại phòng";
            if (dgvRooms.Columns["Floor"] != null) dgvRooms.Columns["Floor"]!.HeaderText = "Vị trí";
            if (dgvRooms.Columns["RoomStatusText"] != null) dgvRooms.Columns["RoomStatusText"]!.HeaderText = "Trạng thái phòng";
            if (dgvRooms.Columns["PricePerNight"] != null)
            {
                dgvRooms.Columns["PricePerNight"]!.HeaderText = "Đơn giá / đêm";
                dgvRooms.Columns["PricePerNight"]!.DefaultCellStyle.Format = "N0";
                dgvRooms.Columns["PricePerNight"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvRooms.Columns["Subtotal"] != null)
            {
                dgvRooms.Columns["Subtotal"]!.HeaderText = "Thành tiền";
                dgvRooms.Columns["Subtotal"]!.DefaultCellStyle.Format = "N0";
                dgvRooms.Columns["Subtotal"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            ValidateCurrentSelection();
        }

        // [TASK CI03] Kiểm tra điều kiện check-in và cập nhật banner thông báo
        private void ValidateCurrentSelection()
        {
            if (_currentBooking == null)
            {
                SetConfirmButtonEnabled(false);
                return;
            }

            bool isValid = _checkInService.ValidateBookingForCheckIn(_currentBooking, dtpActualCheckIn.Value, out string errorMsg);
            if (isValid)
            {
                SetValidationBanner(true, $"Đơn #{_currentBooking.BookingId} đủ điều kiện nhận phòng ({_currentBooking.BookingDetails.Count} phòng sẵn sàng).");
                SetConfirmButtonEnabled(true);
            }
            else
            {
                SetValidationBanner(false, errorMsg);
                SetConfirmButtonEnabled(false);
            }
        }

        // [TASK CI04] Xác nhận nhận phòng và cập nhật Booking + Room status
        private void BtnConfirmCheckIn_Click(object? sender, EventArgs e)
        {
            if (_currentBooking == null)
                return;

            string roomList = string.Join(", ", _currentBooking.BookingDetails.Select(d => d.Room?.RoomNumber ?? d.RoomId.ToString()));
            var confirm = MessageBox.Show(
                $"Xác nhận nhận phòng cho đơn #{_currentBooking.BookingId}?\n" +
                $"• Khách hàng: {_currentBooking.Customer?.FullName}\n" +
                $"• Phòng bàn giao: {roomList}\n" +
                $"• Giờ nhận phòng: {dtpActualCheckIn.Value:dd/MM/yyyy HH:mm}\n\n" +
                "Trạng thái các phòng trên sẽ chuyển sang Đang sử dụng (OCCUPIED).",
                "Xác nhận nhận phòng (Check-in)",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                bool success = _checkInService.ProcessCheckIn(_currentBooking.BookingId, dtpActualCheckIn.Value);
                if (success)
                {
                    CheckInSucceeded = true;
                    MessageBox.Show(
                        $"Nhận phòng thành công cho đơn #{_currentBooking.BookingId}!\nCác phòng [{roomList}] đã chuyển sang trạng thái Đang sử dụng.",
                        "Check-in thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể hoàn tất nhận phòng:\n{ex.Message}",
                    "Lỗi nhận phòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadSpecificBooking(_currentBooking.BookingId);
            }
        }

        private void ClearBookingDisplay()
        {
            _currentBooking = null;
            lblBookingCodeValue.Text = "---";
            lblStatusBadge.Text = "Chưa chọn";
            lblStatusBadge.BackColor = ColorTranslator.FromHtml("#EDF1F4");
            lblStatusBadge.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblCustomerValue.Text = "---";
            lblPhoneCccdValue.Text = "---";
            lblPlannedDatesValue.Text = "---";
            lblPaymentValue.Text = "0 ₫ / 0 ₫";
            dgvRooms.DataSource = null;
            SetConfirmButtonEnabled(false);
        }

        private void SetValidationBanner(bool isValid, string message)
        {
            if (isValid)
            {
                pnlValidation.BackColor = ColorTranslator.FromHtml("#E5F5EC");
                lblValidationMessage.ForeColor = ColorTranslator.FromHtml("#21845B");
                lblValidationMessage.Text = "✓ " + message;
            }
            else
            {
                pnlValidation.BackColor = ColorTranslator.FromHtml("#FCE9E9");
                lblValidationMessage.ForeColor = ColorTranslator.FromHtml("#B93838");
                lblValidationMessage.Text = "! " + message;
            }
        }

        private void SetConfirmButtonEnabled(bool enabled)
        {
            btnConfirmCheckIn.Enabled = enabled;
            if (enabled)
            {
                btnConfirmCheckIn.BackColor = ColorTranslator.FromHtml("#087E8B");
                btnConfirmCheckIn.ForeColor = Color.White;
            }
            else
            {
                btnConfirmCheckIn.BackColor = ColorTranslator.FromHtml("#E7ECEF");
                btnConfirmCheckIn.ForeColor = ColorTranslator.FromHtml("#91A0AA");
            }
        }

        private void ApplyBookingStatusBadge(string? status)
        {
            string s = status?.Trim().ToUpperInvariant() ?? string.Empty;
            switch (s)
            {
                case "PENDING":
                    lblStatusBadge.Text = "● Chờ xác nhận";
                    lblStatusBadge.BackColor = ColorTranslator.FromHtml("#FFF3D8");
                    lblStatusBadge.ForeColor = ColorTranslator.FromHtml("#A86608");
                    break;
                case "CONFIRMED":
                    lblStatusBadge.Text = "● Đã xác nhận";
                    lblStatusBadge.BackColor = ColorTranslator.FromHtml("#E8F1FC");
                    lblStatusBadge.ForeColor = ColorTranslator.FromHtml("#2864A5");
                    break;
                case "CHECKED_IN":
                    lblStatusBadge.Text = "● Đã nhận phòng";
                    lblStatusBadge.BackColor = ColorTranslator.FromHtml("#E5F5EC");
                    lblStatusBadge.ForeColor = ColorTranslator.FromHtml("#21845B");
                    break;
                case "COMPLETED":
                    lblStatusBadge.Text = "● Đã trả phòng";
                    lblStatusBadge.BackColor = ColorTranslator.FromHtml("#EDF1F4");
                    lblStatusBadge.ForeColor = ColorTranslator.FromHtml("#5B6B78");
                    break;
                case "CANCELLED":
                    lblStatusBadge.Text = "● Đã hủy";
                    lblStatusBadge.BackColor = ColorTranslator.FromHtml("#FCE9E9");
                    lblStatusBadge.ForeColor = ColorTranslator.FromHtml("#B93838");
                    break;
                default:
                    lblStatusBadge.Text = s;
                    lblStatusBadge.BackColor = ColorTranslator.FromHtml("#EDF1F4");
                    lblStatusBadge.ForeColor = ColorTranslator.FromHtml("#5B6B78");
                    break;
            }
        }

        private static string FormatRoomStatusVietnamese(string? status)
        {
            return (status?.Trim().ToUpperInvariant()) switch
            {
                "AVAILABLE" => "● Phòng trống",
                "RESERVED" => "● Đã đặt",
                "OCCUPIED" => "● Đang sử dụng",
                "CLEANING" => "● Đang dọn",
                "MAINTENANCE" => "● Bảo trì",
                _ => status ?? "Không rõ"
            };
        }

        private sealed record BookingComboItem(int BookingId, string DisplayText);
    }
}