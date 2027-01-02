using HotelBookingManagement.Business;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Tests;

[Collection("Authorization session")]
public sealed class AuthorizationServiceTests
{
    [Fact]
    public void Demand_WithoutLogin_RejectsDirectServiceAuthorization()
    {
        UserSession.Logout();
        var users = new FakeUserRepository();
        var authorization = new AuthorizationService(users);

        Assert.Throws<UnauthorizedAccessException>(() => authorization.Demand(Permission.Staff));
    }

    [Theory]
    [InlineData("Manager", "Receptionist")]
    [InlineData("Receptionist", "Manager")]
    public void Demand_UsesCurrentDatabaseRoleAfterRoleChange(string initialRole, string changedRole)
    {
        var users = AuthorizationTestSession.Login(initialRole);
        users.SetRole(1, changedRole);
        var authorization = new AuthorizationService(users);

        if (changedRole == "Manager")
        {
            Assert.Equal(changedRole, authorization.Demand(Permission.Manager).Role);
            Assert.Equal(changedRole, UserSession.CurrentUser!.Role);
        }
        else
        {
            Assert.Throws<UnauthorizedAccessException>(() => authorization.Demand(Permission.Manager));
            Assert.Equal(changedRole, UserSession.CurrentUser!.Role);
        }
    }

    [Theory]
    [InlineData("locked")]
    [InlineData("missing")]
    public void Demand_InvalidatesSessionForLockedOrMissingActor(string condition)
    {
        var users = AuthorizationTestSession.Login("Manager");
        if (condition == "locked") users.SetActive(1, false);
        else users.Remove(1);
        var authorization = new AuthorizationService(users);

        Assert.Throws<UnauthorizedAccessException>(() => authorization.Demand(Permission.Staff));
        Assert.False(UserSession.IsLoggedIn);
    }

    [Fact]
    public void Demand_RejectsMismatchedStaleActorId()
    {
        var users = AuthorizationTestSession.Login("Manager");
        var authorization = new AuthorizationService(users);

        Assert.Throws<UnauthorizedAccessException>(() => authorization.Demand(Permission.Staff, actorId: 99));
    }

    [Fact]
    public void RoomService_ReceptionistCannotCallManagerOnlyMethodDirectly()
    {
        var users = AuthorizationTestSession.Login("Receptionist");
        var roomTypes = new RoomServiceTests.FakeRoomTypeRepository();
        var service = new RoomService(new RoomServiceTests.FakeRoomRepository(), roomTypes, users);

        Assert.Throws<UnauthorizedAccessException>(() => service.CreateRoomType(new RoomType()));
        Assert.Empty(roomTypes.GetAll());
    }

    [Fact]
    public void ReceptionistCanUseStaffServiceAndManagerCanUseManagerService()
    {
        var users = AuthorizationTestSession.Login("Receptionist");
        var customerRepo = new AuthorizationCustomerRepository();
        var service = new CustomerService(customerRepo, new AuthorizationBookingRepository(), users);
        var customer = new Customer
        {
            FullName = "Nguyễn Văn An",
            Phone = "0901234567",
            IdentityNumber = "079200001234",
            Email = "an@example.com"
        };

        Assert.True(service.CreateCustomer(customer, out var error), error);
        Assert.Throws<UnauthorizedAccessException>(() => service.DeleteCustomer(customer.CustomerId, out _));

        users.SetRole(1, "Manager");
        Assert.True(service.DeleteCustomer(customer.CustomerId, out error), error);
    }

    [Fact]
    public void ReceptionistCannotReadFinancialReportThroughService()
    {
        var users = AuthorizationTestSession.Login("Receptionist");
        var dashboard = new DashboardService(new ThrowIfDashboardReadRepository(), users);

        Assert.Throws<UnauthorizedAccessException>(() => dashboard.GetRevenueSummary(DateTime.Today, DateTime.Today));
    }

    [Fact]
    public void Checkout_RechecksRoleBeforeTransactionWhenManagerIsDemotedMidCall()
    {
        var users = AuthorizationTestSession.Login("Manager");
        users.BeforeGetById = (call, storedUser) =>
        {
            if (call == 2) storedUser.Role = "Receptionist";
        };
        var bookingRepository = new AuthorizationBookingRepository();
        bookingRepository.Seed(new Booking
        {
            BookingId = 7,
            Status = "CHECKED_IN",
            CheckInDate = DateTime.Today,
            CheckOutDate = DateTime.Today.AddDays(1),
            ActualCheckInAt = DateTime.Now.AddHours(-2),
            TotalAmount = 500_000m,
            BookingDetails = new List<BookingDetail> { new() { PricePerNight = 500_000m, NumberOfNights = 1 } }
        });
        var transactionRepository = new RecordingCheckInRepository();
        var service = new CheckInService(
            bookingRepository,
            new RoomServiceTests.FakeRoomRepository(),
            new AuthorizationPaymentRepository(),
            transactionRepository,
            users);

        Assert.Throws<UnauthorizedAccessException>(() =>
            service.ProcessCheckOut(7, DateTime.Now, 10_000m, "CASH", expectedBalance: 10_000m));
        Assert.False(transactionRepository.CheckOutCalled);
    }

