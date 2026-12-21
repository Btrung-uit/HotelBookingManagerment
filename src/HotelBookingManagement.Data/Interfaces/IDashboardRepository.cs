using System;
using System.Collections.Generic;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Data.Interfaces;

public interface IDashboardRepository
{
    DashboardStats GetDashboardStats();
    BookingStatusStats GetBookingStats(DateTime fromDate, DateTime toDate);
    List<DailyBookingStat> GetDailyBookingTrend(DateTime fromDate, DateTime toDate);
    RevenueSummary GetRevenueSummary(DateTime fromDate, DateTime toDate);
    List<DailyRevenueStat> GetDailyRevenueTrend(DateTime fromDate, DateTime toDate);
    List<PaymentReportItem> GetPaymentReportItems(DateTime fromDate, DateTime toDate);
}
