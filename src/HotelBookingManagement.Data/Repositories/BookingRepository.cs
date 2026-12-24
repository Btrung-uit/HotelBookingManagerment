using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HotelBookingManagement.Data.Database;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Data.Repositories;

/// <summary>
/// Cài đặt truy xuất dữ liệu cho bảng dbo.Bookings và dbo.BookingDetails bằng ADO.NET thuần.
/// Phục vụ tra cứu lịch sử đặt phòng khách hàng (CUS05) và luồng nghiệp vụ Booking.
/// </summary>
public class BookingRepository : IBookingRepository
{
    public IEnumerable<Booking> GetAll()
    {
        var list = new List<Booking>();
        const string query = @"
            SELECT b.BookingId, b.CustomerId, b.BookingDate, b.CheckInDate, b.CheckOutDate,
                   b.ActualCheckInAt, b.ActualCheckOutAt,
                   b.Status, b.TotalAmount, b.CreatedBy, b.CreatedAt,
                   c.FullName AS CustomerName, c.Phone AS CustomerPhone, c.IdentityNumber AS CustomerIdentity,
                   u.FullName AS StaffName, u.Username AS StaffUsername
            FROM dbo.Bookings b
            INNER JOIN dbo.Customers c ON b.CustomerId = c.CustomerId
            LEFT JOIN dbo.Users u ON b.CreatedBy = u.UserId
            ORDER BY b.BookingDate DESC, b.BookingId DESC;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);

