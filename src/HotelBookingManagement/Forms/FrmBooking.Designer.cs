using System.Drawing;
using System.Windows.Forms;

namespace HotelBookingManagement.Forms
{
    partial class FrmBooking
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            groupBox1 = new GroupBox();
            txtCCCD = new TextBox();
            txtSDT = new TextBox();
            label3 = new Label();
            label2 = new Label();
            btnChonKhachCu = new Button();
            txtHoTen = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            lblCheckIn = new Label();
            lblCheckOut = new Label();
            lblLoaiPhong = new Label();
            dtpCheckOut = new DateTimePicker();
            btnKiemTraPhong = new Button();
            cmbLoaiPhong = new ComboBox();
            dtpCheckIn = new DateTimePicker();
            lblRoomListTitle = new Label();
            dgvDanhSachPhong = new DataGridView();
            pnlFooter = new Panel();
            btnTaoBooking = new Button();
            btnHuy = new Button();
            lblUocTinhGia = new Label();
            pnlHeader.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhong).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = ColorTranslator.FromHtml("#15324B");
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(860, 72);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "TẠO ĐƠN ĐẶT PHÒNG MỚI (BOOKING)";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = ColorTranslator.FromHtml("#DCE4EA");
            lblSubtitle.Location = new Point(26, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(495, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Chọn khách hàng, kiểm tra phòng trống theo khoảng ngày và ước tính chi phí trước khi lưu";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(txtCCCD);
            groupBox1.Controls.Add(txtSDT);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnChonKhachCu);
            groupBox1.Controls.Add(txtHoTen);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            groupBox1.ForeColor = ColorTranslator.FromHtml("#15324B");
            groupBox1.Location = new Point(24, 88);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(396, 224);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = " Thông tin Khách hàng ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            label1.Location = new Point(16, 28);
            label1.Name = "label1";
            label1.Size = new Size(92, 15);
            label1.TabIndex = 0;
            label1.Text = "Họ và tên (*):";
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 9.5F);
            txtHoTen.Location = new Point(16, 48);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.PlaceholderText = "Nhập họ tên khách hàng...";
            txtHoTen.Size = new Size(362, 24);
            txtHoTen.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            label2.Location = new Point(16, 80);
            label2.Name = "label2";
            label2.Size = new Size(105, 15);
            label2.TabIndex = 2;
            label2.Text = "Số điện thoại (*):";
            // 
            // txtSDT
            // 
            txtSDT.Font = new Font("Segoe UI", 9.5F);
            txtSDT.Location = new Point(16, 100);
            txtSDT.Name = "txtSDT";
            txtSDT.PlaceholderText = "Nhập SĐT để tìm hoặc tạo mới...";
            txtSDT.Size = new Size(362, 24);
            txtSDT.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            label3.Location = new Point(16, 132);
            label3.Name = "label3";
            label3.Size = new Size(110, 15);
            label3.TabIndex = 4;
            label3.Text = "CCCD / Hộ chiếu (*):";
            // 
            // txtCCCD
            // 
            txtCCCD.Font = new Font("Segoe UI", 9.5F);
            txtCCCD.Location = new Point(16, 152);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.PlaceholderText = "Nhập số CCCD/CMND...";
            txtCCCD.Size = new Size(218, 24);
            txtCCCD.TabIndex = 5;
            // 
            // btnChonKhachCu
            // 
            btnChonKhachCu.BackColor = ColorTranslator.FromHtml("#205574");
            btnChonKhachCu.Cursor = Cursors.Hand;
            btnChonKhachCu.FlatAppearance.BorderSize = 0;
            btnChonKhachCu.FlatStyle = FlatStyle.Flat;
            btnChonKhachCu.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnChonKhachCu.ForeColor = Color.White;
            btnChonKhachCu.Location = new Point(244, 148);
            btnChonKhachCu.Name = "btnChonKhachCu";
            btnChonKhachCu.Size = new Size(134, 32);
            btnChonKhachCu.TabIndex = 6;
            btnChonKhachCu.Text = "Tìm khách cũ";
            btnChonKhachCu.UseVisualStyleBackColor = false;
            btnChonKhachCu.Click += btnChonKhachCu_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(lblCheckIn);
            groupBox2.Controls.Add(lblCheckOut);
            groupBox2.Controls.Add(lblLoaiPhong);
            groupBox2.Controls.Add(dtpCheckOut);
            groupBox2.Controls.Add(btnKiemTraPhong);
            groupBox2.Controls.Add(cmbLoaiPhong);
            groupBox2.Controls.Add(dtpCheckIn);
            groupBox2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            groupBox2.ForeColor = ColorTranslator.FromHtml("#15324B");
            groupBox2.Location = new Point(436, 88);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(400, 224);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = " Thời gian & Lọc phòng trống ";
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Font = new Font("Segoe UI", 9F);
            lblCheckIn.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblCheckIn.Location = new Point(16, 28);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(118, 15);
            lblCheckIn.TabIndex = 0;
            lblCheckIn.Text = "Ngày nhận phòng (*):";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.CustomFormat = "dd/MM/yyyy";
            dtpCheckIn.Font = new Font("Segoe UI", 9.5F);
            dtpCheckIn.Format = DateTimePickerFormat.Custom;
            dtpCheckIn.Location = new Point(16, 48);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(366, 24);
            dtpCheckIn.TabIndex = 1;
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Font = new Font("Segoe UI", 9F);
            lblCheckOut.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblCheckOut.Location = new Point(16, 80);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(110, 15);
            lblCheckOut.TabIndex = 2;
            lblCheckOut.Text = "Ngày trả phòng (*):";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.CustomFormat = "dd/MM/yyyy";
            dtpCheckOut.Font = new Font("Segoe UI", 9.5F);
            dtpCheckOut.Format = DateTimePickerFormat.Custom;
            dtpCheckOut.Location = new Point(16, 100);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(366, 24);
            dtpCheckOut.TabIndex = 3;
            // 
            // lblLoaiPhong
            // 
            lblLoaiPhong.AutoSize = true;
            lblLoaiPhong.Font = new Font("Segoe UI", 9F);
            lblLoaiPhong.ForeColor = ColorTranslator.FromHtml("#5B6B78");
            lblLoaiPhong.Location = new Point(16, 132);
            lblLoaiPhong.Name = "lblLoaiPhong";
            lblLoaiPhong.Size = new Size(85, 15);
            lblLoaiPhong.TabIndex = 4;
            lblLoaiPhong.Text = "Loại phòng:";
            // 
            // cmbLoaiPhong
            // 
            cmbLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLoaiPhong.Font = new Font("Segoe UI", 9.5F);
            cmbLoaiPhong.FormattingEnabled = true;
            cmbLoaiPhong.Location = new Point(16, 152);
            cmbLoaiPhong.Name = "cmbLoaiPhong";
            cmbLoaiPhong.Size = new Size(192, 24);
            cmbLoaiPhong.TabIndex = 5;
            // 
            // btnKiemTraPhong
            // 
            btnKiemTraPhong.BackColor = ColorTranslator.FromHtml("#087E8B");
            btnKiemTraPhong.Cursor = Cursors.Hand;
            btnKiemTraPhong.FlatAppearance.BorderSize = 0;
            btnKiemTraPhong.FlatStyle = FlatStyle.Flat;
            btnKiemTraPhong.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnKiemTraPhong.ForeColor = Color.White;
            btnKiemTraPhong.Location = new Point(218, 148);
            btnKiemTraPhong.Name = "btnKiemTraPhong";
            btnKiemTraPhong.Size = new Size(164, 32);
            btnKiemTraPhong.TabIndex = 6;
            btnKiemTraPhong.Text = "Kiểm Tra Phòng Trống";
            btnKiemTraPhong.UseVisualStyleBackColor = false;
            btnKiemTraPhong.Click += btnKiemTraPhong_Click;
            // 
            // lblRoomListTitle
            // 
            lblRoomListTitle.AutoSize = true;
            lblRoomListTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblRoomListTitle.ForeColor = ColorTranslator.FromHtml("#15324B");
            lblRoomListTitle.Location = new Point(24, 324);
            lblRoomListTitle.Name = "lblRoomListTitle";
            lblRoomListTitle.Size = new Size(420, 19);
            lblRoomListTitle.TabIndex = 3;
            lblRoomListTitle.Text = "Danh sách phòng trống khả dụng (giữ Ctrl để chọn nhiều phòng)";
            // 
            // dgvDanhSachPhong
            // 
            dgvDanhSachPhong.AllowUserToAddRows = false;
            dgvDanhSachPhong.AllowUserToDeleteRows = false;
            dgvDanhSachPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhSachPhong.BackgroundColor = Color.White;
            dgvDanhSachPhong.BorderStyle = BorderStyle.FixedSingle;
            dgvDanhSachPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSachPhong.Location = new Point(24, 348);
            dgvDanhSachPhong.Name = "dgvDanhSachPhong";
            dgvDanhSachPhong.ReadOnly = true;
            dgvDanhSachPhong.RowHeadersVisible = false;
            dgvDanhSachPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhSachPhong.Size = new Size(812, 200);
            dgvDanhSachPhong.TabIndex = 4;
            dgvDanhSachPhong.CellContentClick += dgvDanhSachPhong_CellContentClick;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.BorderStyle = BorderStyle.FixedSingle;
            pnlFooter.Controls.Add(lblUocTinhGia);
            pnlFooter.Controls.Add(btnTaoBooking);
            pnlFooter.Controls.Add(btnHuy);
            pnlFooter.Location = new Point(24, 560);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(812, 60);
            pnlFooter.TabIndex = 5;
            // 
            // lblUocTinhGia
            // 
            lblUocTinhGia.AutoEllipsis = true;
            lblUocTinhGia.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblUocTinhGia.ForeColor = ColorTranslator.FromHtml("#087E8B");
            lblUocTinhGia.Location = new Point(16, 18);
            lblUocTinhGia.Name = "lblUocTinhGia";
            lblUocTinhGia.Size = new Size(465, 24);
            lblUocTinhGia.TabIndex = 0;
            lblUocTinhGia.Text = "Ước tính giá: 0 VNĐ";
            // 
            // btnTaoBooking
            // 
            btnTaoBooking.BackColor = ColorTranslator.FromHtml("#087E8B");
            btnTaoBooking.Cursor = Cursors.Hand;
            btnTaoBooking.FlatAppearance.BorderSize = 0;
            btnTaoBooking.FlatStyle = FlatStyle.Flat;
            btnTaoBooking.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnTaoBooking.ForeColor = Color.White;
            btnTaoBooking.Location = new Point(512, 10);
            btnTaoBooking.Name = "btnTaoBooking";
            btnTaoBooking.Size = new Size(168, 38);
            btnTaoBooking.TabIndex = 1;
            btnTaoBooking.Text = "Tạo Booking";
            btnTaoBooking.UseVisualStyleBackColor = false;
            btnTaoBooking.Click += btnTaoBooking_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.White;
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#DCE4EA");
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI Semibold", 9.5F);
            btnHuy.ForeColor = ColorTranslator.FromHtml("#172B3A");
            btnHuy.Location = new Point(690, 10);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(106, 38);
            btnHuy.TabIndex = 2;
            btnHuy.Text = "Đóng";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // FrmBooking
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ColorTranslator.FromHtml("#F4F7FA");
            ClientSize = new Size(860, 636);
            Controls.Add(pnlFooter);
            Controls.Add(dgvDanhSachPhong);
            Controls.Add(lblRoomListTitle);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmBooking";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tạo đơn đặt phòng mới (Booking)";
            Load += FrmBooking_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhong).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private GroupBox groupBox1;
        private TextBox txtHoTen;
        private Label label1;
        private Button btnChonKhachCu;
        private GroupBox groupBox2;
        private Label lblCheckIn;
        private Label lblCheckOut;
        private Label lblLoaiPhong;
        private Button btnKiemTraPhong;
        private ComboBox cmbLoaiPhong;
        private DateTimePicker dtpCheckIn;
        private Label lblRoomListTitle;
        private DataGridView dgvDanhSachPhong;
        private Panel pnlFooter;
        private Button btnTaoBooking;
        private Button btnHuy;
        private DateTimePicker dtpCheckOut;
        private Label label3;
        private Label label2;
        private Label lblUocTinhGia;
        private TextBox txtCCCD;
        private TextBox txtSDT;
    }
}