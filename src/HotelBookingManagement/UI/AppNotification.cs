using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelBookingManagement.UI;

/// <summary>
/// Chuẩn hóa thông báo thành công (toast tự đóng), lỗi, cảnh báo và hộp thoại xác nhận theo Design System (Mục 5.6 - Task UI06).
/// </summary>
public static class AppNotification
{
	private static readonly Color SuccessBack = ColorTranslator.FromHtml("#E5F5EC");
	private static readonly Color SuccessFore = ColorTranslator.FromHtml("#21845B");
	private static readonly Color SuccessBorder = ColorTranslator.FromHtml("#B7E1C8");

	/// <summary>
	/// Hiển thị thông báo thành công dạng toast ngắn, tự đóng sau 2.6 giây (không chặn thao tác).
	/// </summary>
	public static void ShowSuccess(IWin32Window? owner, string message, string title = "Thành công")
	{
		try
		{
			Form? ownerForm = owner as Form ?? (owner as Control)?.FindForm() ?? Form.ActiveForm;
			var toast = new ToastForm(title, message, ownerForm);
			toast.Show(ownerForm);
		}
		catch
		{
			// Fallback nếu môi trường không cho phép tạo toast modeless
			Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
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

	private sealed class ToastForm : Form
	{
		private readonly System.Windows.Forms.Timer _closeTimer;

		public ToastForm(string title, string message, Form? ownerForm)
		{
			FormBorderStyle = FormBorderStyle.None;
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.Manual;
			TopMost = true;
			BackColor = SuccessBack;
			Padding = new Padding(14, 10, 14, 10);
			AutoSize = false;
			Size = new Size(340, 74);

			var lblTitle = new Label
			{
				AutoSize = false,
				Dock = DockStyle.Top,
				Height = 20,
				Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
				ForeColor = SuccessFore,
				Text = $"✓  {title}"
			};

			var lblMessage = new Label
			{
				AutoSize = false,
				Dock = DockStyle.Fill,
				Font = new Font("Segoe UI", 9F),
				ForeColor = ColorTranslator.FromHtml("#172B3A"),
				Text = message
			};

			Controls.Add(lblMessage);
			Controls.Add(lblTitle);

			Paint += (_, e) =>
			{
				using var pen = new Pen(SuccessBorder, 1);
				e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
			};

			void Dismiss(object? _, EventArgs __) => Close();
			Click += Dismiss;
			lblTitle.Click += Dismiss;
			lblMessage.Click += Dismiss;

			Rectangle area = ownerForm != null && ownerForm.Visible
				? ownerForm.Bounds
				: Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1024, 768);
			Location = new Point(
				Math.Max(area.Left + 12, area.Right - Width - 20),
				Math.Max(area.Top + 12, area.Bottom - Height - 20));

			_closeTimer = new System.Windows.Forms.Timer { Interval = 2600 };
			_closeTimer.Tick += (_, _) =>
			{
				_closeTimer.Stop();
				Close();
			};
			Shown += (_, _) => _closeTimer.Start();
			FormClosed += (_, _) => _closeTimer.Dispose();
		}

		protected override bool ShowWithoutActivation => true;
	}
}
