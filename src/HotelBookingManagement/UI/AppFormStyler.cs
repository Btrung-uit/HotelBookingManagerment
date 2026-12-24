using System.Drawing;
using System.Windows.Forms;

namespace HotelBookingManagement.UI;

/// <summary>
/// Chuẩn hóa màu nền, font, viền ô nhập và hành vi hiển thị của Form / UserControl theo Design System (Task UI04).
/// Giữ nguyên Location, Size, Anchor, Dock và AutoScale để bảo toàn bố cục ở mọi tỷ lệ DPI.
/// </summary>
public static class AppFormStyler
{
	public static readonly Color BackgroundColor = ColorTranslator.FromHtml("#F4F7FA");
	public static readonly Color SurfaceColor = Color.White;
	public static readonly Color ReadOnlyBackColor = ColorTranslator.FromHtml("#EDF1F4");
	public static readonly Color TextPrimaryColor = ColorTranslator.FromHtml("#172B3A");
	public static readonly Color TextSecondaryColor = ColorTranslator.FromHtml("#5B6B78");
	public static readonly Color BrandDarkColor = ColorTranslator.FromHtml("#15324B");

	/// <summary>
	/// Áp dụng chuẩn UI04 cho Form (nền trung tính, font Segoe UI, chuẩn hóa ô nhập liệu bên trong).
	/// </summary>
	public static void ApplyFormDefaults(Form form, bool centerParent = false)
	{
		if (form == null) return;

		form.BackColor = BackgroundColor;
		if (centerParent)
		{
			form.StartPosition = FormStartPosition.CenterParent;
		}

		StyleTextBoxesRecursive(form);
	}

	/// <summary>
	/// Áp dụng chuẩn UI04 cho UserControl (nền trung tính, chuẩn hóa ô nhập liệu bên trong).
	/// </summary>
	public static void ApplyControlDefaults(UserControl control)
	{
		if (control == null) return;

		control.BackColor = BackgroundColor;
		StyleTextBoxesRecursive(control);
	}

	/// <summary>
	/// Chuẩn hóa màu nền, viền và màu chữ cho TextBox (phân biệt rõ trạng thái ReadOnly).
	/// </summary>
	public static void StyleInput(TextBox textBox)
	{
		if (textBox == null) return;

		textBox.BorderStyle = BorderStyle.FixedSingle;
		if (textBox.ReadOnly)
		{
			textBox.BackColor = ReadOnlyBackColor;
			textBox.ForeColor = TextSecondaryColor;
		}
		else
		{
			textBox.BackColor = SurfaceColor;
			textBox.ForeColor = TextPrimaryColor;
		}
	}

	/// <summary>
	/// Duyệt đệ quy và áp dụng chuẩn viền/nền cho toàn bộ TextBox trong container.
	/// </summary>
	public static void StyleTextBoxesRecursive(Control container)
	{
		if (container == null) return;

		foreach (Control child in container.Controls)
		{
			if (child is TextBox textBox)
			{
				StyleInput(textBox);
			}
			else if (child.HasChildren)
			{
				StyleTextBoxesRecursive(child);
			}
		}
	}
}
