using HotelBookingManagement.Business;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Models;
using HotelBookingManagement.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace HotelBookingManagement.Forms
{
    public partial class FrmBooking : Form
    {
        private readonly CustomerService _customerService;
        private readonly RoomService _roomService;
        private readonly BookingService _bookingService;
        private int _currentCustomerId = -1;
        private Customer? _currentCustomer;
        private bool _isRoomListFresh = false;
        private List<Room> _availableRooms = new();
        private readonly HashSet<int> _selectedRoomIds = new();

        public FrmBooking()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
            _customerService = new CustomerService();
            _roomService = new RoomService();
            _bookingService = new BookingService();
        }

        private void FrmBooking_Load(object sender, EventArgs e)
        {
            AppFormStyler.ApplyFormDefaults(this, centerParent: true);
            AppButtonStyler.Apply(btnTaoBooking, AppButtonVariant.Primary);
            AppButtonStyler.Apply(AppButtonVariant.Secondary, btnChonKhachCu, btnKiemTraPhong, btnHuy);

            // [TASK BOOK03] Thiết lập mặc định ngày và khóa ngày quá khứ
            dtpCheckIn.MinDate = DateTime.Today;
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
            dtpCheckOut.Value = DateTime.Today.AddDays(1);

            dtpCheckIn.ValueChanged += ValidateBookingDates;
            dtpCheckOut.ValueChanged += ValidateBookingDates;

            // Xóa khách đã chọn nếu người dùng sửa lại SĐT hoặc CCCD
            txtSDT.TextChanged += CustomerInput_TextChanged;
            txtCCCD.TextChanged += CustomerInput_TextChanged;

            // Chọn nhiều phòng qua checkbox, độc lập với bộ lọc.
            DataGridViewStyler.ApplyStandardStyle(dgvDanhSachPhong);
            dgvDanhSachPhong.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Selected", HeaderText = "Chọn", Width = 64,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle { Padding = new Padding(0) }
            });
            dgvDanhSachPhong.KeyDown += (_, args) =>
            {
                if (args.KeyCode == Keys.Space && dgvDanhSachPhong.CurrentRow != null)
                {
                    ToggleRoom(dgvDanhSachPhong.CurrentRow);
                    args.SuppressKeyPress = true;
                }
            };
            AppButtonStyler.Apply(btnBoPhong, AppButtonVariant.Secondary);
            btnBoPhong.Click += (_, _) =>
            {
                if (lstPhongDaChon.SelectedItem is SelectedRoomItem item)
                {
                    _selectedRoomIds.Remove(item.RoomId);
                    ApplyRoomFilter();
                }
            };
            lstPhongDaChon.SelectedIndexChanged += (_, _) =>
                btnBoPhong.Enabled = lstPhongDaChon.SelectedIndex >= 0;

            // Nạp danh sách loại phòng vào ComboBox lọc
            LoadRoomTypesComboBox();
            cmbLoaiPhong.SelectedIndexChanged += (_, _) => ApplyRoomFilter();

            // Tải luôn danh sách phòng trống cho ngày mặc định
            LoadAvailableRooms();
            Shown += (_, _) => dgvDanhSachPhong.CurrentCell = null;
        }
        private void CustomerInput_TextChanged(object? sender, EventArgs e)
        {
            if (_currentCustomerId > 0 && _currentCustomer != null)
            {
                bool phoneChanged = !string.Equals(txtSDT.Text.Trim(), _currentCustomer.Phone?.Trim(), StringComparison.OrdinalIgnoreCase);
                bool cccdChanged = !string.Equals(txtCCCD.Text.Trim(), _currentCustomer.IdentityNumber?.Trim(), StringComparison.OrdinalIgnoreCase);

                if (phoneChanged || cccdChanged)
                {
                    _currentCustomerId = -1;
                    _currentCustomer = null;
                }
            }
        }

        // ==========================================
        // TASK BOOK02: CHỌN KHÁCH HÀNG (DB THẬT)
        // ==========================================
        private void btnChonKhachCu_Click(object sender, EventArgs e)
        {
            string cccd = txtCCCD.Text.Trim();
            string phone = txtSDT.Text.Trim();

            if (string.IsNullOrEmpty(cccd) && string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng nhập CCCD hoặc Số điện thoại để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu nhập CCCD thì tìm theo CCCD, nếu không có hoặc trống thì tìm tiếp theo SĐT
            Customer? foundCustomer = null;
            try
            {
                if (!string.IsNullOrEmpty(cccd))
                {
                    foundCustomer = _customerService.GetCustomerByIdentityNumber(cccd);
                }
                if (foundCustomer == null && !string.IsNullOrEmpty(phone))
                {
                    foundCustomer = _customerService.GetCustomerByPhone(phone);
                }
            }
            catch (Exception ex)
            {
                AppNotification.ShowWarning(this, ex.Message, "Không thể tra cứu khách hàng");
                return;
            }

            if (foundCustomer != null)
            {
                // 1. Điền các ô TextBox từ biến cục bộ trước (tránh TextChanged xóa _currentCustomer giữa chừng)
                txtHoTen.Text = foundCustomer.FullName;
                txtCCCD.Text = foundCustomer.IdentityNumber;
                txtSDT.Text = foundCustomer.Phone;

                // 2. Sau khi TextBox ổn định mới gán biến trạng thái thành viên
                _currentCustomer = foundCustomer;
                _currentCustomerId = foundCustomer.CustomerId;

                MessageBox.Show($"Đã tìm thấy thông tin khách: {foundCustomer.FullName} (Mã KH: #{foundCustomer.CustomerId})", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _currentCustomer = null;
                _currentCustomerId = -1;
                txtHoTen.Clear();
                MessageBox.Show("Không tìm thấy khách hàng. Bạn có thể nhập Họ tên, SĐT và CCCD trên form để tự động tạo khách mới khi đặt phòng!", "Khách hàng mới", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHoTen.Focus();
            }
        }
        private void ClearRoomSelectionForNewDates()
        {
            _isRoomListFresh = false;
            _selectedRoomIds.Clear();
            _availableRooms.Clear();
            dgvDanhSachPhong.DataSource = null;
            UpdateEstimatedCost();
        }

        // ==========================================
        // TASK BOOK03: KIỂM TRA NGÀY HỢP LỆ
        // ==========================================
        private void ValidateBookingDates(object? sender, EventArgs e)
        {
            DateTime checkIn = dtpCheckIn.Value.Date;

            if (checkIn < DateTime.Today)
            {
                MessageBox.Show("Ngày Check-in không được chọn trong quá khứ!", "Lỗi thời gian", MessageBoxButtons.OK, MessageBoxIcon.Error);

                dtpCheckIn.ValueChanged -= ValidateBookingDates;
                dtpCheckIn.Value = DateTime.Today;
                dtpCheckIn.ValueChanged += ValidateBookingDates;
                checkIn = DateTime.Today;
            }

            dtpCheckOut.ValueChanged -= ValidateBookingDates;
            dtpCheckOut.MinDate = checkIn.AddDays(1);
            if (dtpCheckOut.Value.Date <= checkIn)
            {
                dtpCheckOut.Value = checkIn.AddDays(1);
            }
            dtpCheckOut.ValueChanged += ValidateBookingDates;

            ClearRoomSelectionForNewDates();
        }

        private void LoadRoomTypesComboBox()
        {
            var items = new List<KeyValuePair<int, string>>
            {
                new KeyValuePair<int, string>(0, "Mọi loại phòng")
            };

            try
            {
                var roomTypes = _roomService.GetAllRoomTypes()
                    .OrderBy(rt => rt.Name)
                    .ToList();

                foreach (var rt in roomTypes)
                {
                    items.Add(new KeyValuePair<int, string>(rt.RoomTypeId, rt.Name));
                }
            }
            catch
            {
                // Nếu mất kết nối lúc mở form, vẫn giữ option mặc định để tránh crash form
            }

            cmbLoaiPhong.DataSource = items;
            cmbLoaiPhong.DisplayMember = "Value";
            cmbLoaiPhong.ValueMember = "Key";
            cmbLoaiPhong.SelectedIndex = 0;
        }
        private void LoadAvailableRooms()
        {
            try
            {
                DateTime checkIn = dtpCheckIn.Value.Date;
                DateTime checkOut = dtpCheckOut.Value.Date;

                _availableRooms = _roomService.GetAvailableRoomsByDateRange(checkIn, checkOut).ToList();
                var availableIds = _availableRooms.Select(room => room.RoomId).ToHashSet();
                int removed = _selectedRoomIds.RemoveWhere(id => !availableIds.Contains(id));
                _isRoomListFresh = true;
                ApplyRoomFilter();
                if (removed > 0)
                    AppNotification.ShowWarning(this, $"{removed} phòng đã chọn không còn trống và đã được bỏ khỏi danh sách.");
            }
            catch (Exception ex)
            {
                ClearRoomSelectionForNewDates();
                MessageBox.Show("Không thể tải danh sách phòng trống: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyRoomFilter()
        {
            if (!_isRoomListFresh)
                return;

            int typeId = cmbLoaiPhong.SelectedValue is int id ? id : 0;
            var displayList = _availableRooms.Where(room => typeId == 0 || room.RoomTypeId == typeId).Select(r => new
            {
                RoomId = r.RoomId,
                RoomNumber = r.RoomNumber,
                TypeName = r.RoomType?.Name ?? "N/A",
                PricePerNight = r.RoomType?.PricePerNight ?? 0,
                Floor = r.Floor
            }).ToList();

            dgvDanhSachPhong.DataSource = displayList;
            dgvDanhSachPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Đổi tên và định dạng các cột
            if (dgvDanhSachPhong.Columns["RoomId"] != null) dgvDanhSachPhong.Columns["RoomId"]!.Visible = false;
            if (dgvDanhSachPhong.Columns["RoomNumber"] is { } numberColumn)
            {
                numberColumn.HeaderText = "Số phòng";
                numberColumn.FillWeight = 80;
            }
            if (dgvDanhSachPhong.Columns["TypeName"] is { } typeColumn)
            {
                typeColumn.HeaderText = "Loại phòng";
                typeColumn.FillWeight = 150;
            }
            if (dgvDanhSachPhong.Columns["PricePerNight"] != null)
            {
                dgvDanhSachPhong.Columns["PricePerNight"]!.HeaderText = "Giá mỗi đêm (₫)";
                dgvDanhSachPhong.Columns["PricePerNight"]!.FillWeight = 120;
                dgvDanhSachPhong.Columns["PricePerNight"]!.DefaultCellStyle.Format = "N0";
                dgvDanhSachPhong.Columns["PricePerNight"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvDanhSachPhong.Columns["Floor"] is { } floorColumn)
            {
                floorColumn.HeaderText = "Tầng";
                floorColumn.FillWeight = 50;
            }
            foreach (DataGridViewRow row in dgvDanhSachPhong.Rows)
                row.Cells["Selected"].Value = _selectedRoomIds.Contains(Convert.ToInt32(row.Cells["RoomId"].Value));
            dgvDanhSachPhong.CurrentCell = null;
            UpdateEstimatedCost();
        }

        private void btnKiemTraPhong_Click(object sender, EventArgs e)
        {
            LoadAvailableRooms();

            if (dgvDanhSachPhong.Rows.Count == 0)
            {
                string message = dtpCheckIn.Value.Date == DateTime.Today
                    ? "Không có phòng sẵn sàng bàn giao hôm nay cho khoảng ngày đã chọn."
                    : "Rất tiếc, không còn phòng trống nào trong khoảng thời gian này!";
                AppNotification.ShowInfo(this, message);
            }
        }
        private void btnTaoBooking_Click(object sender, EventArgs e)
        {
            try
            {
                // 0. Kiểm tra phiên đăng nhập của nhân viên
                if (UserSession.UserId is not int actorId || actorId <= 0)
                {
                    MessageBox.Show("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại!", "Lỗi phiên làm việc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!_isRoomListFresh)
                {
                    MessageBox.Show("Khoảng ngày đặt phòng đã thay đổi. Vui lòng bấm 'Kiểm Tra Phòng Trống' và chọn lại phòng trước khi tạo booking!", "Yêu cầu kiểm tra phòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnKiemTraPhong.Focus();
                    return;
                }
                // 1. Kiểm tra chọn phòng trên DataGridView
                if (_selectedRoomIds.Count == 0)
                {
                   
                    MessageBox.Show("Vui lòng chọn ít nhất một phòng từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Xác nhận lại khách hàng nếu chưa chọn hoặc vừa sửa SĐT/CCCD
                if (_currentCustomerId <= 0)
                {
                    string fullName = txtHoTen.Text.Trim();
                    string phone = txtSDT.Text.Trim();
                    string cccd = txtCCCD.Text.Trim();

                    if (!string.IsNullOrEmpty(fullName) && !string.IsNullOrEmpty(phone) && !string.IsNullOrEmpty(cccd))
                    {
                        var existing = _customerService.GetCustomerByIdentityNumber(cccd) ?? _customerService.GetCustomerByPhone(phone);
                        if (existing != null)
                        {
                            var confirmExisting = MessageBox.Show(
                                $"Thông tin trùng với khách hàng đã có:\n- Họ tên: {existing.FullName}\n- SĐT: {existing.Phone}\n- CCCD: {existing.IdentityNumber}\n\nXác nhận đặt phòng cho khách hàng này?",
                                "Xác nhận thông tin khách hàng",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (confirmExisting != DialogResult.Yes)
                                return;

                            // 1. Điền TextBox từ biến cục bộ existing trước
                            txtHoTen.Text = existing.FullName;
                            txtCCCD.Text = existing.IdentityNumber;
                            txtSDT.Text = existing.Phone;

                            // 2. Gán _currentCustomer và _currentCustomerId sau cùng
                            _currentCustomer = existing;
                            _currentCustomerId = existing.CustomerId;
                        }
                        else
                        {
                            var confirmNew = MessageBox.Show(
                                $"Xác nhận tạo khách hàng mới và đặt phòng:\n- Họ tên: {fullName}\n- SĐT: {phone}\n- CCCD: {cccd}",
                                "Xác nhận khách hàng mới",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (confirmNew != DialogResult.Yes)
                                return;

                            var newCust = new Customer
                            {
                                FullName = fullName,
                                Phone = phone,
                                IdentityNumber = cccd
                            };
                            if (_customerService.CreateCustomer(newCust, out string custErr))
                            {
                                _currentCustomer = newCust;
                                _currentCustomerId = newCust.CustomerId;
                            }
                            else
                            {
                                MessageBox.Show(custErr, "Lỗi thông tin khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng tìm khách hàng cũ, hoặc nhập đầy đủ Họ tên, SĐT và CCCD để xác nhận khách trước khi đặt phòng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // 3. Gom danh sách các phòng được chọn và tính tạm tổng giá phòng 1 đêm
                List<int> selectedRoomIds = _selectedRoomIds.ToList();
                decimal pricePerNight = _availableRooms.Where(room => _selectedRoomIds.Contains(room.RoomId))
                    .Sum(room => room.RoomType?.PricePerNight ?? 0m);

                // 4. Tính số đêm và Tổng tiền dự kiến
                DateTime checkIn = dtpCheckIn.Value.Date;
                DateTime checkOut = dtpCheckOut.Value.Date;
                int totalNights = Math.Max(1, (int)(checkOut - checkIn).TotalDays);
                decimal totalAmount = pricePerNight * totalNights;

                // 5. Đóng gói dữ liệu vào Object Booking với CreatedBy lấy từ UserSession
                Booking newBooking = new Booking
                {
                    CustomerId = _currentCustomerId,
                    BookingDate = DateTime.Now,
                    CheckInDate = checkIn,
                    CheckOutDate = checkOut,
                    Status = "PENDING",
                    TotalAmount = totalAmount,
                    CreatedBy = actorId,
                    CreatedAt = DateTime.Now
                };

                // 6. Lưu xuống DB qua tầng Business (DB sẽ tính lại TotalAmount từ tổng Subtotal)
                Booking? result = _bookingService.CreateBooking(newBooking, selectedRoomIds);

                if (result != null && result.BookingId > 0)
                {
                    AppNotification.ShowSuccess(
                        this,
                        $"Mã đơn: #{result.BookingId}  •  Tổng tiền: {result.TotalAmount:N0} VNĐ",
                        "Tạo Booking thành công");

                    _currentCustomerId = -1;
                    _currentCustomer = null;
                    txtHoTen.Clear();
                    txtCCCD.Clear();
                    txtSDT.Clear();

                    _selectedRoomIds.Clear();
                    LoadAvailableRooms();
                }
                else
                {
                    AppNotification.ShowError(this, "Lưu dữ liệu thất bại. Vui lòng kiểm tra lại thông tin và thử lại.", "Lỗi tạo đặt phòng");
                }
            }
            catch (Exception ex)
            {
                AppNotification.ShowError(this, $"Lỗi khi tạo đặt phòng: {ex.Message}\nVui lòng kiểm tra dữ liệu và thử lại.", "Lỗi tạo đặt phòng");
            }
        }



        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDanhSachPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvDanhSachPhong.Columns[e.ColumnIndex].Name == "Selected")
                ToggleRoom(dgvDanhSachPhong.Rows[e.RowIndex]);
        }

        private void ToggleRoom(DataGridViewRow row)
        {
            if (!_isRoomListFresh || row.Cells["RoomId"].Value == null)
                return;
            int roomId = Convert.ToInt32(row.Cells["RoomId"].Value);
            if (!_selectedRoomIds.Add(roomId))
                _selectedRoomIds.Remove(roomId);
            row.Cells["Selected"].Value = _selectedRoomIds.Contains(roomId);
            UpdateEstimatedCost();
        }

        private sealed record SelectedRoomItem(int RoomId, string Label)
        {
            public override string ToString() => Label;
        }
        // ==========================================
        // TASK BOOK08: ƯỚC TÍNH GIÁ BOOKING
        // ==========================================
        private void UpdateEstimatedCost()
        {
            var selectedRooms = _availableRooms.Where(room => _selectedRoomIds.Contains(room.RoomId)).ToList();
            lstPhongDaChon.Items.Clear();
            foreach (var room in selectedRooms)
                lstPhongDaChon.Items.Add(new SelectedRoomItem(room.RoomId, $"{room.RoomNumber} • {room.RoomType?.Name}"));

            lblPhongDaChon.Text = $"Phòng đã chọn ({selectedRooms.Count})";
            btnBoPhong.Enabled = false;
            int nights = (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days;
            decimal totalPricePerNight = selectedRooms.Sum(room => room.RoomType?.PricePerNight ?? 0m);
            lblUocTinhGia.Text = selectedRooms.Count == 0
                ? "Ước tính giá: 0 VNĐ"
                : $"Ước tính giá ({selectedRooms.Count} phòng × {nights} đêm): {totalPricePerNight * nights:N0} VNĐ";
        }

    }

}
