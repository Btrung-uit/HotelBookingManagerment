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
            lblRoomType = new Label();
            dtpCheckOut = new DateTimePicker();
            btnKiemTraPhong = new Button();
            cmbLoaiPhong = new ComboBox();
            dtpCheckIn = new DateTimePicker();
            dgvDanhSachPhong = new DataGridView();
            lblPhongDaChon = new Label();
            lstPhongDaChon = new ListBox();
            btnBoPhong = new Button();
            lblChonPhong = new Label();
            btnTaoBooking = new Button();
            btnHuy = new Button();
            lblUocTinhGia = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhong).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtCCCD);
            groupBox1.Controls.Add(txtSDT);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnChonKhachCu);
            groupBox1.Controls.Add(txtHoTen);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(22, 16);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(368, 216);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin khách hàng";
            // 
            // txtCCCD
            // 
            txtCCCD.Location = new Point(14, 141);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(338, 23);
            txtCCCD.TabIndex = 6;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(14, 91);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(338, 23);
            txtSDT.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 122);
            label3.Name = "label3";
            label3.Size = new Size(80, 15);
            label3.TabIndex = 4;
            label3.Text = "CCCD / Hộ chiếu";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 72);
            label2.Name = "label2";
            label2.Size = new Size(76, 15);
            label2.TabIndex = 3;
            label2.Text = "Số điện thoại";
            // 
            // btnChonKhachCu
            // 
            btnChonKhachCu.Location = new Point(214, 174);
            btnChonKhachCu.Name = "btnChonKhachCu";
            btnChonKhachCu.Size = new Size(138, 28);
            btnChonKhachCu.TabIndex = 7;
            btnChonKhachCu.Text = "Tìm khách đã lưu";
            btnChonKhachCu.UseVisualStyleBackColor = true;
            btnChonKhachCu.Click += btnChonKhachCu_Click;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(14, 41);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(338, 23);
            txtHoTen.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 22);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 0;
            label1.Text = "Họ tên";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dtpCheckOut);
            groupBox2.Controls.Add(btnKiemTraPhong);
            groupBox2.Controls.Add(cmbLoaiPhong);
            groupBox2.Controls.Add(dtpCheckIn);
            groupBox2.Controls.Add(lblCheckIn);
            groupBox2.Controls.Add(lblCheckOut);
            groupBox2.Controls.Add(lblRoomType);
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox2.Location = new Point(410, 16);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(368, 216);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Lịch lưu trú";
            //
            // Labels for the stay dates and room type
            //
            lblCheckIn.AutoSize = true;
            lblCheckIn.Location = new Point(14, 22);
            lblCheckIn.Text = "Ngày nhận phòng";
            lblCheckOut.AutoSize = true;
            lblCheckOut.Location = new Point(14, 72);
            lblCheckOut.Text = "Ngày trả phòng";
            lblRoomType.AutoSize = true;
            lblRoomType.Location = new Point(14, 122);
            lblRoomType.Text = "Loại phòng";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Location = new Point(14, 91);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(338, 23);
            dtpCheckOut.TabIndex = 1;
            dtpCheckOut.Format = DateTimePickerFormat.Custom;
            dtpCheckOut.CustomFormat = "dd/MM/yyyy";
            dtpCheckOut.AccessibleName = "Ngày trả phòng";
            // 
            // btnKiemTraPhong
            // 
            btnKiemTraPhong.Location = new Point(214, 174);
            btnKiemTraPhong.Name = "btnKiemTraPhong";
            btnKiemTraPhong.Size = new Size(138, 28);
            btnKiemTraPhong.TabIndex = 3;
            btnKiemTraPhong.Text = "Tìm phòng trống";
            btnKiemTraPhong.UseVisualStyleBackColor = true;
            btnKiemTraPhong.Click += btnKiemTraPhong_Click;
            // 
            // cmbLoaiPhong
            // 
            cmbLoaiPhong.FormattingEnabled = true;
            cmbLoaiPhong.Location = new Point(14, 141);
            cmbLoaiPhong.Name = "cmbLoaiPhong";
            cmbLoaiPhong.Size = new Size(338, 23);
            cmbLoaiPhong.TabIndex = 2;
            cmbLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLoaiPhong.AccessibleName = "Loại phòng";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Location = new Point(14, 41);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(338, 23);
            dtpCheckIn.TabIndex = 0;
            dtpCheckIn.Format = DateTimePickerFormat.Custom;
            dtpCheckIn.CustomFormat = "dd/MM/yyyy";
            dtpCheckIn.AccessibleName = "Ngày nhận phòng";
            // 
            // dgvDanhSachPhong
            // 
            dgvDanhSachPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSachPhong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDanhSachPhong.Location = new Point(22, 268);
            dgvDanhSachPhong.Name = "dgvDanhSachPhong";
            dgvDanhSachPhong.Size = new Size(504, 238);
            dgvDanhSachPhong.TabIndex = 2;
            dgvDanhSachPhong.CellClick += dgvDanhSachPhong_CellClick;
            lblChonPhong.Location = new Point(22, 242);
            lblChonPhong.Size = new Size(504, 22);
            lblChonPhong.Text = "Phòng trống — tích ô Chọn để thêm phòng";
            lblPhongDaChon.Location = new Point(540, 242);
            lblPhongDaChon.Size = new Size(238, 22);
            lblPhongDaChon.Text = "Phòng đã chọn (0)";
            lstPhongDaChon.Location = new Point(540, 268);
            lstPhongDaChon.Size = new Size(238, 202);
            lstPhongDaChon.HorizontalScrollbar = true;
            lstPhongDaChon.AccessibleName = "Danh sách phòng đã chọn";
            lstPhongDaChon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnBoPhong.Location = new Point(650, 476);
            btnBoPhong.Size = new Size(128, 30);
            btnBoPhong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBoPhong.Text = "Bỏ phòng";
            btnBoPhong.Enabled = false;
            // 
            // btnTaoBooking
            // 
            btnTaoBooking.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnTaoBooking.Location = new Point(650, 520);
            btnTaoBooking.Name = "btnTaoBooking";
            btnTaoBooking.Size = new Size(128, 30);
            btnTaoBooking.TabIndex = 4;
            btnTaoBooking.Text = "Tạo đặt phòng";
            btnTaoBooking.UseVisualStyleBackColor = true;
            btnTaoBooking.Click += btnTaoBooking_Click;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnHuy.Location = new Point(544, 520);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 30);
            btnHuy.TabIndex = 5;
            btnHuy.Text = "Đóng";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // lblUocTinhGia
            // 
            lblUocTinhGia.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblUocTinhGia.AutoEllipsis = true;
            lblUocTinhGia.Location = new Point(22, 520);
            lblUocTinhGia.Name = "lblUocTinhGia";
            lblUocTinhGia.Size = new Size(510, 30);
            lblUocTinhGia.TextAlign = ContentAlignment.MiddleLeft;
            lblUocTinhGia.TabIndex = 6;
            lblUocTinhGia.Text = "Ước tính giá: 0 VNĐ";
            // 
            // FrmBooking
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 566);
            MinimumSize = new Size(816, 590);
            Controls.Add(lblUocTinhGia);
            Controls.Add(btnHuy);
            Controls.Add(btnTaoBooking);
            Controls.Add(dgvDanhSachPhong);
            Controls.Add(lblChonPhong);
            Controls.Add(lblPhongDaChon);
            Controls.Add(lstPhongDaChon);
            Controls.Add(btnBoPhong);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmBooking";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tạo đặt phòng";
            Load += FrmBooking_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtHoTen;
        private Label label1;
        private Button btnChonKhachCu;
        private GroupBox groupBox2;
        private Label lblCheckIn;
        private Label lblCheckOut;
        private Label lblRoomType;
        private Button btnKiemTraPhong;
        private ComboBox cmbLoaiPhong;
        private DateTimePicker dtpCheckIn;
        private DataGridView dgvDanhSachPhong;
        private Label lblChonPhong;
        private Label lblPhongDaChon;
        private ListBox lstPhongDaChon;
        private Button btnBoPhong;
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
