using System;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelBookingManagement.Data.Database;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Data.Repositories;

public class UserRepository : IUserRepository
{
	public User? GetByUsername(string username)
	{
		const string query = @"
		SELECT UserId, Username, PasswordHash, FullName, Role, IsActive, CreatedAt, AuthVersion, UpdatedAt
		FROM dbo.Users
		WHERE Username = @Username";

		using var connection = DatabaseConnection.GetConnection();
		using var command = new SqlCommand(query, connection);

		// Dùng Sql Parameter để chống triệt để tấng công SQL Injection
		command.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username;

		connection.Open();
		using var reader = command.ExecuteReader();
		if (reader.Read())
		{
			return MapReaderToUser(reader);
		}

		return null;
	}

	public User? GetById(int userId)
	{
		const string query = @"
		SELECT UserId, Username, PasswordHash, FullName, Role, IsActive, CreatedAt, AuthVersion, UpdatedAt
		FROM dbo.Users
		WHERE UserId = @UserId";

		using var connection = DatabaseConnection.GetConnection();
		using var command = new SqlCommand(query, connection);
		command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

		connection.Open();
		using var reader = command.ExecuteReader();
		if (reader.Read())
		{
			return MapReaderToUser(reader);
		}

		return null;
	}
	public bool TryUpgradePassword(int userId, string oldHash, string newHash)
	{
		using var connection = DatabaseConnection.GetConnection();
		using var command = new SqlCommand("UPDATE dbo.Users SET PasswordHash=@newHash, UpdatedAt=SYSDATETIME() WHERE UserId=@id AND PasswordHash COLLATE Latin1_General_100_BIN2=@oldHash COLLATE Latin1_General_100_BIN2 AND IsActive=1", connection);
		command.Parameters.Add("@id", SqlDbType.Int).Value = userId;
		command.Parameters.Add("@oldHash", SqlDbType.VarChar, 256).Value = oldHash;
		command.Parameters.Add("@newHash", SqlDbType.VarChar, 256).Value = newHash;
		connection.Open();
		return command.ExecuteNonQuery() == 1;
	}
	// Helper map dữ liệu từ SqlDataReader sang Object Model User
	private static User MapReaderToUser(SqlDataReader reader)
	{
		return new User
		{
			UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
			Username = reader.GetString(reader.GetOrdinal("Username")),
			PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
			FullName = reader.GetString(reader.GetOrdinal("Fullname")),
			Role = reader.GetString(reader.GetOrdinal("Role")),
			IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
			CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
			AuthVersion = reader.GetInt32(reader.GetOrdinal("AuthVersion")),
			UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
		};
	}
}
