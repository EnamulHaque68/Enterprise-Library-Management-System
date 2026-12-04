using FluentAssertions;
using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Reservations;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Finance;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Domain.Entities.Reservations;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Members;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Members;

public class MemberPortalTestFixture
{
    public LmsDbContext DbContext { get; }
    public TenantContext TenantContext { get; }
    public MockCurrentUser CurrentUser { get; }
    public Guid TenantId { get; } = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public Guid MemberUserId { get; } = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public Guid MemberId { get; } = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public Guid MembershipTypeId { get; } = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public FakeCirculationService CirculationService { get; } = new();
    public FakeReservationService ReservationService { get; } = new();
    public FakeFinanceService FinanceService { get; } = new();
    public FakeNotificationService NotificationService { get; } = new();
    public FakeAuthService AuthService { get; } = new();

    public MemberPortalService Service { get; }

    public MemberPortalTestFixture()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_MemberPortal_{Guid.NewGuid()}")
            .Options;

        TenantContext = new TenantContext();
        TenantContext.SetTenant(TenantId, "TEST", "Test University");

        CurrentUser = new MockCurrentUser
        {
            UserId = MemberUserId,
            Username = "patron_jane",
            Email = "jane.doe@university.edu"
        };

        DbContext = new LmsDbContext(options, TenantContext);

        Service = new MemberPortalService(
            DbContext,
            TenantContext,
            CurrentUser,
            CirculationService,
            ReservationService,
            FinanceService,
            NotificationService,
            AuthService,
            NullLogger<MemberPortalService>.Instance);

        SeedData();
    }

    private void SeedData()
    {
        // 1. User
        var user = new User(MemberUserId)
        {
            TenantId = TenantId,
            Username = "patron_jane",
            NormalizedUsername = "PATRON_JANE",
            Email = "jane.doe@university.edu",
            NormalizedEmail = "JANE.DOE@UNIVERSITY.EDU",
            FirstName = "Jane",
            LastName = "Doe",
            IsActive = true
        };
        DbContext.Users.Add(user);

        // 2. Membership Type
        var mt = new MembershipType(MembershipTypeId, TenantId)
        {
            Name = "Student Undergraduate",
            Code = "STUDENT_UG",
            DurationMonths = 12,
            MaxSimultaneousLoans = 5,
            LoanPeriodDays = 14,
            MaxRenewalCount = 2,
            GracePeriodDays = 3,
            DailyFineAmount = 0.50m,
            IsActive = true
        };
        DbContext.MembershipTypes.Add(mt);

        // 3. Member
        var member = new Member(MemberId, TenantId)
        {
            UserId = MemberUserId,
            MembershipTypeId = MembershipTypeId,
            MembershipNumber = "MEM-2026-0001",
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@university.edu",
            PhoneNumber = "+1 555-0199",
            Address = "Campus Hall Dorm 4B",
            MemberCategory = "Student",
            Status = "Active",
            MembershipStartDate = DateTime.UtcNow.AddMonths(-3),
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(9),
            TotalActiveLoans = 1,
            OverdueLoansCount = 0,
            OutstandingFineBalance = 5.00m
        };
        DbContext.Members.Add(member);

        // 4. Library Card
        var card = new LibraryCard(Guid.NewGuid(), TenantId)
        {
            MemberId = MemberId,
            CardNumber = "CARD-001",
            Barcode = "2026001001",
            IssueDate = DateTime.UtcNow.AddMonths(-3),
            ExpiryDate = DateTime.UtcNow.AddMonths(9),
            Status = "Active",
            IsPrimary = true
        };
        DbContext.LibraryCards.Add(card);

        // 5. Membership Renewal History
        var renewal = new MembershipRenewal(Guid.NewGuid(), TenantId)
        {
            MemberId = MemberId,
            MembershipTypeId = MembershipTypeId,
            PreviousExpiryDate = DateTime.UtcNow.AddMonths(-3),
            NewExpiryDate = DateTime.UtcNow.AddMonths(9),
            RenewalDate = DateTime.UtcNow.AddMonths(-3),
            FeePaid = 15.00m,
            PaymentReference = "RCP-REN-001",
            ProcessedBy = "Admin Desk"
        };
        DbContext.MembershipRenewals.Add(renewal);

        // 6. Member Status History
        var statusHistory = new MemberStatusHistory(Guid.NewGuid(), TenantId)
        {
            MemberId = MemberId,
            PreviousStatus = "Pending",
            NewStatus = "Active",
            Reason = "Enrollment confirmed",
            ChangedBy = "Registrar"
        };
        DbContext.MemberStatusHistories.Add(statusHistory);

        DbContext.SaveChanges();
    }
}

