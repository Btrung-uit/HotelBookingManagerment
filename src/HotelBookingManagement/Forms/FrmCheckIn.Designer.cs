using System.Drawing;
using System.Windows.Forms;
using Font = System.Drawing.Font;

namespace HotelBookingManagement.Forms
{
    partial class FrmCheckIn
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlSearch = new Panel();
            lblSearch = new Label();
            txtSearchKeyword = new TextBox();
            btnSearch = new Button();
            cmbMatchingBookings = new ComboBox();
            lblSelectBooking = new Label();
            pnlBookingInfo = new Panel();
            lblSectionBooking = new Label();
            lblBookingCodeTitle = new Label();
            lblBookingCodeValue = new Label();
            lblStatusTitle = new Label();
            lblStatusBadge = new Label();
            lblCustomerTitle = new Label();
            lblCustomerValue = new Label();
            lblPhoneCccdTitle = new Label();
            lblPhoneCccdValue = new Label();
            lblPlannedDatesTitle = new Label();
            lblPlannedDatesValue = new Label();
            lblPaymentTitle = new Label();
            lblPaymentValue = new Label();
            lblActualCheckInTitle = new Label();
            dtpActualCheckIn = new DateTimePicker();
            lblRoomsTitle = new Label();
            dgvRooms = new DataGridView();
            pnlValidation = new Panel();
            lblValidationMessage = new Label();
            btnConfirmCheckIn = new Button();
            btnCancel = new Button();

