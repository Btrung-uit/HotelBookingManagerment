using HotelBookingManagement.Models;

namespace HotelBookingManagement.Business.Interfaces;

public interface IDashboardService
{
	DashboardStats GetStats();
    BookingStatusStats GetBookingStats(DateTime fromDate, DateTime toDate);
    List<DailyBookingStat> GetDailyBookingTrend(DateTime fromDate, DateTime toDate);
}
