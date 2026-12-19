using System.Drawing;
using System.Windows.Forms;

namespace HotelBookingManagement.Forms
{
	partial class MainForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			panelTop = new Panel();
			lblAppTitle = new Label();
			lblUserGreeting = new Label();
			btnLogout = new Button();
			panelSidebar = new Panel();
			btnNavDashboard = new Button();
			btnNavRooms = new Button();
			btnNavCustomers = new Button();
			btnNavBookings = new Button();
			btnNavCheckIn = new Button();
			btnNavPayments = new Button();
			btnNavReports = new Button();
			lblSidebarFooter = new Label();
			panelContent = new Panel();
			panelBody = new Panel();
			tlpDashboardCards = new TableLayoutPanel();
			panelCardRooms = new Panel();
			lblCardRoomsValue = new Label();
			lblCardRoomsTitle = new Label();
			panelCardAvailable = new Panel();
			lblCardAvailableValue = new Label();
			lblCardAvailableTitle = new Label();
			panelCardOccupied = new Panel();
			lblCardOccupiedValue = new Label();
			lblCardOccupiedTitle = new Label();
			panelCardBookings = new Panel();
			lblCardBookingsValue = new Label();
			lblCardBookingsTitle = new Label();
			panelRoomStatusStats = new Panel();
			lblRoomStatsTitle = new Label();
			lblOccupancySummary = new Label();
			btnRefreshDashboard = new Button();
			btnGoToRooms = new Button();
			pnlStatusBarContainer = new Panel();
			segAvailable = new Panel();
			segReserved = new Panel();
			segOccupied = new Panel();
			segCleaning = new Panel();
			segMaintenance = new Panel();
			tlpRoomStatuses = new TableLayoutPanel();
			pnlStatusAvailable = new Panel();
			lblStatusAvailableTitle = new Label();
			lblStatusAvailableCount = new Label();
			lblStatusAvailablePct = new Label();
			pnlTrackAvailable = new Panel();
			pnlFillAvailable = new Panel();
			pnlStatusReserved = new Panel();
			lblStatusReservedTitle = new Label();
			lblStatusReservedCount = new Label();
			lblStatusReservedPct = new Label();
			pnlTrackReserved = new Panel();
			pnlFillReserved = new Panel();
			pnlStatusOccupied = new Panel();
			lblStatusOccupiedTitle = new Label();
			lblStatusOccupiedCount = new Label();
			lblStatusOccupiedPct = new Label();
			pnlTrackOccupied = new Panel();
			pnlFillOccupied = new Panel();
			pnlStatusCleaning = new Panel();
			lblStatusCleaningTitle = new Label();
			lblStatusCleaningCount = new Label();
			lblStatusCleaningPct = new Label();
			pnlTrackCleaning = new Panel();
			pnlFillCleaning = new Panel();
			pnlStatusMaintenance = new Panel();
			lblStatusMaintenanceTitle = new Label();
			lblStatusMaintenanceCount = new Label();
			lblStatusMaintenancePct = new Label();
			pnlTrackMaintenance = new Panel();
			pnlFillMaintenance = new Panel();
			panelWelcome = new Panel();
			lblWelcomeDesc = new Label();
			lblWelcomeTitle = new Label();
			panelContentHeader = new Panel();
			lblPageTitle = new Label();
			panelTop.SuspendLayout();
			panelSidebar.SuspendLayout();
			panelContent.SuspendLayout();
			panelBody.SuspendLayout();
			tlpDashboardCards.SuspendLayout();
			panelCardRooms.SuspendLayout();
			panelCardAvailable.SuspendLayout();
			panelCardOccupied.SuspendLayout();
			panelCardBookings.SuspendLayout();
			panelRoomStatusStats.SuspendLayout();
			pnlStatusBarContainer.SuspendLayout();
			tlpRoomStatuses.SuspendLayout();
			pnlStatusAvailable.SuspendLayout();
			pnlTrackAvailable.SuspendLayout();
			pnlStatusReserved.SuspendLayout();
			pnlTrackReserved.SuspendLayout();
			pnlStatusOccupied.SuspendLayout();
			pnlTrackOccupied.SuspendLayout();
			pnlStatusCleaning.SuspendLayout();
			pnlTrackCleaning.SuspendLayout();
			pnlStatusMaintenance.SuspendLayout();
			pnlTrackMaintenance.SuspendLayout();
			panelWelcome.SuspendLayout();
			panelContentHeader.SuspendLayout();
			SuspendLayout();
			// 
			// panelTop
			// 
			panelTop.BackColor = Color.FromArgb(24, 30, 54);
			panelTop.Controls.Add(lblAppTitle);
			panelTop.Controls.Add(lblUserGreeting);
			panelTop.Controls.Add(btnLogout);
			panelTop.Dock = DockStyle.Top;
			panelTop.Location = new Point(0, 0);
			panelTop.Name = "panelTop";
			panelTop.Size = new Size(1100, 65);
			panelTop.TabIndex = 0;
			// 
			// lblAppTitle
			// 
			lblAppTitle.AutoSize = true;
			lblAppTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
			lblAppTitle.ForeColor = Color.White;
			lblAppTitle.Location = new Point(20, 18);
			lblAppTitle.Name = "lblAppTitle";
			lblAppTitle.Size = new Size(406, 31);
			lblAppTitle.TabIndex = 0;
			lblAppTitle.Text = "🏨 HOTEL BOOKING MANAGEMENT";
			// 
			// lblUserGreeting
			// 
			lblUserGreeting.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			lblUserGreeting.Font = new Font("Segoe UI", 10F);
			lblUserGreeting.ForeColor = Color.FromArgb(220, 224, 230);
			lblUserGreeting.Location = new Point(480, 20);
			lblUserGreeting.Name = "lblUserGreeting";
			lblUserGreeting.Size = new Size(470, 25);
			lblUserGreeting.TabIndex = 1;
			lblUserGreeting.Text = "Xin chào: Nguyễn Quản Lý | Vai trò: Manager";
			lblUserGreeting.TextAlign = ContentAlignment.MiddleRight;
			// 
			// btnLogout
			// 
			btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnLogout.BackColor = Color.FromArgb(220, 53, 69);
			btnLogout.Cursor = Cursors.Hand;
			btnLogout.FlatAppearance.BorderSize = 0;
			btnLogout.FlatStyle = FlatStyle.Flat;
			btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			btnLogout.ForeColor = Color.White;
			btnLogout.Location = new Point(965, 16);
			btnLogout.Name = "btnLogout";
			btnLogout.Size = new Size(110, 33);
			btnLogout.TabIndex = 2;
			btnLogout.Text = "Đăng xuất";
			btnLogout.UseVisualStyleBackColor = false;
			btnLogout.Click += btnLogout_Click;
			// 
			// panelSidebar
			// 
			panelSidebar.BackColor = Color.FromArgb(34, 40, 60);
			panelSidebar.Controls.Add(btnNavDashboard);
			panelSidebar.Controls.Add(btnNavRooms);
			panelSidebar.Controls.Add(btnNavCustomers);
			panelSidebar.Controls.Add(btnNavBookings);
			panelSidebar.Controls.Add(btnNavCheckIn);
			panelSidebar.Controls.Add(btnNavPayments);
			panelSidebar.Controls.Add(btnNavReports);
			panelSidebar.Controls.Add(lblSidebarFooter);
			panelSidebar.Dock = DockStyle.Left;
			panelSidebar.Location = new Point(0, 65);
			panelSidebar.Name = "panelSidebar";
			panelSidebar.Size = new Size(230, 635);
			panelSidebar.TabIndex = 1;
			// 
			// btnNavDashboard
			// 
			btnNavDashboard.BackColor = Color.FromArgb(13, 110, 253);
			btnNavDashboard.Cursor = Cursors.Hand;
			btnNavDashboard.FlatAppearance.BorderSize = 0;
			btnNavDashboard.FlatStyle = FlatStyle.Flat;
			btnNavDashboard.Font = new Font("Segoe UI", 10.5F);
			btnNavDashboard.ForeColor = Color.White;
			btnNavDashboard.Location = new Point(0, 15);
			btnNavDashboard.Name = "btnNavDashboard";
			btnNavDashboard.Padding = new Padding(20, 0, 0, 0);
			btnNavDashboard.Size = new Size(230, 48);
			btnNavDashboard.TabIndex = 0;
			btnNavDashboard.Text = "📊  Tổng quan";
			btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
			btnNavDashboard.UseVisualStyleBackColor = false;
			btnNavDashboard.Click += btnNavDashboard_Click;
			// 
			// btnNavRooms
			// 
			btnNavRooms.BackColor = Color.FromArgb(34, 40, 60);
			btnNavRooms.Cursor = Cursors.Hand;
			btnNavRooms.FlatAppearance.BorderSize = 0;
			btnNavRooms.FlatStyle = FlatStyle.Flat;
			btnNavRooms.Font = new Font("Segoe UI", 10.5F);
			btnNavRooms.ForeColor = Color.Gainsboro;
			btnNavRooms.Location = new Point(0, 68);
			btnNavRooms.Name = "btnNavRooms";
			btnNavRooms.Padding = new Padding(20, 0, 0, 0);
			btnNavRooms.Size = new Size(230, 48);
			btnNavRooms.TabIndex = 1;
			btnNavRooms.Text = "🛏️  Quản lý Phòng";
			btnNavRooms.TextAlign = ContentAlignment.MiddleLeft;
			btnNavRooms.UseVisualStyleBackColor = false;
			btnNavRooms.Click += btnNavRooms_Click;
			// 
			// btnNavCustomers
			// 
			btnNavCustomers.BackColor = Color.FromArgb(34, 40, 60);
			btnNavCustomers.Cursor = Cursors.Hand;
			btnNavCustomers.FlatAppearance.BorderSize = 0;
			btnNavCustomers.FlatStyle = FlatStyle.Flat;
			btnNavCustomers.Font = new Font("Segoe UI", 10.5F);
			btnNavCustomers.ForeColor = Color.Gainsboro;
			btnNavCustomers.Location = new Point(0, 121);
			btnNavCustomers.Name = "btnNavCustomers";
			btnNavCustomers.Padding = new Padding(20, 0, 0, 0);
			btnNavCustomers.Size = new Size(230, 48);
			btnNavCustomers.TabIndex = 2;
			btnNavCustomers.Text = "👥  Quản lý Khách";
			btnNavCustomers.TextAlign = ContentAlignment.MiddleLeft;
			btnNavCustomers.UseVisualStyleBackColor = false;
			btnNavCustomers.Click += btnNavCustomers_Click;
			// 
			// btnNavBookings
			// 
			btnNavBookings.BackColor = Color.FromArgb(34, 40, 60);
			btnNavBookings.Cursor = Cursors.Hand;
			btnNavBookings.FlatAppearance.BorderSize = 0;
			btnNavBookings.FlatStyle = FlatStyle.Flat;
			btnNavBookings.Font = new Font("Segoe UI", 10.5F);
			btnNavBookings.ForeColor = Color.Gainsboro;
			btnNavBookings.Location = new Point(0, 174);
			btnNavBookings.Name = "btnNavBookings";
			btnNavBookings.Padding = new Padding(20, 0, 0, 0);
			btnNavBookings.Size = new Size(230, 48);
			btnNavBookings.TabIndex = 3;
			btnNavBookings.Text = "📅  Đặt phòng";
			btnNavBookings.TextAlign = ContentAlignment.MiddleLeft;
			btnNavBookings.UseVisualStyleBackColor = false;
			btnNavBookings.Click += btnNavBookings_Click;
			// 
			// btnNavCheckIn
			// 
			btnNavCheckIn.BackColor = Color.FromArgb(34, 40, 60);
			btnNavCheckIn.Cursor = Cursors.Hand;
			btnNavCheckIn.FlatAppearance.BorderSize = 0;
			btnNavCheckIn.FlatStyle = FlatStyle.Flat;
			btnNavCheckIn.Font = new Font("Segoe UI", 10.5F);
			btnNavCheckIn.ForeColor = Color.Gainsboro;
			btnNavCheckIn.Location = new Point(0, 227);
			btnNavCheckIn.Name = "btnNavCheckIn";
			btnNavCheckIn.Padding = new Padding(20, 0, 0, 0);
			btnNavCheckIn.Size = new Size(230, 48);
			btnNavCheckIn.TabIndex = 4;
			btnNavCheckIn.Text = "🔑  Nhận / Trả phòng";
			btnNavCheckIn.TextAlign = ContentAlignment.MiddleLeft;
			btnNavCheckIn.UseVisualStyleBackColor = false;
			btnNavCheckIn.Click += btnNavCheckIn_Click;
			// 
			// btnNavReports
			// 
			btnNavPayments.BackColor = Color.FromArgb(34, 40, 60);
			btnNavPayments.Cursor = Cursors.Hand;
			btnNavPayments.FlatAppearance.BorderSize = 0;
			btnNavPayments.FlatStyle = FlatStyle.Flat;
			btnNavPayments.Font = new Font("Segoe UI", 9.5F);
			btnNavPayments.ForeColor = Color.Gainsboro;
			btnNavPayments.Location = new Point(0, 280);
			btnNavPayments.Name = "btnNavPayments";
			btnNavPayments.Padding = new Padding(9, 0, 0, 0);
			btnNavPayments.Size = new Size(230, 48);
			btnNavPayments.TabIndex = 5;
			btnNavPayments.UseMnemonic = false;
			btnNavPayments.Text = "💳 Thanh toán & Hóa đơn";
			btnNavPayments.TextAlign = ContentAlignment.MiddleLeft;
			btnNavPayments.UseVisualStyleBackColor = false;
			btnNavPayments.Click += btnNavPayments_Click;
			btnNavReports.BackColor = Color.FromArgb(34, 40, 60);
			btnNavReports.Cursor = Cursors.Hand;
			btnNavReports.FlatAppearance.BorderSize = 0;
			btnNavReports.FlatStyle = FlatStyle.Flat;
			btnNavReports.Font = new Font("Segoe UI", 10.5F);
			btnNavReports.ForeColor = Color.Gainsboro;
			btnNavReports.Location = new Point(0, 333);
			btnNavReports.Name = "btnNavReports";
			btnNavReports.Padding = new Padding(20, 0, 0, 0);
			btnNavReports.Size = new Size(230, 48);
			btnNavReports.TabIndex = 6;
			btnNavReports.Text = "📈  Báo cáo doanh thu";
			btnNavReports.TextAlign = ContentAlignment.MiddleLeft;
			btnNavReports.UseVisualStyleBackColor = false;
			btnNavReports.Click += btnNavReports_Click;
			// 
			// lblSidebarFooter
			// 
			lblSidebarFooter.Dock = DockStyle.Bottom;
			lblSidebarFooter.Font = new Font("Segoe UI", 8.5F);
			lblSidebarFooter.ForeColor = Color.Gray;
			lblSidebarFooter.Location = new Point(0, 585);
			lblSidebarFooter.Name = "lblSidebarFooter";
			lblSidebarFooter.Size = new Size(230, 50);
			lblSidebarFooter.TabIndex = 6;
			lblSidebarFooter.Text = "IT008 - Đồ án Cuối kỳ\nv1.0.0";
			lblSidebarFooter.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// panelContent
			// 
			panelContent.BackColor = Color.FromArgb(244, 246, 249);
			panelContent.Controls.Add(panelBody);
			panelContent.Controls.Add(panelContentHeader);
			panelContent.Dock = DockStyle.Fill;
			panelContent.Location = new Point(230, 65);
			panelContent.Name = "panelContent";
			panelContent.Size = new Size(870, 635);
			panelContent.TabIndex = 2;
			// 
			// panelBody
			// 
			panelBody.AutoScroll = true;
			panelBody.Controls.Add(panelWelcome);
			panelBody.Controls.Add(panelRoomStatusStats);
			panelBody.Controls.Add(tlpDashboardCards);
			panelBody.Dock = DockStyle.Fill;
			panelBody.Location = new Point(0, 55);
			panelBody.Name = "panelBody";
			panelBody.Padding = new Padding(25);
			panelBody.Size = new Size(870, 580);
			panelBody.TabIndex = 1;
			// 
			// tlpDashboardCards
			// 
			tlpDashboardCards.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			tlpDashboardCards.ColumnCount = 4;
			tlpDashboardCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
			tlpDashboardCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
			tlpDashboardCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
			tlpDashboardCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
			tlpDashboardCards.Controls.Add(panelCardRooms, 0, 0);
			tlpDashboardCards.Controls.Add(panelCardAvailable, 1, 0);
			tlpDashboardCards.Controls.Add(panelCardOccupied, 2, 0);
			tlpDashboardCards.Controls.Add(panelCardBookings, 3, 0);
			tlpDashboardCards.Location = new Point(25, 20);
			tlpDashboardCards.Name = "tlpDashboardCards";
			tlpDashboardCards.RowCount = 1;
			tlpDashboardCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			tlpDashboardCards.Size = new Size(820, 128);
			tlpDashboardCards.TabIndex = 0;
			// 
			// panelCardRooms
			// 
			panelCardRooms.BackColor = Color.FromArgb(13, 110, 253);
			panelCardRooms.Controls.Add(lblCardRoomsValue);
			panelCardRooms.Controls.Add(lblCardRoomsTitle);
			panelCardRooms.Dock = DockStyle.Fill;
			panelCardRooms.Location = new Point(0, 0);
			panelCardRooms.Margin = new Padding(0, 0, 8, 0);
			panelCardRooms.Name = "panelCardRooms";
			panelCardRooms.Size = new Size(197, 128);
			panelCardRooms.TabIndex = 0;
			// 
			// lblCardRoomsValue
			// 
			lblCardRoomsValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblCardRoomsValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
			lblCardRoomsValue.ForeColor = Color.White;
			lblCardRoomsValue.Location = new Point(12, 56);
			lblCardRoomsValue.Name = "lblCardRoomsValue";
			lblCardRoomsValue.Size = new Size(173, 56);
			lblCardRoomsValue.TabIndex = 1;
			lblCardRoomsValue.Text = "0";
			// 
			// lblCardRoomsTitle
			// 
			lblCardRoomsTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblCardRoomsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblCardRoomsTitle.ForeColor = Color.White;
			lblCardRoomsTitle.Location = new Point(12, 10);
			lblCardRoomsTitle.Name = "lblCardRoomsTitle";
			lblCardRoomsTitle.Size = new Size(173, 44);
			lblCardRoomsTitle.TabIndex = 0;
			lblCardRoomsTitle.Text = "TỔNG SỐ PHÒNG";
			// 
			// panelCardAvailable
			// 
			panelCardAvailable.BackColor = Color.FromArgb(33, 132, 91);
			panelCardAvailable.Controls.Add(lblCardAvailableValue);
			panelCardAvailable.Controls.Add(lblCardAvailableTitle);
			panelCardAvailable.Dock = DockStyle.Fill;
			panelCardAvailable.Location = new Point(209, 0);
			panelCardAvailable.Margin = new Padding(4, 0, 4, 0);
			panelCardAvailable.Name = "panelCardAvailable";
			panelCardAvailable.Size = new Size(197, 128);
			panelCardAvailable.TabIndex = 1;
			// 
			// lblCardAvailableValue
			// 
			lblCardAvailableValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblCardAvailableValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
			lblCardAvailableValue.ForeColor = Color.White;
			lblCardAvailableValue.Location = new Point(12, 56);
			lblCardAvailableValue.Name = "lblCardAvailableValue";
			lblCardAvailableValue.Size = new Size(173, 56);
			lblCardAvailableValue.TabIndex = 1;
			lblCardAvailableValue.Text = "0";
			// 
			// lblCardAvailableTitle
			// 
			lblCardAvailableTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblCardAvailableTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblCardAvailableTitle.ForeColor = Color.White;
			lblCardAvailableTitle.Location = new Point(12, 10);
			lblCardAvailableTitle.Name = "lblCardAvailableTitle";
			lblCardAvailableTitle.Size = new Size(173, 44);
			lblCardAvailableTitle.TabIndex = 0;
			lblCardAvailableTitle.Text = "PHÒNG TRỐNG";
			// 
			// panelCardOccupied
			// 
			panelCardOccupied.BackColor = Color.FromArgb(201, 106, 10);
			panelCardOccupied.Controls.Add(lblCardOccupiedValue);
			panelCardOccupied.Controls.Add(lblCardOccupiedTitle);
			panelCardOccupied.Dock = DockStyle.Fill;
			panelCardOccupied.Location = new Point(414, 0);
			panelCardOccupied.Margin = new Padding(4, 0, 4, 0);
			panelCardOccupied.Name = "panelCardOccupied";
			panelCardOccupied.Size = new Size(197, 128);
			panelCardOccupied.TabIndex = 2;
			// 
			// lblCardOccupiedValue
			// 
			lblCardOccupiedValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblCardOccupiedValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
			lblCardOccupiedValue.ForeColor = Color.White;
			lblCardOccupiedValue.Location = new Point(12, 56);
			lblCardOccupiedValue.Name = "lblCardOccupiedValue";
			lblCardOccupiedValue.Size = new Size(173, 56);
			lblCardOccupiedValue.TabIndex = 1;
			lblCardOccupiedValue.Text = "0";
			// 
			// lblCardOccupiedTitle
			// 
			lblCardOccupiedTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblCardOccupiedTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblCardOccupiedTitle.ForeColor = Color.White;
			lblCardOccupiedTitle.Location = new Point(12, 10);
			lblCardOccupiedTitle.Name = "lblCardOccupiedTitle";
			lblCardOccupiedTitle.Size = new Size(173, 44);
			lblCardOccupiedTitle.TabIndex = 0;
			lblCardOccupiedTitle.Text = "ĐANG SỬ DỤNG";
			// 
			// panelCardBookings
			// 
			panelCardBookings.BackColor = Color.FromArgb(255, 193, 7);
			panelCardBookings.Controls.Add(lblCardBookingsValue);
			panelCardBookings.Controls.Add(lblCardBookingsTitle);
			panelCardBookings.Dock = DockStyle.Fill;
			panelCardBookings.Location = new Point(623, 0);
			panelCardBookings.Margin = new Padding(8, 0, 0, 0);
			panelCardBookings.Name = "panelCardBookings";
			panelCardBookings.Size = new Size(197, 128);
			panelCardBookings.TabIndex = 3;
			// 
			// lblCardBookingsValue
			// 
			lblCardBookingsValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblCardBookingsValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
			lblCardBookingsValue.ForeColor = Color.FromArgb(33, 37, 41);
			lblCardBookingsValue.Location = new Point(12, 56);
			lblCardBookingsValue.Name = "lblCardBookingsValue";
			lblCardBookingsValue.Size = new Size(173, 56);
			lblCardBookingsValue.TabIndex = 1;
			lblCardBookingsValue.Text = "0";
			// 
			// lblCardBookingsTitle
			// 
			lblCardBookingsTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblCardBookingsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblCardBookingsTitle.ForeColor = Color.FromArgb(33, 37, 41);
			lblCardBookingsTitle.Location = new Point(12, 10);
			lblCardBookingsTitle.Name = "lblCardBookingsTitle";
			lblCardBookingsTitle.Size = new Size(173, 44);
			lblCardBookingsTitle.TabIndex = 0;
			lblCardBookingsTitle.Text = "ĐƠN ĐẶT PHÒNG";
			// 
			// panelRoomStatusStats
			// 
			panelRoomStatusStats.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			panelRoomStatusStats.BackColor = Color.White;
			panelRoomStatusStats.BorderStyle = BorderStyle.FixedSingle;
			panelRoomStatusStats.Controls.Add(tlpRoomStatuses);
			panelRoomStatusStats.Controls.Add(pnlStatusBarContainer);
			panelRoomStatusStats.Controls.Add(btnGoToRooms);
			panelRoomStatusStats.Controls.Add(btnRefreshDashboard);
			panelRoomStatusStats.Controls.Add(lblOccupancySummary);
			panelRoomStatusStats.Controls.Add(lblRoomStatsTitle);
			panelRoomStatusStats.Location = new Point(25, 162);
			panelRoomStatusStats.Name = "panelRoomStatusStats";
			panelRoomStatusStats.Size = new Size(820, 282);
			panelRoomStatusStats.TabIndex = 1;
			// 
			// lblRoomStatsTitle
			// 
			lblRoomStatsTitle.AutoSize = true;
			lblRoomStatsTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
			lblRoomStatsTitle.ForeColor = Color.FromArgb(24, 30, 54);
			lblRoomStatsTitle.Location = new Point(18, 16);
			lblRoomStatsTitle.Name = "lblRoomStatsTitle";
			lblRoomStatsTitle.Size = new Size(268, 26);
			lblRoomStatsTitle.TabIndex = 0;
			lblRoomStatsTitle.Text = "THỐNG KÊ TRẠNG THÁI PHÒNG";
			// 
			// lblOccupancySummary
			// 
			lblOccupancySummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblOccupancySummary.Font = new Font("Segoe UI", 9.5F);
			lblOccupancySummary.ForeColor = Color.FromArgb(91, 107, 120);
			lblOccupancySummary.Location = new Point(18, 54);
			lblOccupancySummary.Name = "lblOccupancySummary";
			lblOccupancySummary.Size = new Size(784, 42);
			lblOccupancySummary.TabIndex = 1;
			lblOccupancySummary.Text = "Tỷ lệ lấp đầy: 0.0%  •  Khả dụng: 0/0 phòng  •  Khách hàng: 0";
			// 
			// btnRefreshDashboard
			// 
			btnRefreshDashboard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnRefreshDashboard.BackColor = Color.White;
			btnRefreshDashboard.Cursor = Cursors.Hand;
			btnRefreshDashboard.FlatAppearance.BorderColor = Color.FromArgb(220, 228, 234);
			btnRefreshDashboard.FlatAppearance.BorderSize = 1;
			btnRefreshDashboard.FlatStyle = FlatStyle.Flat;
			btnRefreshDashboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			btnRefreshDashboard.ForeColor = Color.FromArgb(23, 43, 58);
			btnRefreshDashboard.Location = new Point(536, 12);
			btnRefreshDashboard.Name = "btnRefreshDashboard";
			btnRefreshDashboard.Size = new Size(112, 36);
			btnRefreshDashboard.TabIndex = 2;
			btnRefreshDashboard.Text = "↻ Làm mới";
			btnRefreshDashboard.UseVisualStyleBackColor = false;
			btnRefreshDashboard.Click += btnRefreshDashboard_Click;
			// 
			// btnGoToRooms
			// 
			btnGoToRooms.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnGoToRooms.BackColor = Color.FromArgb(8, 126, 139);
			btnGoToRooms.Cursor = Cursors.Hand;
			btnGoToRooms.FlatAppearance.BorderSize = 0;
			btnGoToRooms.FlatStyle = FlatStyle.Flat;
			btnGoToRooms.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			btnGoToRooms.ForeColor = Color.White;
			btnGoToRooms.Location = new Point(656, 12);
			btnGoToRooms.Name = "btnGoToRooms";
			btnGoToRooms.Size = new Size(146, 36);
			btnGoToRooms.TabIndex = 3;
			btnGoToRooms.Text = "Quản lý phòng →";
			btnGoToRooms.UseVisualStyleBackColor = false;
			btnGoToRooms.Click += btnGoToRooms_Click;
			// 
			// pnlStatusBarContainer
			// 
			pnlStatusBarContainer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			pnlStatusBarContainer.BackColor = Color.FromArgb(237, 241, 244);
			pnlStatusBarContainer.Controls.Add(segMaintenance);
			pnlStatusBarContainer.Controls.Add(segCleaning);
			pnlStatusBarContainer.Controls.Add(segOccupied);
			pnlStatusBarContainer.Controls.Add(segReserved);
			pnlStatusBarContainer.Controls.Add(segAvailable);
			pnlStatusBarContainer.Location = new Point(18, 102);
			pnlStatusBarContainer.Name = "pnlStatusBarContainer";
			pnlStatusBarContainer.Size = new Size(784, 12);
			pnlStatusBarContainer.TabIndex = 4;
			pnlStatusBarContainer.SizeChanged += pnlStatusBarContainer_SizeChanged;
			// 
			// segAvailable
			// 
			segAvailable.BackColor = Color.FromArgb(33, 132, 91);
			segAvailable.Location = new Point(0, 0);
			segAvailable.Name = "segAvailable";
			segAvailable.Size = new Size(0, 12);
			segAvailable.TabIndex = 0;
			// 
			// segReserved
			// 
			segReserved.BackColor = Color.FromArgb(40, 100, 165);
			segReserved.Location = new Point(0, 0);
			segReserved.Name = "segReserved";
			segReserved.Size = new Size(0, 12);
			segReserved.TabIndex = 1;
			// 
			// segOccupied
			// 
			segOccupied.BackColor = Color.FromArgb(168, 102, 8);
			segOccupied.Location = new Point(0, 0);
			segOccupied.Name = "segOccupied";
			segOccupied.Size = new Size(0, 12);
			segOccupied.TabIndex = 2;
			// 
			// segCleaning
			// 
			segCleaning.BackColor = Color.FromArgb(91, 107, 120);
			segCleaning.Location = new Point(0, 0);
			segCleaning.Name = "segCleaning";
			segCleaning.Size = new Size(0, 12);
			segCleaning.TabIndex = 3;
			// 
			// segMaintenance
			// 
			segMaintenance.BackColor = Color.FromArgb(185, 56, 56);
			segMaintenance.Location = new Point(0, 0);
			segMaintenance.Name = "segMaintenance";
			segMaintenance.Size = new Size(0, 12);
			segMaintenance.TabIndex = 4;
			// 
			// tlpRoomStatuses
			// 
			tlpRoomStatuses.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			tlpRoomStatuses.ColumnCount = 5;
			tlpRoomStatuses.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
			tlpRoomStatuses.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
			tlpRoomStatuses.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
			tlpRoomStatuses.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
			tlpRoomStatuses.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
			tlpRoomStatuses.Controls.Add(pnlStatusAvailable, 0, 0);
			tlpRoomStatuses.Controls.Add(pnlStatusReserved, 1, 0);
			tlpRoomStatuses.Controls.Add(pnlStatusOccupied, 2, 0);
			tlpRoomStatuses.Controls.Add(pnlStatusCleaning, 3, 0);
			tlpRoomStatuses.Controls.Add(pnlStatusMaintenance, 4, 0);
			tlpRoomStatuses.Location = new Point(18, 124);
			tlpRoomStatuses.Name = "tlpRoomStatuses";
			tlpRoomStatuses.RowCount = 1;
			tlpRoomStatuses.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			tlpRoomStatuses.Size = new Size(784, 144);
			tlpRoomStatuses.TabIndex = 5;
			// 
			// pnlStatusAvailable
			// 
			pnlStatusAvailable.BackColor = Color.FromArgb(229, 245, 236);
			pnlStatusAvailable.Controls.Add(pnlTrackAvailable);
			pnlStatusAvailable.Controls.Add(lblStatusAvailablePct);
			pnlStatusAvailable.Controls.Add(lblStatusAvailableCount);
			pnlStatusAvailable.Controls.Add(lblStatusAvailableTitle);
			pnlStatusAvailable.Dock = DockStyle.Fill;
			pnlStatusAvailable.Location = new Point(0, 0);
			pnlStatusAvailable.Margin = new Padding(0, 0, 6, 0);
			pnlStatusAvailable.Name = "pnlStatusAvailable";
			pnlStatusAvailable.Size = new Size(150, 144);
			pnlStatusAvailable.TabIndex = 0;
			// 
			// lblStatusAvailableTitle
			// 
			lblStatusAvailableTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusAvailableTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblStatusAvailableTitle.ForeColor = Color.FromArgb(33, 132, 91);
			lblStatusAvailableTitle.Location = new Point(10, 10);
			lblStatusAvailableTitle.Name = "lblStatusAvailableTitle";
			lblStatusAvailableTitle.Size = new Size(130, 42);
			lblStatusAvailableTitle.TabIndex = 0;
			lblStatusAvailableTitle.Text = "● Phòng trống";
			// 
			// lblStatusAvailableCount
			// 
			lblStatusAvailableCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusAvailableCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
			lblStatusAvailableCount.ForeColor = Color.FromArgb(33, 132, 91);
			lblStatusAvailableCount.Location = new Point(10, 52);
			lblStatusAvailableCount.Name = "lblStatusAvailableCount";
			lblStatusAvailableCount.Size = new Size(130, 40);
			lblStatusAvailableCount.TabIndex = 1;
			lblStatusAvailableCount.Text = "0";
			// 
			// lblStatusAvailablePct
			// 
			lblStatusAvailablePct.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusAvailablePct.Font = new Font("Segoe UI", 8F);
			lblStatusAvailablePct.ForeColor = Color.FromArgb(33, 132, 91);
			lblStatusAvailablePct.Location = new Point(10, 92);
			lblStatusAvailablePct.Name = "lblStatusAvailablePct";
			lblStatusAvailablePct.Size = new Size(130, 40);
			lblStatusAvailablePct.TabIndex = 2;
			lblStatusAvailablePct.Text = "0.0% tổng số phòng";
			// 
			// pnlTrackAvailable
			// 
			pnlTrackAvailable.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			pnlTrackAvailable.BackColor = Color.FromArgb(203, 234, 217);
			pnlTrackAvailable.Controls.Add(pnlFillAvailable);
			pnlTrackAvailable.Location = new Point(10, 134);
			pnlTrackAvailable.Name = "pnlTrackAvailable";
			pnlTrackAvailable.Size = new Size(130, 6);
			pnlTrackAvailable.TabIndex = 3;
			// 
			// pnlFillAvailable
			// 
			pnlFillAvailable.BackColor = Color.FromArgb(33, 132, 91);
			pnlFillAvailable.Dock = DockStyle.Left;
			pnlFillAvailable.Location = new Point(0, 0);
			pnlFillAvailable.Name = "pnlFillAvailable";
			pnlFillAvailable.Size = new Size(0, 6);
			pnlFillAvailable.TabIndex = 0;
			// 
			// pnlStatusReserved
			// 
			pnlStatusReserved.BackColor = Color.FromArgb(232, 241, 252);
			pnlStatusReserved.Controls.Add(pnlTrackReserved);
			pnlStatusReserved.Controls.Add(lblStatusReservedPct);
			pnlStatusReserved.Controls.Add(lblStatusReservedCount);
			pnlStatusReserved.Controls.Add(lblStatusReservedTitle);
			pnlStatusReserved.Dock = DockStyle.Fill;
			pnlStatusReserved.Location = new Point(160, 0);
			pnlStatusReserved.Margin = new Padding(4, 0, 4, 0);
			pnlStatusReserved.Name = "pnlStatusReserved";
			pnlStatusReserved.Size = new Size(148, 144);
			pnlStatusReserved.TabIndex = 1;
			// 
			// lblStatusReservedTitle
			// 
			lblStatusReservedTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusReservedTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblStatusReservedTitle.ForeColor = Color.FromArgb(40, 100, 165);
			lblStatusReservedTitle.Location = new Point(10, 10);
			lblStatusReservedTitle.Name = "lblStatusReservedTitle";
			lblStatusReservedTitle.Size = new Size(128, 42);
			lblStatusReservedTitle.TabIndex = 0;
			lblStatusReservedTitle.Text = "● Đã đặt";
			// 
			// lblStatusReservedCount
			// 
			lblStatusReservedCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusReservedCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
			lblStatusReservedCount.ForeColor = Color.FromArgb(40, 100, 165);
			lblStatusReservedCount.Location = new Point(10, 52);
			lblStatusReservedCount.Name = "lblStatusReservedCount";
			lblStatusReservedCount.Size = new Size(128, 40);
			lblStatusReservedCount.TabIndex = 1;
			lblStatusReservedCount.Text = "0";
			// 
			// lblStatusReservedPct
			// 
			lblStatusReservedPct.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusReservedPct.Font = new Font("Segoe UI", 8F);
			lblStatusReservedPct.ForeColor = Color.FromArgb(40, 100, 165);
			lblStatusReservedPct.Location = new Point(10, 92);
			lblStatusReservedPct.Name = "lblStatusReservedPct";
			lblStatusReservedPct.Size = new Size(128, 40);
			lblStatusReservedPct.TabIndex = 2;
			lblStatusReservedPct.Text = "0.0% tổng số phòng";
			// 
			// pnlTrackReserved
			// 
			pnlTrackReserved.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			pnlTrackReserved.BackColor = Color.FromArgb(200, 221, 247);
			pnlTrackReserved.Controls.Add(pnlFillReserved);
			pnlTrackReserved.Location = new Point(10, 134);
			pnlTrackReserved.Name = "pnlTrackReserved";
			pnlTrackReserved.Size = new Size(128, 6);
			pnlTrackReserved.TabIndex = 3;
			// 
			// pnlFillReserved
			// 
			pnlFillReserved.BackColor = Color.FromArgb(40, 100, 165);
			pnlFillReserved.Dock = DockStyle.Left;
			pnlFillReserved.Location = new Point(0, 0);
			pnlFillReserved.Name = "pnlFillReserved";
			pnlFillReserved.Size = new Size(0, 6);
			pnlFillReserved.TabIndex = 0;
			// 
			// pnlStatusOccupied
			// 
			pnlStatusOccupied.BackColor = Color.FromArgb(255, 243, 216);
			pnlStatusOccupied.Controls.Add(pnlTrackOccupied);
			pnlStatusOccupied.Controls.Add(lblStatusOccupiedPct);
			pnlStatusOccupied.Controls.Add(lblStatusOccupiedCount);
			pnlStatusOccupied.Controls.Add(lblStatusOccupiedTitle);
			pnlStatusOccupied.Dock = DockStyle.Fill;
			pnlStatusOccupied.Location = new Point(316, 0);
			pnlStatusOccupied.Margin = new Padding(4, 0, 4, 0);
			pnlStatusOccupied.Name = "pnlStatusOccupied";
			pnlStatusOccupied.Size = new Size(148, 144);
			pnlStatusOccupied.TabIndex = 2;
			// 
			// lblStatusOccupiedTitle
			// 
			lblStatusOccupiedTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusOccupiedTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblStatusOccupiedTitle.ForeColor = Color.FromArgb(168, 102, 8);
			lblStatusOccupiedTitle.Location = new Point(10, 10);
			lblStatusOccupiedTitle.Name = "lblStatusOccupiedTitle";
			lblStatusOccupiedTitle.Size = new Size(128, 42);
			lblStatusOccupiedTitle.TabIndex = 0;
			lblStatusOccupiedTitle.Text = "● Đang sử dụng";
			// 
			// lblStatusOccupiedCount
			// 
			lblStatusOccupiedCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusOccupiedCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
			lblStatusOccupiedCount.ForeColor = Color.FromArgb(168, 102, 8);
			lblStatusOccupiedCount.Location = new Point(10, 52);
			lblStatusOccupiedCount.Name = "lblStatusOccupiedCount";
			lblStatusOccupiedCount.Size = new Size(128, 40);
			lblStatusOccupiedCount.TabIndex = 1;
			lblStatusOccupiedCount.Text = "0";
			// 
			// lblStatusOccupiedPct
			// 
			lblStatusOccupiedPct.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusOccupiedPct.Font = new Font("Segoe UI", 8F);
			lblStatusOccupiedPct.ForeColor = Color.FromArgb(168, 102, 8);
			lblStatusOccupiedPct.Location = new Point(10, 92);
			lblStatusOccupiedPct.Name = "lblStatusOccupiedPct";
			lblStatusOccupiedPct.Size = new Size(128, 40);
			lblStatusOccupiedPct.TabIndex = 2;
			lblStatusOccupiedPct.Text = "0.0% tổng số phòng";
			// 
			// pnlTrackOccupied
			// 
			pnlTrackOccupied.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			pnlTrackOccupied.BackColor = Color.FromArgb(246, 223, 170);
			pnlTrackOccupied.Controls.Add(pnlFillOccupied);
			pnlTrackOccupied.Location = new Point(10, 134);
			pnlTrackOccupied.Name = "pnlTrackOccupied";
			pnlTrackOccupied.Size = new Size(128, 6);
			pnlTrackOccupied.TabIndex = 3;
			// 
			// pnlFillOccupied
			// 
			pnlFillOccupied.BackColor = Color.FromArgb(168, 102, 8);
			pnlFillOccupied.Dock = DockStyle.Left;
			pnlFillOccupied.Location = new Point(0, 0);
			pnlFillOccupied.Name = "pnlFillOccupied";
			pnlFillOccupied.Size = new Size(0, 6);
			pnlFillOccupied.TabIndex = 0;
			// 
			// pnlStatusCleaning
			// 
			pnlStatusCleaning.BackColor = Color.FromArgb(237, 241, 244);
			pnlStatusCleaning.Controls.Add(pnlTrackCleaning);
			pnlStatusCleaning.Controls.Add(lblStatusCleaningPct);
			pnlStatusCleaning.Controls.Add(lblStatusCleaningCount);
			pnlStatusCleaning.Controls.Add(lblStatusCleaningTitle);
			pnlStatusCleaning.Dock = DockStyle.Fill;
			pnlStatusCleaning.Location = new Point(472, 0);
			pnlStatusCleaning.Margin = new Padding(4, 0, 4, 0);
			pnlStatusCleaning.Name = "pnlStatusCleaning";
			pnlStatusCleaning.Size = new Size(148, 144);
			pnlStatusCleaning.TabIndex = 3;
			// 
			// lblStatusCleaningTitle
			// 
			lblStatusCleaningTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusCleaningTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblStatusCleaningTitle.ForeColor = Color.FromArgb(91, 107, 120);
			lblStatusCleaningTitle.Location = new Point(10, 10);
			lblStatusCleaningTitle.Name = "lblStatusCleaningTitle";
			lblStatusCleaningTitle.Size = new Size(128, 42);
			lblStatusCleaningTitle.TabIndex = 0;
			lblStatusCleaningTitle.Text = "● Đang dọn";
			// 
			// lblStatusCleaningCount
			// 
			lblStatusCleaningCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusCleaningCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
			lblStatusCleaningCount.ForeColor = Color.FromArgb(91, 107, 120);
			lblStatusCleaningCount.Location = new Point(10, 52);
			lblStatusCleaningCount.Name = "lblStatusCleaningCount";
			lblStatusCleaningCount.Size = new Size(128, 40);
			lblStatusCleaningCount.TabIndex = 1;
			lblStatusCleaningCount.Text = "0";
			// 
			// lblStatusCleaningPct
			// 
			lblStatusCleaningPct.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusCleaningPct.Font = new Font("Segoe UI", 8F);
			lblStatusCleaningPct.ForeColor = Color.FromArgb(91, 107, 120);
			lblStatusCleaningPct.Location = new Point(10, 92);
			lblStatusCleaningPct.Name = "lblStatusCleaningPct";
			lblStatusCleaningPct.Size = new Size(128, 40);
			lblStatusCleaningPct.TabIndex = 2;
			lblStatusCleaningPct.Text = "0.0% tổng số phòng";
			// 
			// pnlTrackCleaning
			// 
			pnlTrackCleaning.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			pnlTrackCleaning.BackColor = Color.FromArgb(213, 220, 226);
			pnlTrackCleaning.Controls.Add(pnlFillCleaning);
			pnlTrackCleaning.Location = new Point(10, 134);
			pnlTrackCleaning.Name = "pnlTrackCleaning";
			pnlTrackCleaning.Size = new Size(128, 6);
			pnlTrackCleaning.TabIndex = 3;
			// 
			// pnlFillCleaning
			// 
			pnlFillCleaning.BackColor = Color.FromArgb(91, 107, 120);
			pnlFillCleaning.Dock = DockStyle.Left;
			pnlFillCleaning.Location = new Point(0, 0);
			pnlFillCleaning.Name = "pnlFillCleaning";
			pnlFillCleaning.Size = new Size(0, 6);
			pnlFillCleaning.TabIndex = 0;
			// 
			// pnlStatusMaintenance
			// 
			pnlStatusMaintenance.BackColor = Color.FromArgb(252, 233, 233);
			pnlStatusMaintenance.Controls.Add(pnlTrackMaintenance);
			pnlStatusMaintenance.Controls.Add(lblStatusMaintenancePct);
			pnlStatusMaintenance.Controls.Add(lblStatusMaintenanceCount);
			pnlStatusMaintenance.Controls.Add(lblStatusMaintenanceTitle);
			pnlStatusMaintenance.Dock = DockStyle.Fill;
			pnlStatusMaintenance.Location = new Point(628, 0);
			pnlStatusMaintenance.Margin = new Padding(6, 0, 0, 0);
			pnlStatusMaintenance.Name = "pnlStatusMaintenance";
			pnlStatusMaintenance.Size = new Size(156, 144);
			pnlStatusMaintenance.TabIndex = 4;
			// 
			// lblStatusMaintenanceTitle
			// 
			lblStatusMaintenanceTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusMaintenanceTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblStatusMaintenanceTitle.ForeColor = Color.FromArgb(185, 56, 56);
			lblStatusMaintenanceTitle.Location = new Point(10, 10);
			lblStatusMaintenanceTitle.Name = "lblStatusMaintenanceTitle";
			lblStatusMaintenanceTitle.Size = new Size(136, 42);
			lblStatusMaintenanceTitle.TabIndex = 0;
			lblStatusMaintenanceTitle.Text = "● Bảo trì";
			// 
			// lblStatusMaintenanceCount
			// 
			lblStatusMaintenanceCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusMaintenanceCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
			lblStatusMaintenanceCount.ForeColor = Color.FromArgb(185, 56, 56);
			lblStatusMaintenanceCount.Location = new Point(10, 52);
			lblStatusMaintenanceCount.Name = "lblStatusMaintenanceCount";
			lblStatusMaintenanceCount.Size = new Size(136, 40);
			lblStatusMaintenanceCount.TabIndex = 1;
			lblStatusMaintenanceCount.Text = "0";
			// 
			// lblStatusMaintenancePct
			// 
			lblStatusMaintenancePct.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblStatusMaintenancePct.Font = new Font("Segoe UI", 8F);
			lblStatusMaintenancePct.ForeColor = Color.FromArgb(185, 56, 56);
			lblStatusMaintenancePct.Location = new Point(10, 92);
			lblStatusMaintenancePct.Name = "lblStatusMaintenancePct";
			lblStatusMaintenancePct.Size = new Size(136, 40);
			lblStatusMaintenancePct.TabIndex = 2;
			lblStatusMaintenancePct.Text = "0.0% tổng số phòng";
			// 
			// pnlTrackMaintenance
			// 
			pnlTrackMaintenance.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			pnlTrackMaintenance.BackColor = Color.FromArgb(245, 202, 202);
			pnlTrackMaintenance.Controls.Add(pnlFillMaintenance);
			pnlTrackMaintenance.Location = new Point(10, 134);
			pnlTrackMaintenance.Name = "pnlTrackMaintenance";
			pnlTrackMaintenance.Size = new Size(136, 6);
			pnlTrackMaintenance.TabIndex = 3;
			// 
			// pnlFillMaintenance
			// 
			pnlFillMaintenance.BackColor = Color.FromArgb(185, 56, 56);
			pnlFillMaintenance.Dock = DockStyle.Left;
			pnlFillMaintenance.Location = new Point(0, 0);
			pnlFillMaintenance.Name = "pnlFillMaintenance";
			pnlFillMaintenance.Size = new Size(0, 6);
			pnlFillMaintenance.TabIndex = 0;
			// 
			// panelWelcome
			// 
			panelWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			panelWelcome.BackColor = Color.White;
			panelWelcome.BorderStyle = BorderStyle.FixedSingle;
			panelWelcome.Controls.Add(lblWelcomeDesc);
			panelWelcome.Controls.Add(lblWelcomeTitle);
			panelWelcome.Location = new Point(25, 458);
			panelWelcome.Name = "panelWelcome";
			panelWelcome.Padding = new Padding(20);
			panelWelcome.Size = new Size(820, 192);
			panelWelcome.TabIndex = 2;
			// 
			// lblWelcomeDesc
			// 
			lblWelcomeDesc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			lblWelcomeDesc.Font = new Font("Segoe UI", 9.5F);
			lblWelcomeDesc.ForeColor = Color.FromArgb(70, 80, 95);
			lblWelcomeDesc.Location = new Point(20, 52);
			lblWelcomeDesc.Name = "lblWelcomeDesc";
			lblWelcomeDesc.Size = new Size(776, 130);
			lblWelcomeDesc.TabIndex = 1;
			lblWelcomeDesc.Text = resources.GetString("lblWelcomeDesc.Text");
			// 
			// lblWelcomeTitle
			// 
			lblWelcomeTitle.AutoSize = true;
			lblWelcomeTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			lblWelcomeTitle.ForeColor = Color.FromArgb(24, 30, 54);
			lblWelcomeTitle.Location = new Point(20, 16);
			lblWelcomeTitle.Name = "lblWelcomeTitle";
			lblWelcomeTitle.Size = new Size(514, 28);
			lblWelcomeTitle.TabIndex = 0;
			lblWelcomeTitle.Text = "Chào mừng bạn đến với Hệ thống Quản lý Khách sạn";
			// 
			// panelContentHeader
			// 
			panelContentHeader.BackColor = Color.White;
			panelContentHeader.Controls.Add(lblPageTitle);
			panelContentHeader.Dock = DockStyle.Top;
			panelContentHeader.Location = new Point(0, 0);
			panelContentHeader.Name = "panelContentHeader";
			panelContentHeader.Size = new Size(870, 55);
			panelContentHeader.TabIndex = 0;
			// 
			// lblPageTitle
			// 
			lblPageTitle.AutoSize = true;
			lblPageTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
			lblPageTitle.ForeColor = Color.FromArgb(33, 37, 41);
			lblPageTitle.Location = new Point(25, 14);
			lblPageTitle.Name = "lblPageTitle";
			lblPageTitle.Size = new Size(257, 30);
			lblPageTitle.TabIndex = 0;
			lblPageTitle.Text = "TỔNG QUAN HỆ THỐNG";
			// 
			// MainForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1100, 700);
			Controls.Add(panelContent);
			Controls.Add(panelSidebar);
			Controls.Add(panelTop);
			MinimumSize = new Size(950, 600);
			Name = "MainForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Hệ thống Quản lý Khách sạn - Hotel Booking Management";
			Load += MainForm_Load;
			panelTop.ResumeLayout(false);
			panelTop.PerformLayout();
			panelSidebar.ResumeLayout(false);
			panelContent.ResumeLayout(false);
			panelBody.ResumeLayout(false);
			tlpDashboardCards.ResumeLayout(false);
			panelCardRooms.ResumeLayout(false);
			panelCardAvailable.ResumeLayout(false);
			panelCardOccupied.ResumeLayout(false);
			panelCardBookings.ResumeLayout(false);
			panelRoomStatusStats.ResumeLayout(false);
			panelRoomStatusStats.PerformLayout();
			pnlStatusBarContainer.ResumeLayout(false);
			tlpRoomStatuses.ResumeLayout(false);
			pnlStatusAvailable.ResumeLayout(false);
			pnlTrackAvailable.ResumeLayout(false);
			pnlStatusReserved.ResumeLayout(false);
			pnlTrackReserved.ResumeLayout(false);
			pnlStatusOccupied.ResumeLayout(false);
			pnlTrackOccupied.ResumeLayout(false);
			pnlStatusCleaning.ResumeLayout(false);
			pnlTrackCleaning.ResumeLayout(false);
			pnlStatusMaintenance.ResumeLayout(false);
			pnlTrackMaintenance.ResumeLayout(false);
			panelWelcome.ResumeLayout(false);
			panelWelcome.PerformLayout();
			panelContentHeader.ResumeLayout(false);
			panelContentHeader.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private Panel panelTop;
		private Label lblAppTitle;
		private Label lblUserGreeting;
		private Button btnLogout;
		private Panel panelSidebar;
		private Button btnNavDashboard;
		private Button btnNavRooms;
		private Button btnNavCustomers;
		private Button btnNavBookings;
		private Button btnNavCheckIn;
		private Button btnNavPayments;
		private Button btnNavReports;
		private Label lblSidebarFooter;
		private Panel panelContent;
		private Panel panelContentHeader;
		private Label lblPageTitle;
		private Panel panelBody;
		private TableLayoutPanel tlpDashboardCards;
		private Panel panelCardRooms;
		private Label lblCardRoomsTitle;
		private Label lblCardRoomsValue;
		private Panel panelCardAvailable;
		private Label lblCardAvailableTitle;
		private Label lblCardAvailableValue;
		private Panel panelCardOccupied;
		private Label lblCardOccupiedTitle;
		private Label lblCardOccupiedValue;
		private Panel panelCardBookings;
		private Label lblCardBookingsTitle;
		private Label lblCardBookingsValue;
		private Panel panelRoomStatusStats;
		private Label lblRoomStatsTitle;
		private Label lblOccupancySummary;
		private Button btnRefreshDashboard;
		private Button btnGoToRooms;
		private Panel pnlStatusBarContainer;
		private Panel segAvailable;
		private Panel segReserved;
		private Panel segOccupied;
		private Panel segCleaning;
		private Panel segMaintenance;
		private TableLayoutPanel tlpRoomStatuses;
		private Panel pnlStatusAvailable;
		private Label lblStatusAvailableTitle;
		private Label lblStatusAvailableCount;
		private Label lblStatusAvailablePct;
		private Panel pnlTrackAvailable;
		private Panel pnlFillAvailable;
		private Panel pnlStatusReserved;
		private Label lblStatusReservedTitle;
		private Label lblStatusReservedCount;
		private Label lblStatusReservedPct;
		private Panel pnlTrackReserved;
		private Panel pnlFillReserved;
		private Panel pnlStatusOccupied;
		private Label lblStatusOccupiedTitle;
		private Label lblStatusOccupiedCount;
		private Label lblStatusOccupiedPct;
		private Panel pnlTrackOccupied;
		private Panel pnlFillOccupied;
		private Panel pnlStatusCleaning;
		private Label lblStatusCleaningTitle;
		private Label lblStatusCleaningCount;
		private Label lblStatusCleaningPct;
		private Panel pnlTrackCleaning;
		private Panel pnlFillCleaning;
		private Panel pnlStatusMaintenance;
		private Label lblStatusMaintenanceTitle;
		private Label lblStatusMaintenanceCount;
		private Label lblStatusMaintenancePct;
		private Panel pnlTrackMaintenance;
		private Panel pnlFillMaintenance;
		private Panel panelWelcome;
		private Label lblWelcomeTitle;
		private Label lblWelcomeDesc;
	}
}