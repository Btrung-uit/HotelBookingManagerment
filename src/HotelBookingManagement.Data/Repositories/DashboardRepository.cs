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