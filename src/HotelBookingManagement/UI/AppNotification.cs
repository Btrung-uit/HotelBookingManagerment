using System.Windows.Forms;

namespace HotelBookingManagement.UI;

/// <summary>
/// Chuẩn hóa thông báo thành công, lỗi, cảnh báo và hộp thoại xác nhận theo Design System (Mục 5.6 - Task UI06).
/// </summary>
public static class AppNotification
{
	public static void ShowSuccess(IWin32Window? owner, string message, string title = "Thành công")
	{
		Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
	}

	public static void ShowError(IWin32Window? owner, string message, string title = "Lỗi hệ thống")
	{
		Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
	}

	public static void ShowWarning(IWin32Window? owner, string message, string title = "Cảnh báo")
	{
		Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
	}

	public static void ShowInfo(IWin32Window? owner, string message, string title = "Thông báo")
	{
		Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
	}

	public static bool Confirm(IWin32Window? owner, string message, string title = "Xác nhận")
	{
		return Show(owner, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
	}

	/// <summary>
	/// Hộp thoại xác nhận thao tác xóa/hủy nguy hiểm, mặc định chọn nút No để tránh bấm nhầm Enter.
	/// </summary>
	public static bool ConfirmDanger(IWin32Window? owner, string message, string title = "Xác nhận thao tác")
	{
		var result = owner != null
			? MessageBox.Show(owner, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
			: MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
		return result == DialogResult.Yes;
	}

	private static DialogResult Show(
		IWin32Window? owner,
		string message,
		string title,
		MessageBoxButtons buttons,
		MessageBoxIcon icon)
	{
		return owner != null
			? MessageBox.Show(owner, message, title, buttons, icon)
			: MessageBox.Show(message, title, buttons, icon);
	}
}
