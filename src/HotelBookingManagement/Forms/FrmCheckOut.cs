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
    public partial class FrmCheckOut : Form
    {
        private readonly CheckInService _checkInService;
        private readonly int? _initialBookingId;
        private Booking? _currentBooking;
        private decimal _currentPaidAmount;
        private bool _isBindingDropdown;

        public bool CheckOutSucceeded { get; private set; }

        public FrmCheckOut(int? bookingId = null)
        {
            InitializeComponent();
            _checkInService = new CheckInService();
            _initialBookingId = bookingId;

            InitPaymentMethods();
            StyleGrid();
            WireEvents();
        }

        private void InitPaymentMethods()
        {
            var methods = new List<PaymentMethodItem>
            {
                new("CASH", "Tiền mặt (CASH)"),
                new("BANK_TRANSFER", "Chuyển khoản ngân hàng"),
                new("CREDIT_CARD", "Thẻ tín dụng / ghi nợ")
            };

            cmbPaymentMethod.DataSource = methods;
            cmbPaymentMethod.DisplayMember = nameof(PaymentMethodItem.DisplayText);
            cmbPaymentMethod.ValueMember = nameof(PaymentMethodItem.Code);
            cmbPaymentMethod.SelectedIndex = 0;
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
            dgvRooms.RowTemplate.Height = 35;
        }

        private void WireEvents()
        {
            Load += FrmCheckOut_Load;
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
            dtpActualCheckOut.ValueChanged += (s, e) => RecalculateAndValidate();
            nudSurcharge.ValueChanged += (s, e) => RecalculateAndValidate();
            btnConfirmCheckOut.Click += BtnConfirmCheckOut_Click;
            btnCancel.Click += (s, e) => Close();
        }

        private void FrmCheckOut_Load(object? sender, EventArgs e)
        {
            dtpActualCheckOut.Value = DateTime.Now;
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

        // [TASK CO01] Tìm đơn đang lưu trú để trả phòng
        private void ExecuteSearch(bool showEmptyAlert = true)
        {
            try
            {
                string kw = txtSearchKeyword.Text.Trim();
                var matches = _checkInService.SearchBookingsForCheckOut(kw);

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
                        MessageBox.Show("Không tìm thấy đơn đặt phòng nào đang lưu trú khớp từ khóa!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    return;
                }

                DisplayBooking(matches[0]);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm đơn trả phòng: {ex.Message}",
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
                var items = bookings.Select(b =>
                {
                    string rooms = b.BookingDetails != null && b.BookingDetails.Count > 0
                        ? string.Join(",", b.BookingDetails.Select(d => d.Room?.RoomNumber ?? d.RoomId.ToString()))
                        : "N/A";
                    return new BookingComboItem(
                        b.BookingId,
                        $"#{b.BookingId} - Phòng [{rooms}] - {b.Customer?.FullName ?? "Khách"}"
                    );
                }).ToList();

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
            _currentPaidAmount = _checkInService.GetTotalPaid(booking.BookingId);

            lblBookingCodeValue.Text = $"#{booking.BookingId}";
            ApplyBookingStatusBadge(booking.Status);

            lblCustomerValue.Text = booking.Customer?.FullName ?? $"Khách hàng #{booking.CustomerId}";
            string phone = string.IsNullOrWhiteSpace(booking.Customer?.Phone) ? "Chưa có" : booking.Customer!.Phone;
            string cccd = string.IsNullOrWhiteSpace(booking.Customer?.IdentityNumber) ? "Chưa có" : booking.Customer!.IdentityNumber;
            lblPhoneCccdValue.Text = $"{phone}  |  CCCD: {cccd}";

            int plannedNights = Math.Max(1, (booking.CheckOutDate.Date - booking.CheckInDate.Date).Days);
            lblPlannedDatesValue.Text = $"{booking.CheckInDate:dd/MM/yyyy} → {booking.CheckOutDate:dd/MM/yyyy} ({plannedNights} đêm)";

            var details = booking.BookingDetails ?? new List<BookingDetail>();
            var roomRows = details.Select(d => new
            {
                RoomNumber = d.Room?.RoomNumber ?? $"#{d.RoomId}",
                RoomType = d.Room?.RoomType?.Name ?? "Tiêu chuẩn",
                Floor = d.Room != null ? $"Tầng {d.Room.Floor}" : "---",
                PricePerNight = d.PricePerNight,
                PlannedNights = d.NumberOfNights,
                Subtotal = d.Subtotal
            }).ToList();

            dgvRooms.DataSource = roomRows;

            if (dgvRooms.Columns["RoomNumber"] != null) dgvRooms.Columns["RoomNumber"]!.HeaderText = "Số phòng";
            if (dgvRooms.Columns["RoomType"] != null) dgvRooms.Columns["RoomType"]!.HeaderText = "Loại phòng";
            if (dgvRooms.Columns["Floor"] != null) dgvRooms.Columns["Floor"]!.HeaderText = "Vị trí";
            if (dgvRooms.Columns["PricePerNight"] != null)
            {
                dgvRooms.Columns["PricePerNight"]!.HeaderText = "Đơn giá / đêm";
                dgvRooms.Columns["PricePerNight"]!.DefaultCellStyle.Format = "N0";
                dgvRooms.Columns["PricePerNight"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvRooms.Columns["PlannedNights"] != null)
            {
                dgvRooms.Columns["PlannedNights"]!.HeaderText = "Số đêm đặt";
                dgvRooms.Columns["PlannedNights"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvRooms.Columns["Subtotal"] != null)
            {
                dgvRooms.Columns["Subtotal"]!.HeaderText = "Tạm tính ban đầu";
                dgvRooms.Columns["Subtotal"]!.DefaultCellStyle.Format = "N0";
                dgvRooms.Columns["Subtotal"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            RecalculateAndValidate();
        }

        // [TASK CO02] Tính hóa đơn cuối kỳ lưu trú trực tiếp từ dữ liệu đã nạp
        private void RecalculateAndValidate()
        {
            if (_currentBooking == null)
            {
                SetConfirmButtonEnabled(false);
                return;
            }

            int plannedNights = Math.Max(1, (_currentBooking.CheckOutDate.Date - _currentBooking.CheckInDate.Date).Days);
            int actualNights = Math.Max(1, (dtpActualCheckOut.Value.Date - _currentBooking.CheckInDate.Date).Days);
            int billedNights = Math.Max(plannedNights, actualNights);
            int extraNights = Math.Max(0, actualNights - plannedNights);

            decimal dailyRate = (_currentBooking.BookingDetails ?? new List<BookingDetail>()).Sum(d => d.PricePerNight);
            decimal roomCharge = dailyRate * billedNights;
            decimal surcharge = nudSurcharge.Value;
            decimal finalTotal = _checkInService.CalculateFinalBill(_currentBooking, dtpActualCheckOut.Value, surcharge);
            decimal remaining = Math.Max(0m, finalTotal - _currentPaidAmount);

            lblRoomChargeValue.Text = extraNights > 0
                ? $"{roomCharge:N0} ₫ ({billedNights} đêm, +{extraNights} đêm trễ)"
                : $"{roomCharge:N0} ₫ ({billedNights} đêm)";
            lblFinalTotalValue.Text = $"{finalTotal:N0} ₫";
            lblPaidValue.Text = $"{_currentPaidAmount:N0} ₫";
            lblRemainingValue.Text = $"{remaining:N0} ₫";
            lblRemainingValue.ForeColor = remaining > 0
                ? ColorTranslator.FromHtml("#B93838")
                : ColorTranslator.FromHtml("#21845B");

            bool isValid = _checkInService.ValidateBookingForCheckOut(_currentBooking, dtpActualCheckOut.Value, out string errorMsg);
            if (isValid)
            {
                string note = remaining > 0
                    ? $"Sẵn sàng trả phòng. Khách cần thanh toán thêm {remaining:N0} ₫."
                    : "Sẵn sàng trả phòng. Đơn đã thanh toán đủ tiền.";
                SetValidationBanner(true, note);
                SetConfirmButtonEnabled(true);
            }
            else
            {
                SetValidationBanner(false, errorMsg);
                SetConfirmButtonEnabled(false);
            }
        }

        // [TASK CO03] Xác nhận trả phòng: lưu thanh toán, cập nhật Booking -> COMPLETED & Room -> CLEANING
        private void BtnConfirmCheckOut_Click(object? sender, EventArgs e)
        {
            if (_currentBooking == null)
                return;

            decimal surcharge = nudSurcharge.Value;
            decimal finalTotal = _checkInService.CalculateFinalBill(_currentBooking, dtpActualCheckOut.Value, surcharge);
            decimal remaining = Math.Max(0m, finalTotal - _currentPaidAmount);
            string paymentMethodCode = cmbPaymentMethod.SelectedValue?.ToString() ?? "CASH";
            string roomList = string.Join(", ", _currentBooking.BookingDetails.Select(d => d.Room?.RoomNumber ?? d.RoomId.ToString()));

            var confirm = MessageBox.Show(
                $"Xác nhận trả phòng cho đơn #{_currentBooking.BookingId}?\n" +
                $"• Khách hàng: {_currentBooking.Customer?.FullName}\n" +
                $"• Phòng trả: {roomList}\n" +
                $"• Tổng hóa đơn cuối kỳ: {finalTotal:N0} ₫\n" +
                $"• Thu thêm khi trả phòng: {remaining:N0} ₫ ({cmbPaymentMethod.Text})\n\n" +
                "Đơn đặt phòng sẽ chuyển sang COMPLETED và các phòng trên sẽ chuyển sang Đang dọn (CLEANING).",
                "Xác nhận trả phòng (Check-out)",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                bool success = _checkInService.ProcessCheckOut(_currentBooking.BookingId, dtpActualCheckOut.Value, surcharge, paymentMethodCode);
                if (success)
                {
                    CheckOutSucceeded = true;
                    MessageBox.Show(
                        $"Trả phòng thành công cho đơn #{_currentBooking.BookingId}!\n" +
                        $"Tổng hóa đơn: {finalTotal:N0} ₫.\n" +
                        $"Các phòng [{roomList}] đã chuyển sang trạng thái Đang dọn (CLEANING).",
                        "Check-out thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể hoàn tất trả phòng:\n{ex.Message}",
                    "Lỗi trả phòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadSpecificBooking(_currentBooking.BookingId);
            }
        }

        private void ClearBookingDisplay()
        {
            _currentBooking = null;
            _currentPaidAmount = 0m;
            lblBookingCodeValue.Text = "---";
            lblStatusBadge.Text = "Chưa chọn";
            lblStatusBadge.BackColor = ColorTranslator.FromHtml("#EDF1F4");
            lblStatusBadge.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblCustomerValue.Text = "---";
            lblPhoneCccdValue.Text = "---";
            lblPlannedDatesValue.Text = "---";
            lblRoomChargeValue.Text = "0 ₫";
            lblFinalTotalValue.Text = "0 ₫";
            lblPaidValue.Text = "0 ₫";
            lblRemainingValue.Text = "0 ₫";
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
            btnConfirmCheckOut.Enabled = enabled;
            if (enabled)
            {
                btnConfirmCheckOut.BackColor = ColorTranslator.FromHtml("#087E8B");
                btnConfirmCheckOut.ForeColor = Color.White;
            }
            else
            {
                btnConfirmCheckOut.BackColor = ColorTranslator.FromHtml("#E7ECEF");
                btnConfirmCheckOut.ForeColor = ColorTranslator.FromHtml("#91A0AA");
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

        private sealed record BookingComboItem(int BookingId, string DisplayText);
        private sealed record PaymentMethodItem(string Code, string DisplayText);
    }
}