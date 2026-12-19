using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using HotelBookingManagement.Business.Interfaces;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Controls
{
    public partial class ReportsControl : UserControl
    {
        private readonly IDashboardService _dashboardService;
        private RevenueSummary? _latestSummary;
        private List<DailyRevenueStat> _latestDailyTrend = new();
        private List<PaymentReportItem> _latestPaymentItems = new();
        private bool _filterReady;

        private DateTimePicker _dtpFrom = null!;
        private DateTimePicker _dtpTo = null!;

        private Label _lblCompletedRevValue = null!;
        private Label _lblCompletedRevSub = null!;
        private Label _lblTxCountValue = null!;
        private Label _lblTxCountSub = null!;
        private Label _lblPendingRevValue = null!;
        private Label _lblPendingRevSub = null!;
        private Label _lblRefundedRevValue = null!;
        private Label _lblRefundedRevSub = null!;

        private Panel _pnlMethodBar = null!;
        private Panel _segCash = null!;
        private Panel _segTransfer = null!;
        private Panel _segCard = null!;
        private Label _lblCashValue = null!;
        private Label _lblTransferValue = null!;
        private Label _lblCardValue = null!;

        private DataGridView _dgvDailyRevenue = null!;
        private DataGridView _dgvPaymentDetails = null!;

        public ReportsControl()
        {
            InitializeComponent();
            _dashboardService = new DashboardService(new DashboardRepository());

            lblSub.Text = "Thống kê doanh thu thực thu, cơ cấu phương thức thanh toán và chi tiết giao dịch theo kỳ.";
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
            int innerWidth = panelContainer.ClientSize.Width - 32;

            // 1. Thanh lọc ngày và thao tác nhanh
            var lblFrom = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(91, 107, 120),
                Location = new Point(16, 17),
                Text = "Từ:"
            };

            _dtpFrom = new DateTimePicker
            {
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Custom,
                Location = new Point(46, 13),
                Size = new Size(118, 25)
            };

            var lblTo = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(91, 107, 120),
                Location = new Point(174, 17),
                Text = "Đến:"
            };

            _dtpTo = new DateTimePicker
            {
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Custom,
                Location = new Point(214, 13),
                Size = new Size(118, 25)
            };

            var btnFilter = CreateActionButton("Lọc báo cáo", Color.FromArgb(13, 110, 253), Color.White, new Point(342, 12), new Size(96, 27));
            btnFilter.Click += (_, _) => LoadReportData();

            var btnThisMonth = CreateOutlineButton("Tháng này", new Point(446, 12), new Size(86, 27));
            btnThisMonth.Click += (_, _) =>
            {
                SetDateRange(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today);
            };

            var btnLastMonth = CreateOutlineButton("Tháng trước", new Point(538, 12), new Size(94, 27));
            btnLastMonth.Click += (_, _) =>
            {
                DateTime firstThisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                DateTime firstLastMonth = firstThisMonth.AddMonths(-1);
                DateTime lastDayLastMonth = firstThisMonth.AddDays(-1);
                SetDateRange(firstLastMonth, lastDayLastMonth);
            };

            var btnExportCsv = CreateActionButton("⬇ Xuất CSV", Color.FromArgb(33, 132, 91), Color.White,
                new Point(panelContainer.ClientSize.Width - 16 - 104, 12), new Size(104, 27));
            btnExportCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportCsv.Click += (_, _) => ExportReportToCsv();

            _dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            _dtpTo.Value = DateTime.Today;
            _dtpFrom.ValueChanged += (_, _) => { if (_filterReady) LoadReportData(); };
            _dtpTo.ValueChanged += (_, _) => { if (_filterReady) LoadReportData(); };
            _filterReady = true;

            // 2. Hàng 4 thẻ KPI doanh thu
            var tlpKpi = new TableLayoutPanel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 4,
                Location = new Point(16, 48),
                RowCount = 1,
                Size = new Size(innerWidth, 82)
            };
            for (int i = 0; i < 4; i++)
            {
                tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            tlpKpi.Controls.Add(CreateKpiCard(
                "DOANH THU THỰC THU",
                Color.FromArgb(33, 132, 91),
                Color.White,
                new Padding(0, 0, 6, 0),
                out _lblCompletedRevValue,
                out _lblCompletedRevSub), 0, 0);

            tlpKpi.Controls.Add(CreateKpiCard(
                "GIAO DỊCH HOÀN TẤT",
                Color.FromArgb(13, 110, 253),
                Color.White,
                new Padding(4, 0, 4, 0),
                out _lblTxCountValue,
                out _lblTxCountSub), 1, 0);

            tlpKpi.Controls.Add(CreateKpiCard(
                "CHỜ THANH TOÁN",
                Color.FromArgb(201, 106, 10),
                Color.White,
                new Padding(4, 0, 4, 0),
                out _lblPendingRevValue,
                out _lblPendingRevSub), 2, 0);

            tlpKpi.Controls.Add(CreateKpiCard(
                "ĐÃ HOÀN TIỀN",
                Color.FromArgb(185, 56, 56),
                Color.White,
                new Padding(6, 0, 0, 0),
                out _lblRefundedRevValue,
                out _lblRefundedRevSub), 3, 0);

            // 3. Cơ cấu doanh thu theo phương thức thanh toán
            var lblMethodHeader = new Label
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
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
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

            var tlpMethods = new TableLayoutPanel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 3,
                Location = new Point(16, 176),
                RowCount = 1,
                Size = new Size(innerWidth, 48)
            };
            for (int i = 0; i < 3; i++)
            {
                tlpMethods.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            }
            tlpMethods.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            tlpMethods.Controls.Add(CreateMethodTile(
                "● Tiền mặt (CASH)",
                Color.FromArgb(229, 245, 236),
                Color.FromArgb(33, 132, 91),
                new Padding(0, 0, 6, 0),
                out _lblCashValue), 0, 0);

            tlpMethods.Controls.Add(CreateMethodTile(
                "● Chuyển khoản (BANK_TRANSFER)",
                Color.FromArgb(232, 241, 252),
                Color.FromArgb(13, 110, 253),
                new Padding(4, 0, 4, 0),
                out _lblTransferValue), 1, 0);

            tlpMethods.Controls.Add(CreateMethodTile(
                "● Thẻ tín dụng (CREDIT_CARD)",
                Color.FromArgb(243, 236, 252),
                Color.FromArgb(111, 66, 193),
                new Padding(6, 0, 0, 0),
                out _lblCardValue), 2, 0);

            // 4. Hai tab bảng dữ liệu báo cáo
            var tabReport = new TabControl
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(16, 232),
                Size = new Size(innerWidth, panelContainer.ClientSize.Height - 244)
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
                    Format = "N0"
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
                    Format = "N0"
                }
            });
            _dgvPaymentDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(PaymentReportItem.StatusDisplay),
                HeaderText = "Trạng thái",
                FillWeight = 85
            });
            tabDetails.Controls.Add(_dgvPaymentDetails);

            tabReport.TabPages.Add(tabDaily);
            tabReport.TabPages.Add(tabDetails);

            panelContainer.Controls.AddRange(new Control[]
            {
                lblFrom,
                _dtpFrom,
                lblTo,
                _dtpTo,
                btnFilter,
                btnThisMonth,
                btnLastMonth,
                btnExportCsv,
                tlpKpi,
                lblMethodHeader,
                _pnlMethodBar,
                tlpMethods,
                tabReport
            });
        }

        private void SetDateRange(DateTime fromDate, DateTime toDate)
        {
            _filterReady = false;
            _dtpFrom.Value = fromDate.Date;
            _dtpTo.Value = toDate.Date;
            _filterReady = true;
            LoadReportData();
        }

        private void LoadReportData()
        {
            try
            {
                DateTime fromDate = _dtpFrom.Value.Date;
                DateTime toDate = _dtpTo.Value.Date;

                _latestSummary = _dashboardService.GetRevenueSummary(fromDate, toDate);
                _latestDailyTrend = _dashboardService.GetDailyRevenueTrend(fromDate, toDate);
                _latestPaymentItems = _dashboardService.GetPaymentReportItems(fromDate, toDate);

                RenderSummary(_latestSummary);
                RenderPaymentMethodBar(_latestSummary);

                _dgvDailyRevenue.DataSource = _latestDailyTrend;
                _dgvPaymentDetails.DataSource = _latestPaymentItems;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Khoảng ngày không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải báo cáo doanh thu: {ex.Message}", "Lỗi dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RenderSummary(RevenueSummary summary)
        {
            _lblCompletedRevValue.Text = $"{summary.CompletedRevenue:N0} đ";
            _lblCompletedRevSub.Text = $"TB/giao dịch: {summary.AverageTransactionValue:N0} đ";

            _lblTxCountValue.Text = summary.CompletedTransactionCount.ToString("N0");
            _lblTxCountSub.Text = "Giao dịch đã thu tiền";

            _lblPendingRevValue.Text = $"{summary.PendingRevenue:N0} đ";
            _lblPendingRevSub.Text = $"{summary.PendingTransactionCount:N0} giao dịch chờ xử lý";

            _lblRefundedRevValue.Text = $"{summary.RefundedRevenue:N0} đ";
            _lblRefundedRevSub.Text = $"{summary.RefundedTransactionCount:N0} giao dịch đã hoàn";

            decimal total = summary.CompletedRevenue;
            _lblCashValue.Text = FormatMethodValue(summary.CashRevenue, total);
            _lblTransferValue.Text = FormatMethodValue(summary.BankTransferRevenue, total);
            _lblCardValue.Text = FormatMethodValue(summary.CreditCardRevenue, total);
        }

        private static string FormatMethodValue(decimal amount, decimal total)
        {
            double pct = total > 0m ? Math.Round((double)(amount * 100m / total), 1) : 0.0;
            return $"{amount:N0} đ ({pct:0.0}%)";
        }

        private void RenderPaymentMethodBar(RevenueSummary summary)
        {
            decimal total = summary.CompletedRevenue;
            int barWidth = _pnlMethodBar.ClientSize.Width;
            int height = _pnlMethodBar.ClientSize.Height;

            var segments = new (Panel Seg, decimal Value)[]
            {
                (_segCash, summary.CashRevenue),
                (_segTransfer, summary.BankTransferRevenue),
                (_segCard, summary.CreditCardRevenue)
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
            if (_latestSummary == null)
            {
                MessageBox.Show("Chưa có dữ liệu báo cáo để xuất.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime fromDate = _dtpFrom.Value.Date;
            DateTime toDate = _dtpTo.Value.Date;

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
                var sb = new StringBuilder();
                sb.AppendLine($"BAO CAO DOANH THU TU {fromDate:dd/MM/yyyy} DEN {toDate:dd/MM/yyyy}");
                sb.AppendLine("Chi tieu,So giao dich,So tien (VND)");
                sb.AppendLine($"Doanh thu thuc thu (COMPLETED),{_latestSummary.CompletedTransactionCount},{_latestSummary.CompletedRevenue:0}");
                sb.AppendLine($"Cho thanh toan (PENDING),{_latestSummary.PendingTransactionCount},{_latestSummary.PendingRevenue:0}");
                sb.AppendLine($"Da hoan tien (REFUNDED),{_latestSummary.RefundedTransactionCount},{_latestSummary.RefundedRevenue:0}");
                sb.AppendLine();

                sb.AppendLine("DOANH THU THEO NGAY");
                sb.AppendLine("Ngay,So giao dich,Doanh thu (VND)");
                foreach (var d in _latestDailyTrend)
                {
                    sb.AppendLine($"{d.StatDate:dd/MM/yyyy},{d.TransactionCount},{d.Revenue:0}");
                }
                sb.AppendLine();

                sb.AppendLine("CHI TIET GIAO DICH THANH TOAN");
                sb.AppendLine("Ma TT,Ma Booking,Khach hang,Thoi gian thanh toan,Phuong thuc,So tien (VND),Trang thai");
                foreach (var p in _latestPaymentItems)
                {
                    sb.AppendLine(string.Join(",",
                        p.PaymentId,
                        p.BookingId,
                        EscapeCsv(p.CustomerName),
                        p.PaymentDate.ToString("dd/MM/yyyy HH:mm"),
                        EscapeCsv(p.PaymentMethodDisplay),
                        p.Amount.ToString("0"),
                        EscapeCsv(p.StatusDisplay)));
                }

                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
                MessageBox.Show($"Đã xuất báo cáo thành công:\n{dialog.FileName}", "Xuất CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể xuất file CSV: {ex.Message}", "Lỗi xuất file",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            return new DataGridView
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
        }

        private static Button CreateActionButton(string text, Color backColor, Color foreColor, Point location, Size size)
        {
            var btn = new Button
            {
                BackColor = backColor,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = foreColor,
                Location = location,
                Size = size,
                Text = text,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Button CreateOutlineButton(string text, Point location, Size size)
        {
            var btn = new Button
            {
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(23, 43, 58),
                Location = location,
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
