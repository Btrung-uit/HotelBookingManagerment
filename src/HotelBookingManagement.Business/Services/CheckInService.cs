using System;
using System.Collections.Generic;
using System.Linq;
using HotelBookingManagement.Business.Interfaces;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Business.Services;

public class CheckInService : ICheckInService
{
    private readonly IBookingRepository _bookingRepo;
    private readonly IRoomRepository _roomRepo;
    private readonly IPaymentRepository _paymentRepo;
    private readonly ICheckInRepository _checkInRepo;

    public CheckInService()
        : this(new BookingRepository(), new RoomRepository(), new PaymentRepository(), new CheckInRepository())
    {
    }

    public CheckInService(
        IBookingRepository bookingRepo,
        IRoomRepository roomRepo,
        IPaymentRepository paymentRepo,
        ICheckInRepository checkInRepo)
    {
        _bookingRepo = bookingRepo ?? throw new ArgumentNullException(nameof(bookingRepo));
        _roomRepo = roomRepo ?? throw new ArgumentNullException(nameof(roomRepo));
        _paymentRepo = paymentRepo ?? throw new ArgumentNullException(nameof(paymentRepo));
        _checkInRepo = checkInRepo ?? throw new ArgumentNullException(nameof(checkInRepo));
    }

    private static bool TryParseBookingId(string keyword, out int bookingId)
    {
        string normalized = keyword.Trim().TrimStart('#');
        if (normalized.StartsWith("BK", StringComparison.OrdinalIgnoreCase))
        {
            normalized = normalized.Substring(2);
        }
        return int.TryParse(normalized, out bookingId) && bookingId > 0;
    }

    // [TASK CI02] Lấy thông tin chi tiết đơn đặt phòng theo BookingId
    public Booking GetBookingForCheckIn(int bookingId)
    {
        if (bookingId <= 0)
            throw new ArgumentException("Mã đặt phòng không hợp lệ.", nameof(bookingId));

        var booking = _bookingRepo.GetById(bookingId);
        if (booking == null)
            throw new InvalidOperationException($"Không tìm thấy đơn đặt phòng mã #{bookingId}.");

        return booking;
    }