        connection.Open();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                list.Add(MapReaderToBooking(reader));
            }
        }

        foreach (var booking in list)
        {
            PopulateBookingRelations(booking, connection);
        }

        return list;
    }

    public Booking? GetById(int bookingId)
    {
        const string query = @"
            SELECT b.BookingId, b.CustomerId, b.BookingDate, b.CheckInDate, b.CheckOutDate,
                   b.ActualCheckInAt, b.ActualCheckOutAt,
                   b.Status, b.TotalAmount, b.CreatedBy, b.CreatedAt,
                   c.FullName AS CustomerName, c.Phone AS CustomerPhone, c.IdentityNumber AS CustomerIdentity,
                   u.FullName AS StaffName, u.Username AS StaffUsername
            FROM dbo.Bookings b
            INNER JOIN dbo.Customers c ON b.CustomerId = c.CustomerId
            LEFT JOIN dbo.Users u ON b.CreatedBy = u.UserId
            WHERE b.BookingId = @BookingId;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;

        connection.Open();
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        var booking = MapReaderToBooking(reader);
        reader.Close();

        PopulateBookingRelations(booking, connection);
        return booking;
    }

    public IEnumerable<Booking> GetByCustomerId(int customerId)
    {
        var list = new List<Booking>();
        const string query = @"
            SELECT b.BookingId, b.CustomerId, b.BookingDate, b.CheckInDate, b.CheckOutDate,
                   b.ActualCheckInAt, b.ActualCheckOutAt,
                   b.Status, b.TotalAmount, b.CreatedBy, b.CreatedAt,
                   c.FullName AS CustomerName, c.Phone AS CustomerPhone, c.IdentityNumber AS CustomerIdentity,
                   u.FullName AS StaffName, u.Username AS StaffUsername
            FROM dbo.Bookings b
            INNER JOIN dbo.Customers c ON b.CustomerId = c.CustomerId
            LEFT JOIN dbo.Users u ON b.CreatedBy = u.UserId
            WHERE b.CustomerId = @CustomerId
            ORDER BY b.BookingDate DESC, b.BookingId DESC;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;

        connection.Open();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                list.Add(MapReaderToBooking(reader));
            }
        }

        foreach (var booking in list)
        {
            PopulateBookingRelations(booking, connection);
        }

        return list;
    }

    public IEnumerable<Booking> GetByStatus(string status)
    {
        var list = new List<Booking>();
        const string query = @"
            SELECT b.BookingId, b.CustomerId, b.BookingDate, b.CheckInDate, b.CheckOutDate,
                   b.ActualCheckInAt, b.ActualCheckOutAt,
                   b.Status, b.TotalAmount, b.CreatedBy, b.CreatedAt,
                   c.FullName AS CustomerName, c.Phone AS CustomerPhone, c.IdentityNumber AS CustomerIdentity,
                   u.FullName AS StaffName, u.Username AS StaffUsername
            FROM dbo.Bookings b
            INNER JOIN dbo.Customers c ON b.CustomerId = c.CustomerId
            LEFT JOIN dbo.Users u ON b.CreatedBy = u.UserId
            WHERE b.Status = @Status
            ORDER BY b.BookingDate DESC, b.BookingId DESC;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = status.Trim().ToUpperInvariant();

        connection.Open();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                list.Add(MapReaderToBooking(reader));
            }
        }

        foreach (var booking in list)
        {
            PopulateBookingRelations(booking, connection);
        }

        return list;
    }

    public bool HasOverlappingBooking(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
    {
        const string query = @"
            SELECT COUNT(1)
            FROM dbo.Bookings b
            INNER JOIN dbo.BookingDetails d ON b.BookingId = d.BookingId
            WHERE b.Status IN ('PENDING', 'CONFIRMED', 'CHECKED_IN')
              AND b.CheckInDate < @NewCheckOut
              AND b.CheckOutDate > @NewCheckIn
              AND d.RoomId = @RoomId
              AND (@ExcludeBookingId IS NULL OR b.BookingId != @ExcludeBookingId);";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);

        command.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
        command.Parameters.Add("@NewCheckIn", SqlDbType.DateTime2).Value = checkIn;
        command.Parameters.Add("@NewCheckOut", SqlDbType.DateTime2).Value = checkOut;
        command.Parameters.Add("@ExcludeBookingId", SqlDbType.Int).Value = (object?)excludeBookingId ?? DBNull.Value;

        connection.Open();
        var count = Convert.ToInt32(command.ExecuteScalar());
        return count > 0;
    }

    public IEnumerable<int> GetBookedRoomIdsByDateRange(DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
    {
        var roomIds = new List<int>();
        const string query = @"
            SELECT DISTINCT d.RoomId
            FROM dbo.Bookings b
            INNER JOIN dbo.BookingDetails d ON b.BookingId = d.BookingId
            WHERE b.Status IN ('PENDING', 'CONFIRMED', 'CHECKED_IN')
              AND b.CheckInDate < @NewCheckOut
              AND b.CheckOutDate > @NewCheckIn
              AND (@ExcludeBookingId IS NULL OR b.BookingId != @ExcludeBookingId);";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);

        command.Parameters.Add("@NewCheckIn", SqlDbType.DateTime2).Value = checkIn;
        command.Parameters.Add("@NewCheckOut", SqlDbType.DateTime2).Value = checkOut;
        command.Parameters.Add("@ExcludeBookingId", SqlDbType.Int).Value = (object?)excludeBookingId ?? DBNull.Value;

        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            roomIds.Add(reader.GetInt32(0));
        }

        return roomIds;
    }

    public int Add(Booking booking)
    {
        return AddWithDetails(booking, booking.BookingDetails);
    }

    public int AddWithDetails(Booking booking, IReadOnlyCollection<BookingDetail> details)
    {
        if (booking == null) throw new ArgumentNullException(nameof(booking));
        if (details == null || details.Count == 0)
        {
            throw new ArgumentException("Đơn đặt phòng bắt buộc phải có ít nhất một phòng chi tiết!", nameof(details));
        }
        if (booking.CreatedBy <= 0)
        {
            throw new ArgumentException("Không xác định được nhân viên tạo đơn đặt phòng!", nameof(booking));
        }

        bool requiresReadyRoom = booking.CheckInDate.Date == DateTime.Today;
        using var connection = DatabaseConnection.GetConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);

        try
        {
            const string lockRoomSql = @"
                SELECT r.RoomNumber, r.Status
                FROM dbo.Rooms r WITH (UPDLOCK, ROWLOCK)
                WHERE r.RoomId = @RoomId;";

            const string overlapSql = @"
                SELECT COUNT(1)
                FROM dbo.Bookings b WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.BookingDetails d WITH (UPDLOCK, HOLDLOCK) ON b.BookingId = d.BookingId
                WHERE b.Status IN ('PENDING', 'CONFIRMED', 'CHECKED_IN')
                  AND b.CheckInDate < @NewCheckOut
                  AND b.CheckOutDate > @NewCheckIn
                  AND d.RoomId = @RoomId;";

            foreach (int roomId in details.Select(d => d.RoomId).Distinct().OrderBy(id => id))
            {
                string roomNumber;
                string roomStatus;

                using (var cmdRoom = new SqlCommand(lockRoomSql, connection, transaction))
                {
                    cmdRoom.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                    using var reader = cmdRoom.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException($"Không tìm thấy phòng mã #{roomId}!");
                    }
                    roomNumber = reader.GetString(0);
                    roomStatus = reader.GetString(1).Trim().ToUpperInvariant();
                }

                EnsureRoomCanBeBooked(roomNumber, roomStatus, requiresReadyRoom);

                using (var cmdOverlap = new SqlCommand(overlapSql, connection, transaction))
                {
                    cmdOverlap.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                    cmdOverlap.Parameters.Add("@NewCheckIn", SqlDbType.DateTime2).Value = booking.CheckInDate;
                    cmdOverlap.Parameters.Add("@NewCheckOut", SqlDbType.DateTime2).Value = booking.CheckOutDate;

                    if (Convert.ToInt32(cmdOverlap.ExecuteScalar()) > 0)
                    {
                        throw new InvalidOperationException($"Phòng {roomNumber} đã có đơn đặt trùng lịch trong khoảng thời gian này!");
                    }
                }
            }

            decimal totalAmount = details.Sum(d => d.Subtotal);
            booking.TotalAmount = totalAmount;

            const string insertBookingSql = @"
                INSERT INTO dbo.Bookings (CustomerId, BookingDate, CheckInDate, CheckOutDate, Status, TotalAmount, CreatedBy, CreatedAt)
                VALUES (@CustomerId, @BookingDate, @CheckInDate, @CheckOutDate, @Status, @TotalAmount, @CreatedBy, @CreatedAt);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var cmdBooking = new SqlCommand(insertBookingSql, connection, transaction);
            cmdBooking.Parameters.Add("@CustomerId", SqlDbType.Int).Value = booking.CustomerId;
            cmdBooking.Parameters.Add("@BookingDate", SqlDbType.DateTime2).Value = booking.BookingDate == default ? DateTime.Now : booking.BookingDate;
            cmdBooking.Parameters.Add("@CheckInDate", SqlDbType.DateTime2).Value = booking.CheckInDate;
            cmdBooking.Parameters.Add("@CheckOutDate", SqlDbType.DateTime2).Value = booking.CheckOutDate;
            cmdBooking.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = string.IsNullOrWhiteSpace(booking.Status) ? "PENDING" : booking.Status;
            cmdBooking.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = totalAmount;
            cmdBooking.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = booking.CreatedBy;
            cmdBooking.Parameters.Add("@CreatedAt", SqlDbType.DateTime2).Value = booking.CreatedAt == default ? DateTime.Now : booking.CreatedAt;

            int newBookingId = Convert.ToInt32(cmdBooking.ExecuteScalar());
            booking.BookingId = newBookingId;

            const string insertDetailSql = @"
                INSERT INTO dbo.BookingDetails (BookingId, RoomId, PricePerNight, NumberOfNights, Subtotal)
                VALUES (@BookingId, @RoomId, @PricePerNight, @NumberOfNights, @Subtotal);";

            foreach (var detail in details)
            {
                using var cmdDetail = new SqlCommand(insertDetailSql, connection, transaction);
                cmdDetail.Parameters.Add("@BookingId", SqlDbType.Int).Value = newBookingId;
                cmdDetail.Parameters.Add("@RoomId", SqlDbType.Int).Value = detail.RoomId;
                cmdDetail.Parameters.Add("@PricePerNight", SqlDbType.Decimal).Value = detail.PricePerNight;
                cmdDetail.Parameters.Add("@NumberOfNights", SqlDbType.Int).Value = detail.NumberOfNights;
                cmdDetail.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = detail.Subtotal;
                cmdDetail.ExecuteNonQuery();
            }

            transaction.Commit();
            return newBookingId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public Booking? CreateBooking(Booking newBooking, List<int> selectedRoomIds)
    {
        if (newBooking == null || selectedRoomIds == null || selectedRoomIds.Count == 0)
            return null;

        if (newBooking.CreatedBy <= 0)
            throw new InvalidOperationException("Không xác định được nhân viên tạo đơn đặt phòng!");

        bool requiresReadyRoom = newBooking.CheckInDate.Date == DateTime.Today;
        var distinctRoomIds = selectedRoomIds.Distinct().OrderBy(id => id).ToList();

        using var conn = DatabaseConnection.GetConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted);

        try
        {
            int nights = Math.Max(1, (newBooking.CheckOutDate.Date - newBooking.CheckInDate.Date).Days);
            var details = new List<BookingDetail>();

            const string lockRoomAndPriceQuery = @"
                SELECT r.RoomNumber, r.Status, rt.PricePerNight
                FROM dbo.Rooms r WITH (UPDLOCK, ROWLOCK)
                INNER JOIN dbo.RoomTypes rt ON r.RoomTypeId = rt.RoomTypeId
                WHERE r.RoomId = @RoomId;";

            const string overlapCheckQuery = @"
                SELECT COUNT(1)
                FROM dbo.Bookings b WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.BookingDetails d WITH (UPDLOCK, HOLDLOCK) ON b.BookingId = d.BookingId
                WHERE b.Status IN ('PENDING', 'CONFIRMED', 'CHECKED_IN')
                  AND b.CheckInDate < @NewCheckOut
                  AND b.CheckOutDate > @NewCheckIn
                  AND d.RoomId = @RoomId;";

            foreach (int roomId in distinctRoomIds)
            {
                string roomNumber;
                string roomStatus;
                decimal pricePerNight;

                using (var cmdRoom = new SqlCommand(lockRoomAndPriceQuery, conn, transaction))
                {
                    cmdRoom.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                    using var reader = cmdRoom.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException($"Không tìm thấy phòng mã #{roomId} trong hệ thống!");
                    }

                    roomNumber = reader.GetString(0);
                    roomStatus = reader.GetString(1).Trim().ToUpperInvariant();
                    pricePerNight = reader.GetDecimal(2);
                }

                EnsureRoomCanBeBooked(roomNumber, roomStatus, requiresReadyRoom);

                using (var cmdOverlap = new SqlCommand(overlapCheckQuery, conn, transaction))
                {
                    cmdOverlap.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                    cmdOverlap.Parameters.Add("@NewCheckIn", SqlDbType.DateTime2).Value = newBooking.CheckInDate;
                    cmdOverlap.Parameters.Add("@NewCheckOut", SqlDbType.DateTime2).Value = newBooking.CheckOutDate;

                    if (Convert.ToInt32(cmdOverlap.ExecuteScalar()) > 0)
                    {
                        throw new InvalidOperationException($"Phòng {roomNumber} đã có đơn đặt trùng lịch trong khoảng thời gian này!");
                    }
                }

                decimal subtotal = pricePerNight * nights;
                details.Add(new BookingDetail
                {
                    RoomId = roomId,
                    PricePerNight = pricePerNight,
                    NumberOfNights = nights,
                    Subtotal = subtotal
                });
            }

            decimal totalAmount = details.Sum(d => d.Subtotal);

            const string queryBooking = @"
                INSERT INTO dbo.Bookings (CustomerId, BookingDate, CheckInDate, CheckOutDate, Status, TotalAmount, CreatedBy, CreatedAt)
                OUTPUT INSERTED.BookingId
                VALUES (@CustomerId, GETDATE(), @CheckIn, @CheckOut, 'PENDING', @TotalAmount, @CreatedBy, GETDATE());";

            using (var cmd = new SqlCommand(queryBooking, conn, transaction))
            {
                cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = newBooking.CustomerId;
                cmd.Parameters.Add("@CheckIn", SqlDbType.DateTime2).Value = newBooking.CheckInDate;
                cmd.Parameters.Add("@CheckOut", SqlDbType.DateTime2).Value = newBooking.CheckOutDate;
                cmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = totalAmount;
                cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = newBooking.CreatedBy;

                newBooking.BookingId = Convert.ToInt32(cmd.ExecuteScalar());
                newBooking.Status = "PENDING";
                newBooking.TotalAmount = totalAmount;
                newBooking.BookingDetails = details;
            }

            const string queryDetail = @"
                INSERT INTO dbo.BookingDetails (BookingId, RoomId, PricePerNight, NumberOfNights, Subtotal)
                VALUES (@BookingId, @RoomId, @PricePerNight, @NumberOfNights, @Subtotal);";

            foreach (var detail in details)
            {
                detail.BookingId = newBooking.BookingId;
                using var cmdDetail = new SqlCommand(queryDetail, conn, transaction);
                cmdDetail.Parameters.Add("@BookingId", SqlDbType.Int).Value = newBooking.BookingId;
                cmdDetail.Parameters.Add("@RoomId", SqlDbType.Int).Value = detail.RoomId;
                cmdDetail.Parameters.Add("@PricePerNight", SqlDbType.Decimal).Value = detail.PricePerNight;
                cmdDetail.Parameters.Add("@NumberOfNights", SqlDbType.Int).Value = detail.NumberOfNights;
                cmdDetail.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = detail.Subtotal;
                cmdDetail.ExecuteNonQuery();
            }

            transaction.Commit();
            return newBooking;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void EnsureRoomCanBeBooked(string roomNumber, string roomStatus, bool requiresReadyRoom)
    {
        if (requiresReadyRoom && roomStatus != "AVAILABLE")
        {
            throw new InvalidOperationException($"Phòng {roomNumber} chưa sẵn sàng bàn giao hôm nay ({roomStatus}). Vui lòng kiểm tra lại danh sách và chọn phòng khác.");
        }

        if (roomStatus is "MAINTENANCE" or "OCCUPIED")
        {
            throw new InvalidOperationException($"Phòng {roomNumber} hiện đang ở trạng thái {roomStatus}, không thể đặt!");
        }
    }

    public bool Update(Booking booking)
    {
        if (booking == null) throw new ArgumentNullException(nameof(booking));

        const string query = @"
            UPDATE dbo.Bookings
            SET CheckInDate = @CheckInDate,
                CheckOutDate = @CheckOutDate,
                Status = @Status,
                TotalAmount = @TotalAmount
            WHERE BookingId = @BookingId;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);

        command.Parameters.Add("@BookingId", SqlDbType.Int).Value = booking.BookingId;
        command.Parameters.Add("@CheckInDate", SqlDbType.DateTime2).Value = booking.CheckInDate;
        command.Parameters.Add("@CheckOutDate", SqlDbType.DateTime2).Value = booking.CheckOutDate;
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = booking.Status;
        command.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = booking.TotalAmount;

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    public bool ConfirmPending(int bookingId)
    {
        const string sql = """
            UPDATE dbo.Bookings SET Status = 'CONFIRMED'
            WHERE BookingId = @id AND Status = 'PENDING';
            """;
        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = bookingId;
        connection.Open();
        return command.ExecuteNonQuery() == 1;
    }

    public bool UpdateStatus(int bookingId, string newStatus)
    {
        string normalizedStatus = newStatus.Trim().ToUpperInvariant();
        if (normalizedStatus == "CANCELLED")
            return CancelBooking(bookingId, 0m);

        const string query = @"
            UPDATE dbo.Bookings
            SET Status = @Status
            WHERE BookingId = @BookingId;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);

        command.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = normalizedStatus;

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    public bool CancelBooking(int bookingId, decimal confirmedRefund)
    {
        try
        {
            return CancelAndReleaseRooms(bookingId, confirmedRefund);
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            // Nhận phòng có thể đang giữ khóa đơn trước khi khóa phòng.
            return CancelAndReleaseRooms(bookingId, confirmedRefund);
        }
    }

    private static bool CancelAndReleaseRooms(int bookingId, decimal confirmedRefund)
    {
        const string selectRooms = @"
            SELECT DISTINCT RoomId
            FROM dbo.BookingDetails
            WHERE BookingId = @BookingId
            ORDER BY RoomId;";
        const string lockRoom = @"
            SELECT RoomId FROM dbo.Rooms WITH (UPDLOCK, ROWLOCK) WHERE RoomId = @RoomId;";
        const string cancelBooking = @"
            UPDATE dbo.Bookings WITH (UPDLOCK)
            SET Status = 'CANCELLED'
            WHERE BookingId = @BookingId
              AND Status IN ('PENDING', 'CONFIRMED');
            SELECT @@ROWCOUNT;";
        const string releaseRoom = @"
            UPDATE dbo.Rooms SET Status = 'AVAILABLE', StatusNote = NULL
            WHERE RoomId = @RoomId AND Status = 'RESERVED'
              AND NOT EXISTS (
                  SELECT 1 FROM dbo.BookingDetails d
                  INNER JOIN dbo.Bookings b ON b.BookingId = d.BookingId
                  WHERE d.RoomId = @RoomId AND b.Status IN ('PENDING', 'CONFIRMED', 'CHECKED_IN')
              );";

        using var connection = DatabaseConnection.GetConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
        var roomIds = new List<int>();
        using (var command = new SqlCommand(selectRooms, connection, transaction))
        {
            command.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
            using var reader = command.ExecuteReader();
            while (reader.Read())
                roomIds.Add(reader.GetInt32(0));
        }

        // Khóa phòng theo cùng thứ tự với tạo đơn để tuần tự hóa các thao tác trên cùng phòng.
        using (var command = new SqlCommand(lockRoom, connection, transaction))
        {
            var roomIdParameter = command.Parameters.Add("@RoomId", SqlDbType.Int);
            foreach (int roomId in roomIds)
            {
                roomIdParameter.Value = roomId;
                command.ExecuteScalar();
            }
        }

        using (var command = new SqlCommand(cancelBooking, connection, transaction))
        {
            command.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
            if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                return false;
        }

        // Khóa ghi trên đơn tuần tự hóa thao tác này với thu tiền tại PaymentRepository.
        if (PaymentRepository.ReadPaid(connection, transaction, bookingId) != confirmedRefund)
            return false;

        if (confirmedRefund > 0)
        {
            const string refundPayments = @"
                UPDATE dbo.Payments SET Status = 'REFUNDED'
                WHERE BookingId = @BookingId AND Status = 'COMPLETED' AND Amount > 0;";
            using var command = new SqlCommand(refundPayments, connection, transaction);
            command.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;
            command.ExecuteNonQuery();
        }

        using (var command = new SqlCommand(releaseRoom, connection, transaction))
        {
            var roomIdParameter = command.Parameters.Add("@RoomId", SqlDbType.Int);
            foreach (int roomId in roomIds)
            {
                roomIdParameter.Value = roomId;
                command.ExecuteNonQuery();
            }
        }

        transaction.Commit();
        return true;
    }

    public IEnumerable<BookingDetail> GetDetailsByBookingId(int bookingId)
    {
        var details = new List<BookingDetail>();
        const string query = @"
            SELECT bd.BookingDetailId, bd.BookingId, bd.RoomId, bd.PricePerNight, bd.NumberOfNights, bd.Subtotal,
                   r.RoomNumber, r.Floor, r.Status AS RoomStatus, r.Description AS RoomDescription,
                   rt.RoomTypeId, rt.Name AS RoomTypeName, rt.Capacity, rt.PricePerNight AS StandardPricePerNight
            FROM dbo.BookingDetails bd
            INNER JOIN dbo.Rooms r ON bd.RoomId = r.RoomId
            INNER JOIN dbo.RoomTypes rt ON r.RoomTypeId = rt.RoomTypeId
            WHERE bd.BookingId = @BookingId;";

        using var connection = DatabaseConnection.GetConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;

        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            details.Add(MapReaderToBookingDetail(reader));
        }

        return details;
    }

    private void PopulateBookingRelations(Booking booking, SqlConnection connection)
    {
        const string queryDetails = @"
            SELECT bd.BookingDetailId, bd.BookingId, bd.RoomId, bd.PricePerNight, bd.NumberOfNights, bd.Subtotal,
                   r.RoomNumber, r.Floor, r.Status AS RoomStatus, r.Description AS RoomDescription,
                   rt.RoomTypeId, rt.Name AS RoomTypeName, rt.Capacity, rt.PricePerNight AS StandardPricePerNight
            FROM dbo.BookingDetails bd
            INNER JOIN dbo.Rooms r ON bd.RoomId = r.RoomId
            INNER JOIN dbo.RoomTypes rt ON r.RoomTypeId = rt.RoomTypeId
            WHERE bd.BookingId = @BookingId;";

        using (var cmdDetails = new SqlCommand(queryDetails, connection))
        {
            cmdDetails.Parameters.Add("@BookingId", SqlDbType.Int).Value = booking.BookingId;
            using var reader = cmdDetails.ExecuteReader();
            booking.BookingDetails = new List<BookingDetail>();
            while (reader.Read())
            {
                booking.BookingDetails.Add(MapReaderToBookingDetail(reader, booking));
            }
        }

        const string queryPayments = @"
            SELECT PaymentId, BookingId, Amount, PaymentMethod, PaymentDate, Status
            FROM dbo.Payments
            WHERE BookingId = @BookingId
            ORDER BY PaymentDate ASC;";

        using (var cmdPayments = new SqlCommand(queryPayments, connection))
        {
            cmdPayments.Parameters.Add("@BookingId", SqlDbType.Int).Value = booking.BookingId;
            using var reader = cmdPayments.ExecuteReader();
            booking.Payments = new List<Payment>();
            while (reader.Read())
            {
                booking.Payments.Add(new Payment
                {
                    PaymentId = reader.GetInt32(reader.GetOrdinal("PaymentId")),
                    BookingId = reader.GetInt32(reader.GetOrdinal("BookingId")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                    PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod")),
                    PaymentDate = reader.GetDateTime(reader.GetOrdinal("PaymentDate")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    Booking = booking
                });
            }
        }
    }

    private static Booking MapReaderToBooking(SqlDataReader reader)
    {
        var booking = new Booking
        {
            BookingId = reader.GetInt32(reader.GetOrdinal("BookingId")),
            CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
            BookingDate = reader.GetDateTime(reader.GetOrdinal("BookingDate")),
            CheckInDate = reader.GetDateTime(reader.GetOrdinal("CheckInDate")),
            CheckOutDate = reader.GetDateTime(reader.GetOrdinal("CheckOutDate")),
            ActualCheckInAt = reader.IsDBNull(reader.GetOrdinal("ActualCheckInAt")) ? null : reader.GetDateTime(reader.GetOrdinal("ActualCheckInAt")),
            ActualCheckOutAt = reader.IsDBNull(reader.GetOrdinal("ActualCheckOutAt")) ? null : reader.GetDateTime(reader.GetOrdinal("ActualCheckOutAt")),
            Status = reader.GetString(reader.GetOrdinal("Status")),
            TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
            CreatedBy = reader.GetInt32(reader.GetOrdinal("CreatedBy")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            Customer = new Customer
            {
                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                FullName = reader.GetString(reader.GetOrdinal("CustomerName")),
                Phone = reader.GetString(reader.GetOrdinal("CustomerPhone")),
                IdentityNumber = reader.GetString(reader.GetOrdinal("CustomerIdentity"))
            }
        };

        if (!reader.IsDBNull(reader.GetOrdinal("StaffName")))
        {
            booking.CreatedByUser = new User
            {
                UserId = booking.CreatedBy,
                FullName = reader.GetString(reader.GetOrdinal("StaffName")),
                Username = reader.IsDBNull(reader.GetOrdinal("StaffUsername")) ? string.Empty : reader.GetString(reader.GetOrdinal("StaffUsername"))
            };
        }

        return booking;
    }

    private static BookingDetail MapReaderToBookingDetail(SqlDataReader reader, Booking? parentBooking = null)
    {
        var roomType = new RoomType
        {
            RoomTypeId = reader.GetInt32(reader.GetOrdinal("RoomTypeId")),
            Name = reader.GetString(reader.GetOrdinal("RoomTypeName")),
            Capacity = reader.GetInt32(reader.GetOrdinal("Capacity")),
            PricePerNight = reader.GetDecimal(reader.GetOrdinal("StandardPricePerNight"))
        };

        var room = new Room
        {
            RoomId = reader.GetInt32(reader.GetOrdinal("RoomId")),
            RoomNumber = reader.GetString(reader.GetOrdinal("RoomNumber")),
            RoomTypeId = roomType.RoomTypeId,
            Floor = reader.GetInt32(reader.GetOrdinal("Floor")),
            Status = reader.GetString(reader.GetOrdinal("RoomStatus")),
            Description = reader.IsDBNull(reader.GetOrdinal("RoomDescription")) ? null : reader.GetString(reader.GetOrdinal("RoomDescription")),
            RoomType = roomType
        };

        return new BookingDetail
        {
            BookingDetailId = reader.GetInt32(reader.GetOrdinal("BookingDetailId")),
            BookingId = reader.GetInt32(reader.GetOrdinal("BookingId")),
            RoomId = room.RoomId,
            PricePerNight = reader.GetDecimal(reader.GetOrdinal("PricePerNight")),
            NumberOfNights = reader.GetInt32(reader.GetOrdinal("NumberOfNights")),
            Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
            Booking = parentBooking,
            Room = room
        };
    }
}
