using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using HotelBookingManagement.Business.Interfaces;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Models;
using HotelBookingManagement.UI;

namespace HotelBookingManagement.Controls
{
    public partial class ReportsControl : UserControl
    {
        private const string ReportDescription = "Thống kê doanh thu thực thu, cơ cấu phương thức thanh toán và chi tiết giao dịch theo kỳ.";
        private readonly IDashboardService _dashboardService;
        private RevenueSummary? _latestSummary;
        private List<DailyRevenueStat> _latestDailyTrend = new();
        private List<PaymentReportItem> _latestPaymentItems = new();
        private DateTime? _loadedFromDate;
        private DateTime? _loadedToDate;
        private bool _filterReady;
        private bool _isUpdatingLayout;

        private FlowLayoutPanel _flpFilterBar = null!;
        private DateTimePicker _dtpFrom = null!;
        private DateTimePicker _dtpTo = null!;
        private Button _btnFilter = null!;
        private Button _btnThisMonth = null!;
        private Button _btnLastMonth = null!;
        private Button _btnExportCsv = null!;

        private TableLayoutPanel _tlpKpi = null!;
        private Label _lblCompletedRevValue = null!;
        private Label _lblCompletedRevSub = null!;
        private Label _lblTxCountValue = null!;
        private Label _lblTxCountSub = null!;
        private Label _lblPendingRevValue = null!;
        private Label _lblPendingRevSub = null!;
        private Label _lblRefundedRevValue = null!;
        private Label _lblRefundedRevSub = null!;

        private Label _lblMethodHeader = null!;
        private Panel _pnlMethodBar = null!;
        private Panel _segCash = null!;
        private Panel _segTransfer = null!;
        private Panel _segCard = null!;
        private TableLayoutPanel _tlpMethods = null!;
        private Label _lblCashValue = null!;
        private Label _lblTransferValue = null!;
        private Label _lblCardValue = null!;

        private TabControl _tabReport = null!;
        private DataGridView _dgvDailyRevenue = null!;
        private DataGridView _dgvPaymentDetails = null!;

        public ReportsControl()
        {
            InitializeComponent();
            _dashboardService = new DashboardService(new DashboardRepository());

            lblSub.Text = ReportDescription;
            InitializeReportLayout();

            Load += (_, _) => LoadReportData();
            VisibleChanged += (_, _) =>
            {
                if (Visible && _filterReady)
                {
                    LoadReportData();
                }
            };
        }

        private void InitializeReportLayout()
        {
            panelContainer.Controls.Clear();
            panelContainer.AutoScroll = true;
            panelContainer.AutoScrollMargin = new Size(0, 12);

            int innerWidth = Math.Max(200, panelContainer.ClientSize.Width - 32);

            // 1. Thanh lọc dùng FlowLayoutPanel tự xuống dòng khi thu nhỏ cửa sổ
            _flpFilterBar = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                Location = new Point(16, 10),
                Margin = Padding.Empty,
                MaximumSize = new Size(innerWidth, 0),
                MinimumSize = new Size(innerWidth, 34),
                Padding = Padding.Empty,
                Size = new Size(innerWidth, 34),
                WrapContents = true
            };

            var lblFrom = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(91, 107, 120),
                Margin = new Padding(0, 3, 4, 3),
                Size = new Size(28, 28),
                Text = "Từ:",
                TextAlign = ContentAlignment.MiddleLeft
            };

            _dtpFrom = new DateTimePicker
            {
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Custom,
                Margin = new Padding(0, 4, 10, 3),
                Size = new Size(114, 25)
            };