public class MemberPortalServiceTests
{
    private readonly MemberPortalTestFixture _f = new();

    [Fact]
    public async Task GetDashboardAsync_ReturnsAggregatedPatronMetrics()
    {
        var result = await _f.Service.GetDashboardAsync();

        result.IsSuccess.Should().BeTrue();
        var dash = result.Value;
        dash.FullName.Should().Be("Jane Doe");
        dash.Email.Should().Be("jane.doe@university.edu");
        dash.MembershipNumber.Should().Be("MEM-2026-0001");
        dash.MembershipTypeName.Should().Be("Student Undergraduate");
        dash.MembershipStatus.Should().Be("Active");
        dash.DaysUntilExpiry.Should().BeGreaterThan(0);
        dash.IsMembershipExpired.Should().BeFalse();
        dash.PrimaryCardBarcode.Should().Be("2026001001");
    }

    [Fact]
    public async Task GetProfileAsync_ReturnsAuthenticatedMemberProfile()
    {
        var result = await _f.Service.GetProfileAsync();

        result.IsSuccess.Should().BeTrue();
        var profile = result.Value;
        profile.FullName.Should().Be("Jane Doe");
        profile.Email.Should().Be("jane.doe@university.edu");
        profile.PhoneNumber.Should().Be("+1 555-0199");
        profile.Address.Should().Be("Campus Hall Dorm 4B");
        profile.Cards.Should().HaveCount(1);
        profile.Cards[0].Barcode.Should().Be("2026001001");
    }

    [Fact]
    public async Task UpdateProfileAsync_OnlyModifiesPermittedFields_LeavesProtectedFieldsIntact()
    {
        var request = new UpdateMyProfileRequest
        {
            PhoneNumber = "+1 555-9999",
            Address = "New Off-Campus Apartment 12"
        };

        var result = await _f.Service.UpdateProfileAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.PhoneNumber.Should().Be("+1 555-9999");
        result.Value.Address.Should().Be("New Off-Campus Apartment 12");
        result.Value.MembershipNumber.Should().Be("MEM-2026-0001");
        result.Value.Status.Should().Be("Active");
        result.Value.MemberCategory.Should().Be("Student");

        // Verify in DB directly
        var memberInDb = await _f.DbContext.Members.FindAsync(_f.MemberId);
        memberInDb!.PhoneNumber.Should().Be("+1 555-9999");
        memberInDb.Address.Should().Be("New Off-Campus Apartment 12");
        memberInDb.MembershipNumber.Should().Be("MEM-2026-0001");
    }

    [Fact]
    public async Task GetMembershipInfoAsync_ReturnsTierLimitsAndHistory()
    {
        var result = await _f.Service.GetMembershipInfoAsync();

        result.IsSuccess.Should().BeTrue();
        var info = result.Value;
        info.MembershipNumber.Should().Be("MEM-2026-0001");
        info.MembershipTypeName.Should().Be("Student Undergraduate");
        info.MaxAllowedLoans.Should().Be(5);
        info.LoanPeriodDays.Should().Be(14);
        info.MaxRenewalsAllowed.Should().Be(2);
        info.GracePeriodDays.Should().Be(3);
        info.DailyFineAmount.Should().Be(0.50m);
        info.RenewalHistory.Should().HaveCount(1);
        info.StatusHistory.Should().HaveCount(1);
    }

