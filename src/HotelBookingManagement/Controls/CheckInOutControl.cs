using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Forms;
using HotelBookingManagement.Models;
using Font = System.Drawing.Font;

namespace HotelBookingManagement.Controls
{
    public partial class CheckInOutControl : UserControl
    {
        private readonly CheckInService _checkInService;
        private List<Booking> _cachedBookings = new();
        private bool _isLoaded;
        private bool _suppressFilterEvents;

        private TextBox _txtSearch = null!;
        private ComboBox _cmbFilterStatus = null!;
        private Button _btnOpenCheckIn = null!;
        private Button _btnOpenCheckOut = null!;
        private Button _btnRefresh = null!;
        private DataGridView _dgvBookings = null!;
        private Label _lblSummary = null!;

        public CheckInOutControl()
        {
            InitializeComponent();
            _checkInService = new CheckInService();
            BuildFrontDeskUI();
        }

        private void BuildFrontDeskUI()
        {
            lblHeader.Text = "NHẬN VÀ TRẢ PHÒNG (CHECK-IN / CHECK-OUT)";
            lblSub.Text = "Quản lý lễ tân: tra cứu đơn đặt phòng, xác nhận nhận phòng (Check-in) và thanh toán trả phòng (Check-out).";

            panelContainer.Controls.Clear();
            panelContainer.BackColor = Color.White;

            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                Padding = new Padding(12, 12, 12, 12),
                BackColor = ColorTranslator.FromHtml("#F4F7FA")
            };

            _btnOpenCheckIn = new Button
            {
                Text = "Nhận phòng (Check-in)",
                Size = new Size(175, 38),
                Location = new Point(12, 13),
                BackColor = ColorTranslator.FromHtml("#087E8B"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnOpenCheckIn.FlatAppearance.BorderSize = 0;
            _btnOpenCheckIn.Click += BtnOpenCheckIn_Click;

            _btnOpenCheckOut = new Button
            {
                Text = "Trả phòng (Check-out)",
                Size = new Size(175, 38),
                Location = new Point(195, 13),
                BackColor = ColorTranslator.FromHtml("#205574"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnOpenCheckOut.FlatAppearance.BorderSize = 0;
            _btnOpenCheckOut.Click += BtnOpenCheckOut_Click;

            _txtSearch = new TextBox
            {
                Location = new Point(382, 17),
                Size = new Size(185, 30),
                Font = new Font("Segoe UI", 9.5F),
                PlaceholderText = "Mã đơn, tên, SĐT, số phòng..."
            };
            // Lọc trực tiếp trên danh sách đã nạp trong bộ nhớ, tránh gọi DB liên tục khi đang gõ
            _txtSearch.TextChanged += (s, e) =>
            {
                if (!_suppressFilterEvents)
                {
                    ApplyFilterAndBindGrid();
                }
            };

            _cmbFilterStatus = new ComboBox
            {
                Location = new Point(575, 17),
                Size = new Size(145, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };
            _cmbFilterStatus.Items.AddRange(new object[]
            {
                "Tất cả cần xử lý",
                "Chờ nhận phòng",
                "Đang lưu trú"
            });
            _cmbFilterStatus.SelectedIndex = 0;
            _cmbFilterStatus.SelectedIndexChanged += (s, e) =>
            {
                if (!_suppressFilterEvents)
                {
                    ApplyFilterAndBindGrid();
                }
            };

            _btnRefresh = new Button
            {
                Text = "Làm mới",
                Size = new Size(88, 36),
                Location = new Point(728, 14),
                BackColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#172B3A"),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F),
                Cursor = Cursors.Hand
            };
            _btnRefresh.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#DCE4EA");
            _btnRefresh.Click += (s, e) =>
            {
                _suppressFilterEvents = true;
                _txtSearch.Clear();
                _cmbFilterStatus.SelectedIndex = 0;
                _suppressFilterEvents = false;
                ReloadFromDatabase();
            };

            topBar.Controls.Add(_btnOpenCheckIn);
            topBar.Controls.Add(_btnOpenCheckOut);
            topBar.Controls.Add(_txtSearch);
            topBar.Controls.Add(_cmbFilterStatus);
            topBar.Controls.Add(_btnRefresh);

            var bottomBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                Padding = new Padding(12, 0, 12, 0),
                BackColor = ColorTranslator.FromHtml("#F4F7FA")
            };

            _lblSummary = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9F),
                ForeColor = ColorTranslator.FromHtml("#5B6B78"),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "Đang tải danh sách đơn đặt phòng..."
            };
            bottomBar.Controls.Add(_lblSummary);

            _dgvBookings = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            _dgvBookings.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#EAF0F4");
            _dgvBookings.ColumnHeadersDefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#263B4A");
            _dgvBookings.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            _dgvBookings.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            _dgvBookings.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DDF3F3");
            _dgvBookings.DefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#172B3A");
            _dgvBookings.RowTemplate.Height = 40;
            _dgvBookings.CellDoubleClick += DgvBookings_CellDoubleClick;

            panelContainer.Controls.Add(_dgvBookings);
            panelContainer.Controls.Add(bottomBar);
            panelContainer.Controls.Add(topBar);

            Load += (s, e) =>
            {
                _isLoaded = true;
                ReloadFromDatabase();
            };

            // Tự động đồng bộ lại danh sách từ DB mỗi khi chuyển sang tab Nhận / Trả phòng
            VisibleChanged += (s, e) =>
            {
                if (Visible && _isLoaded)
                {
                    ReloadFromDatabase();
                }
            };
        }

        private void BtnOpenCheckIn_Click(object? sender, EventArgs e)
        {
            int? selectedBookingId = GetSelectedBookingIdForStatus("PENDING", "CONFIRMED");
            using var frm = new FrmCheckIn(selectedBookingId);
            if (frm.ShowDialog(this) == DialogResult.OK || frm.CheckInSucceeded)
            {
                ReloadFromDatabase();
            }
        }

        private void BtnOpenCheckOut_Click(object? sender, EventArgs e)
        {
            int? selectedBookingId = GetSelectedBookingIdForStatus("CHECKED_IN");
            using var frm = new FrmCheckOut(selectedBookingId);
            if (frm.ShowDialog(this) == DialogResult.OK || frm.CheckOutSucceeded)
            {
                ReloadFromDatabase();
            }
        }

        private void DgvBookings_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _dgvBookings.CurrentRow == null)
                return;

