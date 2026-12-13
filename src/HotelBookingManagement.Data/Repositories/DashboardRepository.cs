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
}
