using System;
using System.Collections.Generic;
using System.Linq;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Models;
using Xunit;

namespace HotelBookingManagement.Tests;

/// <summary>
/// Unit Tests cho CustomerService (Task TEST01 - TV02)
/// </summary>
[Collection("Authorization session")]
public class CustomerServiceTests
{
	private readonly FakeBookingRepository _bookingRepo = new();
	private readonly FakeUserRepository _users;
	private readonly FakeCustomerRepository _customerRepo;
	private readonly CustomerService _service;

	public CustomerServiceTests()
	{
		_users = AuthorizationTestSession.Login("Manager");
		_customerRepo = new FakeCustomerRepository(_bookingRepo);
		_service = new CustomerService(_customerRepo, _bookingRepo, _users);
	}

	private static Customer CreateValidCustomer(string suffix = "1") => new()
	{
		FullName = $"Nguyễn Văn {suffix}",
		Phone = $"090123456{suffix}",
		IdentityNumber = $"07920000000{suffix}",
		Email = $"user{suffix}@example.com",
		Address = "TP.HCM",
		DateOfBirth = new DateTime(1998, 5, 10)
	};

	[Fact]
	public void CreateCustomer_ValidCustomer_ReturnsTrueAndAssignsId()
	{
		var customer = CreateValidCustomer("1");

		bool ok = _service.CreateCustomer(customer, out string error);

		Assert.True(ok, error);
		Assert.Equal(string.Empty, error);
		Assert.True(customer.CustomerId > 0);
	}

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	public void CreateCustomer_EmptyFullName_ReturnsFalse(string fullName)
	{
		var customer = CreateValidCustomer("1");
		customer.FullName = fullName;

		bool ok = _service.CreateCustomer(customer, out string error);

		Assert.False(ok);
		Assert.False(string.IsNullOrWhiteSpace(error));
	}

	[Theory]
	[InlineData("123")]
	[InlineData("090123456789012345")]
	[InlineData("090abc1234")]
	public void CreateCustomer_InvalidPhone_ReturnsFalse(string phone)
	{
		var customer = CreateValidCustomer("1");
		customer.Phone = phone;

		bool ok = _service.CreateCustomer(customer, out string error);

		Assert.False(ok);
		Assert.False(string.IsNullOrWhiteSpace(error));
	}

	[Fact]
	public void CreateCustomer_DuplicatePhone_ReturnsFalse()
	{
		_service.CreateCustomer(CreateValidCustomer("1"), out _);
		var second = CreateValidCustomer("2");
		second.Phone = "0901234561";

		bool ok = _service.CreateCustomer(second, out string error);

		Assert.False(ok);
		Assert.Contains("Số điện thoại", error, StringComparison.OrdinalIgnoreCase);
	}

	[Fact]
	public void CreateCustomer_DuplicateIdentityNumber_ReturnsFalse()
	{
		_service.CreateCustomer(CreateValidCustomer("1"), out _);
		var second = CreateValidCustomer("2");
		second.IdentityNumber = "079200000001";

		bool ok = _service.CreateCustomer(second, out string error);

		Assert.False(ok);
		Assert.Contains("CCCD", error, StringComparison.OrdinalIgnoreCase);
	}

	[Fact]
	public void CreateCustomer_InvalidEmail_ReturnsFalse()
	{
		var customer = CreateValidCustomer("1");
		customer.Email = "not-an-email";

		bool ok = _service.CreateCustomer(customer, out string error);

		Assert.False(ok);
		Assert.Contains("Email", error, StringComparison.OrdinalIgnoreCase);
	}

	[Fact]
	public void UpdateCustomer_ValidCustomer_ReturnsTrue()
	{
		var customer = CreateValidCustomer("1");
		_service.CreateCustomer(customer, out _);

		var updatedCustomer = new Customer
		{
			CustomerId = customer.CustomerId,
			FullName = "Nguyễn Văn Đã Sửa",
			Phone = customer.Phone,
			IdentityNumber = customer.IdentityNumber,
			Email = customer.Email,
			Address = customer.Address,
			DateOfBirth = customer.DateOfBirth
		};

		bool ok = _service.UpdateCustomer(updatedCustomer, out string error);

		Assert.True(ok, error);
		var saved = _customerRepo.GetById(customer.CustomerId);
		Assert.NotNull(saved);
		Assert.Equal("Nguyễn Văn Đã Sửa", saved!.FullName);
	}

	[Fact]
	public void DeleteCustomer_WithExistingBookings_ReturnsFalse()
	{
		var customer = CreateValidCustomer("1");
		_service.CreateCustomer(customer, out _);
		_bookingRepo.SeedBooking(new Booking { BookingId = 1, CustomerId = customer.CustomerId });

		bool ok = _service.DeleteCustomer(customer.CustomerId, out string error);

		Assert.False(ok);
		Assert.False(string.IsNullOrWhiteSpace(error));
		Assert.NotNull(_service.GetCustomerById(customer.CustomerId));
	}

