namespace HotelBookingManagement.UI;

internal static class AppToolbar
{
    public static FlowLayoutPanel Create(params Control[] controls)
    {
        var bar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(12, 8, 4, 8),
            BackColor = Color.FromArgb(244, 247, 250)
        };
        foreach (var control in controls)
        {
            if (control is Button button)
            {
                button.AutoSize = true;
                button.MinimumSize = new Size(0, 34);
                button.Padding = new Padding(5, 0, 5, 0);
            }
            control.Margin = new Padding(0, control is Button ? 2 : 7, 8, control is Button ? 2 : 7);
        }
        bar.Controls.AddRange(controls);
        return bar;
    }
}
