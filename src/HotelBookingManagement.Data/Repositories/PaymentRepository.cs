using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelBookingManagement.Data.Database;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Data.Repositories;

public class PaymentRepository : IPaymentRepository
{
    public IEnumerable<Payment> GetAll()
    {
        var list = new List<Payment>();
        const string query = @"
            SELECT PaymentId, BookingId, Amount, PaymentMethod, PaymentDate, Status
            FROM dbo.Payments
            ORDER BY PaymentDate DESC, PaymentId DESC;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);

        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(MapReaderToPayment(reader));
        }

        return list;
    }

    public Payment? GetById(int paymentId)
    {
        const string query = @"
            SELECT PaymentId, BookingId, Amount, PaymentMethod, PaymentDate, Status
            FROM dbo.Payments
            WHERE PaymentId = @PaymentId;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@PaymentId", SqlDbType.Int).Value = paymentId;

        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapReaderToPayment(reader) : null;
    }

    public IEnumerable<Payment> GetByBookingId(int bookingId)
    {
        var list = new List<Payment>();
        const string query = @"
            SELECT PaymentId, BookingId, Amount, PaymentMethod, PaymentDate, Status
            FROM dbo.Payments
            WHERE BookingId = @BookingId
            ORDER BY PaymentDate ASC, PaymentId ASC;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;

        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(MapReaderToPayment(reader));
        }

        return list;
    }

    public decimal GetTotalPaidByBookingId(int bookingId)
    {
        const string query = @"
            SELECT ISNULL(SUM(Amount), 0)
            FROM dbo.Payments
            WHERE BookingId = @BookingId
              AND Status = 'COMPLETED';";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;

        connection.Open();
        object? result = command.ExecuteScalar();
        return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0m;
    }

    internal static decimal ReadPaid(SqlConnection connection, SqlTransaction transaction, int bookingId)
    {
        const string sql = """
            SELECT ISNULL(SUM(Amount), 0) FROM dbo.Payments
            WHERE BookingId = @id AND Status = 'COMPLETED';
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@id", SqlDbType.Int).Value = bookingId;
        return Convert.ToDecimal(command.ExecuteScalar());
    }

    public int Collect(int bookingId, decimal expectedBalance, decimal amount, string method)
    {
        using var connection = DatabaseConnection.GetConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        const string sql = """
            SELECT TotalAmount FROM dbo.Bookings WITH (UPDLOCK)
            WHERE BookingId = @id AND Status IN ('CONFIRMED', 'CHECKED_IN');
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@id", SqlDbType.Int).Value = bookingId;
        if (command.ExecuteScalar() is not decimal total)
            throw new InvalidOperationException("Đơn không còn đủ điều kiện thu tiền.");

        decimal balance = total - ReadPaid(connection, transaction, bookingId);
        if (balance != expectedBalance || amount <= 0 || amount > balance || decimal.Round(amount, 2) != amount)
            throw new InvalidOperationException("Số dư đã thay đổi hoặc số tiền không hợp lệ. Vui lòng kiểm tra lại.");

        int id = Insert(new Payment { BookingId = bookingId, Amount = amount, PaymentMethod = method },
            connection, transaction);
        transaction.Commit();
        return id;
    }

    public int Add(Payment payment)
    {
        if (payment == null) throw new ArgumentNullException(nameof(payment));

        using var connection = DatabaseConnection.GetConnection();
        connection.Open();
        return Insert(payment, connection, null);
    }

    internal static int Insert(Payment payment, SqlConnection connection, SqlTransaction? transaction)
    {
        const string query = @"
            INSERT INTO dbo.Payments (BookingId, Amount, PaymentMethod, PaymentDate, Status)
            VALUES (@BookingId, @Amount, @PaymentMethod, @PaymentDate, @Status);
            SELECT CAST(SCOPE_IDENTITY() AS int);";

        using var command = new SqlCommand(query, connection, transaction);
        command.Parameters.Add("@BookingId", SqlDbType.Int).Value = payment.BookingId;
        command.Parameters.Add("@Amount", SqlDbType.Decimal).Value = payment.Amount;
        command.Parameters.Add("@PaymentMethod", SqlDbType.VarChar, 30).Value =
            string.IsNullOrWhiteSpace(payment.PaymentMethod) ? "CASH" : payment.PaymentMethod.Trim().ToUpperInvariant();
        command.Parameters.Add("@PaymentDate", SqlDbType.DateTime2).Value =
            payment.PaymentDate == default ? DateTime.Now : payment.PaymentDate;
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value =
            string.IsNullOrWhiteSpace(payment.Status) ? "COMPLETED" : payment.Status.Trim().ToUpperInvariant();

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public bool UpdateStatus(int paymentId, string newStatus)
    {
        const string query = @"
            UPDATE dbo.Payments
            SET Status = @Status
            WHERE PaymentId = @PaymentId;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@PaymentId", SqlDbType.Int).Value = paymentId;
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = newStatus.Trim().ToUpperInvariant();

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    private static Payment MapReaderToPayment(SqlDataReader reader)
    {
        return new Payment
        {
            PaymentId = reader.GetInt32(reader.GetOrdinal("PaymentId")),
            BookingId = reader.GetInt32(reader.GetOrdinal("BookingId")),
            Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
            PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod")),
            PaymentDate = reader.GetDateTime(reader.GetOrdinal("PaymentDate")),
            Status = reader.GetString(reader.GetOrdinal("Status"))
        };
    }
}