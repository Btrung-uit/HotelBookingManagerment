using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelBookingManagement.Data.Database;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Data.Repositories;

public class DashboardRepository : IDashboardRepository
{
    public DashboardStats GetDashboardStats()
    {
        var stats = new DashboardStats();

        const string query = @"
            SELECT
                COUNT(*) AS TotalRooms,
                ISNULL(SUM(CASE WHEN Status = 'AVAILABLE' THEN 1 ELSE 0 END), 0) AS AvailableRooms,
                ISNULL(SUM(CASE WHEN Status = 'RESERVED' THEN 1 ELSE 0 END), 0) AS ReservedRooms,
                ISNULL(SUM(CASE WHEN Status = 'OCCUPIED' THEN 1 ELSE 0 END), 0) AS OccupiedRooms,
                ISNULL(SUM(CASE WHEN Status = 'CLEANING' THEN 1 ELSE 0 END), 0) AS CleaningRooms,
                ISNULL(SUM(CASE WHEN Status = 'MAINTENANCE' THEN 1 ELSE 0 END), 0) AS MaintenanceRooms,
                (SELECT COUNT(*) FROM dbo.Bookings) AS TotalBookings,
                (SELECT COUNT(*) FROM dbo.Customers) AS TotalCustomers
            FROM dbo.Rooms;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);