            string rawStatus = _dgvBookings.CurrentRow.Cells["RawStatus"]?.Value?.ToString() ?? string.Empty;
            if (rawStatus == "PENDING" || rawStatus == "CONFIRMED")
            {
                BtnOpenCheckIn_Click(sender, EventArgs.Empty);
            }
            else if (rawStatus == "CHECKED_IN")
            {
                BtnOpenCheckOut_Click(sender, EventArgs.Empty);
            }
        }

        private int? GetSelectedBookingIdForStatus(params string[] allowedStatuses)
        {
            if (_dgvBookings.CurrentRow == null || _dgvBookings.CurrentRow.Index < 0)
                return null;

            string rawStatus = _dgvBookings.CurrentRow.Cells["RawStatus"]?.Value?.ToString() ?? string.Empty;
            if (allowedStatuses.Contains(rawStatus, StringComparer.OrdinalIgnoreCase) &&
                int.TryParse(_dgvBookings.CurrentRow.Cells["BookingId"]?.Value?.ToString(), out int bookingId))
            {
                return bookingId;
            }

            return null;
        }

        private void ReloadFromDatabase()
        {
            try
            {
                _cachedBookings = _checkInService.GetActiveBookingsForFrontDesk();
                ApplyFilterAndBindGrid();
            }
            catch (Exception ex)
            {
                _lblSummary.Text = $"Không thể tải danh sách: {ex.Message}";
            }
        }