    [Fact]
    public void ProductionServiceConstructorsDoNotExposeAuthenticationRepositoryInjection()
    {
        Type[] serviceTypes =
        {
            typeof(AuthService), typeof(AuthorizationService), typeof(CustomerService), typeof(RoomService), typeof(BookingService),
            typeof(CheckInService), typeof(DashboardService), typeof(PaymentService)
        };

        Assert.All(serviceTypes, type =>
            Assert.DoesNotContain(type.GetConstructors().SelectMany(ctor => ctor.GetParameters()),
                parameter => parameter.ParameterType == typeof(Data.Interfaces.IUserRepository)));
    }

    private sealed class ThrowIfDashboardReadRepository : Data.Interfaces.IDashboardRepository
    {
        private static Exception UnexpectedCall() => new Xunit.Sdk.XunitException("Repository must not be reached after permission denial.");
        public DashboardStats GetDashboardStats() => throw UnexpectedCall();
        public BookingStatusStats GetBookingStats(DateTime fromDate, DateTime toDate) => throw UnexpectedCall();
        public List<DailyBookingStat> GetDailyBookingTrend(DateTime fromDate, DateTime toDate) => throw UnexpectedCall();
        public RevenueSummary GetRevenueSummary(DateTime fromDate, DateTime toDate) => throw UnexpectedCall();
        public List<DailyRevenueStat> GetDailyRevenueTrend(DateTime fromDate, DateTime toDate) => throw UnexpectedCall();
        public List<PaymentReportItem> GetPaymentReportItems(DateTime fromDate, DateTime toDate) => throw UnexpectedCall();
    }

    private sealed class AuthorizationCustomerRepository : Data.Interfaces.ICustomerRepository
    {
        private readonly Dictionary<int, Customer> _items = new();
        public IEnumerable<Customer> GetAll() => _items.Values;
        public Customer? GetById(int customerId) => _items.GetValueOrDefault(customerId);
        public Customer? GetByPhone(string phone) => _items.Values.FirstOrDefault(c => c.Phone == phone);
        public Customer? GetByIdentityNumber(string identityNumber) => _items.Values.FirstOrDefault(c => c.IdentityNumber == identityNumber);
        public IEnumerable<Customer> Search(string keyword) => _items.Values;
        public int Add(Customer customer) { customer.CustomerId = 1; _items.Add(1, customer); return 1; }
        public bool Update(Customer customer) { _items[customer.CustomerId] = customer; return true; }
        public bool Delete(int customerId) => _items.Remove(customerId);
        public bool ExistsByPhone(string phone, int? excludeCustomerId = null) => _items.Values.Any(c => c.Phone == phone && c.CustomerId != excludeCustomerId);
        public bool ExistsByIdentityNumber(string identityNumber, int? excludeCustomerId = null) => _items.Values.Any(c => c.IdentityNumber == identityNumber && c.CustomerId != excludeCustomerId);
        public bool HasBookings(int customerId) => false;
    }

    private sealed class AuthorizationBookingRepository : Data.Interfaces.IBookingRepository
    {
        private Booking? _booking;
        public void Seed(Booking booking) => _booking = booking;
        public IEnumerable<Booking> GetAll() => _booking is null ? Enumerable.Empty<Booking>() : new[] { _booking };
        public Booking? GetById(int bookingId) => _booking?.BookingId == bookingId ? _booking : null;
        public IEnumerable<Booking> GetByCustomerId(int customerId) => Enumerable.Empty<Booking>();
        public IEnumerable<Booking> GetByStatus(string status) => Enumerable.Empty<Booking>();
        public IEnumerable<Booking> GetByDateRange(DateTime startDate, DateTime endDate) => Enumerable.Empty<Booking>();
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

    private sealed class AuthorizationPaymentRepository : Data.Interfaces.IPaymentRepository
    {
        public IEnumerable<Payment> GetAll() => Enumerable.Empty<Payment>();
        public Payment? GetById(int paymentId) => null;
        public IEnumerable<Payment> GetByBookingId(int bookingId) => Enumerable.Empty<Payment>();
        public decimal GetTotalPaidByBookingId(int bookingId) => 500_000m;
        public int Add(Payment payment) => 1;
        public bool UpdateStatus(int paymentId, string newStatus) => true;
    }

    private sealed class RecordingCheckInRepository : Data.Interfaces.ICheckInRepository
    {
        public bool CheckOutCalled { get; private set; }
        public bool ExecuteCheckInTransaction(int bookingId, DateTime actualCheckInTime) => false;
        public bool ExecuteCheckOutTransaction(int bookingId, decimal finalTotalAmount, decimal amountToPay, string paymentMethod, DateTime actualCheckOutTime)
        {
            CheckOutCalled = true;
            return true;
        }
    }
}
