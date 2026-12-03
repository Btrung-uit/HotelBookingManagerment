using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using Font = System.Drawing.Font;

namespace HotelBookingManagement.Forms
{
    partial class FrmCheckOut
    {
        private System.ComponentModel.IContainer components = null!;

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
            lblActualCheckOutTitle = new Label();
            dtpActualCheckOut = new DateTimePicker();
            lblRoomsTitle = new Label();
            dgvRooms = new DataGridView();
            pnlBilling = new Panel();
            lblSectionBilling = new Label();
            lblRoomChargeTitle = new Label();
            lblRoomChargeValue = new Label();
            lblSurchargeTitle = new Label();
            nudSurcharge = new NumericUpDown();
            lblPaymentMethodTitle = new Label();
            cmbPaymentMethod = new ComboBox();
            lblFinalTotalTitle = new Label();
            lblFinalTotalValue = new Label();
            lblPaidTitle = new Label();
            lblPaidValue = new Label();
            lblRemainingTitle = new Label();
            lblRemainingValue = new Label();
            pnlValidation = new Panel();
            lblValidationMessage = new Label();
            btnConfirmCheckOut = new Button();
            btnCancel = new Button();

            pnlHeader.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlBookingInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            pnlBilling.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSurcharge).BeginInit();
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
            lblTitle.Size = new Size(345, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "TRẢ PHÒNG & THANH TOÁN (CHECK-OUT)";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = ColorTranslator.FromHtml("#DCE4EA");
            lblSubtitle.Location = new Point(26, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(495, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Tính toán hóa đơn cuối kỳ lưu trú, thu phần tiền còn lại và chuyển phòng sang dọn dẹp";

            // pnlSearch
            pnlSearch.BackColor = Color.White;
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(lblSelectBooking);
            pnlSearch.Controls.Add(cmbMatchingBookings);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(txtSearchKeyword);
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Location = new Point(24, 84);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(812, 84);
            pnlSearch.TabIndex = 1;

            // lblSearch
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblSearch.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblSearch.Location = new Point(16, 10);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(280, 17);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Tìm đơn đang lưu trú (Mã đơn / Phòng / Tên / SĐT):";

            // txtSearchKeyword
            txtSearchKeyword.Font = new Font("Segoe UI", 10F);
            txtSearchKeyword.Location = new Point(16, 34);
            txtSearchKeyword.Name = "txtSearchKeyword";
            txtSearchKeyword.PlaceholderText = "Ví dụ: 101, 12 hoặc Nguyễn Văn A...";
            txtSearchKeyword.Size = new Size(320, 25);
            txtSearchKeyword.TabIndex = 1;

            // btnSearch
            btnSearch.BackColor = ColorTranslator.FromHtml("#087E8B");
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(346, 32);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(115, 30);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm đơn";
            btnSearch.UseVisualStyleBackColor = false;

            // lblSelectBooking
            lblSelectBooking.AutoSize = true;
            lblSelectBooking.Font = new Font("Segoe UI", 9F);
            lblSelectBooking.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblSelectBooking.Location = new Point(478, 10);
            lblSelectBooking.Name = "lblSelectBooking";
            lblSelectBooking.Size = new Size(195, 15);
            lblSelectBooking.TabIndex = 3;
            lblSelectBooking.Text = "Danh sách đơn đang lưu trú khớp:";

            // cmbMatchingBookings
            cmbMatchingBookings.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMatchingBookings.Font = new Font("Segoe UI", 9.5F);
            cmbMatchingBookings.Location = new Point(478, 33);
            cmbMatchingBookings.Name = "cmbMatchingBookings";
            cmbMatchingBookings.Size = new Size(316, 24);
            cmbMatchingBookings.TabIndex = 4;

            // pnlBookingInfo
            pnlBookingInfo.BackColor = Color.White;
            pnlBookingInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlBookingInfo.Controls.Add(dtpActualCheckOut);
            pnlBookingInfo.Controls.Add(lblActualCheckOutTitle);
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
            pnlBookingInfo.Location = new Point(24, 178);
            pnlBookingInfo.Name = "pnlBookingInfo";
            pnlBookingInfo.Size = new Size(812, 134);
            pnlBookingInfo.TabIndex = 2;

            // lblSectionBooking
            lblSectionBooking.AutoSize = true;
            lblSectionBooking.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblSectionBooking.ForeColor = ColorTranslator.FromHtml("#15324B");
            lblSectionBooking.Location = new Point(16, 10);
            lblSectionBooking.Name = "lblSectionBooking";
            lblSectionBooking.Size = new Size(200, 20);
            lblSectionBooking.TabIndex = 0;
            lblSectionBooking.Text = "Thông tin lưu trú & khách hàng";

            // Row 1
            lblBookingCodeTitle.AutoSize = true;
            lblBookingCodeTitle.Font = new Font("Segoe UI", 9.5F);
            lblBookingCodeTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblBookingCodeTitle.Location = new Point(16, 40);
            lblBookingCodeTitle.Name = "lblBookingCodeTitle";
            lblBookingCodeTitle.Size = new Size(92, 17);
            lblBookingCodeTitle.TabIndex = 1;
            lblBookingCodeTitle.Text = "Mã đặt phòng:";

            lblBookingCodeValue.AutoSize = true;
            lblBookingCodeValue.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblBookingCodeValue.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblBookingCodeValue.Location = new Point(145, 39);
            lblBookingCodeValue.Name = "lblBookingCodeValue";
            lblBookingCodeValue.Size = new Size(40, 19);
            lblBookingCodeValue.TabIndex = 2;
            lblBookingCodeValue.Text = "---";

            lblStatusTitle.AutoSize = true;
            lblStatusTitle.Font = new Font("Segoe UI", 9.5F);
            lblStatusTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblStatusTitle.Location = new Point(420, 40);
            lblStatusTitle.Name = "lblStatusTitle";
            lblStatusTitle.Size = new Size(75, 17);
            lblStatusTitle.TabIndex = 3;
            lblStatusTitle.Text = "Trạng thái:";

            lblStatusBadge.AutoSize = true;
            lblStatusBadge.BackColor = ColorTranslator.FromHtml("#EDF1F4");
            lblStatusBadge.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblStatusBadge.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblStatusBadge.Location = new Point(540, 37);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Padding = new Padding(8, 3, 8, 3);
            lblStatusBadge.Size = new Size(90, 23);
            lblStatusBadge.TabIndex = 4;
            lblStatusBadge.Text = "Chưa chọn";

            // Row 2
            lblCustomerTitle.AutoSize = true;
            lblCustomerTitle.Font = new Font("Segoe UI", 9.5F);
            lblCustomerTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblCustomerTitle.Location = new Point(16, 70);
            lblCustomerTitle.Name = "lblCustomerTitle";
            lblCustomerTitle.Size = new Size(82, 17);
            lblCustomerTitle.TabIndex = 5;
            lblCustomerTitle.Text = "Khách hàng:";

            lblCustomerValue.AutoSize = true;
            lblCustomerValue.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblCustomerValue.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblCustomerValue.Location = new Point(145, 69);
            lblCustomerValue.Name = "lblCustomerValue";
            lblCustomerValue.Size = new Size(40, 19);
            lblCustomerValue.TabIndex = 6;
            lblCustomerValue.Text = "---";

            lblPhoneCccdTitle.AutoSize = true;
            lblPhoneCccdTitle.Font = new Font("Segoe UI", 9.5F);
            lblPhoneCccdTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblPhoneCccdTitle.Location = new Point(420, 70);
            lblPhoneCccdTitle.Name = "lblPhoneCccdTitle";
            lblPhoneCccdTitle.Size = new Size(88, 17);
            lblPhoneCccdTitle.TabIndex = 7;
            lblPhoneCccdTitle.Text = "SĐT / CCCD:";

            lblPhoneCccdValue.AutoSize = true;
            lblPhoneCccdValue.Font = new Font("Segoe UI", 10F);
            lblPhoneCccdValue.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblPhoneCccdValue.Location = new Point(540, 69);
            lblPhoneCccdValue.Name = "lblPhoneCccdValue";
            lblPhoneCccdValue.Size = new Size(40, 19);
            lblPhoneCccdValue.TabIndex = 8;
            lblPhoneCccdValue.Text = "---";

            // Row 3
            lblPlannedDatesTitle.AutoSize = true;
            lblPlannedDatesTitle.Font = new Font("Segoe UI", 9.5F);
            lblPlannedDatesTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblPlannedDatesTitle.Location = new Point(16, 100);
            lblPlannedDatesTitle.Name = "lblPlannedDatesTitle";
            lblPlannedDatesTitle.Size = new Size(118, 17);
            lblPlannedDatesTitle.TabIndex = 9;
            lblPlannedDatesTitle.Text = "Lịch đặt ban đầu:";

            lblPlannedDatesValue.AutoSize = true;
            lblPlannedDatesValue.Font = new Font("Segoe UI", 10F);
            lblPlannedDatesValue.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblPlannedDatesValue.Location = new Point(145, 99);
            lblPlannedDatesValue.Name = "lblPlannedDatesValue";
            lblPlannedDatesValue.Size = new Size(40, 19);
            lblPlannedDatesValue.TabIndex = 10;
            lblPlannedDatesValue.Text = "---";

            lblActualCheckOutTitle.AutoSize = true;
            lblActualCheckOutTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblActualCheckOutTitle.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblActualCheckOutTitle.Location = new Point(420, 100);
            lblActualCheckOutTitle.Name = "lblActualCheckOutTitle";
            lblActualCheckOutTitle.Size = new Size(110, 17);
            lblActualCheckOutTitle.TabIndex = 11;
            lblActualCheckOutTitle.Text = "Giờ trả thực tế:";

            dtpActualCheckOut.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpActualCheckOut.Font = new Font("Segoe UI", 9.5F);
            dtpActualCheckOut.Format = DateTimePickerFormat.Custom;
            dtpActualCheckOut.Location = new Point(540, 97);
            dtpActualCheckOut.Name = "dtpActualCheckOut";
            dtpActualCheckOut.Size = new Size(195, 24);
            dtpActualCheckOut.TabIndex = 12;

            // lblRoomsTitle
            lblRoomsTitle.AutoSize = true;
            lblRoomsTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblRoomsTitle.ForeColor = ColorTranslator.FromHtml("#15324B");
            lblRoomsTitle.Location = new Point(24, 322);
            lblRoomsTitle.Name = "lblRoomsTitle";
            lblRoomsTitle.Size = new Size(215, 19);
            lblRoomsTitle.TabIndex = 3;
            lblRoomsTitle.Text = "Chi tiết phòng khách đang ở";

            // dgvRooms
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AllowUserToDeleteRows = false;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.BackgroundColor = Color.White;
            dgvRooms.BorderStyle = BorderStyle.FixedSingle;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRooms.Location = new Point(24, 344);
            dgvRooms.MultiSelect = false;
            dgvRooms.Name = "dgvRooms";
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(812, 120);
            dgvRooms.TabIndex = 4;

            // pnlBilling
            pnlBilling.BackColor = Color.White;
            pnlBilling.BorderStyle = BorderStyle.FixedSingle;
            pnlBilling.Controls.Add(lblRemainingValue);
            pnlBilling.Controls.Add(lblRemainingTitle);
            pnlBilling.Controls.Add(lblPaidValue);
            pnlBilling.Controls.Add(lblPaidTitle);
            pnlBilling.Controls.Add(lblFinalTotalValue);
            pnlBilling.Controls.Add(lblFinalTotalTitle);
            pnlBilling.Controls.Add(cmbPaymentMethod);
            pnlBilling.Controls.Add(lblPaymentMethodTitle);
            pnlBilling.Controls.Add(nudSurcharge);
            pnlBilling.Controls.Add(lblSurchargeTitle);
            pnlBilling.Controls.Add(lblRoomChargeValue);
            pnlBilling.Controls.Add(lblRoomChargeTitle);
            pnlBilling.Controls.Add(lblSectionBilling);
            pnlBilling.Location = new Point(24, 474);
            pnlBilling.Name = "pnlBilling";
            pnlBilling.Size = new Size(812, 128);
            pnlBilling.TabIndex = 5;

            // lblSectionBilling
            lblSectionBilling.AutoSize = true;
            lblSectionBilling.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblSectionBilling.ForeColor = ColorTranslator.FromHtml("#15324B");
            lblSectionBilling.Location = new Point(16, 10);
            lblSectionBilling.Name = "lblSectionBilling";
            lblSectionBilling.Size = new Size(210, 20);
            lblSectionBilling.TabIndex = 0;
            lblSectionBilling.Text = "Quyết toán hóa đơn cuối kỳ";

            // Billing Left Column
            lblRoomChargeTitle.AutoSize = true;
            lblRoomChargeTitle.Font = new Font("Segoe UI", 9.5F);
            lblRoomChargeTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblRoomChargeTitle.Location = new Point(16, 38);
            lblRoomChargeTitle.Name = "lblRoomChargeTitle";
            lblRoomChargeTitle.Size = new Size(125, 17);
            lblRoomChargeTitle.TabIndex = 1;
            lblRoomChargeTitle.Text = "Tiền phòng tạm tính:";

            lblRoomChargeValue.AutoSize = true;
            lblRoomChargeValue.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblRoomChargeValue.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblRoomChargeValue.Location = new Point(175, 37);
            lblRoomChargeValue.Name = "lblRoomChargeValue";
            lblRoomChargeValue.Size = new Size(40, 19);
            lblRoomChargeValue.TabIndex = 2;
            lblRoomChargeValue.Text = "0 ₫";

            lblSurchargeTitle.AutoSize = true;
            lblSurchargeTitle.Font = new Font("Segoe UI", 9.5F);
            lblSurchargeTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblSurchargeTitle.Location = new Point(16, 68);
            lblSurchargeTitle.Name = "lblSurchargeTitle";
            lblSurchargeTitle.Size = new Size(125, 17);
            lblSurchargeTitle.TabIndex = 3;
            lblSurchargeTitle.Text = "Phụ phí phát sinh (₫):";

            nudSurcharge.Font = new Font("Segoe UI", 9.5F);
            nudSurcharge.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            nudSurcharge.Location = new Point(175, 65);
            nudSurcharge.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudSurcharge.Name = "nudSurcharge";
            nudSurcharge.Size = new Size(165, 24);
            nudSurcharge.TabIndex = 4;
            nudSurcharge.ThousandsSeparator = true;

            lblPaymentMethodTitle.AutoSize = true;
            lblPaymentMethodTitle.Font = new Font("Segoe UI", 9.5F);
            lblPaymentMethodTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblPaymentMethodTitle.Location = new Point(16, 98);
            lblPaymentMethodTitle.Name = "lblPaymentMethodTitle";
            lblPaymentMethodTitle.Size = new Size(145, 17);
            lblPaymentMethodTitle.TabIndex = 5;
            lblPaymentMethodTitle.Text = "Phương thức thanh toán:";

            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Font = new Font("Segoe UI", 9.5F);
            cmbPaymentMethod.Location = new Point(175, 95);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(195, 24);
            cmbPaymentMethod.TabIndex = 6;

            // Billing Right Column
            lblFinalTotalTitle.AutoSize = true;
            lblFinalTotalTitle.Font = new Font("Segoe UI", 9.5F);
            lblFinalTotalTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblFinalTotalTitle.Location = new Point(420, 38);
            lblFinalTotalTitle.Name = "lblFinalTotalTitle";
            lblFinalTotalTitle.Size = new Size(118, 17);
            lblFinalTotalTitle.TabIndex = 7;
            lblFinalTotalTitle.Text = "Tổng hóa đơn cuối:";

            lblFinalTotalValue.AutoSize = true;
            lblFinalTotalValue.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblFinalTotalValue.ForeColor = ColorTranslator.FromHtml("#15324B");
            lblFinalTotalValue.Location = new Point(580, 36);
            lblFinalTotalValue.Name = "lblFinalTotalValue";
            lblFinalTotalValue.Size = new Size(40, 19);
            lblFinalTotalValue.TabIndex = 8;
            lblFinalTotalValue.Text = "0 ₫";

            lblPaidTitle.AutoSize = true;
            lblPaidTitle.Font = new Font("Segoe UI", 9.5F);
            lblPaidTitle.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblPaidTitle.Location = new Point(420, 68);
            lblPaidTitle.Name = "lblPaidTitle";
            lblPaidTitle.Size = new Size(135, 17);
            lblPaidTitle.TabIndex = 9;
            lblPaidTitle.Text = "Đã thanh toán / cọc:";

            lblPaidValue.AutoSize = true;
            lblPaidValue.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblPaidValue.ForeColor = ColorTranslator.FromHtml("#21845B");
            lblPaidValue.Location = new Point(580, 67);
            lblPaidValue.Name = "lblPaidValue";
            lblPaidValue.Size = new Size(40, 19);
            lblPaidValue.TabIndex = 10;
            lblPaidValue.Text = "0 ₫";

            lblRemainingTitle.AutoSize = true;
            lblRemainingTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblRemainingTitle.ForeColor = ColorTranslator.FromHtml("#172B3A");
            lblRemainingTitle.Location = new Point(420, 98);
            lblRemainingTitle.Name = "lblRemainingTitle";
            lblRemainingTitle.Size = new Size(145, 19);
            lblRemainingTitle.TabIndex = 11;
            lblRemainingTitle.Text = "Còn phải thanh toán:";

            lblRemainingValue.AutoSize = true;
            lblRemainingValue.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblRemainingValue.ForeColor = ColorTranslator.FromHtml("#B93838");
            lblRemainingValue.Location = new Point(580, 96);
            lblRemainingValue.Name = "lblRemainingValue";
            lblRemainingValue.Size = new Size(40, 20);
            lblRemainingValue.TabIndex = 12;
            lblRemainingValue.Text = "0 ₫";

            // pnlValidation
            pnlValidation.BackColor = ColorTranslator.FromHtml("#EDF1F4");
            pnlValidation.BorderStyle = BorderStyle.FixedSingle;
            pnlValidation.Controls.Add(lblValidationMessage);
            pnlValidation.Location = new Point(24, 612);
            pnlValidation.Name = "pnlValidation";
            pnlValidation.Size = new Size(812, 40);
            pnlValidation.TabIndex = 6;

            // lblValidationMessage
            lblValidationMessage.AutoSize = false;
            lblValidationMessage.Dock = DockStyle.Fill;
            lblValidationMessage.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblValidationMessage.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblValidationMessage.Location = new Point(0, 0);
            lblValidationMessage.Name = "lblValidationMessage";
            lblValidationMessage.Padding = new Padding(12, 0, 12, 0);
            lblValidationMessage.Size = new Size(810, 38);
            lblValidationMessage.TabIndex = 0;
            lblValidationMessage.Text = "Vui lòng chọn đơn đang lưu trú để tính hóa đơn cuối kỳ và xác nhận trả phòng.";
            lblValidationMessage.TextAlign = ContentAlignment.MiddleLeft;

            // btnConfirmCheckOut
            btnConfirmCheckOut.BackColor = ColorTranslator.FromHtml("#087E8B");
            btnConfirmCheckOut.Cursor = Cursors.Hand;
            btnConfirmCheckOut.FlatAppearance.BorderSize = 0;
            btnConfirmCheckOut.FlatStyle = FlatStyle.Flat;
            btnConfirmCheckOut.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnConfirmCheckOut.ForeColor = Color.White;
            btnConfirmCheckOut.Location = new Point(504, 662);
            btnConfirmCheckOut.Name = "btnConfirmCheckOut";
            btnConfirmCheckOut.Size = new Size(208, 38);
            btnConfirmCheckOut.TabIndex = 7;
            btnConfirmCheckOut.Text = "Xác nhận trả phòng";
            btnConfirmCheckOut.UseVisualStyleBackColor = false;

            // btnCancel
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#DCE4EA");
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9.5F);
            btnCancel.ForeColor = ColorTranslator.FromHtml("#172B3A");
            btnCancel.Location = new Point(724, 662);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 38);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Đóng";
            btnCancel.UseVisualStyleBackColor = false;

            // FrmCheckOut
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ColorTranslator.FromHtml("#F4F7FA");
            ClientSize = new Size(860, 712);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirmCheckOut);
            Controls.Add(pnlValidation);
            Controls.Add(pnlBilling);
            Controls.Add(dgvRooms);
            Controls.Add(lblRoomsTitle);
            Controls.Add(pnlBookingInfo);
            Controls.Add(pnlSearch);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCheckOut";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Trả phòng & Thanh toán (Check-out)";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlBookingInfo.ResumeLayout(false);
            pnlBookingInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            pnlBilling.ResumeLayout(false);
            pnlBilling.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSurcharge).EndInit();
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
        private Label lblActualCheckOutTitle = null!;
        private DateTimePicker dtpActualCheckOut = null!;
        private Label lblRoomsTitle = null!;
        private DataGridView dgvRooms = null!;
        private Panel pnlBilling = null!;
        private Label lblSectionBilling = null!;
        private Label lblRoomChargeTitle = null!;
        private Label lblRoomChargeValue = null!;
        private Label lblSurchargeTitle = null!;
        private NumericUpDown nudSurcharge = null!;
        private Label lblPaymentMethodTitle = null!;
        private ComboBox cmbPaymentMethod = null!;
        private Label lblFinalTotalTitle = null!;
        private Label lblFinalTotalValue = null!;
        private Label lblPaidTitle = null!;
        private Label lblPaidValue = null!;
        private Label lblRemainingTitle = null!;
        private Label lblRemainingValue = null!;
        private Panel pnlValidation = null!;
        private Label lblValidationMessage = null!;
        private Button btnConfirmCheckOut = null!;
        private Button btnCancel = null!;
    }
}