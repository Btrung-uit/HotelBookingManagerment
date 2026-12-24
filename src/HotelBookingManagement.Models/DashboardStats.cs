namespace HotelBookingManagement.Models;

// Chứa các thống kê trên Dashboard
public class DashboardStats
{
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
    public int ReservedRooms { get; set; }
    public int OccupiedRooms { get; set; }
    public int CleaningRooms { get; set; }
    public int MaintenanceRooms { get; set; }
    public int TotalBookings { get; set; }
    public int TotalCustomers { get; set; }

    /// <summary>
    /// Tỷ lệ lấp đầy phòng hiện tại (%) tính trên tổng số phòng.
    /// </summary>
    public double OccupancyRate => TotalRooms > 0
        ? Math.Round((double)OccupiedRooms * 100.0 / TotalRooms, 1)
        : 0.0;
}

public class BookingStatusStats
{
    public int TotalBookings { get; set; }
    public int PendingCount { get; set; }
    public int ConfirmedCount { get; set; }
    public int CheckedInCount { get; set; }
    public int CompletedCount { get; set; }
    public int CancelledCount { get; set; }

    public double CancellationRate => TotalBookings > 0
        ? Math.Round((double)CancelledCount * 100.0 / TotalBookings, 1)
        : 0.0;
}

public class DailyBookingStat
{
    public DateTime StatDate { get; set; }
    public int BookingCount { get; set; }
}