    [Fact]
    public async Task RequestLoanRenewalAsync_ValidatesOwnershipAndRenews()
    {
        var loanId = Guid.NewGuid();

        // Seed loan in DbContext so MemberPortalService can verify ownership
        var loanEntity = new Loan(loanId, _f.TenantId)
        {
            MemberId = _f.MemberId,
            BookCopyId = Guid.NewGuid(),
            BranchId = Guid.NewGuid(),
            DueDateUtc = DateTime.UtcNow.AddDays(7),
            Status = "Active"
        };
        _f.DbContext.Loans.Add(loanEntity);
        await _f.DbContext.SaveChangesAsync();

        _f.CirculationService.RenewResult = new LoanDto
        {
            Id = loanId,
            MemberId = _f.MemberId,
            BookTitle = "Introduction to Algorithms",
            CopyBarcode = "COPY-ALGO-01",
            Status = "Active",
            DueDateUtc = DateTime.UtcNow.AddDays(14),
            RenewalCount = 1
        };

        var result = await _f.Service.RequestLoanRenewalAsync(loanId);

        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().Be(loanId);
        _f.CirculationService.LastRenewLoanRequest.Should().NotBeNull();
        _f.CirculationService.LastRenewLoanRequest!.LoanId.Should().Be(loanId);
    }

    [Fact]
    public async Task CancelReservationAsync_ValidatesOwnershipAndCancels()
    {
        var resId = Guid.NewGuid();

        // Seed reservation in DbContext
        var resEntity = new Reservation(resId, _f.TenantId)
        {
            MemberId = _f.MemberId,
            BookId = Guid.NewGuid(),
            BranchId = Guid.NewGuid(),
            Status = "Queued",
            QueuePosition = 2
        };
        _f.DbContext.Reservations.Add(resEntity);
        await _f.DbContext.SaveChangesAsync();

        var result = await _f.Service.CancelReservationAsync(resId, new CancelMyReservationRequest { Reason = "No longer needed" });

        result.IsSuccess.Should().BeTrue();
        _f.ReservationService.LastCancelledId.Should().Be(resId);
    }

    [Fact]
    public async Task GetFinancialSummaryAsync_ReturnsAggregatedFinesAndBalances()
    {
        _f.FinanceService.FinancialSummaryResult = new MemberFinancialSummaryDto
        {
            MemberId = _f.MemberId,
            TotalOutstandingBalance = 5.00m,
            TotalPaidAmount = 10.00m,
            TotalWaivedAmount = 0.00m,
            UnpaidFinesCount = 1,
            MaxFineThreshold = 20.00m
        };

        var result = await _f.Service.GetFinancialSummaryAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalOutstandingBalance.Should().Be(5.00m);
        result.Value.UnpaidFinesCount.Should().Be(1);
    }

    [Fact]
    public async Task GetReceiptAsync_ValidatesOwnership()
    {
        var paymentId = Guid.NewGuid();

        // Seed payment in DbContext
        var payment = new Payment(paymentId, _f.TenantId)
        {
            MemberId = _f.MemberId,
            Amount = 15.00m,
            PaymentMethod = "Cash",
            ReceiptNumber = "RCP-2026-0099"
        };
        _f.DbContext.Payments.Add(payment);
        await _f.DbContext.SaveChangesAsync();

        _f.FinanceService.ReceiptResult = new PaymentReceiptDto
        {
            MemberId = _f.MemberId,
            ReceiptNumber = "RCP-2026-0099",
            Amount = 15.00m
        };

        var result = await _f.Service.GetReceiptAsync(paymentId);

        result.IsSuccess.Should().BeTrue();
        result.Value.ReceiptNumber.Should().Be("RCP-2026-0099");
    }

    [Fact]
    public async Task ChangePasswordAsync_ValidatesAndCallsAuthService()
    {
        var req = new ChangePasswordRequest("OldPassword123!", "NewStrongPassword456!");

        var result = await _f.Service.ChangePasswordAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();
        _f.AuthService.LastChangedUserId.Should().Be(_f.MemberUserId);
    }
}

#region Fake Services for Testing

public class FakeCirculationService : ICirculationService
{
    public RenewLoanRequest? LastRenewLoanRequest { get; set; }
    public LoanDto? RenewResult { get; set; }

    public Task<Result<LoanDto>> RenewLoanAsync(RenewLoanRequest request, CancellationToken ct = default)
    {
        LastRenewLoanRequest = request;
        return Task.FromResult(Result.Success(RenewResult ?? new LoanDto { Id = request.LoanId ?? Guid.Empty }));
    }

    public Task<Result<IReadOnlyList<LoanDto>>> GetActiveLoansByMemberAsync(Guid memberId, CancellationToken ct = default)
    {
        IReadOnlyList<LoanDto> list = new List<LoanDto>();
        return Task.FromResult(Result.Success(list));
    }