        private void ApplyFilterAndBindGrid()
        {
            IEnumerable<Booking> filtered = _cachedBookings;

            string filterCode = _cmbFilterStatus.SelectedIndex switch
            {
                1 => "WAIT_CHECKIN",
                2 => "CHECKED_IN",
                _ => "ALL"
            };

            if (filterCode == "WAIT_CHECKIN")
            {
                filtered = filtered.Where(b => b.Status == "PENDING" || b.Status == "CONFIRMED");
            }
            else if (filterCode == "CHECKED_IN")
            {
                filtered = filtered.Where(b => string.Equals(b.Status, "CHECKED_IN", StringComparison.OrdinalIgnoreCase));
            }

            string kw = _txtSearch.Text.Trim();
            if (!string.IsNullOrWhiteSpace(kw))
            {
                bool isId = TryParseBookingId(kw, out int searchedId);

                filtered = filtered.Where(b =>
                    (isId && b.BookingId == searchedId) ||
                    (b.Customer != null && (
                        (!string.IsNullOrEmpty(b.Customer.FullName) && b.Customer.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(b.Customer.Phone) && b.Customer.Phone.Contains(kw, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(b.Customer.IdentityNumber) && b.Customer.IdentityNumber.Contains(kw, StringComparison.OrdinalIgnoreCase))
                    )) ||
                    (b.BookingDetails != null && b.BookingDetails.Any(d =>
                        d.Room != null && d.Room.RoomNumber.Contains(kw, StringComparison.OrdinalIgnoreCase)))
                )
                .OrderByDescending(b => isId && b.BookingId == searchedId)
                .ThenByDescending(b => b.BookingDate)
                .ThenByDescending(b => b.BookingId);
            }

            var bookings = filtered.ToList();

            var rows = bookings.Select(b => new
            {
                BookingId = b.BookingId,
                CustomerName = b.Customer?.FullName ?? $"Khách #{b.CustomerId}",
                Phone = b.Customer?.Phone ?? string.Empty,
                IdentityNumber = b.Customer?.IdentityNumber ?? string.Empty,
                Rooms = b.BookingDetails != null && b.BookingDetails.Count > 0
                    ? string.Join(", ", b.BookingDetails.Select(d => d.Room?.RoomNumber ?? d.RoomId.ToString()))
                    : "Chưa gán",
                CheckInDate = b.CheckInDate.ToString("dd/MM/yyyy"),
                CheckOutDate = b.CheckOutDate.ToString("dd/MM/yyyy"),
                TotalAmount = b.TotalAmount,
                StatusText = FormatBookingStatusText(b.Status),
                RawStatus = b.Status
            }).ToList();

            _dgvBookings.DataSource = rows;

            if (_dgvBookings.Columns["BookingId"] != null)
            {
                _dgvBookings.Columns["BookingId"]!.HeaderText = "Mã đơn";
                _dgvBookings.Columns["BookingId"]!.Width = 75;
            }
            if (_dgvBookings.Columns["CustomerName"] != null) _dgvBookings.Columns["CustomerName"]!.HeaderText = "Khách hàng";
            if (_dgvBookings.Columns["Phone"] != null) _dgvBookings.Columns["Phone"]!.HeaderText = "Số điện thoại";
            if (_dgvBookings.Columns["IdentityNumber"] != null) _dgvBookings.Columns["IdentityNumber"]!.HeaderText = "CCCD";
            if (_dgvBookings.Columns["Rooms"] != null) _dgvBookings.Columns["Rooms"]!.HeaderText = "Phòng";
            if (_dgvBookings.Columns["CheckInDate"] != null) _dgvBookings.Columns["CheckInDate"]!.HeaderText = "Ngày nhận";
            if (_dgvBookings.Columns["CheckOutDate"] != null) _dgvBookings.Columns["CheckOutDate"]!.HeaderText = "Ngày trả";
            if (_dgvBookings.Columns["TotalAmount"] != null)
            {
                _dgvBookings.Columns["TotalAmount"]!.HeaderText = "Tổng tiền (₫)";
                _dgvBookings.Columns["TotalAmount"]!.DefaultCellStyle.Format = "N0";
                _dgvBookings.Columns["TotalAmount"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (_dgvBookings.Columns["StatusText"] != null) _dgvBookings.Columns["StatusText"]!.HeaderText = "Trạng thái";
            if (_dgvBookings.Columns["RawStatus"] != null) _dgvBookings.Columns["RawStatus"]!.Visible = false;

            int waitCount = bookings.Count(b => b.Status == "PENDING" || b.Status == "CONFIRMED");
            int stayingCount = bookings.Count(b => b.Status == "CHECKED_IN");
            _lblSummary.Text = $"Tổng hiển thị: {bookings.Count} đơn  |  Chờ nhận phòng: {waitCount}  |  Đang lưu trú: {stayingCount}";
        }

        private static bool TryParseBookingId(string keyword, out int bookingId)
        {
            string normalized = keyword.Trim().TrimStart('#');
            if (normalized.StartsWith("BK", StringComparison.OrdinalIgnoreCase))
            {
                normalized = normalized.Substring(2);
            }
            return int.TryParse(normalized, out bookingId) && bookingId > 0;
        }

        private static string FormatBookingStatusText(string? status)
        {
            return (status?.Trim().ToUpperInvariant()) switch
            {
                "PENDING" => "● Chờ xác nhận",
                "CONFIRMED" => "● Đã xác nhận",
                "CHECKED_IN" => "● Đã nhận phòng",
                "COMPLETED" => "● Đã trả phòng",
                "CANCELLED" => "● Đã hủy",
                _ => status ?? string.Empty
            };
        }
    }
}