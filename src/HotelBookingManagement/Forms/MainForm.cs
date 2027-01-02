using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HotelBookingManagement.Business;
using HotelBookingManagement.Business.Interfaces;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Controls;
using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Models;
using HotelBookingManagement.UI;

namespace HotelBookingManagement.Forms
{
    public partial class MainForm : Form
    {
        private readonly Color _activeNavColor = Color.FromArgb(13, 110, 253);
        private readonly Color _defaultNavColor = Color.FromArgb(34, 40, 60);
        private readonly IDashboardService _dashboardService;
        private readonly AuthorizationService _authorization = new();
        private readonly System.Windows.Forms.Timer _sessionTimer = new() { Interval = 10000 };
        private DashboardStats? _latestStats;
        private BookingStatusStats? _latestBookingStats;
        private bool _bookingFilterReady;

        // Các control của khối Thống kê booking (DASH03)
        private Panel _panelBookingStats = null!;
        private DateTimePicker _dtpBookingFrom = null!;
        private DateTimePicker _dtpBookingTo = null!;
        private Label _lblBookingSummary = null!;
        private Panel _pnlBookingBarContainer = null!;
        private Panel _segPending = null!;
        private Panel _segConfirmed = null!;
        private Panel _segCheckedIn = null!;
        private Panel _segCompleted = null!;
        private Panel _segCancelled = null!;
        private Label _lblPendingCount = null!;
        private Label _lblPendingPct = null!;
        private Panel _pnlTrackPending = null!;
        private Panel _pnlFillPending = null!;
        private Label _lblConfirmedCount = null!;
        private Label _lblConfirmedPct = null!;
        private Panel _pnlTrackConfirmed = null!;
        private Panel _pnlFillConfirmed = null!;
        private Label _lblCheckedInCount = null!;
        private Label _lblCheckedInPct = null!;
        private Panel _pnlTrackCheckedIn = null!;
        private Panel _pnlFillCheckedIn = null!;
        private Label _lblCompletedCount = null!;
        private Label _lblCompletedPct = null!;
        private Panel _pnlTrackCompleted = null!;
        private Panel _pnlFillCompleted = null!;
        private Label _lblCancelledCount = null!;
        private Label _lblCancelledPct = null!;
        private Panel _pnlTrackCancelled = null!;
        private Panel _pnlFillCancelled = null!;
        private DataGridView _dgvDailyBookings = null!;

        // Khai báo các UserControl đại diện cho module của từng thành viên
        private RoomsControl? _roomsControl;
        private CustomersControl? _customersControl;
        private BookingsControl? _bookingsControl;
        private CheckInOutControl? _checkInOutControl;
        private PaymentsControl? _paymentsControl;
        private ReportsControl? _reportsControl;
        private StaffAccountsControl? _staffControl;
        private readonly Button _btnNavStaff = new() { Name = "btnNavStaff", Text = "👤  Tài khoản nhân viên" };
        private readonly Button _btnChangePassword = new() { Name = "btnChangePassword", Text = "🔐  Đổi mật khẩu" };

        public MainForm()
        {
            InitializeComponent();
            InitializeStaffNavigation();
            lblSidebarFooter.Text = $"IT008 - Đồ án Cuối kỳ\nv{typeof(MainForm).Assembly.GetName().Version?.ToString(3)}";
            InitializeBookingStatsSection();
            AppButtonStyler.Apply(btnLogout, AppButtonVariant.Danger);
            AppButtonStyler.Apply(btnRefreshDashboard, AppButtonVariant.Secondary);
            AppButtonStyler.Apply(btnGoToRooms, AppButtonVariant.Primary);
            var dashboardRepo = new DashboardRepository();
            _dashboardService = new DashboardService(dashboardRepo);
            _sessionTimer.Tick += (_, _) =>
            {
                if (Form.ActiveForm == this) RefreshSession();
            };
            Activated += (_, _) =>
            {
                if (_sessionTimer.Enabled) RefreshSession();
            };
            FormClosed += (_, _) => _sessionTimer.Dispose();
        }

