using System;

namespace HotelBookingManagement.Data.Interfaces;

public interface ICheckInRepository
{
    bool ExecuteCheckInTransaction(int bookingId, DateTime actualCheckInTime);
    bool ExecuteCheckOutTransaction(int bookingId, decimal finalTotalAmount, decimal amountToPay, string paymentMethod, DateTime actualCheckOutTime);
}