    public Task<Result<PagedList<LoanDto>>> GetPagedLoansAsync(LoanFilterRequest request, CancellationToken ct = default)
    {
        var paged = new PagedList<LoanDto>(new List<LoanDto>(), 0, request.PageNumber, request.PageSize);
        return Task.FromResult(Result.Success(paged));
    }

    public Task<Result<LoanDetailDto>> GetLoanByIdAsync(Guid id, CancellationToken ct = default)
    {
        return Task.FromResult(Result.Success(new LoanDetailDto { Id = id }));
    }

    public Task<Result<LoanDto>> IssueBookAsync(IssueBookRequest request, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<LoanDto>> ReturnBookAsync(ReturnBookRequest request, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<PagedList<LoanDto>>> GetOverdueLoansAsync(LoanFilterRequest request, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<CirculationStatsDto>> GetCirculationStatsAsync(Guid? branchId = null, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<int>> ProcessOverdueLoansAsync(CancellationToken ct = default) => throw new NotImplementedException();
}

public class FakeReservationService : IReservationService
{
    public Guid? LastCancelledId { get; set; }

    public Task<Result<ReservationDto>> CreateReservationAsync(CreateReservationRequest request, CancellationToken ct = default)
    {
        var dto = new ReservationDto { Id = Guid.NewGuid(), BookId = request.BookId, MemberId = request.MemberId ?? Guid.Empty };
        return Task.FromResult(Result.Success(dto));
    }

    public Task<Result<ReservationDto>> CancelReservationAsync(Guid reservationId, CancelReservationRequest request, CancellationToken ct = default)
    {
        LastCancelledId = reservationId;
        return Task.FromResult(Result.Success(new ReservationDto { Id = reservationId, Status = "Cancelled" }));
    }

    public Task<Result<IReadOnlyList<ReservationDto>>> GetActiveReservationsByMemberAsync(Guid memberId, CancellationToken ct = default)
    {
        IReadOnlyList<ReservationDto> list = new List<ReservationDto>();
        return Task.FromResult(Result.Success(list));
    }

    public Task<Result<PagedList<ReservationDto>>> GetPagedReservationsAsync(ReservationFilterRequest request, CancellationToken ct = default)
    {
        var paged = new PagedList<ReservationDto>(new List<ReservationDto>(), 0, request.PageNumber, request.PageSize);
        return Task.FromResult(Result.Success(paged));
    }

    public Task<Result<ReservationDetailDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return Task.FromResult(Result.Success(new ReservationDetailDto { Id = id }));
    }

    public Task<Result<ReservationDto>> AllocateCopyAsync(Guid reservationId, AllocateReservationRequest request, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<ReservationDto?>> AutoAllocateAvailableCopyAsync(Guid bookCopyId, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<LoanDto>> FulfillReservationAsync(Guid reservationId, FulfillReservationRequest request, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<ReservationQueueSummaryDto>> GetQueueByBookIdAsync(Guid bookId, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<IReadOnlyList<ReservationDto>>> GetReadyForPickupAsync(Guid? branchId = null, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<int>> ProcessExpiredHoldsAsync(CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<ReservationStatsDto>> GetStatsAsync(Guid? branchId = null, CancellationToken ct = default) => throw new NotImplementedException();
}

public class FakeFinanceService : IFinanceService
{
    public MemberFinancialSummaryDto? FinancialSummaryResult { get; set; }
    public PaymentReceiptDto? ReceiptResult { get; set; }

    public Task<Result<MemberFinancialSummaryDto>> GetMemberFinancialSummaryAsync(Guid memberId, CancellationToken ct = default)
    {
        return Task.FromResult(Result.Success(FinancialSummaryResult ?? new MemberFinancialSummaryDto { MemberId = memberId }));
    }

    public Task<Result<IReadOnlyList<FineChargeDto>>> GetOutstandingFinesByMemberAsync(Guid memberId, CancellationToken ct = default)
    {
        IReadOnlyList<FineChargeDto> list = new List<FineChargeDto>();
        return Task.FromResult(Result.Success(list));
    }

    public Task<Result<PagedList<PaymentDto>>> GetPagedPaymentsAsync(PaymentFilterRequest request, CancellationToken ct = default)
    {
        var paged = new PagedList<PaymentDto>(new List<PaymentDto>(), 0, request.PageNumber, request.PageSize);
        return Task.FromResult(Result.Success(paged));
    }

    public Task<Result<PaymentReceiptDto>> GetReceiptByPaymentIdAsync(Guid paymentId, CancellationToken ct = default)
    {
        return Task.FromResult(Result.Success(ReceiptResult ?? new PaymentReceiptDto()));
    }

    public Task<Result<FineChargeDto>> AssessFineAsync(AssessFineRequest request, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<FineChargeDto>> WaiveFineAsync(Guid fineChargeId, WaiveFineRequest request, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<PaymentDto>> RecordPaymentAsync(RecordPaymentRequest request, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<FineChargeDetailDto>> GetFineByIdAsync(Guid id, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<PagedList<FineChargeDto>>> GetPagedFinesAsync(FineFilterRequest request, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<PaymentDetailDto>> GetPaymentByIdAsync(Guid id, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<PaymentReceiptDto>> GetReceiptByNumberAsync(string receiptNumber, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<FinanceStatsDto>> GetStatsAsync(CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Result<FineCalculationResultDto>> CalculateOverdueFineAsync(Guid loanId, DateTime? returnDateUtc = null, CancellationToken ct = default) => throw new NotImplementedException();
}

public class FakeNotificationService : INotificationService
{
    public List<NotificationDto> Notifications { get; } = new();

    public Task<PagedList<NotificationDto>> GetNotificationsAsync(NotificationFilterRequest request, CancellationToken cancellationToken = default)
    {
        var filtered = Notifications.Where(n => !request.UserId.HasValue || n.UserId == request.UserId.Value).ToList();
        return Task.FromResult(new PagedList<NotificationDto>(filtered, filtered.Count, request.PageNumber, request.PageSize));
    }

    public Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Notifications.Count(n => n.UserId == userId && !n.IsRead));
    }

    public Task<bool> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = Notifications.FirstOrDefault(n => n.Id == id);
        if (item != null) item.IsRead = true;
        return Task.FromResult(true);
    }

    public Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var items = Notifications.Where(n => n.UserId == userId && !n.IsRead).ToList();
        items.ForEach(n => n.IsRead = true);
        return Task.FromResult(items.Count);
    }

    public Task<IReadOnlyCollection<NotificationPreferenceDto>> GetUserPreferencesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<NotificationPreferenceDto> prefs = new List<NotificationPreferenceDto>
        {
            new() { UserId = userId, Category = "Circulation", InAppEnabled = true, EmailEnabled = true, IsMandatory = true }
        };
        return Task.FromResult(prefs);
    }

    public Task<bool> UpdateUserPreferencesAsync(Guid userId, BatchUpdatePreferencesRequest request, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(true);
    }

    public Task<NotificationDto?> GetNotificationByIdAsync(Guid id, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<NotificationDto> DispatchTemplateNotificationAsync(DispatchNotificationRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<bool> RetryNotificationAsync(Guid id, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<NotificationSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<IReadOnlyCollection<NotificationTemplateDto>> GetTemplatesAsync(CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<NotificationTemplateDto?> GetTemplateByCodeAsync(string templateCode, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<NotificationTemplateDto> CreateTemplateAsync(CreateNotificationTemplateRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<NotificationTemplateDto?> UpdateTemplateAsync(Guid id, UpdateNotificationTemplateRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<bool> DeleteTemplateAsync(Guid id, CancellationToken cancellationToken = default) => throw new NotImplementedException();
}

public class FakeAuthService : IAuthService
{
    public Guid? LastChangedUserId { get; set; }

    public Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        LastChangedUserId = userId;
        return Task.FromResult(true);
    }

    public Task<AuthResponse> LoginAsync(LoginRequest request, string? ipAddress = null, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<AuthResponse> RegisterAsync(RegisterRequest request, string? ipAddress = null, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, string? ipAddress = null, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<bool> RevokeTokenAsync(RevokeTokenRequest request, Guid? currentUserId = null, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<bool> RevokeAllTokensAsync(Guid userId, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<bool> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<bool> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<bool> VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<bool> ResendVerificationAsync(ResendVerificationRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
}

#endregion
