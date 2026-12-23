using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelBookingManagement.Data.Database;
using HotelBookingManagement.Data.Interfaces;

namespace HotelBookingManagement.Data.Repositories;

public class CheckInRepository : ICheckInRepository
{
    public bool ExecuteCheckInTransaction(int bookingId, DateTime actualCheckInTime)
    {
        using var connection = DatabaseConnection.GetConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);

        try
        {
            string bookingStatus;
            DateTime checkInDate;
            DateTime checkOutDate;

            const string lockBookingSql = @"
                SELECT Status, CheckInDate, CheckOutDate
                FROM dbo.Bookings WITH (UPDLOCK, ROWLOCK)
                WHERE BookingId = @BookingId;";

            using (var cmdBooking = new SqlCommand(lockBookingSql, connection, transaction))
            {
                cmdBooking.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
                using var reader = cmdBooking.ExecuteReader();
                if (!reader.Read())
                {
                    throw new InvalidOperationException($"Không tìm thấy đơn đặt phòng mã #{bookingId}.");
                }

                bookingStatus = reader.GetString(0).Trim().ToUpperInvariant();
                checkInDate = reader.GetDateTime(1);
                checkOutDate = reader.GetDateTime(2);
            }

            if (bookingStatus != "PENDING" && bookingStatus != "CONFIRMED")
            {
                throw new InvalidOperationException($"Đơn đặt phòng #{bookingId} đang ở trạng thái {bookingStatus}, không thể thực hiện check-in.");
            }

            if (actualCheckInTime.Date < checkInDate.Date)
            {
                throw new InvalidOperationException($"Chưa đến ngày nhận phòng dự kiến ({checkInDate:dd/MM/yyyy}), không thể check-in sớm!");
            }

            if (actualCheckInTime.Date >= checkOutDate.Date)
            {
                throw new InvalidOperationException($"Đơn đặt phòng đã quá ngày trả phòng dự kiến ({checkOutDate:dd/MM/yyyy}), không thể check-in!");
            }

            var roomIds = new List<int>();
            const string getRoomsSql = @"
                SELECT DISTINCT RoomId
                FROM dbo.BookingDetails
                WHERE BookingId = @BookingId
                ORDER BY RoomId ASC;";

            using (var cmdGetRooms = new SqlCommand(getRoomsSql, connection, transaction))
            {
                cmdGetRooms.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
                using var reader = cmdGetRooms.ExecuteReader();
                while (reader.Read())
                {
                    roomIds.Add(reader.GetInt32(0));
                }
            }

            if (roomIds.Count == 0)
            {
                throw new InvalidOperationException($"Đơn đặt phòng #{bookingId} chưa được gán phòng nào!");
            }

            const string lockRoomSql = @"
                SELECT RoomNumber, Status
                FROM dbo.Rooms WITH (UPDLOCK, ROWLOCK)
                WHERE RoomId = @RoomId;";

            foreach (int roomId in roomIds)
            {
                using var cmdLockRoom = new SqlCommand(lockRoomSql, connection, transaction);
                cmdLockRoom.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                using var reader = cmdLockRoom.ExecuteReader();
                if (!reader.Read())
                {
                    throw new InvalidOperationException($"Không tìm thấy phòng mã #{roomId} trong hệ thống.");
                }

                string roomNumber = reader.GetString(0);
                string roomStatus = reader.GetString(1).Trim().ToUpperInvariant();
                if (roomStatus != "AVAILABLE" && roomStatus != "RESERVED")
                {
                    throw new InvalidOperationException($"Phòng {roomNumber} hiện đang ở trạng thái {roomStatus}, chưa sẵn sàng để nhận khách!");
                }
            }

            const string updateBookingSql = @"
                UPDATE dbo.Bookings
                SET Status = 'CHECKED_IN',
                    ActualCheckInAt = @ActualCheckInAt
                WHERE BookingId = @BookingId
                  AND Status IN ('PENDING', 'CONFIRMED');";

            using (var cmdUpdateBooking = new SqlCommand(updateBookingSql, connection, transaction))
            {
                cmdUpdateBooking.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
                cmdUpdateBooking.Parameters.Add("@ActualCheckInAt", SqlDbType.DateTime2).Value = actualCheckInTime;
                if (cmdUpdateBooking.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException($"Đơn đặt phòng #{bookingId} đã thay đổi trạng thái, không thể hoàn tất nhận phòng.");
                }
            }

            const string updateRoomSql = @"
                UPDATE dbo.Rooms
                SET Status = 'OCCUPIED'
                WHERE RoomId = @RoomId;";

            foreach (int roomId in roomIds)
            {
                using var cmdUpdateRoom = new SqlCommand(updateRoomSql, connection, transaction);
                cmdUpdateRoom.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                cmdUpdateRoom.ExecuteNonQuery();
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public bool ExecuteCheckOutTransaction(int bookingId, decimal finalTotalAmount, decimal amountToPay, string paymentMethod, DateTime actualCheckOutTime)
    {
        using var connection = DatabaseConnection.GetConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);

        try
        {
            string bookingStatus;
            DateTime checkInDate;
            DateTime? actualCheckInAt;

            const string lockBookingSql = @"
                SELECT Status, CheckInDate, ActualCheckInAt
                FROM dbo.Bookings WITH (UPDLOCK, ROWLOCK)
                WHERE BookingId = @BookingId;";

            using (var cmdBooking = new SqlCommand(lockBookingSql, connection, transaction))
            {
                cmdBooking.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
                using var reader = cmdBooking.ExecuteReader();
                if (!reader.Read())
                {
                    throw new InvalidOperationException($"Không tìm thấy đơn đặt phòng mã #{bookingId}.");
                }
                bookingStatus = reader.GetString(0).Trim().ToUpperInvariant();
                checkInDate = reader.GetDateTime(1);
                actualCheckInAt = reader.IsDBNull(2) ? null : reader.GetDateTime(2);
            }

            if (bookingStatus != "CHECKED_IN")
            {
                throw new InvalidOperationException($"Đơn đặt phòng #{bookingId} đang ở trạng thái {bookingStatus}, chỉ đơn CHECKED_IN mới được check-out.");
            }

            if (actualCheckInAt.HasValue)
            {
                if (actualCheckOutTime <= actualCheckInAt.Value)
                {
                    throw new InvalidOperationException($"Giờ trả phòng thực tế ({actualCheckOutTime:dd/MM/yyyy HH:mm}) phải sau giờ nhận phòng thực tế ({actualCheckInAt.Value:dd/MM/yyyy HH:mm})!");
                }
            }
            else if (actualCheckOutTime.Date < checkInDate.Date)
            {
                throw new InvalidOperationException($"Ngày trả phòng ({actualCheckOutTime:dd/MM/yyyy}) không thể trước ngày nhận phòng theo lịch ({checkInDate:dd/MM/yyyy})!");
            }

            var roomIds = new List<int>();
            const string getRoomsSql = @"
                SELECT DISTINCT RoomId
                FROM dbo.BookingDetails
                WHERE BookingId = @BookingId
                ORDER BY RoomId ASC;";

            using (var cmdGetRooms = new SqlCommand(getRoomsSql, connection, transaction))
            {
                cmdGetRooms.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
                using var reader = cmdGetRooms.ExecuteReader();
                while (reader.Read())
                {
                    roomIds.Add(reader.GetInt32(0));
                }
            }

            if (roomIds.Count == 0)
            {
                throw new InvalidOperationException($"Đơn đặt phòng #{bookingId} chưa có phòng nào để trả!");
            }

            const string lockRoomSql = @"
                SELECT RoomNumber, Status
                FROM dbo.Rooms WITH (UPDLOCK, ROWLOCK)
                WHERE RoomId = @RoomId;";

            var roomsToClean = new List<int>();

            foreach (int roomId in roomIds)
            {
                using var cmdLockRoom = new SqlCommand(lockRoomSql, connection, transaction);
                cmdLockRoom.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                using var reader = cmdLockRoom.ExecuteReader();
                if (!reader.Read())
                {
                    throw new InvalidOperationException($"Không tìm thấy phòng mã #{roomId} trong hệ thống.");
                }

                string roomNumber = reader.GetString(0);
                string roomStatus = reader.GetString(1).Trim().ToUpperInvariant();

                if (roomStatus == "OCCUPIED")
                {
                    roomsToClean.Add(roomId);
                }
                else if (roomStatus == "MAINTENANCE")
                {
                    // Giữ nguyên trạng thái MAINTENANCE khi hoàn tất trả phòng
                }
                else
                {
                    throw new InvalidOperationException($"Phòng {roomNumber} đang ở trạng thái {roomStatus}, không hợp lệ để trả phòng!");
                }
            }

            if (amountToPay > 0)
            {
                const string insertPaymentSql = @"
                    INSERT INTO dbo.Payments (BookingId, Amount, PaymentMethod, PaymentDate, Status)
                    VALUES (@BookingId, @Amount, @PaymentMethod, @PaymentDate, 'COMPLETED');";

                using var cmdPayment = new SqlCommand(insertPaymentSql, connection, transaction);
                cmdPayment.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
                cmdPayment.Parameters.Add("@Amount", SqlDbType.Decimal).Value = amountToPay;
                cmdPayment.Parameters.Add("@PaymentMethod", SqlDbType.VarChar, 30).Value =
                    string.IsNullOrWhiteSpace(paymentMethod) ? "CASH" : paymentMethod.Trim().ToUpperInvariant();
                cmdPayment.Parameters.Add("@PaymentDate", SqlDbType.DateTime2).Value = actualCheckOutTime;
                cmdPayment.ExecuteNonQuery();
            }

            const string updateBookingSql = @"
                UPDATE dbo.Bookings
                SET Status = 'COMPLETED',
                    TotalAmount = @TotalAmount,
                    ActualCheckOutAt = @ActualCheckOutAt
                WHERE BookingId = @BookingId
                  AND Status = 'CHECKED_IN';";

            using (var cmdUpdateBooking = new SqlCommand(updateBookingSql, connection, transaction))
            {
                cmdUpdateBooking.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
                cmdUpdateBooking.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = finalTotalAmount;
                cmdUpdateBooking.Parameters.Add("@ActualCheckOutAt", SqlDbType.DateTime2).Value = actualCheckOutTime;
                if (cmdUpdateBooking.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException($"Đơn đặt phòng #{bookingId} đã thay đổi trạng thái, không thể hoàn tất trả phòng.");
                }
            }

            DateTime effectiveCheckIn = actualCheckInAt ?? checkInDate;
            int actualNights = Math.Max(1, (actualCheckOutTime.Date - effectiveCheckIn.Date).Days);

            const string updateDetailsSql = @"
                UPDATE dbo.BookingDetails
                SET NumberOfNights = @ActualNights,
                    Subtotal = PricePerNight * @ActualNights
                WHERE BookingId = @BookingId;";

            using (var cmdUpdateDetails = new SqlCommand(updateDetailsSql, connection, transaction))
            {
                cmdUpdateDetails.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
                cmdUpdateDetails.Parameters.Add("@ActualNights", SqlDbType.Int).Value = actualNights;
                cmdUpdateDetails.ExecuteNonQuery();
            }

            const string updateRoomSql = @"
                UPDATE dbo.Rooms
                SET Status = 'CLEANING'
                WHERE RoomId = @RoomId
                  AND Status = 'OCCUPIED';";

            foreach (int roomId in roomsToClean)
            {
                using var cmdUpdateRoom = new SqlCommand(updateRoomSql, connection, transaction);
                cmdUpdateRoom.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                cmdUpdateRoom.ExecuteNonQuery();
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}