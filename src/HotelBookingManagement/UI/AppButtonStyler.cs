using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace HotelBookingManagement.UI;

/// <summary>
/// Các biến thể nút bấm chuẩn theo Design System (Mục 5.1 - Task UI03).
/// </summary>
public enum AppButtonVariant
{
	Primary,
	Secondary,
	Tertiary,
	Danger,
	Success
}

/// <summary>
/// Chuẩn hóa giao diện và trạng thái nút bấm (mặc định, hover, pressed, disabled, loading) toàn hệ thống (Task UI03).
/// </summary>
public static class AppButtonStyler
{
	private static readonly Color PrimaryBack = ColorTranslator.FromHtml("#087E8B");
	private static readonly Color PrimaryHover = ColorTranslator.FromHtml("#066873");
	private static readonly Color PrimaryLight = ColorTranslator.FromHtml("#DDF3F3");
	private static readonly Color SurfaceBack = Color.White;
	private static readonly Color BorderColor = ColorTranslator.FromHtml("#DCE4EA");
	private static readonly Color TextPrimary = ColorTranslator.FromHtml("#172B3A");
	private static readonly Color DangerBack = ColorTranslator.FromHtml("#B93838");
	private static readonly Color DangerHover = ColorTranslator.FromHtml("#992B2B");
	private static readonly Color SuccessBack = ColorTranslator.FromHtml("#21845B");
	private static readonly Color SuccessHover = ColorTranslator.FromHtml("#1A6B4A");
	internal static readonly Color DisabledBack = ColorTranslator.FromHtml("#E7ECEF");
	internal static readonly Color DisabledText = ColorTranslator.FromHtml("#91A0AA");

	private sealed class ButtonState
	{
		public AppButtonVariant Variant { get; set; }
		public bool Hooked { get; set; }
		public bool IsLoading { get; set; }
		public string? OriginalText { get; set; }
		public bool WasEnabled { get; set; }
	}

	private static readonly ConditionalWeakTable<Button, ButtonState> States = new();

	/// <summary>
	/// Áp dụng biến thể chuẩn UI03 cho một Button mà không làm thay đổi vị trí, kích thước hay tỷ lệ DPI.
	/// </summary>
	public static void Apply(Button button, AppButtonVariant variant, bool preserveFont = false)
	{
		if (button == null) return;

		button.FlatStyle = FlatStyle.Flat;
		button.Cursor = button.Enabled ? Cursors.Hand : Cursors.Default;
		button.UseVisualStyleBackColor = false;

		if (!preserveFont)
		{
			button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
		}

		var state = States.GetOrCreateValue(button);
		state.Variant = variant;

		if (!state.Hooked)
		{
			state.Hooked = true;
			button.EnabledChanged += OnButtonEnabledChanged;
			button.Paint += OnButtonPaint;
		}

		ApplyColors(button, variant);
		button.Invalidate();
	}

	/// <summary>
	/// Áp dụng nhanh cùng một biến thể UI03 cho nhiều nút.
	/// </summary>
	public static void Apply(AppButtonVariant variant, params Button[] buttons)
	{
		if (buttons == null) return;
		foreach (var button in buttons)
		{
			Apply(button, variant);
		}
	}

	/// <summary>
	/// Bật trạng thái loading cho nút (chặn bấm lặp và hiển thị nội dung đang xử lý).
	/// Trả về đối tượng IDisposable để tự động khôi phục trạng thái trong khối using/finally.
	/// </summary>
	public static IDisposable BeginLoading(Button button, string loadingText = "Đang xử lý...")
	{
		if (button == null)
		{
			return EmptyScope.Instance;
		}

		var state = States.GetOrCreateValue(button);
		if (state.IsLoading)
		{
			return EmptyScope.Instance;
		}

		state.IsLoading = true;
		state.OriginalText = button.Text;
		state.WasEnabled = button.Enabled;

		button.Text = loadingText;
		button.Enabled = false;
		button.Cursor = Cursors.WaitCursor;
		button.Invalidate();
		button.Update();

		return new LoadingScope(button, state);
	}

	private sealed class EmptyScope : IDisposable
	{
		public static readonly EmptyScope Instance = new();
		public void Dispose() { }
	}

	private sealed class LoadingScope(Button button, ButtonState state) : IDisposable
	{
		private bool _disposed;

		public void Dispose()
		{
			if (_disposed) return;
			_disposed = true;

			if (button.IsDisposed) return;

			state.IsLoading = false;
			button.Text = state.OriginalText ?? button.Text;
			button.Enabled = state.WasEnabled;
			button.Cursor = button.Enabled ? Cursors.Hand : Cursors.Default;
			ApplyColors(button, state.Variant);
			button.Invalidate();
		}
	}

