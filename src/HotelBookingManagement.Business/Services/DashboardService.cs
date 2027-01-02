using HotelBookingManagement.Business.Interfaces;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Models;
using System;

namespace HotelBookingManagement.Business.Services;

public class DashboardService : IDashboardService
{
	private readonly IDashboardRepository _repository;
	private readonly AuthorizationService _authorization;

	public DashboardService(IDashboardRepository repository) : this(repository, null) { }

	internal DashboardService(IDashboardRepository repository, IUserRepository? users)
	{
		_repository = repository ?? throw new ArgumentNullException(nameof(repository));
		_authorization = new AuthorizationService(users);
	}
    public BookingStatusStats GetBookingStats(DateTime fromDate, DateTime toDate)
    {
        _authorization.Demand(Permission.Staff);
        ValidateDateRange(fromDate, toDate);
        return _repository.GetBookingStats(fromDate, toDate);
    }

    public List<DailyBookingStat> GetDailyBookingTrend(DateTime fromDate, DateTime toDate)
    {
        _authorization.Demand(Permission.Staff);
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
        _authorization.Demand(Permission.Manager);
        ValidateDateRange(fromDate, toDate);
        return _repository.GetRevenueSummary(fromDate, toDate);
    }

    public List<DailyRevenueStat> GetDailyRevenueTrend(DateTime fromDate, DateTime toDate)
    {
        _authorization.Demand(Permission.Manager);
        ValidateDateRange(fromDate, toDate);
        return _repository.GetDailyRevenueTrend(fromDate, toDate);
    }

    public List<PaymentReportItem> GetPaymentReportItems(DateTime fromDate, DateTime toDate)
    {
        _authorization.Demand(Permission.Manager);
        ValidateDateRange(fromDate, toDate);
        return _repository.GetPaymentReportItems(fromDate, toDate);
    }
    public DashboardStats GetStats()
	{
		_authorization.Demand(Permission.Staff);
		return _repository.GetDashboardStats();
	}

}
