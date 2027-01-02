using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Business;
using HotelBookingManagement.Data.Database;
using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Models;
using Microsoft.Data.SqlClient;

string? expectedDatabaseOverride = null;
if (args.Length == 3 && args[0] == "--t05-lifecycle" && args[1] == "--database")
{
    string lifecycleDatabase = args[2];
    if (!System.Text.RegularExpressions.Regex.IsMatch(lifecycleDatabase, @"^HotelBookingDB_T05_[A-Za-z0-9_]+$"))
        throw new InvalidOperationException("T05 lifecycle requires an isolated HotelBookingDB_T05_<run> database.");
    string lifecycleConnection = ConnectionSettings.Resolve();
    var lifecycleBuilder = new SqlConnectionStringBuilder(lifecycleConnection);
    if (!string.Equals(lifecycleBuilder.InitialCatalog, lifecycleDatabase, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("T05 lifecycle connection target differs from the expected database.");
    using var lifecycleGuardConnection = new SqlConnection(lifecycleBuilder.ConnectionString);
    lifecycleGuardConnection.Open();
    using var lifecycleGuardCommand = new SqlCommand("SELECT DB_NAME();", lifecycleGuardConnection);
    if (!string.Equals(Convert.ToString(lifecycleGuardCommand.ExecuteScalar()), lifecycleDatabase, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("T05 lifecycle SQL context differs from the expected database.");
    Environment.SetEnvironmentVariable("HOTELBOOKING_CONNECTION_STRING", lifecycleBuilder.ConnectionString);
    expectedDatabaseOverride = lifecycleDatabase;
    args = Array.Empty<string>();
}

if (args.Length != 0)
{
    if (args.Length == 3 && args[0] == "--t05-staff-accounts" && args[1] == "--database")
    {
        string expectedDatabaseT05 = args[2];
        if (!System.Text.RegularExpressions.Regex.IsMatch(expectedDatabaseT05, @"^HotelBookingDB_T05_[A-Za-z0-9_]+$"))
            throw new InvalidOperationException("T05 smoke requires an isolated HotelBookingDB_T05_<run> database.");
        string t05Connection = ConnectionSettings.Resolve();
        var t05Builder = new SqlConnectionStringBuilder(t05Connection);
        if (!string.Equals(t05Builder.InitialCatalog, expectedDatabaseT05, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("T05 connection target differs from the expected isolated database.");
        using (var guardConnection = new SqlConnection(t05Builder.ConnectionString))
        {
            guardConnection.Open();
            using var guardCommand = new SqlCommand("SELECT DB_NAME();", guardConnection);
            if (!string.Equals(Convert.ToString(guardCommand.ExecuteScalar()), expectedDatabaseT05, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("T05 SQL context differs from the expected isolated database.");
        }
        DatabaseConnection.ConnectionString = t05Builder.ConnectionString;
        var authT05 = new AuthService();
        var accountService = new StaffAccountService();
        var usersT05 = new UserRepository();
        var managerT05 = usersT05.GetByUsername("admin") ?? throw new InvalidOperationException("T05 seeded Manager is missing.");
        var receptionistT05 = usersT05.GetByUsername("receptionist") ?? throw new InvalidOperationException("T05 seeded Receptionist is missing.");
        string originalHash = receptionistT05.PasswordHash;
        int originalVersion = receptionistT05.AuthVersion;
        DateTime? originalUpdatedAt = receptionistT05.UpdatedAt;
        int originalReceptionistBookings = CountCreatedBookings(t05Builder.ConnectionString, receptionistT05.UserId);
        string testUsername = $"t05_{Guid.NewGuid():N}";
        int createdUserId = 0;
        try
        {
            Check(authT05.Login("admin", "Admin@123", out var loginError), $"Manager login: {loginError}");
            accountService.Create(testUsername, "T05 Staff Fixture", "Receptionist", "OldPassword@123");
            var created = accountService.List().Single(a => a.Username == testUsername);
            createdUserId = created.UserId;
            Check(created.IsActive && created.Role == "Receptionist", "Manager created a Receptionist account");
            Check(authT05.Login(testUsername, "OldPassword@123", out var newAccountError), $"new account login: {newAccountError}");
            Check(!authT05.Login(testUsername, "wrong", out _), "new account rejects an incorrect password");
            Check(authT05.Login("admin", "Admin@123", out loginError), $"Manager relogin: {loginError}");
            AssertThrows<InvalidOperationException>(() => accountService.Create(testUsername, "Duplicate", "Receptionist", "Password@123"));
            Check(authT05.Login("receptionist", "Reception@123", out loginError), $"Receptionist login: {loginError}");
            AssertDenied(() => new StaffAccountService().Create($"denied_{Guid.NewGuid():N}", "Should Fail", "Receptionist", "Password@123"));
            Check(authT05.Login("admin", "Admin@123", out loginError), $"Manager relogin: {loginError}");

            accountService.Update(createdUserId, testUsername, "T05 Staff Renamed", "Manager", isActive: true, expected: created);
            AssertThrows<InvalidOperationException>(() => accountService.Update(createdUserId, created.Username, "Stale edit", created.Role, created.IsActive, created));
            Check(usersT05.GetById(createdUserId)?.Role == "Manager", "Manager changed account role");
            accountService.ResetPassword(createdUserId, "ResetPassword@123");
            Check(usersT05.GetById(createdUserId)?.AuthVersion >= 2, "role update and password reset advanced AuthVersion");
            Check(!authT05.Login(testUsername, "OldPassword@123", out _), "reset invalidated the old password");
            Check(authT05.Login(testUsername, "ResetPassword@123", out loginError), $"reset password accepted: {loginError}");
            var accountSelfService = new StaffAccountService();
            accountSelfService.ChangePassword("ResetPassword@123", "SelfChanged@123");
            Check(!UserSession.IsLoggedIn, "own password change invalidated the current session");
            Check(authT05.Login(testUsername, "SelfChanged@123", out loginError), $"self-changed password accepted: {loginError}");
            Check(authT05.Login("admin", "Admin@123", out loginError), $"Manager relogin after own password change: {loginError}");

            Check(authT05.Login("receptionist", "Reception@123", out loginError), $"legacy-upgrade login: {loginError}");
            using (var updateConnection = new SqlConnection(t05Builder.ConnectionString))
            {
                updateConnection.Open();
                using var legacy = new SqlCommand("UPDATE dbo.Users SET PasswordHash=@hash WHERE UserId=@id;", updateConnection);
                legacy.Parameters.AddWithValue("@hash", Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("Legacy@123"))));
                legacy.Parameters.AddWithValue("@id", receptionistT05.UserId);
                Check(legacy.ExecuteNonQuery() == 1, "legacy hash fixture installed");
            }
            Check(authT05.Login("receptionist", "Legacy@123", out loginError), $"legacy password accepted and upgraded: {loginError}");
            Check(usersT05.GetById(receptionistT05.UserId)?.PasswordHash.StartsWith("pbkdf2-sha256$", StringComparison.Ordinal) == true,
                "legacy SHA-256 hash upgraded to PBKDF2 after successful login");

            Check(authT05.Login("receptionist", "Legacy@123", out loginError), $"login before AuthVersion invalidation: {loginError}");
            using (var updateConnection = new SqlConnection(t05Builder.ConnectionString))
            {
                updateConnection.Open();
                using var invalidateSession = new SqlCommand("UPDATE dbo.Users SET AuthVersion=AuthVersion+1 WHERE UserId=@id;", updateConnection);
                invalidateSession.Parameters.AddWithValue("@id", receptionistT05.UserId);
                Check(invalidateSession.ExecuteNonQuery() == 1, "isolated session version fixture incremented");
            }
            AssertDenied(() => new RoomService().GetAllRooms());
            Check(!UserSession.IsLoggedIn, "version change invalidated the active Receptionist session");

            Check(authT05.Login("admin", "Admin@123", out loginError), $"Manager relogin: {loginError}");
            accountService.SetActive(createdUserId, false);
            Check(!usersT05.GetById(createdUserId)!.IsActive, "Manager locked the test account");
            Check(!authT05.Login(testUsername, "SelfChanged@123", out _), "locked account login rejected");
            Check(authT05.Login("admin", "Admin@123", out loginError), $"Manager relogin before unlock: {loginError}");
            accountService.SetActive(createdUserId, true);
            Check(authT05.Login(testUsername, "SelfChanged@123", out loginError), $"unlocked account login: {loginError}");
            Check(authT05.Login("admin", "Admin@123", out loginError), $"Manager relogin after unlock: {loginError}");

            accountService.Update(createdUserId, testUsername, "T05 Staff Renamed", "Receptionist", isActive: true);
            string secondManagerUsername = $"t05_manager_{Guid.NewGuid():N}";
            accountService.Create(secondManagerUsername, "Second Manager", "Manager", "SecondManager@123");
            var managers = accountService.List().Where(a => a.Role == "Manager" && a.IsActive).ToList();
            var secondManager = managers.Single(a => a.Username == secondManagerUsername);
            Check(managers.Count == 2, "concurrency fixture has exactly two active Managers");
            var firstActor = usersT05.GetById(managerT05.UserId)!;
            var secondActor = usersT05.GetById(secondManager.UserId)!;
            CheckConcurrentManagerLocks(t05Builder.ConnectionString, firstActor, secondActor);
            Check(authT05.Login("admin", "Admin@123", out loginError), $"Manager relogin after concurrency fixture: {loginError}");
            accountService.Update(secondManager.UserId, secondManager.Username, secondManager.FullName, "Receptionist", isActive: true);
            AssertThrows<InvalidOperationException>(() => accountService.Update(managerT05.UserId, managerT05.Username, managerT05.FullName, "Receptionist", isActive: true));
            AssertThrows<InvalidOperationException>(() => accountService.Update(managerT05.UserId, managerT05.Username, managerT05.FullName, "Manager", isActive: false));

            accountService.SetActive(receptionistT05.UserId, false);
            Check(!usersT05.GetById(receptionistT05.UserId)!.IsActive &&
                CountCreatedBookings(t05Builder.ConnectionString, receptionistT05.UserId) == originalReceptionistBookings,
                "locking a seeded employee preserved historical booking links");
            accountService.SetActive(receptionistT05.UserId, true);

            Check(CountCreatedBookings(t05Builder.ConnectionString, receptionistT05.UserId) == originalReceptionistBookings,
                "account role/password operations preserved booking history links");
            Console.WriteLine($"T05 STAFF ACCOUNT SMOKE PASS: Database={expectedDatabaseT05}; fixtureUserId={createdUserId}.");
        }
        finally
        {
            UserSession.Logout();
            using var restoreConnection = new SqlConnection(t05Builder.ConnectionString);
            restoreConnection.Open();
            using var restore = new SqlCommand("UPDATE dbo.Users SET PasswordHash=@hash, AuthVersion=@version, UpdatedAt=@updatedAt, IsActive=@active, Role=@role WHERE UserId=@id;", restoreConnection);
            restore.Parameters.AddWithValue("@hash", originalHash);
            restore.Parameters.AddWithValue("@version", originalVersion);
            restore.Parameters.AddWithValue("@updatedAt", (object?)originalUpdatedAt ?? DBNull.Value);
            restore.Parameters.AddWithValue("@id", receptionistT05.UserId);
            restore.Parameters.AddWithValue("@active", receptionistT05.IsActive);
            restore.Parameters.AddWithValue("@role", receptionistT05.Role);
            restore.ExecuteNonQuery();
        }
        return;
    }

    if (args.Length == 3 && args[0] == "--t04-authorization" && args[1] == "--database")
    {
        string expectedDatabaseT04 = args[2];
        if (!System.Text.RegularExpressions.Regex.IsMatch(expectedDatabaseT04, @"^HotelBookingDB_T04_[A-Za-z0-9_]+$"))
            throw new InvalidOperationException("T04 smoke requires an isolated HotelBookingDB_T04_<run> database.");
        string t04Connection = ConnectionSettings.Resolve();
        var t04Builder = new SqlConnectionStringBuilder(t04Connection);
        if (!string.Equals(t04Builder.InitialCatalog, expectedDatabaseT04, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("T04 connection target differs from the expected isolated database.");
        using (var guardConnection = new SqlConnection(t04Builder.ConnectionString))
        {
            guardConnection.Open();
            using var guardCommand = new SqlCommand("SELECT DB_NAME();", guardConnection);
            if (!string.Equals(Convert.ToString(guardCommand.ExecuteScalar()), expectedDatabaseT04, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("T04 SQL context differs from the expected isolated database.");
        }
        DatabaseConnection.ConnectionString = t04Builder.ConnectionString;
        var authT04 = new AuthService();
        var roomServiceT04 = new RoomService();
        var checkInServiceT04 = new CheckInService();
        var dashboardT04 = new DashboardService(new DashboardRepository());
        var userRepoT04 = new UserRepository();
        var receptionistT04 = userRepoT04.GetByUsername("receptionist") ?? throw new InvalidOperationException("T04 seeded Receptionist is missing.");
        Check(authT04.Login("receptionist", "Reception@123", out var loginErrorT04), $"Receptionist login: {loginErrorT04}");
        AssertDenied(() => roomServiceT04.CreateRoomType(new RoomType()));
        AssertDenied(() => dashboardT04.GetRevenueSummary(DateTime.Today, DateTime.Today));
        AssertDenied(() => checkInServiceT04.ProcessCheckOut(1, DateTime.Now, 1m, "CASH"));
        Check(authT04.Login("admin", "Admin@123", out loginErrorT04), $"Manager login: {loginErrorT04}");
        string typeNameT04 = $"T04 {Guid.NewGuid():N}";
        int typeIdT04 = roomServiceT04.CreateRoomType(new RoomType { Name = typeNameT04, Capacity = 1, PricePerNight = 1m });
        Check(typeIdT04 > 0 && roomServiceT04.DeleteRoomType(typeIdT04), "Manager direct service create and delete succeeded");

        try
        {
            Check(authT04.Login("receptionist", "Reception@123", out loginErrorT04), $"login before live role change: {loginErrorT04}");
            using (var updateConnection = new SqlConnection(t04Builder.ConnectionString))
            {
                updateConnection.Open();
                using var promote = new SqlCommand("UPDATE dbo.Users SET Role = 'Manager' WHERE UserId = @UserId;", updateConnection);
                promote.Parameters.AddWithValue("@UserId", receptionistT04.UserId);
                Check(promote.ExecuteNonQuery() == 1, "isolated Receptionist fixture promoted");
            }
            int promotedTypeId = roomServiceT04.CreateRoomType(new RoomType { Name = $"T04 promoted {Guid.NewGuid():N}", Capacity = 1, PricePerNight = 1m });
            Check(promotedTypeId > 0, "active session recognized live Manager role after database change");
            Check(roomServiceT04.DeleteRoomType(promotedTypeId), "promoted Manager removed the temporary room type");
            using (var updateConnection = new SqlConnection(t04Builder.ConnectionString))
            {
                updateConnection.Open();
                using var demote = new SqlCommand("UPDATE dbo.Users SET Role = 'Receptionist' WHERE UserId = @UserId;", updateConnection);
                demote.Parameters.AddWithValue("@UserId", receptionistT04.UserId);
                Check(demote.ExecuteNonQuery() == 1, "isolated Manager fixture demoted");
            }
            AssertDenied(() => roomServiceT04.CreateRoomType(new RoomType { Name = $"T04 demoted {Guid.NewGuid():N}", Capacity = 1, PricePerNight = 1m }));
            using (var updateConnection = new SqlConnection(t04Builder.ConnectionString))
            {
                updateConnection.Open();
                using var lockAccount = new SqlCommand("UPDATE dbo.Users SET IsActive = 0 WHERE UserId = @UserId;", updateConnection);
                lockAccount.Parameters.AddWithValue("@UserId", receptionistT04.UserId);
                Check(lockAccount.ExecuteNonQuery() == 1, "isolated Receptionist fixture locked");
            }
            AssertDenied(() => roomServiceT04.ApplyStatusAction(1, "CLEANING", RoomStatusAction.FinishCleaning));
            Check(!UserSession.IsLoggedIn, "locked account invalidated the live session");
        }
        finally
        {
            using var restoreConnection = new SqlConnection(t04Builder.ConnectionString);
            restoreConnection.Open();
            using var restore = new SqlCommand("UPDATE dbo.Users SET Role = @Role, IsActive = @IsActive WHERE UserId = @UserId;", restoreConnection);
            restore.Parameters.AddWithValue("@Role", receptionistT04.Role);
            restore.Parameters.AddWithValue("@IsActive", receptionistT04.IsActive);
            restore.Parameters.AddWithValue("@UserId", receptionistT04.UserId);
            restore.ExecuteNonQuery();
            UserSession.Logout();
        }
        Console.WriteLine($"T04 AUTHORIZATION SMOKE PASS: Database={expectedDatabaseT04}; ReceptionistId={receptionistT04.UserId}.");
        return;
    }

    // Read-only T03 probe: exercise the exact app configuration and startup path.
    if (args.Length != 3 || args[0] != "--connection-only" || args[1] != "--database")
        throw new ArgumentException("Usage: --connection-only --database HotelBookingDB_T03_<run>");
    string probeDatabase = args[2];
    if (!System.Text.RegularExpressions.Regex.IsMatch(probeDatabase, @"^HotelBookingDB_T03_[A-Za-z0-9_]+$"))
        throw new InvalidOperationException("Connection probe requires an isolated T03 database.");

    string resolved = ConnectionSettings.Resolve();
    var probeBuilder = new SqlConnectionStringBuilder(resolved);
    if (!string.Equals(probeBuilder.InitialCatalog, probeDatabase, StringComparison.Ordinal))
        throw new InvalidOperationException("Connection probe target differs from the expected database.");

    using (var probeConnection = new SqlConnection(resolved))
    {
        probeConnection.Open();
        using var guard = new SqlCommand("SELECT DB_NAME();", probeConnection);
        if (!string.Equals(Convert.ToString(guard.ExecuteScalar()), probeDatabase, StringComparison.Ordinal))
            throw new InvalidOperationException("Connection probe SQL context differs from the expected database.");
    }

    DatabaseConnection.ConnectionString = resolved;
    Check(DatabaseConnection.TestConnection(out string message), message);
    var admin = new UserRepository().GetByUsername("admin");
    Check(admin is { IsActive: true, Role: "Manager" }, "demo Manager account is active and readable");
    Console.WriteLine($"PASS: T03 application configuration and startup schema guard for {probeDatabase}.");
    return;
}

string expectedDatabase = expectedDatabaseOverride ?? "HotelBookingDB_T01";
string? connectionString = Environment.GetEnvironmentVariable("HOTELBOOKING_CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Set HOTELBOOKING_CONNECTION_STRING to the dedicated T01 test database.");

var builder = new SqlConnectionStringBuilder(connectionString);
if (!string.Equals(builder.InitialCatalog, expectedDatabase, StringComparison.OrdinalIgnoreCase))
    throw new InvalidOperationException($"Refusing to run: Initial Catalog must be {expectedDatabase}.");

using (var guardConnection = new SqlConnection(builder.ConnectionString))
{
    guardConnection.Open();
    using var guardCommand = new SqlCommand("SELECT DB_NAME();", guardConnection);
    string actualDatabase = Convert.ToString(guardCommand.ExecuteScalar()) ?? string.Empty;
    if (!string.Equals(actualDatabase, expectedDatabase, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException($"Refusing to write: SQL Server reports DB_NAME()={actualDatabase}.");
    Console.WriteLine($"Database guard passed: {actualDatabase} on {builder.DataSource}.");
}

DatabaseConnection.ConnectionString = builder.ConnectionString;

static void Check(bool condition, string assertion)
{
    if (!condition) throw new InvalidOperationException($"ASSERTION FAILED: {assertion}");
    Console.WriteLine($"PASS: {assertion}");
}

static void CheckConcurrentManagerLocks(string connectionString, User first, User second)
{
    // Distinct actor snapshots model two WinForms processes; the DAL must serialize the writes.
    using var start = new Barrier(2);
    Task<bool> Attempt(User actor, User target) => Task.Run(() =>
    {
        if (!start.SignalAndWait(TimeSpan.FromSeconds(10))) throw new TimeoutException("Concurrency fixture did not start.");
        try
        {
            new StaffAccountRepository().SetActive(actor.UserId, actor.AuthVersion, target.UserId, false);
            return true;
        }
        catch (UnauthorizedAccessException) { return false; }
        catch (InvalidOperationException) { return false; }
    });
    try
    {
        var firstAttempt = Attempt(first, second);
        var secondAttempt = Attempt(second, first);
        Task.WaitAll(firstAttempt, secondAttempt);
        Check(firstAttempt.Result != secondAttempt.Result, "concurrent Manager lock attempts allow exactly one write");
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var count = new SqlCommand("SELECT COUNT(*) FROM dbo.Users WHERE Role='Manager' AND IsActive=1;", connection);
        Check(Convert.ToInt32(count.ExecuteScalar()) == 1, "concurrent account operations preserved one active Manager");
    }
    finally
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        foreach (var user in new[] { first, second })
        {
            using var restore = new SqlCommand("UPDATE dbo.Users SET IsActive=@active, AuthVersion=@version, UpdatedAt=@updatedAt WHERE UserId=@id;", connection);
            restore.Parameters.AddWithValue("@active", user.IsActive);
            restore.Parameters.AddWithValue("@version", user.AuthVersion);
            restore.Parameters.AddWithValue("@updatedAt", (object?)user.UpdatedAt ?? DBNull.Value);
            restore.Parameters.AddWithValue("@id", user.UserId);
            Check(restore.ExecuteNonQuery() == 1, "restored isolated concurrency account");
        }
    }
}

static void AssertDenied(Action operation)
{
    try
    {
        operation();
    }
    catch (UnauthorizedAccessException)
    {
        Console.WriteLine("PASS: direct unauthorized service call rejected");
        return;
    }
    throw new InvalidOperationException("ASSERTION FAILED: unauthorized direct service call was accepted.");
}

static void AssertThrows<TException>(Action operation) where TException : Exception
{
    try
    {
        operation();
    }
    catch (TException)
    {
        Console.WriteLine($"PASS: expected {typeof(TException).Name} was thrown");
        return;
    }
    throw new InvalidOperationException($"ASSERTION FAILED: expected {typeof(TException).Name}.");
}

static int CountCreatedBookings(string connectionString, int userId)
{
    using var connection = new SqlConnection(connectionString);
    connection.Open();
    using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Bookings WHERE CreatedBy=@UserId;", connection);
    command.Parameters.AddWithValue("@UserId", userId);
    return Convert.ToInt32(command.ExecuteScalar());
}

var customers = new CustomerRepository();
var rooms = new RoomRepository();
var users = new UserRepository();
var bookingService = new BookingService();
var paymentService = new PaymentService();
var checkInService = new CheckInService();
var roomService = new RoomService();

var actor = users.GetByUsername("admin") ?? throw new InvalidOperationException("Seeded admin user not found.");
Check(actor.IsActive, $"seeded actor {actor.Username} is active (UserId={actor.UserId})");
Check(new AuthService().Login(actor.Username, "Admin@123", out var actorLoginError), $"service session login: {actorLoginError}");

var room = bookingService.GetAvailableRooms(DateTime.Today, DateTime.Today.AddDays(1), 0)
        .FirstOrDefault(r => r.Status == "AVAILABLE" && r.RoomType?.PricePerNight > 0m)
    ?? throw new InvalidOperationException("No AVAILABLE room in T01 DB; fresh seed room is required.");
Check(room.RoomType is not null, $"selected room {room.RoomNumber} has a room type");

string runId = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
var customer = new Customer
{
    FullName = $"T01 Smoke {runId}",
    Phone = $"09{runId[^8..]}",
    IdentityNumber = $"T01{runId}",
    Email = null,
    CreatedAt = DateTime.Now
};
int customerId = customers.Add(customer);
Check(customerId > 0, $"created unique customer fixture CustomerId={customerId}");

DateTime checkInDate = DateTime.Today;
DateTime checkOutDate = checkInDate.AddDays(1);
var booking = new Booking
{
    CustomerId = customerId,
    BookingDate = DateTime.Now,
    CheckInDate = checkInDate,
    CheckOutDate = checkOutDate,
    CreatedBy = actor.UserId,
    Status = "PENDING",
    BookingDetails = new List<BookingDetail>
    {
        new()
        {
            RoomId = room.RoomId,
            PricePerNight = room.RoomType!.PricePerNight,
            NumberOfNights = 1,
            Subtotal = room.RoomType.PricePerNight
        }
    }
};
var createdBooking = bookingService.CreateBooking(booking, new List<int> { room.RoomId })
    ?? throw new InvalidOperationException("BookingService.CreateBooking returned null.");
int bookingId = createdBooking.BookingId;
Check(bookingId > 0, $"created one-night booking BookingId={bookingId} Room={room.RoomNumber}");

paymentService.ConfirmBooking(bookingId);
var confirmed = paymentService.Find(bookingId);
Check(confirmed.Status == "CONFIRMED", "confirmation persisted as CONFIRMED");

decimal roomCharge = room.RoomType.PricePerNight;
decimal deposit = decimal.Round(roomCharge / 2m, 2, MidpointRounding.AwayFromZero);
if (deposit <= 0m || deposit >= roomCharge)
    throw new InvalidOperationException($"Room rate {roomCharge} cannot produce a positive partial deposit.");
int depositPaymentId = paymentService.Collect(confirmed, deposit, "CASH");
Check(depositPaymentId > 0, $"collected partial deposit {deposit:N2} (PaymentId={depositPaymentId})");

DateTime actualNow = DateTime.Now;
DateTime actualCheckIn = actualNow.TimeOfDay > TimeSpan.FromMinutes(1)
    ? actualNow.AddMinutes(-1)
    : DateTime.Today;
Check(checkInService.ProcessCheckIn(bookingId, actualCheckIn), "check-in transaction succeeded");
var checkedIn = checkInService.GetBookingForCheckIn(bookingId);
Check(checkedIn.Status == "CHECKED_IN", "check-in status persisted as CHECKED_IN");
Check(rooms.GetById(room.RoomId)?.Status == "OCCUPIED", "check-in set room to OCCUPIED");

const decimal surcharge = 125000m;
DateTime actualCheckOut = DateTime.Now;
decimal finalBill = checkInService.CalculateFinalBill(checkedIn, actualCheckOut, surcharge);
decimal remaining = finalBill - deposit;
Check(finalBill == roomCharge + surcharge, $"calculated bill {finalBill:N2} equals room charge {roomCharge:N2} plus surcharge {surcharge:N2}");
Check(checkInService.ProcessCheckOut(bookingId, actualCheckOut, surcharge, "CASH", remaining), "checkout transaction succeeded");

var completed = checkInService.GetBookingForCheckIn(bookingId);
var finalPayments = new PaymentRepository().GetByBookingId(bookingId).ToList();
decimal paid = finalPayments.Where(p => p.Status == "COMPLETED").Sum(p => p.Amount);
decimal finalRemaining = completed.TotalAmount - paid;
Check(completed.Status == "COMPLETED", "checkout status persisted as COMPLETED");
Check(completed.ActualCheckInAt == actualCheckIn && completed.ActualCheckOutAt == actualCheckOut,
    "actual check-in and check-out timestamps persisted");
Check(completed.TotalAmount == finalBill, $"final booking total {completed.TotalAmount:N2} equals one night plus surcharge {finalBill:N2}");
Check(finalPayments.Count == 2 && finalPayments.All(p => p.Status == "COMPLETED"), "payment history contains deposit and checkout balance, both COMPLETED");
Check(finalPayments.Single(p => p.PaymentId == depositPaymentId).Amount == deposit
      && finalPayments.Single(p => p.PaymentId != depositPaymentId).Amount == remaining,
    $"payment amounts match deposit {deposit:N2} and checkout balance {remaining:N2}");
Check(paid == finalBill && finalRemaining == 0m, $"paid={paid:N2}; remaining={finalRemaining:N2}");
Check(rooms.GetById(room.RoomId)?.Status == "CLEANING", "checkout moved room to CLEANING");

Check(roomService.ApplyStatusAction(room.RoomId, "CLEANING", RoomStatusAction.FinishCleaning), "FinishCleaning action succeeded");
Check(rooms.GetById(room.RoomId)?.Status == "AVAILABLE", "finished cleaning moved room to AVAILABLE");

Console.WriteLine($"SMOKE PASS: CustomerId={customerId}; BookingId={bookingId}; Room={room.RoomNumber}; DepositPaymentId={depositPaymentId}; paymentCount={finalPayments.Count}; finalBill={finalBill:N2}; remaining={finalRemaining:N2}.");
