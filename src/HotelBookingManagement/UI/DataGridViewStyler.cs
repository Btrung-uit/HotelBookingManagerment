using System.Drawing;
using System.Windows.Forms;

namespace HotelBookingManagement.UI;

/// <summary>
/// Chuẩn hóa giao diện và hành vi DataGridView toàn hệ thống theo Design System (Mục 5.4 - Task UI05).
/// </summary>
public static class DataGridViewStyler
{
	private static readonly Color HeaderBackColor = ColorTranslator.FromHtml("#EAF0F4");
	private static readonly Color HeaderForeColor = ColorTranslator.FromHtml("#263B4A");
	private static readonly Color SelectionBackColor = ColorTranslator.FromHtml("#DDF3F3");
	private static readonly Color TextPrimaryColor = ColorTranslator.FromHtml("#172B3A");
	private static readonly Color BorderColor = ColorTranslator.FromHtml("#DCE4EA");
	private static readonly Color AltRowBackColor = ColorTranslator.FromHtml("#F4F7FA");

	/// <summary>
	/// Áp dụng style chuẩn UI05 cho DataGridView: header #EAF0F4/#263B4A,
	/// chiều cao hàng 42px, chọn hàng #DDF3F3, viền ngang #DCE4EA.
	/// </summary>
	public static void ApplyStandardStyle(DataGridView grid, bool allowMultiSelect = false)
	{
		if (grid == null) return;

		grid.EnableHeadersVisualStyles = false;
		grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		grid.BackgroundColor = Color.White;
		grid.BorderStyle = BorderStyle.None;
		grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
		grid.GridColor = BorderColor;
		grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
		grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		grid.ColumnHeadersHeight = 42;

		grid.RowHeadersVisible = false;
		grid.RowTemplate.Height = 42;
		grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		grid.MultiSelect = allowMultiSelect;
		grid.AllowUserToAddRows = false;
		grid.AllowUserToDeleteRows = false;
		grid.AllowUserToResizeRows = false;
		grid.ReadOnly = true;

		grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
		{
			Alignment = DataGridViewContentAlignment.MiddleLeft,
			BackColor = HeaderBackColor,
			ForeColor = HeaderForeColor,
			Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
			Padding = new Padding(8, 0, 8, 0),
			SelectionBackColor = HeaderBackColor,
			SelectionForeColor = HeaderForeColor
		};

		grid.DefaultCellStyle = new DataGridViewCellStyle
		{
			BackColor = Color.White,
			ForeColor = TextPrimaryColor,
			Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
			Padding = new Padding(8, 0, 8, 0),
			SelectionBackColor = SelectionBackColor,
			SelectionForeColor = TextPrimaryColor
		};

		grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
		{
			BackColor = AltRowBackColor,
			ForeColor = TextPrimaryColor,
			Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
			Padding = new Padding(8, 0, 8, 0),
			SelectionBackColor = SelectionBackColor,
			SelectionForeColor = TextPrimaryColor
		};
	}

	/// <summary>
	/// Áp dụng style chuẩn UI05 cho nhiều DataGridView cùng lúc.
	/// </summary>
	public static void ApplyStandardStyle(params DataGridView[] grids)
	{
		if (grids == null) return;
		foreach (var grid in grids)
		{
			ApplyStandardStyle(grid);
		}
	}
}
