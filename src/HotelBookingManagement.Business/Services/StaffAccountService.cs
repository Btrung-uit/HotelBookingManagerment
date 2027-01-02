using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Business.Services;

public sealed class StaffAccountService
{
    private readonly IStaffAccountRepository _accounts;
    private readonly IUserRepository _users;

    public StaffAccountService() : this(new StaffAccountRepository(), new UserRepository()) { }

    internal StaffAccountService(IStaffAccountRepository accounts, IUserRepository users)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _users = users ?? throw new ArgumentNullException(nameof(users));
    }

    private (int id, int version) Session(Permission permission)
    {
        var user = new AuthorizationService(_users).Demand(permission);
        return (user.UserId, user.AuthVersion);
    }

    private static string Username(string value)
    {
        value = value?.Trim() ?? "";
        if (value.Length is < 1 or > 50 || value.Any(c => !(char.IsAsciiLetterOrDigit(c) || c == '.' || c == '_' || c == '-')))
            throw new ArgumentException("Tên đăng nhập dài 1–50 ký tự, chỉ gồm chữ không dấu, số, dấu chấm, gạch dưới hoặc gạch ngang.");
        return value;
    }

    private static string Name(string value)
    {
        value = value?.Trim() ?? "";
        if (value.Length is < 1 or > 100)
            throw new ArgumentException("Họ tên phải có từ 1 đến 100 ký tự.");
        return value;
    }

    private static string Role(string value) => value is "Manager" or "Receptionist"
        ? value : throw new ArgumentException("Vai trò không hợp lệ.");

    private static void Password(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length < 8 || value.Length > 256)
            throw new ArgumentException("Mật khẩu phải có từ 8 đến 256 ký tự và không chỉ gồm khoảng trắng.");
    }

    private static void Id(int id)
    {
        if (id <= 0) throw new ArgumentException("Mã tài khoản không hợp lệ.");
    }

    public IReadOnlyList<StaffAccount> List()
    {
        var (id, version) = Session(Permission.Manager);
        return _accounts.List(id, version);
    }

    public void Create(string username, string fullName, string role, string password)
    {
        var (id, version) = Session(Permission.Manager);
        username = Username(username);
        fullName = Name(fullName);
        role = Role(role);
        Password(password);
        _accounts.Create(id, version, username, fullName, role, PasswordHasher.Hash(password));
    }

    public void Update(int userId, string username, string fullName, string role, bool isActive, StaffAccount? expected = null)
    {
        var (id, version) = Session(Permission.Manager);
        Id(userId);
        if (expected != null && expected.UserId != userId)
            throw new ArgumentException("Thông tin tài khoản đã chọn không khớp.");
        var existing = _users.GetById(userId);
        if (existing == null) throw new InvalidOperationException("Không tìm thấy tài khoản.");
        // Preserve an unchanged legacy username even if it predates the new naming rules.
        if (!string.Equals(username, existing.Username, StringComparison.Ordinal))
            username = Username(username);
        _accounts.Update(id, version, userId, username, Name(fullName), Role(role), isActive, expected);
    }

    public void SetActive(int userId, bool active)
    {
        var (id, version) = Session(Permission.Manager);
        Id(userId);
        _accounts.SetActive(id, version, userId, active);
    }

    public void ResetPassword(int userId, string password)
    {
        var (id, version) = Session(Permission.Manager);
        Id(userId);
        Password(password);
        _accounts.ResetPassword(id, version, userId, PasswordHasher.Hash(password));
    }

    public void ChangePassword(string currentPassword, string newPassword)
    {
        var (id, version) = Session(Permission.Staff);
        if (string.IsNullOrEmpty(currentPassword))
            throw new ArgumentException("Vui lòng nhập mật khẩu hiện tại.");
        Password(newPassword);
        var user = _users.GetById(id);
        if (user == null || !user.IsActive || user.AuthVersion != version)
            throw new UnauthorizedAccessException("Phiên đăng nhập không còn hợp lệ.");
        if (!PasswordHasher.Verify(currentPassword, user.PasswordHash, out _))
            throw new ArgumentException("Mật khẩu hiện tại không chính xác.");
        _accounts.ChangePassword(id, version, user.PasswordHash, PasswordHasher.Hash(newPassword));
        UserSession.Logout();
    }
}
