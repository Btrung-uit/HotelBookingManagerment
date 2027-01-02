namespace HotelBookingManagement.Business.Interfaces;

/// <summary>
/// Hợp đồng nghiệp vụ xác thực tài khoản và bảo mật mật khẩu.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Xác thực đăng nhập: kiểm tra username, password và trạng thái IsActive.
    /// </summary>
    /// <param name="username">Tên tài khoản người dùng nhập</param>
    /// <param name="password">Mật khẩu thô (chưa băm)</param>
    /// <param name="errorMessage">Thông báo lỗi trả về cho giao diện nếu đăng nhập thất bại</param>
    /// <returns>True nếu đăng nhập thành công; False nếu thất bại</returns>
    bool Login(string username, string password, out string errorMessage);

    /// <summary>
    /// Tạo hash PBKDF2 có salt và tham số phiên bản.
    /// </summary>
    /// <param name="rawPassword">Mật khẩu thô</param>
    /// <returns>Chuỗi hash PBKDF2 chứa salt và số vòng lặp</returns>
    string HashPassword(string rawPassword);
}
