using System.Drawing.Printing;
using System.Globalization;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Models;
using HotelBookingManagement.UI;

namespace HotelBookingManagement.Forms;

public class FrmInvoice : Form
{
    private const int PageWidth = 740;
    private const int RowsPerPage = 13;
    private readonly Booking _booking;
    private readonly Line[][] _pages;
    private sealed record Line(string Description, string Detail, string Rate, decimal Amount, bool IsPayment = false);

    public static void Open(IWin32Window owner, int bookingId)
    {
        try
        {
            using var form = new FrmInvoice(new PaymentService().Find(bookingId));
            form.ShowDialog(owner);
        }
        catch (Exception ex)
        {
            AppNotification.ShowError(owner, ex.Message, "Không mở được hóa đơn");
        }
    }

    public FrmInvoice(Booking booking)
    {
        if (booking.Status != "COMPLETED")
            throw new InvalidOperationException("Hóa đơn được lập khi hoàn tất trả phòng.");

        _booking = booking;
        _pages = BuildLines(booking).Chunk(RowsPerPage).ToArray();
        Text = $"Hóa đơn HD-{booking.BookingId:D6}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(800, Math.Min(795, SystemInformation.WorkingArea.Height - 90));
        MinimumSize = new Size(480, 400);
        BackColor = Color.FromArgb(228, 235, 240);
        Font = new Font("Segoe UI", 10);
        var preview = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, AutoScroll = true, WrapContents = false,
            FlowDirection = FlowDirection.TopDown, Padding = new Padding(12)
        };
        for (int i = 0; i < _pages.Length; i++)
        {
            int index = i;
            var sheet = new Panel { BackColor = Color.White, Margin = new Padding(0, 0, 0, 12) };
            sheet.Paint += (_, e) => DrawPage(e.Graphics, index, sheet.ClientRectangle);
            sheet.Resize += (_, _) => sheet.Invalidate();
            preview.Controls.Add(sheet);
        }
        preview.SizeChanged += (_, _) =>
        {
            int width = Math.Clamp(preview.Width - 44, 600, 980);
            for (int i = 0; i < _pages.Length; i++)
                preview.Controls[i].Size = new Size(width, (int)Math.Ceiling(width * PageHeight(i) / (double)PageWidth));
        };