            var lblTo = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(91, 107, 120),
                Margin = new Padding(0, 3, 4, 3),
                Size = new Size(34, 28),
                Text = "Đến:",
                TextAlign = ContentAlignment.MiddleLeft
            };

            _dtpTo = new DateTimePicker
            {
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Custom,
                Margin = new Padding(0, 4, 10, 3),
                Size = new Size(114, 25)
            };

            _btnFilter = CreateActionButton("Lọc báo cáo", Color.FromArgb(13, 110, 253), Color.White, new Size(96, 28));
            AppButtonStyler.Apply(_btnFilter, AppButtonVariant.Primary);
            _btnFilter.Margin = new Padding(0, 3, 8, 3);
            _btnFilter.Click += (_, _) => LoadReportData();

            _btnThisMonth = CreateOutlineButton("Tháng này", new Size(86, 28));
            AppButtonStyler.Apply(_btnThisMonth, AppButtonVariant.Secondary);
            _btnThisMonth.Margin = new Padding(0, 3, 8, 3);
            _btnThisMonth.Click += (_, _) =>
            {
                SetDateRange(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today);
            };

            _btnLastMonth = CreateOutlineButton("Tháng trước", new Size(94, 28));
            AppButtonStyler.Apply(_btnLastMonth, AppButtonVariant.Secondary);
            _btnLastMonth.Margin = new Padding(0, 3, 8, 3);
            _btnLastMonth.Click += (_, _) =>
            {
                DateTime firstThisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                DateTime firstLastMonth = firstThisMonth.AddMonths(-1);
                DateTime lastDayLastMonth = firstThisMonth.AddDays(-1);
                SetDateRange(firstLastMonth, lastDayLastMonth);
            };

            _btnExportCsv = CreateActionButton("⬇ Xuất CSV", Color.FromArgb(33, 132, 91), Color.White, new Size(104, 28));
            AppButtonStyler.Apply(_btnExportCsv, AppButtonVariant.Success);
            _btnExportCsv.Margin = new Padding(0, 3, 0, 3);
            _btnExportCsv.Enabled = false;
            _btnExportCsv.Click += (_, _) => ExportReportToCsv();

            _flpFilterBar.Controls.AddRange(new Control[]
            {
                lblFrom,
                _dtpFrom,
                lblTo,
                _dtpTo,
                _btnFilter,
                _btnThisMonth,
                _btnLastMonth,
                _btnExportCsv
            });

            _dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            _dtpTo.Value = DateTime.Today;
            _dtpFrom.ValueChanged += (_, _) => { if (_filterReady) LoadReportData(); };
            _dtpTo.ValueChanged += (_, _) => { if (_filterReady) LoadReportData(); };
            _filterReady = true;

            // 2. Hàng 4 thẻ KPI doanh thu
            _tlpKpi = new TableLayoutPanel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                ColumnCount = 4,
                Location = new Point(16, 48),
                RowCount = 1,
                Size = new Size(innerWidth, 82)
            };
            for (int i = 0; i < 4; i++)
            {
                _tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            _tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _tlpKpi.Controls.Add(CreateKpiCard(
                "DOANH THU THỰC THU",
                Color.FromArgb(33, 132, 91),
                Color.White,
                new Padding(0, 0, 6, 0),
                out _lblCompletedRevValue,
                out _lblCompletedRevSub), 0, 0);

            _tlpKpi.Controls.Add(CreateKpiCard(
                "GIAO DỊCH HOÀN TẤT",
                Color.FromArgb(13, 110, 253),
                Color.White,
                new Padding(4, 0, 4, 0),
                out _lblTxCountValue,
                out _lblTxCountSub), 1, 0);

            _tlpKpi.Controls.Add(CreateKpiCard(
                "CHỜ THANH TOÁN",
                Color.FromArgb(201, 106, 10),
                Color.White,
                new Padding(4, 0, 4, 0),
                out _lblPendingRevValue,
                out _lblPendingRevSub), 2, 0);

            _tlpKpi.Controls.Add(CreateKpiCard(
                "ĐÃ HOÀN TIỀN",
                Color.FromArgb(185, 56, 56),
                Color.White,
                new Padding(6, 0, 0, 0),
                out _lblRefundedRevValue,
                out _lblRefundedRevSub), 3, 0);

            // 3. Cơ cấu doanh thu theo phương thức thanh toán
            _lblMethodHeader = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 54),
                Location = new Point(16, 138),
                Text = "Cơ cấu doanh thu thực thu theo phương thức thanh toán"
            };

            _segCash = new Panel { BackColor = Color.FromArgb(33, 132, 91), Location = Point.Empty, Size = new Size(0, 10) };
            _segTransfer = new Panel { BackColor = Color.FromArgb(13, 110, 253), Location = Point.Empty, Size = new Size(0, 10) };
            _segCard = new Panel { BackColor = Color.FromArgb(111, 66, 193), Location = Point.Empty, Size = new Size(0, 10) };

            _pnlMethodBar = new Panel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                BackColor = Color.FromArgb(237, 241, 244),
                Location = new Point(16, 160),
                Size = new Size(innerWidth, 10)
            };
            _pnlMethodBar.Controls.AddRange(new Control[] { _segCard, _segTransfer, _segCash });
            _pnlMethodBar.SizeChanged += (_, _) =>
            {
                if (_latestSummary != null)
                {
                    RenderPaymentMethodBar(_latestSummary);
                }
            };

            _tlpMethods = new TableLayoutPanel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                ColumnCount = 3,
                Location = new Point(16, 176),
                RowCount = 1,
                Size = new Size(innerWidth, 48)
            };
            for (int i = 0; i < 3; i++)
            {
                _tlpMethods.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            }
            _tlpMethods.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _tlpMethods.Controls.Add(CreateMethodTile(
                "● Tiền mặt (CASH)",
                Color.FromArgb(229, 245, 236),
                Color.FromArgb(33, 132, 91),
                new Padding(0, 0, 6, 0),
                out _lblCashValue), 0, 0);

            _tlpMethods.Controls.Add(CreateMethodTile(
                "● Chuyển khoản (BANK_TRANSFER)",
                Color.FromArgb(232, 241, 252),
                Color.FromArgb(13, 110, 253),
                new Padding(4, 0, 4, 0),
                out _lblTransferValue), 1, 0);

            _tlpMethods.Controls.Add(CreateMethodTile(
                "● Thẻ tín dụng (CREDIT_CARD)",
                Color.FromArgb(243, 236, 252),
                Color.FromArgb(111, 66, 193),
                new Padding(6, 0, 0, 0),
                out _lblCardValue), 2, 0);

            // 4. Hai tab bảng dữ liệu báo cáo (giữ chiều cao tối thiểu 220px để cuộn dọc được khi cửa sổ hẹp)
            _tabReport = new TabControl
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(16, 232),
                Size = new Size(innerWidth, 220)
            };

            var tabDaily = new TabPage("Doanh thu theo ngày");
            _dgvDailyRevenue = CreateStyledGrid();
            _dgvDailyRevenue.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DailyRevenueStat.StatDate),
                HeaderText = "Ngày thanh toán",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });
            _dgvDailyRevenue.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DailyRevenueStat.TransactionCount),
                HeaderText = "Số giao dịch",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N0"
                }
            });
            _dgvDailyRevenue.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DailyRevenueStat.Revenue),
                HeaderText = "Doanh thu thực thu (VNĐ)",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N2"
                }
            });
            tabDaily.Controls.Add(_dgvDailyRevenue);

            var tabDetails = new TabPage("Chi tiết giao dịch thanh toán");
            _dgvPaymentDetails = CreateStyledGrid();
            _dgvPaymentDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(PaymentReportItem.PaymentId),
                HeaderText = "Mã TT",
                FillWeight = 55
            });
            _dgvPaymentDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(PaymentReportItem.BookingId),
                HeaderText = "Mã Booking",
                FillWeight = 70
            });
            _dgvPaymentDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(PaymentReportItem.CustomerName),
                HeaderText = "Khách hàng",
                FillWeight = 135
            });
            _dgvPaymentDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(PaymentReportItem.PaymentDate),
                HeaderText = "Thời gian thanh toán",
                FillWeight = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
            _dgvPaymentDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(PaymentReportItem.PaymentMethodDisplay),
                HeaderText = "Phương thức",
                FillWeight = 95
            });
            _dgvPaymentDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(PaymentReportItem.Amount),
                HeaderText = "Số tiền (VNĐ)",
                FillWeight = 95,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N2"
                }
            });
            _dgvPaymentDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(PaymentReportItem.StatusDisplay),
                HeaderText = "Trạng thái",
                FillWeight = 85
            });
            tabDetails.Controls.Add(_dgvPaymentDetails);

            _tabReport.TabPages.Add(tabDaily);
            _tabReport.TabPages.Add(tabDetails);

            panelContainer.Controls.AddRange(new Control[]
            {
                _flpFilterBar,
                _tlpKpi,
                _lblMethodHeader,
                _pnlMethodBar,
                _tlpMethods,
                _tabReport
            });

            _flpFilterBar.SizeChanged += (_, _) => UpdateReportLayoutPositions();
            panelContainer.SizeChanged += (_, _) => UpdateReportLayoutPositions();

            UpdateReportLayoutPositions();
        }

        private void UpdateReportLayoutPositions()
        {
            if (_isUpdatingLayout || _flpFilterBar == null || _tlpKpi == null || _tabReport == null)
            {
                return;
            }

            _isUpdatingLayout = true;
            try
            {
                int innerWidth = Math.Max(200, panelContainer.ClientSize.Width - 32);

                _flpFilterBar.MaximumSize = new Size(innerWidth, 0);
                _flpFilterBar.MinimumSize = new Size(innerWidth, 34);
                _flpFilterBar.Width = innerWidth;

                _tlpKpi.Top = _flpFilterBar.Bottom + 8;
                _tlpKpi.Width = innerWidth;

                _lblMethodHeader.Top = _tlpKpi.Bottom + 8;

                _pnlMethodBar.Top = _lblMethodHeader.Bottom + 4;
                _pnlMethodBar.Width = innerWidth;

                _tlpMethods.Top = _pnlMethodBar.Bottom + 6;
                _tlpMethods.Width = innerWidth;

                _tabReport.Top = _tlpMethods.Bottom + 8;
                _tabReport.Width = innerWidth;

                int contentTopInVirtual = _tabReport.Top - panelContainer.AutoScrollPosition.Y;
                int availableHeight = panelContainer.ClientSize.Height - contentTopInVirtual - 12;
                _tabReport.Height = Math.Max(220, availableHeight);
            }
            finally
            {
                _isUpdatingLayout = false;
            }
        }

        private void SetDateRange(DateTime fromDate, DateTime toDate)
        {
            _filterReady = false;
            _btnExportCsv.Enabled = false;
            _dtpFrom.Value = fromDate.Date;
            _dtpTo.Value = toDate.Date;
            _filterReady = true;
            LoadReportData();
        }

        private void LoadReportData()
        {
            _btnExportCsv.Enabled = false;

            DateTime fromDate = _dtpFrom.Value.Date;
            DateTime toDate = _dtpTo.Value.Date;

            if (fromDate > toDate)
            {
                const string message = "Ngày bắt đầu không được lớn hơn ngày kết thúc.";
                ClearReport(message);
                AppNotification.ShowWarning(this, message, "Khoảng ngày không hợp lệ");
                return;
            }

            try
            {
                using var loading = AppButtonStyler.BeginLoading(_btnFilter, "Đang tải...");
                // Tải cả 3 phần vào biến tạm; chỉ cập nhật dữ liệu và kỳ báo cáo khi cả 3 thành công
                RevenueSummary summary = _dashboardService.GetRevenueSummary(fromDate, toDate);
                List<DailyRevenueStat> dailyTrend = _dashboardService.GetDailyRevenueTrend(fromDate, toDate);
                List<PaymentReportItem> paymentItems = _dashboardService.GetPaymentReportItems(fromDate, toDate);

                _latestSummary = summary;
                _latestDailyTrend = dailyTrend;
                _latestPaymentItems = paymentItems;
                _loadedFromDate = fromDate;
                _loadedToDate = toDate;

                RenderSummary(summary);
                RenderPaymentMethodBar(summary);

                _dgvDailyRevenue.DataSource = dailyTrend;
                _dgvPaymentDetails.DataSource = paymentItems;

                lblSub.Text = ReportDescription;
                _btnExportCsv.Enabled = true;
            }
            catch (ArgumentException ex)
            {
                ClearReport(ex.Message);
                AppNotification.ShowWarning(this, ex.Message, "Khoảng ngày không hợp lệ");
            }
            catch (Exception ex)
            {
                ClearReport("Không tải được báo cáo. Vui lòng thử lọc lại.");
                AppNotification.ShowWarning(this, $"Không thể tải báo cáo doanh thu: {ex.Message}", "Lỗi dữ liệu");
            }
        }

        private void ClearReport(string message)
        {
            _latestSummary = null;
            _loadedFromDate = null;
            _loadedToDate = null;
            _latestDailyTrend = new();
            _latestPaymentItems = new();
            _dgvDailyRevenue.DataSource = null;
            _dgvPaymentDetails.DataSource = null;
            _btnExportCsv.Enabled = false;

            _lblCompletedRevValue.Text = "—";
            _lblTxCountValue.Text = "—";
            _lblPendingRevValue.Text = "—";
            _lblRefundedRevValue.Text = "—";
            _lblCashValue.Text = "—";
            _lblTransferValue.Text = "—";
            _lblCardValue.Text = "—";
            _lblCompletedRevSub.Text = string.Empty;
            _lblPendingRevSub.Text = string.Empty;
            _lblRefundedRevSub.Text = string.Empty;
            RenderPaymentMethodBar(null);
            lblSub.Text = message;
        }

        private void RenderSummary(RevenueSummary summary)
        {
            _lblCompletedRevValue.Text = $"{summary.CompletedRevenue:N2} đ";
            _lblCompletedRevSub.Text = $"TB/giao dịch: {summary.AverageTransactionValue:N2} đ";

            _lblTxCountValue.Text = summary.CompletedTransactionCount.ToString("N0");
            _lblTxCountSub.Text = "Giao dịch đã thu tiền";

            _lblPendingRevValue.Text = $"{summary.PendingRevenue:N2} đ";
            _lblPendingRevSub.Text = $"{summary.PendingTransactionCount:N0} giao dịch chờ xử lý";

            _lblRefundedRevValue.Text = $"{summary.RefundedRevenue:N2} đ";
            _lblRefundedRevSub.Text = $"{summary.RefundedTransactionCount:N0} giao dịch đã hoàn";

            decimal total = summary.CompletedRevenue;
            _lblCashValue.Text = FormatMethodValue(summary.CashRevenue, total);
            _lblTransferValue.Text = FormatMethodValue(summary.BankTransferRevenue, total);
            _lblCardValue.Text = FormatMethodValue(summary.CreditCardRevenue, total);
        }

        private static string FormatMethodValue(decimal amount, decimal total)
        {
            double pct = total > 0m ? Math.Round((double)(amount * 100m / total), 1) : 0.0;
            return $"{amount:N2} đ ({pct:0.0}%)";
        }

        private void RenderPaymentMethodBar(RevenueSummary? summary)
        {
            decimal total = summary?.CompletedRevenue ?? 0m;
            int barWidth = _pnlMethodBar.ClientSize.Width;
            int height = _pnlMethodBar.ClientSize.Height;

            var segments = new (Panel Seg, decimal Value)[]
            {
                (_segCash, summary?.CashRevenue ?? 0m),
                (_segTransfer, summary?.BankTransferRevenue ?? 0m),
                (_segCard, summary?.CreditCardRevenue ?? 0m)
            };

            int currentX = 0;
            for (int i = 0; i < segments.Length; i++)
            {
                var item = segments[i];
                int segWidth = 0;

                if (total > 0m && item.Value > 0m && barWidth > 0)
                {
                    bool isLastNonZero = true;
                    for (int j = i + 1; j < segments.Length; j++)
                    {
                        if (segments[j].Value > 0m)
                        {
                            isLastNonZero = false;
                            break;
                        }
                    }

                    double ratio = (double)(item.Value / total);
                    segWidth = isLastNonZero
                        ? Math.Max(0, barWidth - currentX)
                        : Math.Max(2, (int)Math.Round(barWidth * ratio));
                }

                item.Seg.Location = new Point(currentX, 0);
                item.Seg.Size = new Size(segWidth, height);
                currentX += segWidth;
            }
        }

        private void ExportReportToCsv()
        {
            if (_latestSummary == null || !_loadedFromDate.HasValue || !_loadedToDate.HasValue || !_btnExportCsv.Enabled)
            {
                MessageBox.Show("Chưa có dữ liệu báo cáo hợp lệ để xuất.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime fromDate = _loadedFromDate.Value;
            DateTime toDate = _loadedToDate.Value;

            using var dialog = new SaveFileDialog
            {
                Title = "Xuất báo cáo doanh thu ra CSV",
                Filter = "CSV file (*.csv)|*.csv",
                FileName = $"BaoCaoDoanhThu_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.csv"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                WriteReportCsv(dialog.FileName, fromDate, toDate, _latestSummary);
                MessageBox.Show($"Đã xuất báo cáo thành công:\n{dialog.FileName}", "Xuất CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể xuất file CSV: {ex.Message}", "Lỗi xuất file",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WriteReportCsv(string filePath, DateTime fromDate, DateTime toDate, RevenueSummary summary)
        {
            // CSV dùng dấu phẩy phân cột và dấu chấm cho phần thập phân ở mọi thiết lập vùng.
            var sb = new StringBuilder();
            sb.AppendLine(FormattableString.Invariant($"BAO CAO DOANH THU TU {fromDate:dd/MM/yyyy} DEN {toDate:dd/MM/yyyy}"));
            sb.AppendLine("Chi tieu,So giao dich,So tien (VND)");
            sb.AppendLine(FormattableString.Invariant($"Doanh thu thuc thu (COMPLETED),{summary.CompletedTransactionCount},{summary.CompletedRevenue:F2}"));
            sb.AppendLine(FormattableString.Invariant($"Cho thanh toan (PENDING),{summary.PendingTransactionCount},{summary.PendingRevenue:F2}"));
            sb.AppendLine(FormattableString.Invariant($"Da hoan tien (REFUNDED),{summary.RefundedTransactionCount},{summary.RefundedRevenue:F2}"));
            sb.AppendLine();

            sb.AppendLine("DOANH THU THEO NGAY");
            sb.AppendLine("Ngay,So giao dich,Doanh thu (VND)");
            foreach (var day in _latestDailyTrend)
            {
                sb.AppendLine(FormattableString.Invariant($"{day.StatDate:dd/MM/yyyy},{day.TransactionCount},{day.Revenue:F2}"));
            }
            sb.AppendLine();

            sb.AppendLine("CHI TIET GIAO DICH THANH TOAN");
            sb.AppendLine("Ma TT,Ma Booking,Khach hang,Thoi gian thanh toan,Phuong thuc,So tien (VND),Trang thai");
            foreach (var payment in _latestPaymentItems)
            {
                sb.AppendLine(string.Join(",",
                    payment.PaymentId,
                    payment.BookingId,
                    EscapeCsv(payment.CustomerName),
                    payment.PaymentDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
                    EscapeCsv(payment.PaymentMethodDisplay),
                    payment.Amount.ToString("F2", CultureInfo.InvariantCulture),
                    EscapeCsv(payment.StatusDisplay)));
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        private static string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }

            return value;
        }

        private static Panel CreateKpiCard(
            string title,
            Color bgColor,
            Color fgColor,
            Padding margin,
            out Label lblValue,
            out Label lblSub)
        {
            var card = new Panel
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
                Size = new Size(165, 18),
                Text = title
            };

            lblValue = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = fgColor,
                Location = new Point(10, 28),
                Size = new Size(165, 28),
                Text = "0 đ"
            };

            lblSub = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 8F),
                ForeColor = fgColor,
                Location = new Point(10, 58),
                Size = new Size(165, 18),
                Text = string.Empty
            };

            card.Controls.Add(lblSub);
            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            return card;
        }

        private static Panel CreateMethodTile(
            string title,
            Color bgColor,
            Color fgColor,
            Padding margin,
            out Label lblValue)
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
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = fgColor,
                Location = new Point(8, 5),
                Size = new Size(220, 17),
                Text = title
            };

            lblValue = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = fgColor,
                Location = new Point(8, 24),
                Size = new Size(220, 20),
                Text = "0 đ (0.0%)"
            };

            tile.Controls.Add(lblValue);
            tile.Controls.Add(lblTitle);
            return tile;
        }

        private static DataGridView CreateStyledGrid()
        {
            var grid = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            DataGridViewStyler.ApplyStandardStyle(grid);
            return grid;
        }

        private static Button CreateActionButton(string text, Color backColor, Color foreColor, Size size)
        {
            var btn = new Button
            {
                BackColor = backColor,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = foreColor,
                Size = size,
                Text = text,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Button CreateOutlineButton(string text, Size size)
        {
            var btn = new Button
            {
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(23, 43, 58),
                Size = size,
                Text = text,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(220, 228, 234);
            btn.FlatAppearance.BorderSize = 1;
            return btn;
        }
    }
}
