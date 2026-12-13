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
