using System;
using System.Windows.Forms;
using HotelBookingManagement.Business;
using HotelBookingManagement.Business.Interfaces;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.UI;

namespace HotelBookingManagement.Forms
{
	public partial class LoginForm : Form
	{
		private readonly IAuthService _authService;
		public LoginForm()
		{
			InitializeComponent();
			_authService = new AuthService();
		}

		private void LoginForm_Load(object sender, EventArgs e)
		{
			StartPosition = FormStartPosition.CenterScreen;
			this.FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			AcceptButton = btnLogin;
			CancelButton = btnExit;
			AppFormStyler.ApplyFormDefaults(this);
			AppButtonStyler.Apply(btnLogin, AppButtonVariant.Primary, preserveFont: true);
			AppButtonStyler.Apply(btnExit, AppButtonVariant.Secondary, preserveFont: true);
		}

		private void btnLogin_Click(object sender, EventArgs e)
		{
			lbErorrMessage.Text = string.Empty;

			string username  = tbUsername.Text.Trim();
			string password = tbPassword.Text;

			// Gọi tầng BLL để xác thực tài khoản và băm mật khẩu
			bool authenticated;
			string errorMessage;
			try
			{
				authenticated = _authService.Login(username, password, out errorMessage);
			}
			catch (Exception)
			{
				UserSession.Logout();
				authenticated = false;
				errorMessage = "Không thể xác thực tài khoản. Vui lòng kiểm tra kết nối cơ sở dữ liệu và thử lại.";
			}
			if (authenticated)
			{
				// Đánh dấu kết quả OK và đóng Login Form để chuyển sang form chính
				this.DialogResult = DialogResult.OK;
				this.Close();
			}
			else
			{
				// Đăng nhập thất bại -> Hiển thị lỗi màu đỏ lên form
				lbErorrMessage.Text = errorMessage;
				tbPassword.Clear();
				tbPassword.Focus();
			}
		}

		private void btnExit_Click(object sender, EventArgs e)
		{
			this.DialogResult = DialogResult.Cancel;
			this.Close();
		}

		private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
		{
			// Tích chọn: Hiện mật khẩu; Bỏ tích: che bằng chấm tròn đen
			tbPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
		}
	}
}
