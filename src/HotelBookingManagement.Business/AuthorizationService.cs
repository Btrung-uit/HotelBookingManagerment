using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Models;
namespace HotelBookingManagement.Business;
public enum Permission { Staff, Manager }
public sealed class AuthorizationService
{
    private readonly IUserRepository _users;
    public AuthorizationService() : this(new UserRepository()) { }

    internal AuthorizationService(IUserRepository? users) => _users = users ?? new UserRepository();
    public User Demand(Permission permission, int? actorId = null)
    {
        int? id = UserSession.UserId;
        if (!id.HasValue || id <= 0 || (actorId.HasValue && actorId != id))
            throw new UnauthorizedAccessException("Phiên đăng nhập không hợp lệ hoặc nhân viên không khớp.");
        var user = _users.GetById(id.Value);
        if (user == null || user.UserId != id || !user.IsActive || UserSession.CurrentUser == null || user.AuthVersion != UserSession.AuthVersion ||
            !(string.Equals(user.Role, "Manager", StringComparison.OrdinalIgnoreCase) || string.Equals(user.Role, "Receptionist", StringComparison.OrdinalIgnoreCase)))
        {
            UserSession.Logout();
            throw new UnauthorizedAccessException("Tài khoản không còn hoạt động hoặc không có quyền hợp lệ.");
        }
        UserSession.Refresh(user);
        if (permission == Permission.Manager && !string.Equals(user.Role, "Manager", StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Thao tác này chỉ dành cho Quản lý.");
        if (permission != Permission.Manager && permission != Permission.Staff)
            throw new UnauthorizedAccessException("Quyền yêu cầu không hợp lệ.");
        return user;
    }
}
