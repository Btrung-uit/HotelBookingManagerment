using System;
using System.Collections.Generic;
using System.Linq;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Business.Interfaces;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Business.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly IRoomRepository _roomRepo;
        private readonly AuthorizationService _authorization;

        public BookingService() : this(new BookingRepository(), new RoomRepository())
        {
        }

        public BookingService(IBookingRepository bookingRepo, IRoomRepository roomRepo)
            : this(bookingRepo, roomRepo, null) { }

        internal BookingService(IBookingRepository bookingRepo, IRoomRepository roomRepo, IUserRepository? users)
        {
            _bookingRepo = bookingRepo ?? throw new ArgumentNullException(nameof(bookingRepo));
            _roomRepo = roomRepo ?? throw new ArgumentNullException(nameof(roomRepo));
            _authorization = new AuthorizationService(users);
        }

        // --- TASK BOOK05 & BOOK06: Tạo Booking và chặn trùng lịch ---
        public Booking? CreateBooking(Booking newBooking, List<int> selectedRoomIds)
        {
            _authorization.Demand(Permission.Staff, newBooking?.CreatedBy);
            if (newBooking == null || selectedRoomIds == null || selectedRoomIds.Count == 0)
                return null;

            if (newBooking.CreatedBy <= 0)
                throw new InvalidOperationException("Không xác định được nhân viên tạo đơn đặt phòng!");

            if (newBooking.CheckOutDate.Date <= newBooking.CheckInDate.Date)
                throw new InvalidOperationException("Ngày Check-out phải lớn hơn ngày Check-in!");

            foreach (int roomId in selectedRoomIds.Distinct())
            {
                var room = _roomRepo.GetById(roomId);
                if (room == null)
                    throw new InvalidOperationException($"Không tìm thấy phòng mã #{roomId}!");

                var status = room.Status?.Trim().ToUpperInvariant();
                if (status == "MAINTENANCE" || status == "OCCUPIED")
                    throw new InvalidOperationException($"Phòng {room.RoomNumber} hiện đang ở trạng thái {status}, không thể đặt!");

                if (_bookingRepo.HasOverlappingBooking(roomId, newBooking.CheckInDate, newBooking.CheckOutDate))
                    throw new InvalidOperationException($"Phòng {room.RoomNumber} vừa có người đặt trong khoảng thời gian này. Vui lòng làm mới danh sách phòng!");
            }

            return _bookingRepo.CreateBooking(newBooking, selectedRoomIds);
        }

        // --- TASK BOOK04: Lấy danh sách phòng trống ---
        public List<Room> GetAvailableRooms(DateTime checkInDate, DateTime checkOutDate, int roomTypeId)
        {
            _authorization.Demand(Permission.Staff);
            int? filterTypeId = roomTypeId > 0 ? roomTypeId : null;
            return _roomRepo.GetAvailableRoomsByDateRange(checkInDate, checkOutDate, filterTypeId).ToList();
        }

        // --- TASK BOOK05: Kiểm tra phòng có trống trong khoảng ngày không ---
        public bool IsRoomAvailable(int roomId, DateTime checkInDate, DateTime checkOutDate)
        {
            _authorization.Demand(Permission.Staff);
            if (roomId <= 0 || checkOutDate <= checkInDate)
                return false;

            var room = _roomRepo.GetById(roomId);
            if (room == null || !string.Equals(room.Status, "AVAILABLE", StringComparison.OrdinalIgnoreCase))
                return false;

            return !_bookingRepo.HasOverlappingBooking(roomId, checkInDate, checkOutDate);
        }

        // --- Tính toán chi phí dự kiến ---
        public decimal EstimateBookingCost(List<int> roomIds, DateTime checkInDate, DateTime checkOutDate)
        {
            _authorization.Demand(Permission.Staff);
            if (roomIds == null || roomIds.Count == 0 || checkOutDate <= checkInDate)
                return 0m;

            int nights = Math.Max(1, (checkOutDate.Date - checkInDate.Date).Days);
            decimal totalPerNight = 0m;

            foreach (int roomId in roomIds.Distinct())
            {
                var room = _roomRepo.GetById(roomId);
                if (room?.RoomType != null)
                {
                    totalPerNight += room.RoomType.PricePerNight;
                }
            }

            return totalPerNight * nights;
        }

        // --- TASK BOOK07: Hủy Booking (chống ghi đè đồng thời với Check-in) ---
        public bool CancelBooking(int bookingId, out string errorMessage, decimal confirmedRefund = 0)
        {
            _authorization.Demand(Permission.Staff);
            errorMessage = string.Empty;
            if (bookingId <= 0)
            {
                errorMessage = "Mã đặt phòng không hợp lệ.";
                return false;
            }

            try
            {
                var currentBooking = _bookingRepo.GetById(bookingId);
                if (currentBooking == null)
                {
                    errorMessage = "Không tìm thấy thông tin đơn đặt phòng.";
                    return false;
                }

                if (currentBooking.Status == "CANCELLED")
                {
                    errorMessage = "Đơn đặt phòng này đã được hủy từ trước.";
                    return false;
                }
                if (currentBooking.Status == "CHECKED_IN" || currentBooking.Status == "COMPLETED")
                {
                    errorMessage = "Không thể hủy vì phòng đang được sử dụng hoặc giao dịch đã hoàn tất.";
                    return false;
                }

                if (PaymentService.Paid(currentBooking) != confirmedRefund)
                {
                    errorMessage = "Số tiền đã thu chưa khớp với số tiền hoàn được xác nhận. Vui lòng kiểm tra lại giao dịch.";
                    return false;
                }

                bool success = _bookingRepo.CancelBooking(bookingId, confirmedRefund);
                if (!success)
                {
                    errorMessage = "Trạng thái đơn hoặc số tiền đã thu vừa thay đổi. Vui lòng tải lại danh sách và kiểm tra giao dịch.";
                }
                return success;
            }
            catch (Exception ex)
            {
                errorMessage = $"Lỗi hệ thống: {ex.Message}";
                return false;
            }
        }

        public IEnumerable<Booking> GetAll()
        {
            _authorization.Demand(Permission.Staff);
            return _bookingRepo.GetAll();
        }
    }
}
