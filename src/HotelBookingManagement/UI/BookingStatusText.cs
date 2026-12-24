namespace HotelBookingManagement.UI;

internal static class BookingStatusText
{
    public static bool IsExpired(string status, DateTime departure) =>
        (status is "PENDING" or "CONFIRMED") && departure.Date <= DateTime.Today;

    public static string Format(string status, DateTime? departure = null) => status switch
    {
        _ when departure.HasValue && IsExpired(status, departure.Value) => "Quá hạn nhận",
        "PENDING" => "Chờ xác nhận",
        "CONFIRMED" => "Đã xác nhận",
        "CHECKED_IN" => "Đang lưu trú",
        "COMPLETED" => "Đã trả phòng",
        "CANCELLED" => "Đã hủy",
        _ => status
    };
}