        var print = new Button
        {
            Text = "In hóa đơn", Dock = DockStyle.Bottom, Height = 46
        };
        AppButtonStyler.Apply(print, AppButtonVariant.Primary);
        print.Click += PrintInvoice;
        Controls.Add(preview);
        Controls.Add(print);
    }

    internal static string MethodName(string method) => method switch
    {
        "CASH" => "Tiền mặt",
        "BANK_TRANSFER" => "Chuyển khoản",
        "CREDIT_CARD" => "Thẻ",
        _ => method
    };

    private static string Money(decimal value) =>
        value.ToString("#,0.##", CultureInfo.GetCultureInfo("vi-VN")) + " ₫";

    private static IEnumerable<Line> BuildLines(Booking booking)
    {
        int? nights = booking.ActualCheckOutAt is DateTime end
            ? new CheckInService().CalculateActualNights(booking, end) : null;
        decimal roomTotal = 0;
        foreach (var detail in booking.BookingDetails)
        {
            int count = nights ?? detail.NumberOfNights;
            decimal amount = count * detail.PricePerNight;
            roomTotal += amount;
            yield return new Line($"Phòng {detail.Room?.RoomNumber ?? detail.RoomId.ToString()}",
                count.ToString(), Money(detail.PricePerNight), amount);
        }
        decimal adjustment = booking.TotalAmount - roomTotal;
        if (adjustment != 0 || booking.BookingDetails.Count == 0)
        {
            string label = booking.BookingDetails.Count == 0 ? "Chi phí lưu trú" :
                nights.HasValue && adjustment > 0 ? "Phụ phí phát sinh" : "Điều chỉnh";
            yield return new Line(label, "", "", adjustment);
        }
        foreach (var payment in booking.Payments.Where(p => p.Status == "COMPLETED"))
            yield return new Line($"#{payment.PaymentId}", payment.PaymentDate.ToString("dd/MM/yyyy HH:mm"),
                MethodName(payment.PaymentMethod), payment.Amount, true);
    }

    private int PageHeight(int index) => 526 + _pages[index].Length * 34;

    private void DrawPage(Graphics graphics, int index, Rectangle bounds)
    {
        var state = graphics.Save();
        float scale = Math.Min(bounds.Width / (float)PageWidth, bounds.Height / (float)PageHeight(index));
        graphics.TranslateTransform(bounds.X + (bounds.Width - PageWidth * scale) / 2, bounds.Y);
        graphics.ScaleTransform(scale, scale);
        graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        using var ink = new SolidBrush(Color.FromArgb(22, 49, 70));
        using var muted = new SolidBrush(Color.FromArgb(72, 96, 113));
        using var teal = new SolidBrush(Color.FromArgb(5, 107, 117));
        using var tint = new SolidBrush(Color.FromArgb(231, 245, 244));
        using var rule = new Pen(Color.FromArgb(201, 216, 222));
        using var normal = new Font("Segoe UI", 15, GraphicsUnit.Pixel);
        using var bold = new Font("Segoe UI", 15, FontStyle.Bold, GraphicsUnit.Pixel);
        using var small = new Font("Segoe UI", 13, GraphicsUnit.Pixel);
        using var title = new Font("Segoe UI", 29, FontStyle.Bold, GraphicsUnit.Pixel);
        using var total = new Font("Segoe UI", 20, FontStyle.Bold, GraphicsUnit.Pixel);
        using var format = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        void Cell(string text, int x, int y, int width, Font font, Brush brush, bool right = false, int height = 32)
        {
            format.Alignment = right ? StringAlignment.Far : StringAlignment.Near;
            graphics.DrawString(text, font, brush, new RectangleF(x, y, width, height), format);
        }

        Cell("HOTEL BOOKING MANAGEMENT", 36, 18, 400, bold, teal);
        Cell($"HD-{_booking.BookingId:D6}", 465, 18, 239, bold, ink, true);
        Cell("HÓA ĐƠN LƯU TRÚ", 35, 48, 470, title, ink, height: 48);
        Cell($"Mã đặt phòng  #{_booking.BookingId}", 470, 57, 234, normal, muted, true);
        graphics.FillRectangle(teal, 36, 105, 668, 3);
        Cell("KHÁCH HÀNG", 36, 121, 300, small, muted);
        Cell(_booking.Customer?.FullName ?? "—", 36, 149, 305, bold, ink, height: 56);
        Cell(_booking.ActualCheckInAt.HasValue ? "Nhận phòng" : "Nhận dự kiến", 370, 134, 145, normal, muted);
        Cell($"{_booking.ActualCheckInAt ?? _booking.CheckInDate:dd/MM/yyyy HH:mm}", 515, 134, 189, bold, ink, true);
        Cell(_booking.ActualCheckOutAt.HasValue ? "Trả phòng" : "Trả dự kiến", 370, 169, 145, normal, muted);
        Cell($"{_booking.ActualCheckOutAt ?? _booking.CheckOutDate:dd/MM/yyyy HH:mm}", 515, 169, 189, bold, ink, true);

        int y = 225;
        foreach (var group in _pages[index].GroupBy(line => line.IsPayment))
        {
            bool paid = group.Key;
            graphics.FillRectangle(ink, 36, y, 668, 34);
            Cell(paid ? "Giao dịch" : "Khoản mục", 46, y, 177, bold, Brushes.White);
            Cell(paid ? "Thời gian" : "Số đêm", 225, y, 155, bold, Brushes.White, true);
            Cell(paid ? "Hình thức" : "Đơn giá", 381, y, 145, bold, Brushes.White, true);
            Cell(paid ? "Đã thu" : "Thành tiền", 528, y, 166, bold, Brushes.White, true);
            y += 34;
            foreach (var line in group)
            {
                Cell(line.Description, 46, y, 177, normal, ink);
                Cell(line.Detail, 225, y, 155, normal, ink, true);
                Cell(line.Rate, 381, y, 145, normal, ink, true);
                Cell(Money(line.Amount), 528, y, 166, normal, ink, true);
                y += 34;
                graphics.DrawLine(rule, 36, y, 704, y);
            }
            y += 22;
        }

        if (index == _pages.Length - 1)
        {
            decimal collected = PaymentService.Paid(_booking);
            decimal due = _booking.TotalAmount - collected;
            Cell("Tổng cộng", 345, y, 140, bold, ink);
            Cell(Money(_booking.TotalAmount), 480, y, 214, bold, ink, true);
            Cell("Đã thanh toán", 345, y + 32, 140, normal, muted);
            Cell(Money(collected), 480, y + 32, 214, normal, ink, true);
            y += 74;
            graphics.FillRectangle(tint, 36, y, 668, 48);
            Cell(due < 0 ? "Tiền thu dư" : "Còn phải trả", 46, y + 7, 330, total, teal);
            Cell(Money(Math.Abs(due)), 380, y + 7, 314, total, teal, true);
        }
        int footer = PageHeight(index) - 54;
        graphics.DrawLine(rule, 36, footer, 704, footer);
        Cell(index == _pages.Length - 1 ? "Cảm ơn quý khách đã lưu trú!" : "Tiếp theo ở trang sau", 36, footer + 6, 460, small, muted);
        Cell($"Trang {index + 1} / {_pages.Length}", 530, footer + 6, 174, small, muted, true);
        graphics.Restore(state);
    }

    private void PrintInvoice(object? sender, EventArgs args)
    {
        try
        {
            using var document = new PrintDocument { DocumentName = Text };
            document.DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);
            using var dialog = new PrintDialog { Document = document };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            int index = 0;
            document.PrintPage += (_, page) =>
            {
                var graphics = page.Graphics ?? throw new InvalidOperationException("Máy in chưa sẵn sàng.");
                DrawPage(graphics, index, page.MarginBounds);
                page.HasMorePages = ++index < _pages.Length;
            };
            document.Print();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể in hóa đơn");
        }
    }
}
