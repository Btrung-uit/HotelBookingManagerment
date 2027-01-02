using System.Security.Cryptography;
using System.Text;
using HotelBookingManagement.Business;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Tests;

[Collection("Authorization session")]
public sealed class StaffAccountServiceTests
{
    [Fact]
    public void PasswordHasher_UsesVersionedPbkdf2AndRejectsWrongOrMalformedHashes()
    {
        string hash = PasswordHasher.Hash("Correct horse battery staple");

        Assert.StartsWith("pbkdf2-sha256$600000$", hash);
        Assert.True(PasswordHasher.Verify("Correct horse battery staple", hash, out bool legacy));
        Assert.False(legacy);
        Assert.False(PasswordHasher.Verify("wrong password", hash, out _));
        Assert.False(PasswordHasher.Verify("password", "pbkdf2-sha256$bad$%%%$%%%", out _));
    }

    [Fact]
    public void Login_UpgradesLegacySha256OnlyAfterValidPasswordAndSuccessfulCompareAndSet()
    {
        var users = new FakeUserRepository();
        users.Add(1);
        users.SetHash(1, Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("test-password"))));
        var auth = new AuthService(users);

        Assert.False(auth.Login("staff1", "wrong-password", out _));
        Assert.Equal(64, users.GetHash(1).Length);
        Assert.True(auth.Login("staff1", "test-password", out var error), error);
        Assert.StartsWith("pbkdf2-sha256$", users.GetHash(1));
        Assert.True(UserSession.IsLoggedIn);
    }

    [Fact]
    public void Login_RejectsMissingBadPasswordLockedAndInvalidRoleAndClearsPriorSession()
    {
        var users = new FakeUserRepository();
        users.Add(1);
        users.Add(2, "Receptionist", active: false);
        users.Add(3, "Unknown");
        var auth = new AuthService(users);
        Assert.True(auth.Login("staff1", "test-password", out _));

        Assert.False(auth.Login("missing", "test-password", out _));
        Assert.False(UserSession.IsLoggedIn);
        Assert.False(auth.Login("staff1", "wrong-password", out _));
        Assert.False(auth.Login("staff2", "test-password", out _));
        Assert.False(auth.Login("staff3", "test-password", out _));
    }

    [Fact]
    public void StaffService_ManagerCanCreateUpdateResetAndListWithoutPasswordMaterial()
    {
        var users = AuthorizationTestSession.Login("Manager");
        var repository = new FakeStaffAccountRepository(users);
        var service = new StaffAccountService(repository, users);

        service.Create("front.desk", "Lê Tiếp Tân", "Receptionist", "Reception@123");
        var account = Assert.Single(service.List());
        Assert.Equal("front.desk", account.Username);
        Assert.DoesNotContain(typeof(StaffAccount).GetProperties(), p => p.Name.Contains("Password", StringComparison.OrdinalIgnoreCase));

        service.Update(account.UserId, "front.desk", "Lê Tiếp Tân 2", "Receptionist", isActive: true);
        service.ResetPassword(account.UserId, "NewReception@123");
        Assert.Equal("Lê Tiếp Tân 2", Assert.Single(service.List()).FullName);
    }

    [Fact]
    public void StaffService_ValidatesInputsAndRejectsDuplicateUsername()
    {
        var users = AuthorizationTestSession.Login("Manager");
        var repository = new FakeStaffAccountRepository(users);
        var service = new StaffAccountService(repository, users);
        service.Create("staff.two", "Nhân viên hai", "Receptionist", "Password@123");

        Assert.Throws<InvalidOperationException>(() => service.Create(" staff.two ", "Trùng", "Receptionist", "Password@123"));
        Assert.Throws<ArgumentException>(() => service.Create("invalid name", "Sai", "Receptionist", "Password@123"));
        Assert.Throws<ArgumentException>(() => service.Create("staff.three", "Sai", "Guest", "Password@123"));
        Assert.Throws<ArgumentException>(() => service.Create("staff.three", "Sai", "Manager", "short"));
    }

    [Fact]
    public void ReceptionistCannotUseStaffAccountService()
    {
        var users = AuthorizationTestSession.Login("Receptionist");
        var repository = new FakeStaffAccountRepository(users);
        var service = new StaffAccountService(repository, users);

        Assert.Throws<UnauthorizedAccessException>(() => service.List());
        Assert.Throws<UnauthorizedAccessException>(() => service.Create("new.staff", "Nhân viên", "Receptionist", "Password@123"));
        Assert.Throws<UnauthorizedAccessException>(() => service.SetActive(10, false));
    }

    [Fact]
    public void AccountChangesIncrementVersionAndInvalidateCurrentSession()
    {
        var users = AuthorizationTestSession.Login("Manager");
        var repository = new FakeStaffAccountRepository(users);
        var service = new StaffAccountService(repository, users);
        int initialVersion = users.GetById(1)!.AuthVersion;

        service.Create("second.manager", "Second Manager", "Manager", "Second@Password123");
        service.Update(1, "staff1", "Staff 1", "Receptionist", isActive: true);
        Assert.Equal(initialVersion + 1, users.GetById(1)!.AuthVersion);
        Assert.Throws<UnauthorizedAccessException>(() => new AuthorizationService(users).Demand(Permission.Staff));
        Assert.False(UserSession.IsLoggedIn);
    }

    [Fact]
    public void LastActiveManagerCannotBeDemotedOrLocked()
    {
        var users = AuthorizationTestSession.Login("Manager");
        var repository = new FakeStaffAccountRepository(users);
        var service = new StaffAccountService(repository, users);

        Assert.Throws<InvalidOperationException>(() => service.Update(1, "staff1", "Staff 1", "Receptionist", isActive: true));
        Assert.Throws<InvalidOperationException>(() => service.Update(1, "staff1", "Staff 1", "Manager", isActive: false));
        Assert.Throws<InvalidOperationException>(() => service.SetActive(1, false));
        Assert.True(users.GetById(1)!.IsActive);
        Assert.Equal("Manager", users.GetById(1)!.Role);
    }

    [Fact]
    public void Update_RejectsStaleAccountSnapshotInsteadOfOverwritingConcurrentEdit()
    {
        var users = AuthorizationTestSession.Login("Manager");
        var repository = new FakeStaffAccountRepository(users);
        var service = new StaffAccountService(repository, users);
        service.Create("stale.target", "Original Name", "Receptionist", "Password@123");
        var original = Assert.Single(service.List());

        service.Update(original.UserId, "stale.target", "Concurrent Name", "Receptionist", true);
        Assert.Throws<InvalidOperationException>(() =>
            service.Update(original.UserId, original.Username, "Stale Name", original.Role, original.IsActive, original));
        Assert.Equal("Concurrent Name", service.List().Single(a => a.UserId == original.UserId).FullName);
    }

    [Theory]
    [InlineData("Manager")]
    [InlineData("Receptionist")]
    public void ChangePasswordRequiresCurrentPasswordAndInvalidatesSession(string role)
    {
        var users = AuthorizationTestSession.Login(role);
        var repository = new FakeStaffAccountRepository(users);
        var service = new StaffAccountService(repository, users);

        Assert.Throws<ArgumentException>(() => service.ChangePassword("wrong", "NewPassword@123"));
        service.ChangePassword("test-password", "NewPassword@123");
        Assert.False(UserSession.IsLoggedIn);
        Assert.True(new AuthService(users).Login("staff1", "NewPassword@123", out var error), error);
    }

    private sealed class FakeStaffAccountRepository(FakeUserRepository users) : IStaffAccountRepository
    {
        private readonly object _gate = new();
        private readonly Dictionary<int, StaffAccount> _accounts = new();
        private int _nextId = 10;

        public IReadOnlyList<StaffAccount> List(int actorId, int version)
        {
            DemandManager(actorId, version);
            lock (_gate) return _accounts.Values.Select(Copy).ToArray();
        }

        public void Create(int actorId, int version, string username, string fullName, string role, string hash)
        {
            lock (_gate)
            {
                DemandManager(actorId, version);
                if (_accounts.Values.Any(a => a.Username.Equals(username, StringComparison.OrdinalIgnoreCase)) || users.GetByUsername(username) != null)
                    throw new InvalidOperationException("duplicate username");
                int id = _nextId++;
                _accounts[id] = new StaffAccount { UserId = id, Username = username, FullName = fullName, Role = role, IsActive = true, CreatedAt = DateTime.Now };
                var user = users.Add(id, role);
                user.Username = username;
                user.FullName = fullName;
                user.PasswordHash = hash;
                user.UpdatedAt = DateTime.Now;
                _accounts[id].UpdatedAt = user.UpdatedAt;
            }
        }

        public void Update(int actorId, int version, int id, string username, string fullName, string role, bool active, StaffAccount? expected = null)
        {
            lock (_gate)
            {
                DemandManager(actorId, version);
                if (users.GetByUsername(username) is { } duplicate && duplicate.UserId != id) throw new InvalidOperationException("duplicate username");
                if (expected != null && (!_accounts.TryGetValue(id, out var current) ||
                    current.Username != expected.Username || current.FullName != expected.FullName ||
                    current.Role != expected.Role || current.IsActive != expected.IsActive || current.UpdatedAt != expected.UpdatedAt))
                    throw new InvalidOperationException("stale account snapshot");
                var target = users.GetById(id) ?? throw new InvalidOperationException("account missing");
                if (string.Equals(target.Role, "Manager", StringComparison.Ordinal) && target.IsActive &&
                    (!active || !string.Equals(role, "Manager", StringComparison.Ordinal)) &&
                    CountManagers(excludingId: id) == 0)
                    throw new InvalidOperationException("cannot remove last active Manager");
                bool changed = target.Username != username || target.Role != role || target.IsActive != active;
                target.Username = username;
                target.FullName = fullName;
                target.Role = role;
                target.IsActive = active;
                if (changed) target.AuthVersion++;
                target.UpdatedAt = DateTime.Now;
                users.Replace(target);
                _accounts[id] = new StaffAccount { UserId = id, Username = username, FullName = fullName, Role = role, IsActive = active, CreatedAt = target.CreatedAt, UpdatedAt = target.UpdatedAt };
            }
        }

        public void ResetPassword(int actorId, int version, int id, string hash)
        {
            lock (_gate)
            {
                DemandManager(actorId, version);
                var target = users.GetById(id) ?? throw new InvalidOperationException("account missing");
                target.PasswordHash = hash;
                target.AuthVersion++;
                target.UpdatedAt = DateTime.Now;
                users.Replace(target);
                if (_accounts.TryGetValue(id, out var account)) account.UpdatedAt = target.UpdatedAt;
            }
        }

        public void SetActive(int actorId, int version, int id, bool active)
        {
            lock (_gate)
            {
                DemandManager(actorId, version);
                var target = users.GetById(id) ?? throw new InvalidOperationException("account missing");
                if (target.IsActive == active) return;
                if (target.IsActive && !active && target.Role == "Manager" && CountManagers(excludingId: id) == 0)
                    throw new InvalidOperationException("cannot deactivate last active Manager");
                target.IsActive = active;
                target.AuthVersion++;
                target.UpdatedAt = DateTime.Now;
                users.Replace(target);
                if (_accounts.TryGetValue(id, out var account))
                {
                    account.IsActive = active;
                    account.UpdatedAt = target.UpdatedAt;
                }
            }
        }

        public void ChangePassword(int actorId, int version, string oldHash, string newHash)
        {
            lock (_gate)
            {
                var target = DemandActor(actorId, version);
                if (!string.Equals(target.PasswordHash, oldHash, StringComparison.Ordinal)) throw new InvalidOperationException("password changed");
                target.PasswordHash = newHash;
                target.AuthVersion++;
                target.UpdatedAt = DateTime.Now;
                users.Replace(target);
            }
        }

        private User DemandManager(int actorId, int version)
        {
            var actor = DemandActor(actorId, version);
            if (actor.Role != "Manager") throw new UnauthorizedAccessException();
            return actor;
        }

        private User DemandActor(int actorId, int version)
        {
            var actor = users.GetById(actorId);
            if (actor == null || actor.AuthVersion != version || !actor.IsActive || actor.Role is not ("Manager" or "Receptionist"))
                throw new UnauthorizedAccessException();
            return actor;
        }
        private int CountManagers(int excludingId) => users.All().Count(u => u.UserId != excludingId && u.IsActive && u.Role == "Manager") +
            _accounts.Values.Count(a => a.UserId != excludingId && a.IsActive && a.Role == "Manager" && users.GetById(a.UserId) == null);
        private static StaffAccount Copy(StaffAccount a) => new() { UserId=a.UserId, Username=a.Username, FullName=a.FullName, Role=a.Role, IsActive=a.IsActive, CreatedAt=a.CreatedAt, UpdatedAt=a.UpdatedAt };
    }
}