        connection.Open();
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            stats.TotalRooms = reader.GetInt32(reader.GetOrdinal("TotalRooms"));
            stats.AvailableRooms = reader.GetInt32(reader.GetOrdinal("AvailableRooms"));
            stats.ReservedRooms = reader.GetInt32(reader.GetOrdinal("ReservedRooms"));
            stats.OccupiedRooms = reader.GetInt32(reader.GetOrdinal("OccupiedRooms"));
            stats.CleaningRooms = reader.GetInt32(reader.GetOrdinal("CleaningRooms"));
            stats.MaintenanceRooms = reader.GetInt32(reader.GetOrdinal("MaintenanceRooms"));
            stats.TotalBookings = reader.GetInt32(reader.GetOrdinal("TotalBookings"));
            stats.TotalCustomers = reader.GetInt32(reader.GetOrdinal("TotalCustomers"));
        }

        return stats;
    }
    public RevenueSummary GetRevenueSummary(DateTime fromDate, DateTime toDate)
    {
        var summary = new RevenueSummary();

        const string query = @"
            SELECT
                ISNULL(SUM(CASE WHEN Status = 'COMPLETED' THEN Amount ELSE 0 END), 0) AS CompletedRevenue,
                ISNULL(SUM(CASE WHEN Status = 'COMPLETED' THEN 1 ELSE 0 END), 0) AS CompletedTransactionCount,
                ISNULL(SUM(CASE WHEN Status = 'PENDING' THEN Amount ELSE 0 END), 0) AS PendingRevenue,
                ISNULL(SUM(CASE WHEN Status = 'PENDING' THEN 1 ELSE 0 END), 0) AS PendingTransactionCount,
                ISNULL(SUM(CASE WHEN Status = 'REFUNDED' THEN Amount ELSE 0 END), 0) AS RefundedRevenue,
                ISNULL(SUM(CASE WHEN Status = 'REFUNDED' THEN 1 ELSE 0 END), 0) AS RefundedTransactionCount,
                ISNULL(SUM(CASE WHEN Status = 'COMPLETED' AND PaymentMethod = 'CASH' THEN Amount ELSE 0 END), 0) AS CashRevenue,
                ISNULL(SUM(CASE WHEN Status = 'COMPLETED' AND PaymentMethod = 'BANK_TRANSFER' THEN Amount ELSE 0 END), 0) AS BankTransferRevenue,
                ISNULL(SUM(CASE WHEN Status = 'COMPLETED' AND PaymentMethod = 'CREDIT_CARD' THEN Amount ELSE 0 END), 0) AS CreditCardRevenue
            FROM dbo.Payments
            WHERE PaymentDate >= CAST(@FromDate AS date)
              AND PaymentDate < DATEADD(DAY, 1, CAST(@ToDate AS date));";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.Date;

        connection.Open();
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            summary.CompletedRevenue = reader.GetDecimal(reader.GetOrdinal("CompletedRevenue"));
            summary.CompletedTransactionCount = reader.GetInt32(reader.GetOrdinal("CompletedTransactionCount"));
            summary.PendingRevenue = reader.GetDecimal(reader.GetOrdinal("PendingRevenue"));
            summary.PendingTransactionCount = reader.GetInt32(reader.GetOrdinal("PendingTransactionCount"));
            summary.RefundedRevenue = reader.GetDecimal(reader.GetOrdinal("RefundedRevenue"));
            summary.RefundedTransactionCount = reader.GetInt32(reader.GetOrdinal("RefundedTransactionCount"));
            summary.CashRevenue = reader.GetDecimal(reader.GetOrdinal("CashRevenue"));
            summary.BankTransferRevenue = reader.GetDecimal(reader.GetOrdinal("BankTransferRevenue"));
            summary.CreditCardRevenue = reader.GetDecimal(reader.GetOrdinal("CreditCardRevenue"));
        }

        return summary;
    }

    public List<DailyRevenueStat> GetDailyRevenueTrend(DateTime fromDate, DateTime toDate)
    {
        const string query = @"
            SELECT
                CAST(PaymentDate AS date) AS StatDate,
                COUNT(*) AS TransactionCount,
                ISNULL(SUM(Amount), 0) AS Revenue
            FROM dbo.Payments
            WHERE PaymentDate >= CAST(@FromDate AS date)
              AND PaymentDate < DATEADD(DAY, 1, CAST(@ToDate AS date))
              AND Status = 'COMPLETED'
            GROUP BY CAST(PaymentDate AS date)
            ORDER BY StatDate ASC;";

        var byDate = new Dictionary<DateTime, (int Count, decimal Revenue)>();
        var sparseRows = new List<DailyRevenueStat>();

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.Date;

        connection.Open();
        using var reader = command.ExecuteReader();
        int dateOrdinal = reader.GetOrdinal("StatDate");
        int countOrdinal = reader.GetOrdinal("TransactionCount");
        int revOrdinal = reader.GetOrdinal("Revenue");

        while (reader.Read())
        {
            DateTime day = reader.GetDateTime(dateOrdinal).Date;
            int count = reader.GetInt32(countOrdinal);
            decimal rev = reader.GetDecimal(revOrdinal);

            byDate[day] = (count, rev);
            sparseRows.Add(new DailyRevenueStat
            {
                StatDate = day,
                TransactionCount = count,
                Revenue = rev
            });
        }

        DateTime start = fromDate.Date;
        DateTime end = toDate.Date;
        if ((end - start).TotalDays > 366)
        {
            return sparseRows;
        }

        var filled = new List<DailyRevenueStat>();
        for (DateTime d = start; d <= end; d = d.AddDays(1))
        {
            bool found = byDate.TryGetValue(d, out var entry);
            filled.Add(new DailyRevenueStat
            {
                StatDate = d,
                TransactionCount = found ? entry.Count : 0,
                Revenue = found ? entry.Revenue : 0m
            });
        }

        return filled;
    }

    public List<PaymentReportItem> GetPaymentReportItems(DateTime fromDate, DateTime toDate)
    {
        var items = new List<PaymentReportItem>();

        const string query = @"
            SELECT
                p.PaymentId,
                p.BookingId,
                c.FullName AS CustomerName,
                p.PaymentDate,
                p.PaymentMethod,
                p.Amount,
                p.Status
            FROM dbo.Payments p
            INNER JOIN dbo.Bookings b ON p.BookingId = b.BookingId
            INNER JOIN dbo.Customers c ON b.CustomerId = c.CustomerId
            WHERE p.PaymentDate >= CAST(@FromDate AS date)
              AND p.PaymentDate < DATEADD(DAY, 1, CAST(@ToDate AS date))
            ORDER BY p.PaymentDate DESC, p.PaymentId DESC;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.Date;

        connection.Open();
        using var reader = command.ExecuteReader();
        int idOrd = reader.GetOrdinal("PaymentId");
        int bookingOrd = reader.GetOrdinal("BookingId");
        int custOrd = reader.GetOrdinal("CustomerName");
        int dateOrd = reader.GetOrdinal("PaymentDate");
        int methodOrd = reader.GetOrdinal("PaymentMethod");
        int amountOrd = reader.GetOrdinal("Amount");
        int statusOrd = reader.GetOrdinal("Status");

        while (reader.Read())
        {
            items.Add(new PaymentReportItem
            {
                PaymentId = reader.GetInt32(idOrd),
                BookingId = reader.GetInt32(bookingOrd),
                CustomerName = reader.GetString(custOrd),
                PaymentDate = reader.GetDateTime(dateOrd),
                PaymentMethod = reader.GetString(methodOrd),
                Amount = reader.GetDecimal(amountOrd),
                Status = reader.GetString(statusOrd)
            });
        }

        return items;
    }

    public BookingStatusStats GetBookingStats(DateTime fromDate, DateTime toDate)
    {
        var stats = new BookingStatusStats();

        const string query = @"
            SELECT
                COUNT(*) AS TotalBookings,
                ISNULL(SUM(CASE WHEN Status = 'PENDING' THEN 1 ELSE 0 END), 0) AS PendingCount,
                ISNULL(SUM(CASE WHEN Status = 'CONFIRMED' THEN 1 ELSE 0 END), 0) AS ConfirmedCount,
                ISNULL(SUM(CASE WHEN Status = 'CHECKED_IN' THEN 1 ELSE 0 END), 0) AS CheckedInCount,
                ISNULL(SUM(CASE WHEN Status = 'COMPLETED' THEN 1 ELSE 0 END), 0) AS CompletedCount,
                ISNULL(SUM(CASE WHEN Status = 'CANCELLED' THEN 1 ELSE 0 END), 0) AS CancelledCount
            FROM dbo.Bookings
            WHERE BookingDate >= CAST(@FromDate AS date)
              AND BookingDate < DATEADD(DAY, 1, CAST(@ToDate AS date));";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.Date;

        connection.Open();
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            stats.TotalBookings = reader.GetInt32(reader.GetOrdinal("TotalBookings"));
            stats.PendingCount = reader.GetInt32(reader.GetOrdinal("PendingCount"));
            stats.ConfirmedCount = reader.GetInt32(reader.GetOrdinal("ConfirmedCount"));
            stats.CheckedInCount = reader.GetInt32(reader.GetOrdinal("CheckedInCount"));
            stats.CompletedCount = reader.GetInt32(reader.GetOrdinal("CompletedCount"));
            stats.CancelledCount = reader.GetInt32(reader.GetOrdinal("CancelledCount"));
        }

        return stats;
    }

    public List<DailyBookingStat> GetDailyBookingTrend(DateTime fromDate, DateTime toDate)
    {
        const string query = @"
            SELECT
                CAST(BookingDate AS date) AS StatDate,
                COUNT(*) AS BookingCount
            FROM dbo.Bookings
            WHERE BookingDate >= CAST(@FromDate AS date)
              AND BookingDate < DATEADD(DAY, 1, CAST(@ToDate AS date))
            GROUP BY CAST(BookingDate AS date)
            ORDER BY StatDate ASC;";

        var countsByDate = new Dictionary<DateTime, int>();
        var sparseRows = new List<DailyBookingStat>();

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.Date;

        connection.Open();
        using var reader = command.ExecuteReader();
        int dateOrdinal = reader.GetOrdinal("StatDate");
        int countOrdinal = reader.GetOrdinal("BookingCount");

        while (reader.Read())
        {
            DateTime day = reader.GetDateTime(dateOrdinal).Date;
            int count = reader.GetInt32(countOrdinal);
            countsByDate[day] = count;
            sparseRows.Add(new DailyBookingStat { StatDate = day, BookingCount = count });
        }

        DateTime start = fromDate.Date;
        DateTime end = toDate.Date;
        if ((end - start).TotalDays > 366)
        {
            return sparseRows;
        }

        var filled = new List<DailyBookingStat>();
        for (DateTime d = start; d <= end; d = d.AddDays(1))
        {
            filled.Add(new DailyBookingStat
            {
                StatDate = d,
                BookingCount = countsByDate.TryGetValue(d, out int count) ? count : 0
            });
        }

        return filled;
    }
}