	private static void OnButtonEnabledChanged(object? sender, EventArgs e)
	{
		if (sender is Button button && States.TryGetValue(button, out var state))
		{
			button.Cursor = state.IsLoading ? Cursors.WaitCursor : (button.Enabled ? Cursors.Hand : Cursors.Default);
			ApplyColors(button, state.Variant);
			button.Invalidate();
		}
	}

	/// <summary>
	/// WinForms mặc định vẽ chữ nút disabled bằng SystemColors.GrayText nên bỏ qua ForeColor.
	/// Tự vẽ lại nền, viền và chữ #91A0AA khi nút disabled để khớp Design System.
	/// </summary>
	private static void OnButtonPaint(object? sender, PaintEventArgs e)
	{
		if (sender is not Button button || button.Enabled) return;

		var rect = button.ClientRectangle;
		using (var bgBrush = new SolidBrush(DisabledBack))
		{
			e.Graphics.FillRectangle(bgBrush, rect);
		}

		using (var borderPen = new Pen(BorderColor, 1))
		{
			e.Graphics.DrawRectangle(borderPen, 0, 0, rect.Width - 1, rect.Height - 1);
		}

		var flags = TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | GetTextFormatFlags(button.TextAlign);
		var textRect = Rectangle.Inflate(rect, -button.Padding.Horizontal / 2 - 2, -button.Padding.Vertical / 2 - 1);
		TextRenderer.DrawText(e.Graphics, button.Text, button.Font, textRect, DisabledText, flags);
	}

	private static TextFormatFlags GetTextFormatFlags(ContentAlignment alignment)
	{
		TextFormatFlags flags = alignment switch
		{
			ContentAlignment.TopLeft or ContentAlignment.MiddleLeft or ContentAlignment.BottomLeft => TextFormatFlags.Left,
			ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight => TextFormatFlags.Right,
			_ => TextFormatFlags.HorizontalCenter
		};

		flags |= alignment switch
		{
			ContentAlignment.TopLeft or ContentAlignment.TopCenter or ContentAlignment.TopRight => TextFormatFlags.Top,
			ContentAlignment.BottomLeft or ContentAlignment.BottomCenter or ContentAlignment.BottomRight => TextFormatFlags.Bottom,
			_ => TextFormatFlags.VerticalCenter
		};

		return flags;
	}

	private static void ApplyColors(Button button, AppButtonVariant variant)
	{
		if (!button.Enabled)
		{
			button.BackColor = DisabledBack;
			button.ForeColor = DisabledText;
			button.FlatAppearance.BorderSize = 1;
			button.FlatAppearance.BorderColor = BorderColor;
			button.FlatAppearance.MouseOverBackColor = DisabledBack;
			button.FlatAppearance.MouseDownBackColor = DisabledBack;
			return;
		}

		switch (variant)
		{
			case AppButtonVariant.Primary:
				button.BackColor = PrimaryBack;
				button.ForeColor = Color.White;
				button.FlatAppearance.BorderSize = 0;
				button.FlatAppearance.MouseOverBackColor = PrimaryHover;
				button.FlatAppearance.MouseDownBackColor = PrimaryHover;
				break;

			case AppButtonVariant.Secondary:
				button.BackColor = SurfaceBack;
				button.ForeColor = TextPrimary;
				button.FlatAppearance.BorderSize = 1;
				button.FlatAppearance.BorderColor = BorderColor;
				button.FlatAppearance.MouseOverBackColor = PrimaryLight;
				button.FlatAppearance.MouseDownBackColor = BorderColor;
				break;

			case AppButtonVariant.Tertiary:
				button.BackColor = Color.Transparent;
				button.ForeColor = PrimaryBack;
				button.FlatAppearance.BorderSize = 0;
				button.FlatAppearance.MouseOverBackColor = PrimaryLight;
				button.FlatAppearance.MouseDownBackColor = BorderColor;
				break;

			case AppButtonVariant.Danger:
				button.BackColor = DangerBack;
				button.ForeColor = Color.White;
				button.FlatAppearance.BorderSize = 0;
				button.FlatAppearance.MouseOverBackColor = DangerHover;
				button.FlatAppearance.MouseDownBackColor = DangerHover;
				break;

			case AppButtonVariant.Success:
				button.BackColor = SuccessBack;
				button.ForeColor = Color.White;
				button.FlatAppearance.BorderSize = 0;
				button.FlatAppearance.MouseOverBackColor = SuccessHover;
				button.FlatAppearance.MouseDownBackColor = SuccessHover;
				break;
		}
	}
}