        private void InitializeStaffNavigation()
        {
            var navigation = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown,
                WrapContents = false, Padding = new Padding(0, 15, 0, 0), BackColor = panelSidebar.BackColor
            };
            foreach (var button in new[] { _btnNavStaff, _btnChangePassword })
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.BackColor = _defaultNavColor;
                button.ForeColor = Color.Gainsboro;
                button.Font = new Font("Segoe UI", 10F);
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Padding = new Padding(18, 0, 0, 0);
                button.Cursor = Cursors.Hand;
                button.UseVisualStyleBackColor = false;
            }
            var buttons = new[] { btnNavDashboard, btnNavRooms, btnNavCustomers, btnNavBookings,
                btnNavCheckIn, btnNavPayments, btnNavReports, _btnNavStaff, _btnChangePassword };
            foreach (var button in buttons)
            {
                button.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                button.Size = new Size(panelSidebar.Width - SystemInformation.VerticalScrollBarWidth, 48);
                button.Margin = new Padding(0, 0, 0, 5);
                navigation.Controls.Add(button);
            }
            panelSidebar.Controls.Add(navigation);
            navigation.BringToFront();
            _btnNavStaff.Click += ShowStaffAccounts;
            _btnChangePassword.Click += ChangeOwnPassword;
        }

        private void InitializeBookingStatsSection()
        {
            int left = panelRoomStatusStats.Left;
            int width = panelRoomStatusStats.Width;
            int top = panelRoomStatusStats.Bottom + 14;

            _panelBookingStats = new Panel
            {
                Name = "panelBookingStats",
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(left, top),
                Size = new Size(width, 434)
            };

            int innerWidth = _panelBookingStats.ClientSize.Width - 36;

            var lblTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 54),
                Location = new Point(18, 16),
                Text = "THỐNG KÊ ĐẶT PHÒNG (BOOKING)"
            };

            var btnGoToBookings = new Button
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(_panelBookingStats.ClientSize.Width - 18 - 160, 12),
                Size = new Size(160, 34),
                Text = "Quản lý đặt phòng →"
            };
            AppButtonStyler.Apply(btnGoToBookings, AppButtonVariant.Primary);
            btnGoToBookings.Click += (_, _) => btnNavBookings.PerformClick();

            var lblFrom = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(91, 107, 120),
                Location = new Point(18, 58),
                Text = "Từ:"
            };

            _dtpBookingFrom = new DateTimePicker
            {
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Custom,
                Location = new Point(50, 54),
                Size = new Size(128, 25)
            };

            var lblTo = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(91, 107, 120),
                Location = new Point(192, 58),
                Text = "Đến:"
            };

            _dtpBookingTo = new DateTimePicker
            {
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Custom,
                Location = new Point(234, 54),
                Size = new Size(128, 25)
            };

            var btnApplyFilter = new Button
            {
                Location = new Point(374, 53),
                Size = new Size(76, 27),
                Text = "Lọc"
            };
            AppButtonStyler.Apply(btnApplyFilter, AppButtonVariant.Secondary);
            btnApplyFilter.Click += (_, _) => LoadBookingStats();

            _dtpBookingFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            _dtpBookingTo.Value = DateTime.Today;
            _dtpBookingFrom.ValueChanged += (_, _) => { if (_bookingFilterReady) LoadBookingStats(); };
            _dtpBookingTo.ValueChanged += (_, _) => { if (_bookingFilterReady) LoadBookingStats(); };
            _bookingFilterReady = true;

            _lblBookingSummary = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(91, 107, 120),
                Location = new Point(18, 90),
                Size = new Size(innerWidth, 24),
                Text = "Tổng đơn trong kỳ: 0  •  Tỷ lệ hủy: 0.0%  •  Đang lưu trú: 0"
            };

            _segPending = new Panel { BackColor = Color.FromArgb(168, 102, 8), Location = Point.Empty, Size = new Size(0, 12) };
            _segConfirmed = new Panel { BackColor = Color.FromArgb(40, 100, 165), Location = Point.Empty, Size = new Size(0, 12) };
            _segCheckedIn = new Panel { BackColor = Color.FromArgb(8, 126, 139), Location = Point.Empty, Size = new Size(0, 12) };
            _segCompleted = new Panel { BackColor = Color.FromArgb(33, 132, 91), Location = Point.Empty, Size = new Size(0, 12) };
            _segCancelled = new Panel { BackColor = Color.FromArgb(185, 56, 56), Location = Point.Empty, Size = new Size(0, 12) };

            _pnlBookingBarContainer = new Panel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(237, 241, 244),
                Location = new Point(18, 120),
                Size = new Size(innerWidth, 12)
            };
            _pnlBookingBarContainer.Controls.AddRange(new Control[]
            {
                _segCancelled,
                _segCompleted,
                _segCheckedIn,
                _segConfirmed,
                _segPending
            });
            _pnlBookingBarContainer.SizeChanged += (_, _) =>
            {
                if (_latestBookingStats != null)
                {
                    RenderBookingStatusStats(_latestBookingStats);
                }
            };

            var tlpBookingStatuses = new TableLayoutPanel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 5,
                Location = new Point(18, 142),
                RowCount = 1,
                Size = new Size(innerWidth, 112)
            };
            for (int i = 0; i < 5; i++)
            {
                tlpBookingStatuses.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            }
            tlpBookingStatuses.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            tlpBookingStatuses.Controls.Add(CreateBookingStatusTile(
                "● Chờ xác nhận",
                Color.FromArgb(255, 243, 216),
                Color.FromArgb(168, 102, 8),
                Color.FromArgb(246, 223, 170),
                new Padding(0, 0, 6, 0),
                out _lblPendingCount,
                out _lblPendingPct,
                out _pnlTrackPending,
                out _pnlFillPending), 0, 0);

            tlpBookingStatuses.Controls.Add(CreateBookingStatusTile(
                "● Đã xác nhận",
                Color.FromArgb(232, 241, 252),
                Color.FromArgb(40, 100, 165),
                Color.FromArgb(200, 221, 247),
                new Padding(4, 0, 4, 0),
                out _lblConfirmedCount,
                out _lblConfirmedPct,
                out _pnlTrackConfirmed,
                out _pnlFillConfirmed), 1, 0);

            tlpBookingStatuses.Controls.Add(CreateBookingStatusTile(
                "● Đang lưu trú",
                Color.FromArgb(226, 244, 246),
                Color.FromArgb(8, 126, 139),
                Color.FromArgb(191, 228, 232),
                new Padding(4, 0, 4, 0),
                out _lblCheckedInCount,
                out _lblCheckedInPct,
                out _pnlTrackCheckedIn,
                out _pnlFillCheckedIn), 2, 0);

            tlpBookingStatuses.Controls.Add(CreateBookingStatusTile(
                "● Hoàn tất",
                Color.FromArgb(229, 245, 236),
                Color.FromArgb(33, 132, 91),
                Color.FromArgb(203, 234, 217),
                new Padding(4, 0, 4, 0),
                out _lblCompletedCount,
                out _lblCompletedPct,
                out _pnlTrackCompleted,
                out _pnlFillCompleted), 3, 0);

            tlpBookingStatuses.Controls.Add(CreateBookingStatusTile(
                "● Đã hủy",
                Color.FromArgb(252, 233, 233),
                Color.FromArgb(185, 56, 56),
                Color.FromArgb(245, 202, 202),
                new Padding(6, 0, 0, 0),
                out _lblCancelledCount,
                out _lblCancelledPct,
                out _pnlTrackCancelled,
                out _pnlFillCancelled), 4, 0);

            var lblDailyTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 54),
                Location = new Point(18, 264),
                Text = "Số đơn đặt theo ngày trong kỳ"
            };

            _dgvDailyBookings = new DataGridView
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoGenerateColumns = false,
                Location = new Point(18, 286),
                Size = new Size(innerWidth, 132)
            };
            DataGridViewStyler.ApplyStandardStyle(_dgvDailyBookings);
            _dgvDailyBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DailyBookingStat.StatDate),
                HeaderText = "Ngày đặt",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });
            _dgvDailyBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DailyBookingStat.BookingCount),
                HeaderText = "Số đơn đặt",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N0"
                }
            });

            _panelBookingStats.Controls.AddRange(new Control[]
            {
                lblTitle,
                btnGoToBookings,
                lblFrom,
                _dtpBookingFrom,
                lblTo,
                _dtpBookingTo,
                btnApplyFilter,
                _lblBookingSummary,
                _pnlBookingBarContainer,
                tlpBookingStatuses,
                lblDailyTitle,
                _dgvDailyBookings
            });

            panelBody.Controls.Add(_panelBookingStats);

        }

        private static Panel CreateBookingStatusTile(
            string title,
            Color bgColor,
            Color fgColor,
            Color trackColor,
            Padding margin,
            out Label lblCount,
            out Label lblPct,
            out Panel pnlTrack,
            out Panel pnlFill)
        {
            var tile = new Panel
            {
                BackColor = bgColor,
                Dock = DockStyle.Fill,
                Margin = margin
            };

            var lblTitle = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = fgColor,
                Location = new Point(10, 8),
                Size = new Size(128, 24),
                Text = title
            };

            lblCount = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 16.5F, FontStyle.Bold),
                ForeColor = fgColor,
                Location = new Point(10, 34),
                Size = new Size(128, 34),
                Text = "0"
            };

            lblPct = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 8F),
                ForeColor = fgColor,
                Location = new Point(10, 72),
                Size = new Size(128, 24),
                Text = "0.0% đơn trong kỳ"
            };

            pnlFill = new Panel
            {
                BackColor = fgColor,
                Dock = DockStyle.Left,
                Location = Point.Empty,
                Size = new Size(0, 6)
            };

            pnlTrack = new Panel
            {
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = trackColor,
                Location = new Point(10, 100),
                Size = new Size(128, 6)
            };
            pnlTrack.Controls.Add(pnlFill);

            tile.Controls.Add(pnlTrack);
            tile.Controls.Add(lblPct);
            tile.Controls.Add(lblCount);
            tile.Controls.Add(lblTitle);

            return tile;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (!RefreshSession()) return;
            _sessionTimer.Start();

            // Nạp dữ liệu thống kê ban đầu cho Dashboard
            ShowDashboard();

            // Hiển thị lời chào dạng toast sau khi MainForm đã sẵn sàng để người dùng có thời gian đọc
            if (UserSession.IsLoggedIn)
            {
                Shown += OnMainFormShownShowGreeting;
            }
        }

        private bool RefreshSession()
        {
            try
            {
                var user = _authorization.Demand(Permission.Staff);
                bool isManager = UserSession.IsManager;
                string roleName = isManager ? "Quản lý (Manager)" : "Tiếp tân (Receptionist)";
                lblUserGreeting.Text = $"Xin chào: {user.FullName} | Vai trò: {roleName}";
                btnNavReports.Visible = isManager;
                _btnNavStaff.Visible = isManager;
                _roomsControl?.ApplyPermissions();
                _customersControl?.ApplyPermissions();
                _paymentsControl?.ApplyPermissions();

                if (!isManager && _reportsControl != null)
                {
                    bool wasVisible = _reportsControl.Visible;
                    _reportsControl.Dispose();
                    _reportsControl = null;
                    if (wasVisible) ShowDashboard();
                }
                if (!isManager && _staffControl != null)
                {
                    bool wasVisible = _staffControl.Visible;
                    _staffControl.Dispose();
                    _staffControl = null;
                    if (wasVisible) ShowDashboard();
                }
                return true;
            }
            catch (Exception ex)
            {
                _sessionTimer.Stop();
                UserSession.Logout();
                AppNotification.ShowWarning(this, ex.Message, "Không thể xác thực phiên đăng nhập");
                Close();
                return false;
            }
        }

        private void OnMainFormShownShowGreeting(object? sender, EventArgs e)
        {
            Shown -= OnMainFormShownShowGreeting;
            if (!UserSession.IsLoggedIn) return;
            AppNotification.ShowSuccess(
                this,
                $"Xin chào {UserSession.CurrentUser?.FullName} ({UserSession.CurrentUser?.Role})!",
                "Đăng nhập thành công");
        }

        // Nạp số liệu thống kê thật từ database lên Dashboard (KPI + DASH02 + DASH03)
        private void LoadDashboardStats()
        {
            try
            {
                _latestStats = _dashboardService.GetStats();
                lblCardRoomsValue.Text = _latestStats.TotalRooms.ToString();
                lblCardAvailableValue.Text = _latestStats.AvailableRooms.ToString();
                lblCardOccupiedValue.Text = _latestStats.OccupiedRooms.ToString();
                lblCardBookingsValue.Text = _latestStats.TotalBookings.ToString();

                RenderRoomStatusStats(_latestStats);
                LoadBookingStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải dữ liệu thống kê: {ex.Message}", "Lỗi dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadBookingStats()
        {
            try
            {
                DateTime fromDate = _dtpBookingFrom.Value.Date;
                DateTime toDate = _dtpBookingTo.Value.Date;

                _latestBookingStats = _dashboardService.GetBookingStats(fromDate, toDate);
                List<DailyBookingStat> trend = _dashboardService.GetDailyBookingTrend(fromDate, toDate);

                RenderBookingStatusStats(_latestBookingStats);
                _dgvDailyBookings.DataSource = trend;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Khoảng ngày không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải thống kê booking: {ex.Message}", "Lỗi dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RenderBookingStatusStats(BookingStatusStats stats)
        {
            int total = stats.TotalBookings;
            _lblBookingSummary.Text =
                $"Tổng đơn trong kỳ: {total:N0}  •  Tỷ lệ hủy: {stats.CancellationRate:0.0}%  •  Đang lưu trú: {stats.CheckedInCount:N0}";

            var tiles = new (Label Count, Label Pct, Panel Fill, Panel Track, Panel Segment, int Value)[]
            {
                (_lblPendingCount, _lblPendingPct, _pnlFillPending, _pnlTrackPending, _segPending, stats.PendingCount),
                (_lblConfirmedCount, _lblConfirmedPct, _pnlFillConfirmed, _pnlTrackConfirmed, _segConfirmed, stats.ConfirmedCount),
                (_lblCheckedInCount, _lblCheckedInPct, _pnlFillCheckedIn, _pnlTrackCheckedIn, _segCheckedIn, stats.CheckedInCount),
                (_lblCompletedCount, _lblCompletedPct, _pnlFillCompleted, _pnlTrackCompleted, _segCompleted, stats.CompletedCount),
                (_lblCancelledCount, _lblCancelledPct, _pnlFillCancelled, _pnlTrackCancelled, _segCancelled, stats.CancelledCount)
            };

            int barTotalWidth = _pnlBookingBarContainer.ClientSize.Width;
            int currentX = 0;

            for (int i = 0; i < tiles.Length; i++)
            {
                var tile = tiles[i];
                double ratio = total > 0 ? (double)tile.Value / total : 0.0;
                double pct = Math.Round(ratio * 100.0, 1);

                tile.Count.Text = tile.Value.ToString("N0");
                tile.Pct.Text = $"{pct:0.0}% đơn trong kỳ";

                int trackWidth = tile.Track.ClientSize.Width;
                tile.Fill.Width = total > 0 && tile.Value > 0
                    ? Math.Max(4, (int)Math.Round(trackWidth * ratio))
                    : 0;

                int segWidth = 0;
                if (total > 0 && tile.Value > 0 && barTotalWidth > 0)
                {
                    bool isLastNonZero = true;
                    for (int j = i + 1; j < tiles.Length; j++)
                    {
                        if (tiles[j].Value > 0)
                        {
                            isLastNonZero = false;
                            break;
                        }
                    }

                    segWidth = isLastNonZero
                        ? Math.Max(0, barTotalWidth - currentX)
                        : Math.Max(2, (int)Math.Round(barTotalWidth * ratio));
                }

                tile.Segment.Location = new Point(currentX, 0);
                tile.Segment.Size = new Size(segWidth, _pnlBookingBarContainer.ClientSize.Height);
                currentX += segWidth;
            }
        }

        /// <summary>
        /// Cập nhật panel Thống kê trạng thái phòng (DASH02) từ dữ liệu DashboardStats.
        /// </summary>
        private void RenderRoomStatusStats(DashboardStats stats)
        {
            int total = stats.TotalRooms;
            lblOccupancySummary.Text =
                $"Tỷ lệ lấp đầy: {stats.OccupancyRate:0.0}%  •  Sẵn sàng đón khách: {stats.AvailableRooms}/{total} phòng  •  Khách hàng: {stats.TotalCustomers}";

            var tiles = new (Label Count, Label Pct, Panel Fill, Panel Track, Panel Segment, int Value)[]
            {
                (lblStatusAvailableCount, lblStatusAvailablePct, pnlFillAvailable, pnlTrackAvailable, segAvailable, stats.AvailableRooms),
                (lblStatusReservedCount, lblStatusReservedPct, pnlFillReserved, pnlTrackReserved, segReserved, stats.ReservedRooms),
                (lblStatusOccupiedCount, lblStatusOccupiedPct, pnlFillOccupied, pnlTrackOccupied, segOccupied, stats.OccupiedRooms),
                (lblStatusCleaningCount, lblStatusCleaningPct, pnlFillCleaning, pnlTrackCleaning, segCleaning, stats.CleaningRooms),
                (lblStatusMaintenanceCount, lblStatusMaintenancePct, pnlFillMaintenance, pnlTrackMaintenance, segMaintenance, stats.MaintenanceRooms)
            };

            int barTotalWidth = pnlStatusBarContainer.ClientSize.Width;
            int currentX = 0;

            for (int i = 0; i < tiles.Length; i++)
            {
                var tile = tiles[i];
                double ratio = total > 0 ? (double)tile.Value / total : 0.0;
                double pct = Math.Round(ratio * 100.0, 1);

                tile.Count.Text = tile.Value.ToString();
                tile.Pct.Text = $"{pct:0.0}% tổng số phòng";

                int trackWidth = tile.Track.ClientSize.Width;
                tile.Fill.Width = total > 0 && tile.Value > 0
                    ? Math.Max(4, (int)Math.Round(trackWidth * ratio))
                    : 0;

                int segWidth = 0;
                if (total > 0 && tile.Value > 0 && barTotalWidth > 0)
                {
                    bool isLastNonZero = true;
                    for (int j = i + 1; j < tiles.Length; j++)
                    {
                        if (tiles[j].Value > 0)
                        {
                            isLastNonZero = false;
                            break;
                        }
                    }

                    segWidth = isLastNonZero
                        ? Math.Max(0, barTotalWidth - currentX)
                        : Math.Max(2, (int)Math.Round(barTotalWidth * ratio));
                }

                tile.Segment.Location = new Point(currentX, 0);
                tile.Segment.Size = new Size(segWidth, pnlStatusBarContainer.ClientSize.Height);
                currentX += segWidth;
            }
        }

        private void pnlStatusBarContainer_SizeChanged(object? sender, EventArgs e)
        {
            if (_latestStats != null)
            {
                RenderRoomStatusStats(_latestStats);
            }
        }

        private void btnRefreshDashboard_Click(object? sender, EventArgs e)
        {
            if (RefreshSession()) LoadDashboardStats();
        }

        private void btnGoToRooms_Click(object? sender, EventArgs e)
        {
            btnNavRooms.PerformClick();
        }

        // Đổi màu nút Sidebar đang chọn
        private void SetActiveTab(Button activeButton, string pageTitle)
        {
            btnNavDashboard.BackColor = _defaultNavColor;
            btnNavRooms.BackColor = _defaultNavColor;
            btnNavCustomers.BackColor = _defaultNavColor;
            btnNavBookings.BackColor = _defaultNavColor;
            btnNavCheckIn.BackColor = _defaultNavColor;
            btnNavPayments.BackColor = _defaultNavColor;
            btnNavReports.BackColor = _defaultNavColor;
            _btnNavStaff.BackColor = _defaultNavColor;

            activeButton.BackColor = _activeNavColor;
            lblPageTitle.Text = pageTitle;
        }

        private void SetDashboardVisibility(bool visible)
        {
            tlpDashboardCards.Visible = visible;
            panelRoomStatusStats.Visible = visible;
            if (_panelBookingStats != null)
            {
                _panelBookingStats.Visible = visible;
            }

        }

        // Cơ chế điều hướng: Hiển thị Dashboard
        private void ShowDashboard()
        {
            SetActiveTab(btnNavDashboard, "Tổng quan");

            // Ẩn tất cả các UserControl con nếu đang mở
            foreach (Control c in panelBody.Controls)
            {
                if (c is UserControl uc)
                {
                    uc.Visible = false;
                }
            }

            // Hiện lại các thẻ thống kê của Dashboard
            SetDashboardVisibility(true);

            LoadDashboardStats();
        }

        // Cơ chế điều hướng: Nhúng một UserControl vào panelBody (Navigation Container Pattern)
        private void ShowView(UserControl view)
        {
            // Ẩn các thành phần của Dashboard
            SetDashboardVisibility(false);

            // Ẩn các UserControl khác
            foreach (Control c in panelBody.Controls)
            {
                if (c is UserControl uc && uc != view)
                {
                    uc.Visible = false;
                }
            }

            // Nếu UserControl chưa có trong panelBody thì thêm vào
            if (!panelBody.Controls.Contains(view))
            {
                view.Dock = DockStyle.Fill;
                panelBody.Controls.Add(view);
            }

            view.Visible = true;
            view.BringToFront();
        }

        // 1. Click nút Tổng quan (Dashboard)
        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            if (RefreshSession()) ShowDashboard();
        }

        // 2. Click nút Quản lý Phòng (Module TV02)
        private void btnNavRooms_Click(object sender, EventArgs e)
        {
            if (!RefreshSession()) return;
            bool returning = _roomsControl != null;
            _roomsControl ??= new RoomsControl();
            SetActiveTab(btnNavRooms, "Phòng và loại phòng");
            ShowView(_roomsControl);
            if (returning)
                _roomsControl.Reload();
        }

        // 3. Click nút Quản lý Khách hàng (Module TV02)
        private void btnNavCustomers_Click(object sender, EventArgs e)
        {
            if (!RefreshSession()) return;
            bool returning = _customersControl != null;
            _customersControl ??= new CustomersControl();
            SetActiveTab(btnNavCustomers, "Khách hàng");
            ShowView(_customersControl);
            if (returning)
                _customersControl.Reload();
        }

        // 4. Click nút Đặt phòng (Module TV03)
        private void btnNavBookings_Click(object sender, EventArgs e)
        {
            if (!RefreshSession()) return;
            _bookingsControl ??= new BookingsControl();
            SetActiveTab(btnNavBookings, "Đặt phòng");
            ShowView(_bookingsControl);
            _bookingsControl.Reload();
        }

        // 5. Click nút Nhận / Trả phòng (Module TV03)
        private void btnNavCheckIn_Click(object sender, EventArgs e)
        {
            if (!RefreshSession()) return;
            _checkInOutControl ??= new CheckInOutControl();
            SetActiveTab(btnNavCheckIn, "Nhận và trả phòng");
            ShowView(_checkInOutControl);
            _checkInOutControl.Reload();
        }

        // 6. Click nút Báo cáo doanh thu (Module TV04)
        private void btnNavPayments_Click(object sender, EventArgs e)
        {
            if (!RefreshSession()) return;
            const string title = "Thanh toán và hóa đơn";
            _paymentsControl ??= new PaymentsControl();
            SetActiveTab(btnNavPayments, title);
            ShowView(_paymentsControl);
            _paymentsControl.Reload();
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            if (!RefreshSession() || !UserSession.IsManager) return;
            _reportsControl ??= new ReportsControl();
            SetActiveTab(btnNavReports, "Báo cáo doanh thu");
            ShowView(_reportsControl);
        }

        private void ShowStaffAccounts(object? sender, EventArgs e)
        {
            if (!RefreshSession() || !UserSession.IsManager) return;
            if (_staffControl == null)
            {
                _staffControl = new StaffAccountsControl();
                _staffControl.AccountChanged += (_, _) => RefreshSession();
            }
            SetActiveTab(_btnNavStaff, "Tài khoản nhân viên");
            ShowView(_staffControl);
            _staffControl.Reload();
        }

        private void ChangeOwnPassword(object? sender, EventArgs e)
        {
            if (!RefreshSession()) return;
            _sessionTimer.Stop();
            using var dialog = new StaffPasswordDialog(new StaffAccountService());
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                UserSession.Logout();
                AppNotification.ShowInfo(this, "Đã đổi mật khẩu. Vui lòng đăng nhập lại.", "Đổi mật khẩu thành công");
                Close();
            }
            else if (RefreshSession())
            {
                _sessionTimer.Start();
            }
        }

        // Xử lý sự kiện bấm Đăng xuất
        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (AppNotification.Confirm(
                this,
                "Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?",
                "Xác nhận đăng xuất"))
            {
                UserSession.Logout();
                this.Close();
            }
        }
    }
}