    // [TASK CI02] Tìm kiếm các đơn đặt phòng chờ nhận phòng theo Mã đơn / SĐT / CCCD / Tên khách
    public List<Booking> SearchBookingsForCheckIn(string? keyword)
    {
        var allBookings = _bookingRepo.GetAll()
            .Where(b => string.Equals(b.Status, "PENDING", StringComparison.OrdinalIgnoreCase)
                     || string.Equals(b.Status, "CONFIRMED", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (string.IsNullOrWhiteSpace(keyword))
            return allBookings;

        string cleanKw = keyword.Trim();
        bool hasBookingId = TryParseBookingId(cleanKw, out int searchedId);

        return allBookings.Where(b =>
            (hasBookingId && b.BookingId == searchedId) ||
            (b.Customer != null && (
                (!string.IsNullOrEmpty(b.Customer.FullName) && b.Customer.FullName.Contains(cleanKw, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(b.Customer.Phone) && b.Customer.Phone.Contains(cleanKw, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(b.Customer.IdentityNumber) && b.Customer.IdentityNumber.Contains(cleanKw, StringComparison.OrdinalIgnoreCase))
            ))
        ).ToList();
    }

    // [TASK CO01] Tìm kiếm các đơn đang lưu trú (CHECKED_IN) theo Mã đơn / Số phòng / Tên / SĐT / CCCD
    public List<Booking> SearchBookingsForCheckOut(string? keyword)
    {
        var stayingBookings = _bookingRepo.GetAll()
            .Where(b => string.Equals(b.Status, "CHECKED_IN", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (string.IsNullOrWhiteSpace(keyword))
            return stayingBookings;

        string cleanKw = keyword.Trim();
        bool hasBookingId = TryParseBookingId(cleanKw, out int searchedId);

        return stayingBookings.Where(b =>
            (hasBookingId && b.BookingId == searchedId) ||
            (b.Customer != null && (
                (!string.IsNullOrEmpty(b.Customer.FullName) && b.Customer.FullName.Contains(cleanKw, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(b.Customer.Phone) && b.Customer.Phone.Contains(cleanKw, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(b.Customer.IdentityNumber) && b.Customer.IdentityNumber.Contains(cleanKw, StringComparison.OrdinalIgnoreCase))
            )) ||
            (b.BookingDetails != null && b.BookingDetails.Any(d =>
                d.Room != null && d.Room.RoomNumber.Contains(cleanKw, StringComparison.OrdinalIgnoreCase)))
        ).ToList();
    }

    // Lấy danh sách đơn phục vụ màn hình tổng quan Check-in / Check-out
    public List<Booking> GetActiveBookingsForFrontDesk(string? keyword = null, string? statusFilter = null)
    {
        var list = _bookingRepo.GetAll()
            .Where(b => b.Status == "PENDING" || b.Status == "CONFIRMED" || b.Status == "CHECKED_IN")
            .ToList();

        if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "ALL")
        {
            if (statusFilter == "WAIT_CHECKIN")
            {
                list = list.Where(b => b.Status == "PENDING" || b.Status == "CONFIRMED").ToList();
            }
            else
            {
                list = list.Where(b => string.Equals(b.Status, statusFilter, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string kw = keyword.Trim();
            bool isId = TryParseBookingId(kw, out int id);

            list = list.Where(b =>
                (isId && b.BookingId == id) ||
                (b.Customer != null && (
                    b.Customer.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    b.Customer.Phone.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    b.Customer.IdentityNumber.Contains(kw, StringComparison.OrdinalIgnoreCase)
                )) ||
                (b.BookingDetails != null && b.BookingDetails.Any(d =>
                    d.Room != null && d.Room.RoomNumber.Contains(kw, StringComparison.OrdinalIgnoreCase)))
            ).ToList();
        }

        return list;
    }

    // [TASK CI03] Xác thực đầy đủ điều kiện nghiệp vụ trước khi check-in
    public bool ValidateBookingForCheckIn(Booking? booking, DateTime actualCheckInTime, out string errorMessage)
    {
        errorMessage = string.Empty;

        if (booking == null)
        {
            errorMessage = "Không có thông tin đơn đặt phòng để kiểm tra.";
            return false;
        }

        string status = booking.Status?.Trim().ToUpperInvariant() ?? string.Empty;
        if (status == "CHECKED_IN")
        {
            errorMessage = "Đơn đặt phòng này đã được check-in trước đó!";
            return false;
        }
        if (status == "COMPLETED")
        {
            errorMessage = "Đơn đặt phòng này đã hoàn tất (đã trả phòng)!";
            return false;
        }
        if (status == "CANCELLED")
        {
            errorMessage = "Đơn đặt phòng này đã bị hủy, không thể check-in!";
            return false;
        }
        if (status != "PENDING" && status != "CONFIRMED")
        {
            errorMessage = $"Trạng thái đơn ({status}) không hợp lệ để check-in.";
            return false;
        }

        if (booking.BookingDetails == null || booking.BookingDetails.Count == 0)
        {
            errorMessage = "Đơn đặt phòng chưa có phòng nào được gán.";
            return false;
        }

        if (actualCheckInTime.Date < booking.CheckInDate.Date)
        {
            errorMessage = $"Chưa đến ngày nhận phòng dự kiến ({booking.CheckInDate:dd/MM/yyyy}). Không thể check-in trước ngày đặt!";
            return false;
        }

        if (actualCheckInTime.Date >= booking.CheckOutDate.Date)
        {
            errorMessage = $"Đơn đặt phòng đã quá ngày trả phòng dự kiến ({booking.CheckOutDate:dd/MM/yyyy})!";
            return false;
        }

        foreach (var detail in booking.BookingDetails)
        {
            var latestRoom = _roomRepo.GetById(detail.RoomId);
            if (latestRoom == null)
            {
                errorMessage = $"Không tìm thấy thông tin phòng mã #{detail.RoomId} trong hệ thống.";
                return false;
            }

            string roomStatus = latestRoom.Status?.Trim().ToUpperInvariant() ?? string.Empty;
            if (roomStatus == "OCCUPIED")
            {
                errorMessage = $"Phòng {latestRoom.RoomNumber} hiện đang có khách sử dụng (OCCUPIED), chưa thể nhận phòng!";
                return false;
            }
            if (roomStatus == "CLEANING")
            {
                errorMessage = $"Phòng {latestRoom.RoomNumber} hiện đang dọn dẹp (CLEANING), chưa sẵn sàng nhận khách!";
                return false;
            }
            if (roomStatus == "MAINTENANCE")
            {
                errorMessage = $"Phòng {latestRoom.RoomNumber} hiện đang bảo trì (MAINTENANCE), không thể nhận phòng!";
                return false;
            }
            if (roomStatus != "AVAILABLE" && roomStatus != "RESERVED")
            {
                errorMessage = $"Phòng {latestRoom.RoomNumber} đang ở trạng thái {roomStatus}, không đủ điều kiện nhận phòng.";
                return false;
            }
        }

        return true;
    }

    // [TASK CI03 + CI04] Thực hiện check-in và cập nhật trạng thái Booking + Room
    public bool ProcessCheckIn(int bookingId, DateTime actualCheckInTime)
    {
        var booking = GetBookingForCheckIn(bookingId);

        if (!ValidateBookingForCheckIn(booking, actualCheckInTime, out string errorMessage))
        {
            throw new InvalidOperationException(errorMessage);
        }

        return _checkInRepo.ExecuteCheckInTransaction(bookingId, actualCheckInTime);
    }

    public decimal GetTotalPaid(int bookingId)
    {
        return _paymentRepo.GetTotalPaidByBookingId(bookingId);
    }

    // Xác thực điều kiện trước khi check-out
    public bool ValidateBookingForCheckOut(Booking? booking, DateTime actualCheckOutTime, out string errorMessage)
    {
        errorMessage = string.Empty;

        if (booking == null)
        {
            errorMessage = "Không có thông tin đơn đặt phòng để kiểm tra trả phòng.";
            return false;
        }

        string status = booking.Status?.Trim().ToUpperInvariant() ?? string.Empty;
        if (status == "PENDING" || status == "CONFIRMED")
        {
            errorMessage = "Đơn đặt phòng này chưa thực hiện nhận phòng (Check-in), không thể trả phòng!";
            return false;
        }
        if (status == "COMPLETED")
        {
            errorMessage = "Đơn đặt phòng này đã hoàn tất trả phòng trước đó!";
            return false;
        }
        if (status == "CANCELLED")
        {
            errorMessage = "Đơn đặt phòng này đã bị hủy, không thể trả phòng!";
            return false;
        }
        if (status != "CHECKED_IN")
        {
            errorMessage = $"Trạng thái đơn ({status}) không hợp lệ để trả phòng.";
            return false;
        }

        if (booking.BookingDetails == null || booking.BookingDetails.Count == 0)
        {
            errorMessage = "Đơn đặt phòng chưa có phòng nào được gán.";
            return false;
        }

        if (actualCheckOutTime.Date < booking.CheckInDate.Date)
        {
            errorMessage = $"Ngày trả phòng không được nhỏ hơn ngày nhận phòng ({booking.CheckInDate:dd/MM/yyyy})!";
            return false;
        }

        return true;
    }

    // [TASK CO02] Tính tổng hóa đơn cuối kỳ lưu trú theo chuẩn interface
    public decimal CalculateFinalBill(int bookingId, DateTime actualCheckOutTime)
    {
        var booking = GetBookingForCheckIn(bookingId);
        return CalculateFinalBill(booking, actualCheckOutTime, 0m);
    }

    // [TASK CO02] Tính hóa đơn cuối kỳ lưu trú kèm phụ phí (tính trên dữ liệu đã tải, không gọi lại SQL)
    public decimal CalculateFinalBill(Booking booking, DateTime actualCheckOutTime, decimal surcharge = 0m)
    {
        if (booking == null)
            throw new ArgumentNullException(nameof(booking));

        int plannedNights = Math.Max(1, (booking.CheckOutDate.Date - booking.CheckInDate.Date).Days);
        int actualNights = Math.Max(1, (actualCheckOutTime.Date - booking.CheckInDate.Date).Days);
        int billedNights = Math.Max(plannedNights, actualNights);

        decimal dailyRate = (booking.BookingDetails ?? new List<BookingDetail>()).Sum(d => d.PricePerNight);
        decimal safeSurcharge = Math.Max(0m, surcharge);
        return (dailyRate * billedNights) + safeSurcharge;
    }

    // [TASK CO03] Thực hiện check-out mặc định theo interface
    public bool ProcessCheckOut(int bookingId, DateTime actualCheckOutTime)
    {
        return ProcessCheckOut(bookingId, actualCheckOutTime, 0m, "CASH");
    }

    // [TASK CO03] Thực hiện check-out: ghi nhận thanh toán còn thiếu, cập nhật Booking -> COMPLETED và Room -> CLEANING
    public bool ProcessCheckOut(int bookingId, DateTime actualCheckOutTime, decimal surcharge, string paymentMethod)
    {
        var booking = GetBookingForCheckIn(bookingId);

        if (!ValidateBookingForCheckOut(booking, actualCheckOutTime, out string errorMessage))
        {
            throw new InvalidOperationException(errorMessage);
        }

        decimal finalBill = CalculateFinalBill(booking, actualCheckOutTime, surcharge);
        decimal paid = _paymentRepo.GetTotalPaidByBookingId(bookingId);
        decimal remaining = Math.Max(0m, finalBill - paid);

        return _checkInRepo.ExecuteCheckOutTransaction(bookingId, finalBill, remaining, paymentMethod, actualCheckOutTime);
    }
}