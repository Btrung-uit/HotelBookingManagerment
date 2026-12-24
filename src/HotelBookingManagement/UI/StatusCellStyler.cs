namespace HotelBookingManagement.UI;

internal static class StatusCellStyler
{
    private static readonly (string Ink, string Background, string Selected) Neutral = ("#354958", "#EDF1F4", "#D9E3EA");
    private static readonly (string Ink, string Background, string Selected) Blue = ("#174F88", "#E8F1FC", "#C9E0F9");
    private static readonly (string Ink, string Background, string Selected) Green = ("#175838", "#E5F5EC", "#CCEAD9");
    private static readonly (string Ink, string Background, string Selected) Teal = ("#075D66", "#E2F4F6", "#BFE6EA");
    private static readonly (string Ink, string Background, string Selected) Amber = ("#754700", "#FFF3D8", "#F6DFA9");
    private static readonly (string Ink, string Background, string Selected) Red = ("#962F32", "#FCE9E9", "#F4CFD0");
    private static readonly (string Ink, string Background, string Selected) Purple = ("#603B8C", "#F2EAFB", "#E3D2F6");
    private static readonly Font StatusFont = new("Segoe UI", 9F, FontStyle.Bold);

    public static void ApplyBooking(DataGridViewCellStyle style, string status, bool expired)
    {
        Apply(style, expired ? Red : status switch
        {
            "PENDING" => Amber,
            "CONFIRMED" => Blue,
            "CHECKED_IN" => Teal,
            "COMPLETED" => Green,
            "CANCELLED" => Neutral,
            _ => Neutral
        });
    }

    public static string FormatPayment(DataGridViewCellStyle style, string status)
    {
        var (label, palette) = status switch
        {
            "COMPLETED" => ("Đã thu", Green),
            "REFUNDED" => ("Đã hoàn tiền", Purple),
            "PENDING" => ("Chờ xử lý", Amber),
            "UNPAID" => ("Chưa thanh toán", Amber),
            "PARTIALLY_PAID" => ("Thanh toán một phần", Blue),
            "PAID" => ("Đã thanh toán", Green),
            "OVERPAID" => ("Thu dư", Red),
            "CLOSED_UNPAID" => ("Chưa thu tiền", Neutral),
            _ => (status, Neutral)
        };
        Apply(style, palette);
        return label;
    }

    private static void Apply(DataGridViewCellStyle style, (string Ink, string Background, string Selected) palette)
    {
        style.ForeColor = style.SelectionForeColor = ColorTranslator.FromHtml(palette.Ink);
        style.BackColor = ColorTranslator.FromHtml(palette.Background);
        style.SelectionBackColor = ColorTranslator.FromHtml(palette.Selected);
        style.Font = StatusFont;
    }
}
