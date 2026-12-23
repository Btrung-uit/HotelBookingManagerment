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
/// Chuẩn hóa giao diện và trạng thái nút bấm (mặc định, hover, pressed, disabled) toàn hệ thống (Task UI03).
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
	private static readonly Color DisabledBack = ColorTranslator.FromHtml("#E7ECEF");
	private static readonly Color DisabledText = ColorTranslator.FromHtml("#91A0AA");

	private sealed class ButtonState
	{
		public AppButtonVariant Variant { get; set; }
		public bool Hooked { get; set; }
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
		}

		ApplyColors(button, variant);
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

	private static void OnButtonEnabledChanged(object? sender, EventArgs e)
	{
		if (sender is Button button && States.TryGetValue(button, out var state))
		{
			button.Cursor = button.Enabled ? Cursors.Hand : Cursors.Default;
			ApplyColors(button, state.Variant);
		}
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
