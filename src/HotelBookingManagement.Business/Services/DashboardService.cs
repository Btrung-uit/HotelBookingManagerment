using HotelBookingManagement.Business.Interfaces;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Models;
using System;

namespace HotelBookingManagement.Business.Services;

public class DashboardService : IDashboardService
{
	private readonly IDashboardRepository _repository;

	public DashboardService(IDashboardRepository repository)
	{
		_repository = repository ?? throw new ArgumentNullException(nameof(repository));
	}
    public BookingStatusStats GetBookingStats(DateTime fromDate, DateTime toDate)
    {
        ValidateDateRange(fromDate, toDate);
        return _repository.GetBookingStats(fromDate, toDate);
    }

    public List<DailyBookingStat> GetDailyBookingTrend(DateTime fromDate, DateTime toDate)
    {
        ValidateDateRange(fromDate, toDate);
        return _repository.GetDailyBookingTrend(fromDate, toDate);
    }

    private static void ValidateDateRange(DateTime fromDate, DateTime toDate)
    {
        if (fromDate.Date > toDate.Date)
        {
            throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
        }
    }

    public RevenueSummary GetRevenueSummary(DateTime fromDate, DateTime toDate)
    {
        ValidateDateRange(fromDate, toDate);
        return _repository.GetRevenueSummary(fromDate, toDate);
    }

    public List<DailyRevenueStat> GetDailyRevenueTrend(DateTime fromDate, DateTime toDate)
    {
        ValidateDateRange(fromDate, toDate);
        return _repository.GetDailyRevenueTrend(fromDate, toDate);
    }

    public List<PaymentReportItem> GetPaymentReportItems(DateTime fromDate, DateTime toDate)
    {
        ValidateDateRange(fromDate, toDate);
        return _repository.GetPaymentReportItems(fromDate, toDate);
    }
    public DashboardStats GetStats()
	{
		return _repository.GetDashboardStats();
	}

}