            pnlHeader.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlBookingInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            pnlValidation.SuspendLayout();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = ColorTranslator.FromHtml("#15324B");
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(860, 72);
            pnlHeader.TabIndex = 0;

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "NHẬN PHÒNG KHÁCH SẠN (CHECK-IN)";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = ColorTranslator.FromHtml("#DCE4EA");
            lblSubtitle.Location = new Point(26, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(460, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Tra cứu đơn đặt phòng, xác thực điều kiện nhận phòng và bàn giao phòng cho khách";

            // pnlSearch
            pnlSearch.BackColor = Color.White;
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(lblSelectBooking);
            pnlSearch.Controls.Add(cmbMatchingBookings);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(txtSearchKeyword);
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Location = new Point(24, 88);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(812, 92);
            pnlSearch.TabIndex = 1;

            // lblSearch
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblSearch.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblSearch.Location = new Point(16, 12);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(260, 17);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Tìm đơn đặt phòng (Mã đơn / SĐT / CCCD / Tên):";

            // txtSearchKeyword
            txtSearchKeyword.Font = new Font("Segoe UI", 10F);
            txtSearchKeyword.Location = new Point(16, 36);
            txtSearchKeyword.Name = "txtSearchKeyword";
            txtSearchKeyword.PlaceholderText = "Ví dụ: 12, 0901234567 hoặc Nguyễn Văn A...";
            txtSearchKeyword.Size = new Size(320, 25);
            txtSearchKeyword.TabIndex = 1;

            // btnSearch
            btnSearch.BackColor = ColorTranslator.FromHtml("#087E8B");
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(346, 34);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(115, 30);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm booking";
            btnSearch.UseVisualStyleBackColor = false;

            // lblSelectBooking
            lblSelectBooking.AutoSize = true;
            lblSelectBooking.Font = new Font("Segoe UI", 9F);
            lblSelectBooking.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblSelectBooking.Location = new Point(478, 12);
            lblSelectBooking.Name = "lblSelectBooking";
            lblSelectBooking.Size = new Size(210, 15);
            lblSelectBooking.TabIndex = 3;
            lblSelectBooking.Text = "Danh sách đơn chờ nhận phòng khớp:";

            // cmbMatchingBookings
            cmbMatchingBookings.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMatchingBookings.Font = new Font("Segoe UI", 9.5F);
            cmbMatchingBookings.Location = new Point(478, 35);
            cmbMatchingBookings.Name = "cmbMatchingBookings";
            cmbMatchingBookings.Size = new Size(316, 24);
            cmbMatchingBookings.TabIndex = 4;

            // pnlBookingInfo
            pnlBookingInfo.BackColor = Color.White;
            pnlBookingInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlBookingInfo.Controls.Add(dtpActualCheckIn);
            pnlBookingInfo.Controls.Add(lblActualCheckInTitle);
            pnlBookingInfo.Controls.Add(lblPaymentValue);
            pnlBookingInfo.Controls.Add(lblPaymentTitle);
            pnlBookingInfo.Controls.Add(lblPlannedDatesValue);
            pnlBookingInfo.Controls.Add(lblPlannedDatesTitle);
            pnlBookingInfo.Controls.Add(lblPhoneCccdValue);
            pnlBookingInfo.Controls.Add(lblPhoneCccdTitle);
            pnlBookingInfo.Controls.Add(lblCustomerValue);
            pnlBookingInfo.Controls.Add(lblCustomerTitle);
            pnlBookingInfo.Controls.Add(lblStatusBadge);
            pnlBookingInfo.Controls.Add(lblStatusTitle);
            pnlBookingInfo.Controls.Add(lblBookingCodeValue);
            pnlBookingInfo.Controls.Add(lblBookingCodeTitle);
            pnlBookingInfo.Controls.Add(lblSectionBooking);
            pnlBookingInfo.Location = new Point(24, 192);
            pnlBookingInfo.Name = "pnlBookingInfo";
            pnlBookingInfo.Size = new Size(812, 168);
            pnlBookingInfo.TabIndex = 2;

            // lblSectionBooking
            lblSectionBooking.AutoSize = true;
            lblSectionBooking.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblSectionBooking.ForeColor = ColorTranslator.FromHtml("#15324B");
            lblSectionBooking.Location = new Point(16, 12);
            lblSectionBooking.Name = "lblSectionBooking";
            lblSectionBooking.Size = new Size(210, 20);
            lblSectionBooking.TabIndex = 0;
            lblSectionBooking.Text = "Thông tin đơn đặt phòng & khách";

            // Row 1: Mã đơn & Trạng thái
            lblBookingCodeTitle.AutoSize = true;
            lblBookingCodeTitle.Font = new Font("Segoe UI", 9.5F);
            lblBookingCodeTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblBookingCodeTitle.Location = new Point(16, 44);
            lblBookingCodeTitle.Name = "lblBookingCodeTitle";
            lblBookingCodeTitle.Size = new Size(92, 17);
            lblBookingCodeTitle.TabIndex = 1;
            lblBookingCodeTitle.Text = "Mã đặt phòng:";

            lblBookingCodeValue.AutoSize = true;
            lblBookingCodeValue.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblBookingCodeValue.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblBookingCodeValue.Location = new Point(135, 43);
            lblBookingCodeValue.Name = "lblBookingCodeValue";
            lblBookingCodeValue.Size = new Size(40, 19);
            lblBookingCodeValue.TabIndex = 2;
            lblBookingCodeValue.Text = "---";

            lblStatusTitle.AutoSize = true;
            lblStatusTitle.Font = new Font("Segoe UI", 9.5F);
            lblStatusTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblStatusTitle.Location = new Point(420, 44);
            lblStatusTitle.Name = "lblStatusTitle";
            lblStatusTitle.Size = new Size(75, 17);
            lblStatusTitle.TabIndex = 3;
            lblStatusTitle.Text = "Trạng thái:";

            lblStatusBadge.AutoSize = true;
            lblStatusBadge.BackColor = ColorTranslator.FromHtml("#EDF1F4");
            lblStatusBadge.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblStatusBadge.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblStatusBadge.Location = new Point(540, 41);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Padding = new Padding(8, 3, 8, 3);
            lblStatusBadge.Size = new Size(90, 23);
            lblStatusBadge.TabIndex = 4;
            lblStatusBadge.Text = "Chưa chọn";

            // Row 2: Khách hàng & SĐT/CCCD
            lblCustomerTitle.AutoSize = true;
            lblCustomerTitle.Font = new Font("Segoe UI", 9.5F);
            lblCustomerTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblCustomerTitle.Location = new Point(16, 74);
            lblCustomerTitle.Name = "lblCustomerTitle";
            lblCustomerTitle.Size = new Size(82, 17);
            lblCustomerTitle.TabIndex = 5;
            lblCustomerTitle.Text = "Khách hàng:";

            lblCustomerValue.AutoSize = true;
            lblCustomerValue.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblCustomerValue.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblCustomerValue.Location = new Point(135, 73);
            lblCustomerValue.Name = "lblCustomerValue";
            lblCustomerValue.Size = new Size(40, 19);
            lblCustomerValue.TabIndex = 6;
            lblCustomerValue.Text = "---";

            lblPhoneCccdTitle.AutoSize = true;
            lblPhoneCccdTitle.Font = new Font("Segoe UI", 9.5F);
            lblPhoneCccdTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblPhoneCccdTitle.Location = new Point(420, 74);
            lblPhoneCccdTitle.Name = "lblPhoneCccdTitle";
            lblPhoneCccdTitle.Size = new Size(88, 17);
            lblPhoneCccdTitle.TabIndex = 7;
            lblPhoneCccdTitle.Text = "SĐT / CCCD:";

            lblPhoneCccdValue.AutoSize = true;
            lblPhoneCccdValue.Font = new Font("Segoe UI", 10F);
            lblPhoneCccdValue.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblPhoneCccdValue.Location = new Point(540, 73);
            lblPhoneCccdValue.Name = "lblPhoneCccdValue";
            lblPhoneCccdValue.Size = new Size(40, 19);
            lblPhoneCccdValue.TabIndex = 8;
            lblPhoneCccdValue.Text = "---";

            // Row 3: Thời gian dự kiến & Thanh toán
            lblPlannedDatesTitle.AutoSize = true;
            lblPlannedDatesTitle.Font = new Font("Segoe UI", 9.5F);
            lblPlannedDatesTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblPlannedDatesTitle.Location = new Point(16, 104);
            lblPlannedDatesTitle.Name = "lblPlannedDatesTitle";
            lblPlannedDatesTitle.Size = new Size(110, 17);
            lblPlannedDatesTitle.TabIndex = 9;
            lblPlannedDatesTitle.Text = "Lịch đặt dự kiến:";

            lblPlannedDatesValue.AutoSize = true;
            lblPlannedDatesValue.Font = new Font("Segoe UI", 10F);
            lblPlannedDatesValue.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblPlannedDatesValue.Location = new Point(135, 103);
            lblPlannedDatesValue.Name = "lblPlannedDatesValue";
            lblPlannedDatesValue.Size = new Size(40, 19);
            lblPlannedDatesValue.TabIndex = 10;
            lblPlannedDatesValue.Text = "---";

            lblPaymentTitle.AutoSize = true;
            lblPaymentTitle.Font = new Font("Segoe UI", 9.5F);
            lblPaymentTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblPaymentTitle.Location = new Point(420, 104);
            lblPaymentTitle.Name = "lblPaymentTitle";
            lblPaymentTitle.Size = new Size(105, 17);
            lblPaymentTitle.TabIndex = 11;
            lblPaymentTitle.Text = "Tổng / Đã cọc:";

            lblPaymentValue.AutoSize = true;
            lblPaymentValue.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblPaymentValue.ForeColor = ColorTranslator.FromHtml("#087E8B");
            lblPaymentValue.Location = new Point(540, 103);
            lblPaymentValue.Name = "lblPaymentValue";
            lblPaymentValue.Size = new Size(40, 19);
            lblPaymentValue.TabIndex = 12;
            lblPaymentValue.Text = "0 ₫ / 0 ₫";

            // Row 4: Giờ check-in thực tế
            lblActualCheckInTitle.AutoSize = true;
            lblActualCheckInTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblActualCheckInTitle.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblActualCheckInTitle.Location = new Point(16, 134);
            lblActualCheckInTitle.Name = "lblActualCheckInTitle";
            lblActualCheckInTitle.Size = new Size(115, 17);
            lblActualCheckInTitle.TabIndex = 13;
            lblActualCheckInTitle.Text = "Giờ nhận thực tế:";

            dtpActualCheckIn.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpActualCheckIn.Font = new Font("Segoe UI", 9.5F);
            dtpActualCheckIn.Format = DateTimePickerFormat.Custom;
            dtpActualCheckIn.Location = new Point(138, 131);
            dtpActualCheckIn.Name = "dtpActualCheckIn";
            dtpActualCheckIn.Size = new Size(195, 24);
            dtpActualCheckIn.TabIndex = 14;

            // lblRoomsTitle
            lblRoomsTitle.AutoSize = true;
            lblRoomsTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblRoomsTitle.ForeColor = ColorTranslator.FromHtml("#15324B");
            lblRoomsTitle.Location = new Point(24, 372);
            lblRoomsTitle.Name = "lblRoomsTitle";
            lblRoomsTitle.Size = new Size(235, 19);
            lblRoomsTitle.TabIndex = 3;
            lblRoomsTitle.Text = "Danh sách phòng trong đơn đặt";

            // dgvRooms
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AllowUserToDeleteRows = false;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.BackgroundColor = Color.White;
            dgvRooms.BorderStyle = BorderStyle.FixedSingle;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRooms.Location = new Point(24, 396);
            dgvRooms.MultiSelect = false;
            dgvRooms.Name = "dgvRooms";
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(812, 145);
            dgvRooms.TabIndex = 4;

            // pnlValidation
            pnlValidation.BackColor = ColorTranslator.FromHtml("#EDF1F4");
            pnlValidation.BorderStyle = BorderStyle.FixedSingle;
            pnlValidation.Controls.Add(lblValidationMessage);
            pnlValidation.Location = new Point(24, 553);
            pnlValidation.Name = "pnlValidation";
            pnlValidation.Size = new Size(812, 42);
            pnlValidation.TabIndex = 5;

            // lblValidationMessage
            lblValidationMessage.AutoSize = false;
            lblValidationMessage.Dock = DockStyle.Fill;
            lblValidationMessage.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblValidationMessage.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblValidationMessage.Location = new Point(0, 0);
            lblValidationMessage.Name = "lblValidationMessage";
            lblValidationMessage.Padding = new Padding(12, 0, 12, 0);
            lblValidationMessage.Size = new Size(810, 40);
            lblValidationMessage.TabIndex = 0;
            lblValidationMessage.Text = "Vui lòng tìm và chọn một đơn đặt phòng để kiểm tra điều kiện nhận phòng.";
            lblValidationMessage.TextAlign = ContentAlignment.MiddleLeft;

            // btnConfirmCheckIn
            btnConfirmCheckIn.BackColor = ColorTranslator.FromHtml("#087E8B");
            btnConfirmCheckIn.Cursor = Cursors.Hand;
            btnConfirmCheckIn.FlatAppearance.BorderSize = 0;
            btnConfirmCheckIn.FlatStyle = FlatStyle.Flat;
            btnConfirmCheckIn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnConfirmCheckIn.ForeColor = Color.White;
            btnConfirmCheckIn.Location = new Point(512, 608);
            btnConfirmCheckIn.Name = "btnConfirmCheckIn";
            btnConfirmCheckIn.Size = new Size(200, 40);
            btnConfirmCheckIn.TabIndex = 6;
            btnConfirmCheckIn.Text = "Xác nhận nhận phòng";
            btnConfirmCheckIn.UseVisualStyleBackColor = false;

            // btnCancel
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#DCE4EA");
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9.5F);
            btnCancel.ForeColor = ColorTranslator.FromHtml("#172B3A");
            btnCancel.Location = new Point(724, 608);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 40);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Đóng";
            btnCancel.UseVisualStyleBackColor = false;

