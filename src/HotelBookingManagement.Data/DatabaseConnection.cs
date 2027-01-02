using Microsoft.Data.SqlClient;

namespace HotelBookingManagement.Data.Database;

public static class DatabaseConnection
{
    private static string? connectionString;

    public static string ConnectionString
    {
        get => connectionString ??= ConnectionSettings.Resolve();
        set => connectionString = value;
    }

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    /// <summary>Checks connection and supported schema before starting the application.</summary>
    public static bool TestConnection(out string message)
    {
        try
        {
            using var connection = GetConnection();
            connection.Open();
            CheckSchemaCompatibility(connection);
            message = $"Kết nối thành công tới Database [{connection.Database}] trên Server [{connection.DataSource}]!";
            return true;
        }
        catch (Exception ex)
        {
            message = $"Lỗi kết nối CSDL: {ex.Message}";
            return false;
        }
    }

    private static void CheckSchemaCompatibility(SqlConnection connection)
    {
        // T05 requires the user security migration before login or account management.
        using var command = connection.CreateCommand();
        command.CommandText = """
            IF EXISTS (
                SELECT 1 FROM (VALUES
                (N'dbo.Users',N'UserId'),
                (N'dbo.Users',N'Username'),
                (N'dbo.Users',N'PasswordHash'),
                (N'dbo.Users',N'FullName'),
                (N'dbo.Users',N'Role'),
                (N'dbo.Users',N'IsActive'),
                (N'dbo.Users',N'CreatedAt'),
                (N'dbo.Users',N'AuthVersion'),
                (N'dbo.Users',N'UpdatedAt'),
                (N'dbo.Customers',N'CustomerId'),
                (N'dbo.Customers',N'FullName'),
                (N'dbo.Customers',N'Phone'),
                (N'dbo.Customers',N'Email'),
                (N'dbo.Customers',N'IdentityNumber'),
                (N'dbo.Customers',N'Address'),
                (N'dbo.Customers',N'DateOfBirth'),
                (N'dbo.Customers',N'CreatedAt'),
                (N'dbo.RoomTypes',N'RoomTypeId'),
                (N'dbo.RoomTypes',N'Name'),
                (N'dbo.RoomTypes',N'Capacity'),
                (N'dbo.RoomTypes',N'PricePerNight'),
                (N'dbo.RoomTypes',N'Description'),
                (N'dbo.Rooms',N'RoomId'),
                (N'dbo.Rooms',N'RoomNumber'),
                (N'dbo.Rooms',N'RoomTypeId'),
                (N'dbo.Rooms',N'Floor'),
                (N'dbo.Rooms',N'Status'),
                (N'dbo.Rooms',N'Description'),
                (N'dbo.Rooms',N'StatusNote'),
                (N'dbo.Bookings',N'BookingId'),
                (N'dbo.Bookings',N'CustomerId'),
                (N'dbo.Bookings',N'BookingDate'),
                (N'dbo.Bookings',N'CheckInDate'),
                (N'dbo.Bookings',N'CheckOutDate'),
                (N'dbo.Bookings',N'ActualCheckInAt'),
                (N'dbo.Bookings',N'ActualCheckOutAt'),
                (N'dbo.Bookings',N'Status'),
                (N'dbo.Bookings',N'TotalAmount'),
                (N'dbo.Bookings',N'CreatedBy'),
                (N'dbo.Bookings',N'CreatedAt'),
                (N'dbo.BookingDetails',N'BookingDetailId'),
                (N'dbo.BookingDetails',N'BookingId'),
                (N'dbo.BookingDetails',N'RoomId'),
                (N'dbo.BookingDetails',N'PricePerNight'),
                (N'dbo.BookingDetails',N'NumberOfNights'),
                (N'dbo.BookingDetails',N'Subtotal'),
                (N'dbo.Payments',N'PaymentId'),
                (N'dbo.Payments',N'BookingId'),
                (N'dbo.Payments',N'Amount'),
                (N'dbo.Payments',N'PaymentMethod'),
                (N'dbo.Payments',N'PaymentDate'),
                (N'dbo.Payments',N'Status')
                ) expected(TableName,ColumnName)
                WHERE OBJECT_ID(expected.TableName,N'U') IS NULL
                   OR COL_LENGTH(expected.TableName,expected.ColumnName) IS NULL
            )
                THROW 50101, 'Database schema is not compatible with T05. Run the versioned migration before starting the app.', 1;

            IF NOT EXISTS (SELECT 1 FROM sys.columns c JOIN sys.default_constraints dc ON dc.object_id=c.default_object_id
                WHERE c.object_id=OBJECT_ID(N'dbo.Users') AND c.name=N'AuthVersion'
                    AND c.system_type_id=TYPE_ID(N'int') AND c.is_nullable=0 AND dc.name=N'DF_Users_AuthVersion')
                OR NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.Users') AND name=N'UpdatedAt'
                    AND system_type_id=TYPE_ID(N'datetime2') AND scale=7 AND is_nullable=1)
                OR NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.Users')
                    AND name=N'CK_Users_AuthVersion' AND is_disabled=0 AND is_not_trusted=0)
                THROW 50101, 'Database security schema is not compatible with T05.', 1;

            IF OBJECT_ID(N'dbo.SchemaVersions', N'U') IS NULL
                THROW 50102, 'Database migration version is not compatible with this application. Run the versioned migration.', 1;
            ELSE
            BEGIN
                EXEC sys.sp_executesql N'
                    IF (SELECT COUNT(*) FROM dbo.SchemaVersions) <> 3
                        OR NOT EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE MigrationId COLLATE Latin1_General_100_BIN2 = ''BASELINE_V1_0_4'' AND ScriptChecksum = ''9E1E23BE184FD2AD4259D834D817E230FF45393557D87C59CB2C1AA0427621A4'' AND Source IN (''LEGACY'',''FRESH''))
                        OR NOT EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE MigrationId COLLATE Latin1_General_100_BIN2 = ''M003_001_SchemaVersions'' AND ScriptChecksum = ''8B14A762230A4C09A592404A5C4389C9F783768611C8766C5203E83EB0338EA0'' AND Source = ''MIGRATION'')
                        OR NOT EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE MigrationId COLLATE Latin1_General_100_BIN2 = ''M005_001_UserSecurity'' AND ScriptChecksum = ''180C6A7876DD30FE9E698927B5B936609E694E52C21DBBCF2EED493EA24095C3'' AND Source = ''MIGRATION'')
                        THROW 50102, ''Database migration version is not compatible with this application.'', 1;';
            END;
            """;
        command.ExecuteNonQuery();
    }
}
