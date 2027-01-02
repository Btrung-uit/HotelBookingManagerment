using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Business.Services;

public class PaymentService
{
    private readonly BookingRepository _bookings = new();
    private readonly PaymentRepository _payments = new();
    private readonly AuthorizationService _authorization;

    public PaymentService() : this(null) { }

    internal PaymentService(IUserRepository? users) => _authorization = new AuthorizationService(users);

    public Booking Find(int id)
    {
        _authorization.Demand(Permission.Staff);
        return _bookings.GetById(id) ?? throw new InvalidOperationException("Không tìm thấy đơn đặt phòng.");
    }

    public IEnumerable<Booking> GetBookings()
    {
        _authorization.Demand(Permission.Staff);
        return _bookings.GetAll();
    }

    public void ConfirmBooking(int id)
    {
        _authorization.Demand(Permission.Staff);
        if (!_bookings.ConfirmPending(id))
            throw new InvalidOperationException("Đơn không còn ở trạng thái chờ xác nhận.");
    }

    public static decimal Paid(Booking booking) =>
        booking.Payments.Where(p => p.Status == "COMPLETED").Sum(p => p.Amount);

    public static decimal Refunded(Booking booking) =>
        booking.Payments.Where(p => p.Status == "REFUNDED").Sum(p => p.Amount);

    public static void Validate(decimal amount, decimal remaining, string method)
    {
        if (amount <= 0 || decimal.Round(amount, 2) != amount)
            throw new InvalidOperationException("Số tiền phải dương và có tối đa hai chữ số thập phân.");
        if (amount > remaining)
            throw new InvalidOperationException($"Số tiền vượt mức còn phải trả ({remaining:N2} ₫).");
        if (method is not ("CASH" or "BANK_TRANSFER" or "CREDIT_CARD"))
            throw new InvalidOperationException("Phương thức thanh toán không hợp lệ.");
    }

    public int Collect(Booking booking, decimal amount, string method)
    {
        _authorization.Demand(Permission.Staff);
        if (booking.Status is not ("CONFIRMED" or "CHECKED_IN"))
            throw new InvalidOperationException("Chỉ thu tiền đơn đã xác nhận hoặc đang lưu trú.");

        decimal balance = booking.TotalAmount - Paid(booking);
        Validate(amount, balance, method);
        return _payments.Collect(booking.BookingId, balance, amount, method);
    }

    public List<Payment> History(Booking? booking, DateTime? from, DateTime? to)
    {
        _authorization.Demand(booking == null ? Permission.Manager : Permission.Staff);
        if (from?.Date > to?.Date)
            throw new InvalidOperationException("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
        var rows = booking?.Payments ?? _payments.GetAll();
        return rows.Where(p => (!from.HasValue || p.PaymentDate.Date >= from.Value.Date)
                            && (!to.HasValue || p.PaymentDate.Date <= to.Value.Date))
                   .OrderByDescending(p => p.PaymentDate).ThenByDescending(p => p.PaymentId).ToList();
    }
}