            // FrmCheckIn
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ColorTranslator.FromHtml("#F4F7FA");
            ClientSize = new Size(860, 664);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirmCheckIn);
            Controls.Add(pnlValidation);
            Controls.Add(dgvRooms);
            Controls.Add(lblRoomsTitle);
            Controls.Add(pnlBookingInfo);
            Controls.Add(pnlSearch);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCheckIn";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nhận phòng khách sạn (Check-in)";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlBookingInfo.ResumeLayout(false);
            pnlBookingInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            pnlValidation.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Panel pnlSearch = null!;
        private Label lblSearch = null!;
        private TextBox txtSearchKeyword = null!;
        private Button btnSearch = null!;
        private ComboBox cmbMatchingBookings = null!;
        private Label lblSelectBooking = null!;
        private Panel pnlBookingInfo = null!;
        private Label lblSectionBooking = null!;
        private Label lblBookingCodeTitle = null!;
        private Label lblBookingCodeValue = null!;
        private Label lblStatusTitle = null!;
        private Label lblStatusBadge = null!;
        private Label lblCustomerTitle = null!;
        private Label lblCustomerValue = null!;
        private Label lblPhoneCccdTitle = null!;
        private Label lblPhoneCccdValue = null!;
        private Label lblPlannedDatesTitle = null!;
        private Label lblPlannedDatesValue = null!;
        private Label lblPaymentTitle = null!;
        private Label lblPaymentValue = null!;
        private Label lblActualCheckInTitle = null!;
        private DateTimePicker dtpActualCheckIn = null!;
        private Label lblRoomsTitle = null!;
        private DataGridView dgvRooms = null!;
        private Panel pnlValidation = null!;
        private Label lblValidationMessage = null!;
        private Button btnConfirmCheckIn = null!;
        private Button btnCancel = null!;
    }
}