	[Fact]
	public void DeleteCustomer_WithoutBookings_ReturnsTrue()
	{
		var customer = CreateValidCustomer("1");
		_service.CreateCustomer(customer, out _);

		bool ok = _service.DeleteCustomer(customer.CustomerId, out string error);

		Assert.True(ok, error);
		Assert.Null(_service.GetCustomerById(customer.CustomerId));
	}

	[Fact]
	public void SearchCustomers_ByKeyword_ReturnsMatchingCustomers()
	{
		_service.CreateCustomer(CreateValidCustomer("1"), out _);
		var c2 = CreateValidCustomer("2");
		c2.FullName = "Trần Thị Bình";
		_service.CreateCustomer(c2, out _);

		var results = _service.SearchCustomers("Bình").ToList();

		Assert.Single(results);
		Assert.Equal("Trần Thị Bình", results[0].FullName);
	}

	[Fact]
	public void GetCustomerBookingHistory_ReturnsCustomerBookings()
	{
		var customer = CreateValidCustomer("1");
		_service.CreateCustomer(customer, out _);
		_bookingRepo.SeedBooking(new Booking { BookingId = 10, CustomerId = customer.CustomerId });
		_bookingRepo.SeedBooking(new Booking { BookingId = 11, CustomerId = customer.CustomerId + 99 });

		var history = _service.GetCustomerBookingHistory(customer.CustomerId).ToList();

		Assert.Single(history);
		Assert.Equal(10, history[0].BookingId);
	}

	private sealed class FakeCustomerRepository(FakeBookingRepository bookingRepo) : ICustomerRepository
	{
		private readonly List<Customer> _items = new();
		private int _nextId = 1;

		public IEnumerable<Customer> GetAll() => _items.ToList();
		public Customer? GetById(int customerId) => _items.FirstOrDefault(c => c.CustomerId == customerId);
		public Customer? GetByPhone(string phone) => _items.FirstOrDefault(c => c.Phone == phone);
		public Customer? GetByIdentityNumber(string identityNumber) => _items.FirstOrDefault(c => c.IdentityNumber == identityNumber);

		public IEnumerable<Customer> Search(string keyword) =>
			_items.Where(c =>
				c.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
				c.Phone.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
				c.IdentityNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase));

		public int Add(Customer customer)
		{
			customer.CustomerId = _nextId++;
			_items.Add(customer);
			return customer.CustomerId;
		}

		public bool Update(Customer customer)
		{
			int idx = _items.FindIndex(c => c.CustomerId == customer.CustomerId);
			if (idx < 0) return false;
			_items[idx] = customer;
			return true;
		}

		public bool Delete(int customerId)
		{
			if (HasBookings(customerId))
			{
				throw new InvalidOperationException("Không thể xóa khách hàng đã có lịch sử đặt phòng.");
			}
			return _items.RemoveAll(c => c.CustomerId == customerId) > 0;
		}
		public bool ExistsByPhone(string phone, int? excludeCustomerId = null) =>
			_items.Any(c => c.Phone == phone && (!excludeCustomerId.HasValue || c.CustomerId != excludeCustomerId.Value));
		public bool ExistsByIdentityNumber(string identityNumber, int? excludeCustomerId = null) =>
			_items.Any(c => c.IdentityNumber == identityNumber && (!excludeCustomerId.HasValue || c.CustomerId != excludeCustomerId.Value));
		public bool HasBookings(int customerId) => bookingRepo.GetByCustomerId(customerId).Any();
	}

	private sealed class FakeBookingRepository : IBookingRepository
	{
		private readonly List<Booking> _bookings = new();
		public void SeedBooking(Booking booking) => _bookings.Add(booking);
		public IEnumerable<Booking> GetAll() => _bookings;
		public Booking? GetById(int bookingId) => _bookings.FirstOrDefault(b => b.BookingId == bookingId);
		public IEnumerable<Booking> GetByCustomerId(int customerId) => _bookings.Where(b => b.CustomerId == customerId);
		public IEnumerable<Booking> GetByStatus(string status) => _bookings.Where(b => b.Status == status);
		public IEnumerable<Booking> GetByDateRange(DateTime startDate, DateTime endDate) => _bookings;
		public int CreateBookingWithDetails(Booking booking, IEnumerable<BookingDetail> details) => 1;
		public bool UpdateStatus(int bookingId, string newStatus) => true;
		public bool CancelBooking(int bookingId, decimal confirmedRefund) => true;
		public bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null) => true;
		public IEnumerable<BookingDetail> GetBookingDetails(int bookingId) => Enumerable.Empty<BookingDetail>();
		public bool HasOverlappingBooking(int roomId, DateTime checkInDate, DateTime checkOutDate, int? excludeBookingId = null) => false;
		public IEnumerable<int> GetBookedRoomIdsByDateRange(DateTime checkInDate, DateTime checkOutDate, int? excludeBookingId = null) => Enumerable.Empty<int>();
		public int Add(Booking booking) => 1;
		public int AddWithDetails(Booking booking, IReadOnlyCollection<BookingDetail> details) => 1;
		public bool Update(Booking booking) => true;
		public IEnumerable<BookingDetail> GetDetailsByBookingId(int bookingId) => Enumerable.Empty<BookingDetail>();
		public Booking CreateBooking(Booking booking, List<int> roomIds) => booking;
	}
}
