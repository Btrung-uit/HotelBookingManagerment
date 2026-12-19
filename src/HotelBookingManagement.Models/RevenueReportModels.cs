using System;

namespace HotelBookingManagement.Models;

public class RevenueSummary
{
    public decimal CompletedRevenue { get; set; }
    public int CompletedTransactionCount { get; set; }
    public decimal PendingRevenue { get; set; }
    public int PendingTransactionCount { get; set; }
    public decimal RefundedRevenue { get; set; }
    public int RefundedTransactionCount { get; set; }
    public decimal CashRevenue { get; set; }
    public decimal BankTransferRevenue { get; set; }
    public decimal CreditCardRevenue { get; set; }

    public decimal AverageTransactionValue => CompletedTransactionCount > 0
        ? Math.Round(CompletedRevenue / CompletedTransactionCount, 0)
        : 0m;
}

public class DailyRevenueStat
{
    public DateTime StatDate { get; set; }
    public int TransactionCount { get; set; }
    public decimal Revenue { get; set; }
}

public class PaymentReportItem
{
    public int PaymentId { get; set; }
    public int BookingId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;

    public string PaymentMethodDisplay => PaymentMethod switch
    {
        "CASH" => "Tiền mặt",
        "BANK_TRANSFER" => "Chuyển khoản",
        "CREDIT_CARD" => "Thẻ tín dụng",
        _ => PaymentMethod
    };

    public string StatusDisplay => Status switch
    {
        "COMPLETED" => "Hoàn tất",
        "PENDING" => "Chờ thanh toán",
        "REFUNDED" => "Đã hoàn tiền",
        _ => Status
    };
}
