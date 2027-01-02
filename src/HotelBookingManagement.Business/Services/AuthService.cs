using System;
using HotelBookingManagement.Business.Interfaces;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Data.Repositories;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Business.Services;

/// <summary>
/// Xử lý toàn bộ logic nghiệp vụ đăng nhập, mã hóa mật khẩu và phân quyền.
/// </summary>
public class AuthService : IAuthService
{
	private readonly IUserRepository _userRepository;

	// Kỹ thuật Constructor Dependency Injection:
	// Nhận IUserRepository từ bên ngoài truyền vào, giúp tách biệt hoàn toàn Bussiness và Data
	public AuthService() : this(new UserRepository()) { }

	internal AuthService(IUserRepository userRepository)
	{
		_userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
	}

	public bool Login(string username, string password, out string errorMessage)
	{
		UserSession.Logout();
		errorMessage = string.Empty;

		// Bước 1: Validate dữ liệu đầu vào cơ bản
		if (string.IsNullOrWhiteSpace(username))
		{
			errorMessage = "Vui lòng nhập tên đăng nhâp!";
			return false;
		}
		if (username.Trim().Length > 50)
		{
			errorMessage = "Tên đăng nhập không hợp lệ.";
			return false;
		}

		if (string.IsNullOrWhiteSpace(password))
		{
			errorMessage = "Vui lòng nhập mật khẩu!";
			return false;
		}

		// Bước 2: Gọi tầng Data để truy vấn thông tin User từ Database
		var user = _userRepository.GetByUsername(username.Trim());
		if (user == null)
		{
			// Dùng chung câu thông báo để ngăn chặn kẻ xấu dò quét username
			errorMessage = "Tên đăng nhập hoặc mật khẩu không chính xác!";
			return false;
		}

		// Bước 3: Kiểm tra trạng thái tài khoản có bị khóa không
		if (!user.IsActive)
		{
			errorMessage = "Tài khoản của bạn đã bị vô hiệu hóa. Vui lòng liên hệ Quản lý!";
			return false;
		}
		if (user.UserId <= 0 || !(string.Equals(user.Role, "Manager", StringComparison.OrdinalIgnoreCase) ||
			string.Equals(user.Role, "Receptionist", StringComparison.OrdinalIgnoreCase)))
		{
			errorMessage = "Tài khoản không có quyền đăng nhập hợp lệ.";
			return false;
		}

        if (!PasswordHasher.Verify(password, user.PasswordHash, out bool legacy))
        {
            errorMessage = "Tên đăng nhập hoặc mật khẩu không chính xác!";
            return false;
        }
        if (legacy && !_userRepository.TryUpgradePassword(user.UserId, user.PasswordHash, PasswordHasher.Hash(password)))
        {
            errorMessage = "Tài khoản đã thay đổi, vui lòng đăng nhập lại.";
            return false;
        }
        // Re-read after verification to avoid starting a session from stale account state.
        var current = _userRepository.GetById(user.UserId);
        if (current == null || !current.IsActive || current.AuthVersion != user.AuthVersion ||
            !string.Equals(current.Role, user.Role, StringComparison.OrdinalIgnoreCase) ||
            (!legacy && !string.Equals(current.PasswordHash, user.PasswordHash, StringComparison.Ordinal)))
        {
            errorMessage = "Tài khoản đã thay đổi, vui lòng đăng nhập lại.";
            return false;
        }
        user = current;

		// Bước 5: Đăng nhập thành công -> Thiết lập phiên đăng nhập toàn cục
		UserSession.Login(user);
		return true;
	}

    /// <summary>Tạo hash mật khẩu có salt và hệ số công việc.</summary>
    public string HashPassword(string rawPassword) => PasswordHasher.Hash(rawPassword);
}
