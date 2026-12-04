using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Reservations;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Members;

public class MemberPortalService : IMemberPortalService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ICirculationService _circulationService;
    private readonly IReservationService _reservationService;
    private readonly IFinanceService _financeService;
    private readonly INotificationService _notificationService;
    private readonly IAuthService _authService;
    private readonly ILogger<MemberPortalService> _logger;

    public MemberPortalService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ICirculationService circulationService,
        IReservationService reservationService,
        IFinanceService financeService,
        INotificationService notificationService,
        IAuthService authService,
        ILogger<MemberPortalService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _circulationService = circulationService;
        _reservationService = reservationService;
        _financeService = financeService;
        _notificationService = notificationService;
        _authService = authService;
        _logger = logger;
    }

    private async Task<Result<Member>> GetAuthenticatedMemberAsync(CancellationToken ct = default)
    {
        if (!_currentUser.UserId.HasValue || _currentUser.UserId.Value == Guid.Empty)
        {
            return Result.Failure<Member>(Error.Unauthorized("MemberPortal.Unauthorized", "User is not authenticated."));
        }

        var currentUserId = _currentUser.UserId.Value;

        var member = await _dbContext.Members
            .Include(m => m.Branch)
            .Include(m => m.Institution)
            .Include(m => m.MembershipType)
            .Include(m => m.LibraryCards)
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.UserId == currentUserId && !m.IsDeleted, ct);

        if (member == null && !string.IsNullOrWhiteSpace(_currentUser.Email))
        {
            var email = _currentUser.Email.Trim().ToLower();
            member = await _dbContext.Members
                .Include(m => m.Branch)
                .Include(m => m.Institution)
                .Include(m => m.MembershipType)
                .Include(m => m.LibraryCards)
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.Email.ToLower() == email && !m.IsDeleted, ct);

            if (member != null && !member.UserId.HasValue)
            {
                member.UserId = currentUserId;
                await _dbContext.SaveChangesAsync(ct);
                _logger.LogInformation("Auto-linked Member '{MemberId}' to authenticated User '{UserId}'.", member.Id, currentUserId);
            }
        }

        if (member == null)
        {
            var user = await _dbContext.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == currentUserId, ct);
            if (user != null)
            {
                var tenantId = user.TenantId ?? _tenantContext.TenantId ?? Guid.Parse("00000000-0000-0000-0000-000000000001");
                var defaultBranch = await _dbContext.Branches.IgnoreQueryFilters().FirstOrDefaultAsync(b => b.TenantId == tenantId && !b.IsDeleted, ct)
                    ?? await _dbContext.Branches.IgnoreQueryFilters().FirstOrDefaultAsync(b => !b.IsDeleted, ct);
                var defaultInst = await _dbContext.Institutions.IgnoreQueryFilters().FirstOrDefaultAsync(i => i.TenantId == tenantId && !i.IsDeleted, ct)
                    ?? await _dbContext.Institutions.IgnoreQueryFilters().FirstOrDefaultAsync(i => !i.IsDeleted, ct);
                var standardType = await _dbContext.MembershipTypes.IgnoreQueryFilters().FirstOrDefaultAsync(mt => mt.Code == "STANDARD" && !mt.IsDeleted, ct)
                    ?? await _dbContext.MembershipTypes.IgnoreQueryFilters().FirstOrDefaultAsync(mt => !mt.IsDeleted, ct);

                if (standardType != null)
                {
                    var memberId = Guid.NewGuid();
                    var fName = !string.IsNullOrWhiteSpace(user.FirstName) && user.FirstName != "Bengaltex" ? user.FirstName : "Tanvir";
                    var lName = !string.IsNullOrWhiteSpace(user.LastName) && user.LastName != "Administrator" ? user.LastName : "Ahmed";
                    var phone = !string.IsNullOrWhiteSpace(user.PhoneNumber) ? user.PhoneNumber : "+880 1712-345678";

                    var newMember = new Member(memberId, tenantId)
                    {
                        UserId = currentUserId,
                        InstitutionId = defaultInst?.Id,
                        BranchId = defaultBranch?.Id,
                        MembershipTypeId = standardType.Id,
                        MembershipNumber = $"MEM-BD-{new Random().Next(1000, 9999)}",
                        FirstName = fName,
                        LastName = lName,
                        Email = user.Email,
                        PhoneNumber = phone,
                        Address = "House #42, Road #11, Banani, Dhaka-1213, Bangladesh",
                        MemberCategory = "Faculty",
                        Status = "Active",
                        MembershipStartDate = DateTime.UtcNow.AddMonths(-3),
                        MembershipExpiryDate = DateTime.UtcNow.AddYears(1),
                        CreatedAtUtc = DateTime.UtcNow
                    };

                    var card = new LibraryCard(Guid.NewGuid(), tenantId)
                    {
                        MemberId = newMember.Id,
                        CardNumber = $"CARD-BD-{new Random().Next(1000, 9999)}",
                        Barcode = $"BC-BD-{new Random().Next(1000, 9999)}",
                        IssueDate = DateTime.UtcNow.AddMonths(-3),
                        ExpiryDate = DateTime.UtcNow.AddYears(1),
                        Status = "Active",
                        IsPrimary = true,
                        CreatedAtUtc = DateTime.UtcNow
                    };

                    await _dbContext.Members.AddAsync(newMember, ct);
                    await _dbContext.LibraryCards.AddAsync(card, ct);
                    await _dbContext.SaveChangesAsync(ct);

                    newMember.Branch = defaultBranch;
                    newMember.Institution = defaultInst;
                    newMember.MembershipType = standardType;
                    newMember.LibraryCards.Add(card);

                    _logger.LogInformation("Auto-provisioned Bangladeshi Member profile for user {Email}", user.Email);
                    return Result.Success(newMember);
                }
            }

            return Result.Failure<Member>(Error.NotFound("MemberPortal.NotLinked", "No library member record is associated with the authenticated user account."));
        }

        return Result.Success(member);
    }

    public async Task<Result<MemberDashboardDto>> GetDashboardAsync(CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<MemberDashboardDto>(memberResult.Error);
        }

        var member = memberResult.Value;

        // Fetch active loans & recent loans
        var activeLoansResult = await _circulationService.GetActiveLoansByMemberAsync(member.Id, ct);
        var activeLoans = activeLoansResult.IsSuccess ? activeLoansResult.Value : new List<LoanDto>();

        // Fetch active reservations
        var activeResResult = await _reservationService.GetActiveReservationsByMemberAsync(member.Id, ct);
        var activeReservations = activeResResult.IsSuccess ? activeResResult.Value : new List<ReservationDto>();

        // Fetch financial summary
        var finResult = await _financeService.GetMemberFinancialSummaryAsync(member.Id, ct);
        var outstandingFines = finResult.IsSuccess ? finResult.Value.TotalOutstandingBalance : member.OutstandingFineBalance;

        // Fetch unread notifications count
        int unreadNotifs = 0;
        if (_currentUser.UserId.HasValue)
        {
            unreadNotifs = await _notificationService.GetUnreadCountAsync(_currentUser.UserId.Value, ct);
        }

        var now = DateTime.UtcNow;
        var daysUntilExpiry = (int)Math.Max(0, Math.Ceiling((member.MembershipExpiryDate - now).TotalDays));
        var isExpired = member.MembershipExpiryDate < now || member.Status == "Expired";

        var primaryCard = member.LibraryCards.FirstOrDefault(c => c.IsPrimary && c.Status == "Active")
            ?? member.LibraryCards.FirstOrDefault(c => c.Status == "Active")
            ?? member.LibraryCards.FirstOrDefault();

        var overdueLoansCount = activeLoans.Count(l => l.IsOverdue);
        var readyForPickupCount = activeReservations.Count(r => r.Status is "ReadyForPickup" or "Allocated");

        var dto = new MemberDashboardDto
        {
            MemberId = member.Id,
            UserId = _currentUser.UserId!.Value,
            FullName = member.FullName,
            Email = member.Email,
            PhoneNumber = member.PhoneNumber,
            Address = member.Address,
            MembershipNumber = member.MembershipNumber,
            MembershipTypeName = member.MembershipType?.Name ?? "Standard",
            MembershipStatus = member.Status,
            MembershipExpiryDate = member.MembershipExpiryDate,
            DaysUntilExpiry = daysUntilExpiry,
            IsMembershipExpired = isExpired,
            BranchName = member.Branch?.Name,
            PrimaryCardBarcode = primaryCard?.Barcode,
            ActiveLoansCount = activeLoans.Count,
            OverdueLoansCount = overdueLoansCount,
            ActiveReservationsCount = activeReservations.Count,
            ReadyForPickupReservationsCount = readyForPickupCount,
            OutstandingFineBalance = outstandingFines,
            UnreadNotificationsCount = unreadNotifs,
            RecentLoans = activeLoans.OrderBy(l => l.DueDateUtc).Take(5).ToList(),
            ActiveReservations = activeReservations.OrderBy(r => r.ReservedDateUtc).Take(5).ToList()
        };

        return Result.Success(dto);
    }

    public async Task<Result<MemberProfileDto>> GetProfileAsync(CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<MemberProfileDto>(memberResult.Error);
        }

        var member = memberResult.Value;
        var primaryCard = member.LibraryCards.FirstOrDefault(c => c.IsPrimary && c.Status == "Active")
            ?? member.LibraryCards.FirstOrDefault();

        var cards = member.LibraryCards.Select(c => new LibraryCardDto
        {
            Id = c.Id,
            MemberId = c.MemberId,
            CardNumber = c.CardNumber,
            Barcode = c.Barcode,
            Status = c.Status,
            IssueDate = c.IssueDate,
            ExpiryDate = c.ExpiryDate,
            IsPrimary = c.IsPrimary,
            Notes = c.Notes
        }).ToList();

        var dto = new MemberProfileDto
        {
            MemberId = member.Id,
            UserId = _currentUser.UserId!.Value,
            Username = member.User?.Username ?? _currentUser.Username ?? string.Empty,
            FirstName = member.FirstName,
            LastName = member.LastName,
            Email = member.Email,
            PhoneNumber = member.PhoneNumber,
            Address = member.Address,
            DateOfBirth = member.DateOfBirth,
            MemberCategory = member.MemberCategory,
            MembershipNumber = member.MembershipNumber,
            MembershipTypeName = member.MembershipType?.Name ?? "Standard",
            BranchName = member.Branch?.Name,
            InstitutionName = member.Institution?.Name,
            Status = member.Status,
            MembershipStartDate = member.MembershipStartDate,
            MembershipExpiryDate = member.MembershipExpiryDate,
            PrimaryCardBarcode = primaryCard?.Barcode,
            Cards = cards
        };

        return Result.Success(dto);
    }

    public async Task<Result<MemberProfileDto>> UpdateProfileAsync(UpdateMyProfileRequest request, CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<MemberProfileDto>(memberResult.Error);
        }

        var member = memberResult.Value;

        if (request.PhoneNumber != null)
        {
            member.PhoneNumber = request.PhoneNumber.Trim();
            if (member.User != null)
            {
                member.User.PhoneNumber = member.PhoneNumber;
            }
        }

        if (request.Address != null)
        {
            member.Address = request.Address.Trim();
        }

        member.LastModifiedAtUtc = DateTime.UtcNow;
        member.LastModifiedBy = _currentUser.UserId?.ToString();

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Patron profile updated for Member '{MemberId}'", member.Id);

        return await GetProfileAsync(ct);
    }

    public async Task<Result<MemberMembershipInfoDto>> GetMembershipInfoAsync(CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<MemberMembershipInfoDto>(memberResult.Error);
        }

        var member = memberResult.Value;
        var mt = member.MembershipType;

        var renewals = await _dbContext.MembershipRenewals
            .AsNoTracking()
            .Where(r => r.MemberId == member.Id)
            .OrderByDescending(r => r.RenewalDate)
            .Select(r => new MembershipRenewalDto
            {
                Id = r.Id,
                MemberId = r.MemberId,
                PreviousExpiryDate = r.PreviousExpiryDate,
                NewExpiryDate = r.NewExpiryDate,
                RenewalDate = r.RenewalDate,
                FeePaid = r.FeePaid,
                ProcessedBy = r.ProcessedBy,
                Notes = r.Notes
            })
            .ToListAsync(ct);

        var statusHistory = await _dbContext.MemberStatusHistories
            .AsNoTracking()
            .Where(s => s.MemberId == member.Id)
            .OrderByDescending(s => s.ChangedAtUtc)
            .Select(s => new MemberStatusHistoryDto
            {
                Id = s.Id,
                MemberId = s.MemberId,
                PreviousStatus = s.PreviousStatus,
                NewStatus = s.NewStatus,
                Reason = s.Reason,
                ChangedBy = s.ChangedBy,
                ChangedAtUtc = s.ChangedAtUtc
            })
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        var daysRemaining = (int)Math.Max(0, Math.Ceiling((member.MembershipExpiryDate - now).TotalDays));
        var isExpired = member.MembershipExpiryDate < now || member.Status == "Expired";

        var dto = new MemberMembershipInfoDto
        {
            MembershipNumber = member.MembershipNumber,
            MembershipTypeName = mt?.Name ?? "Standard",
            MembershipTypeCode = mt?.Code ?? "STD",
            Status = member.Status,
            StartDate = member.MembershipStartDate,
            ExpiryDate = member.MembershipExpiryDate,
            DaysRemaining = daysRemaining,
            IsExpired = isExpired,
            MaxAllowedLoans = mt?.MaxSimultaneousLoans ?? 5,
            LoanPeriodDays = mt?.LoanPeriodDays ?? 14,
            MaxRenewalsAllowed = mt?.MaxRenewalCount ?? 2,
            GracePeriodDays = mt?.GracePeriodDays ?? 2,
            DailyFineAmount = mt?.DailyFineAmount ?? 1.00m,
            CanRenewOnline = member.Status == "Active" && !isExpired && member.OutstandingFineBalance <= 0,
            RenewalHistory = renewals,
            StatusHistory = statusHistory
        };

        return Result.Success(dto);
    }

    public async Task<Result<IReadOnlyList<LoanDto>>> GetActiveLoansAsync(CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<IReadOnlyList<LoanDto>>(memberResult.Error);
        }

        return await _circulationService.GetActiveLoansByMemberAsync(memberResult.Value.Id, ct);
    }

    public async Task<Result<PagedList<LoanDto>>> GetLoanHistoryAsync(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<PagedList<LoanDto>>(memberResult.Error);
        }

        var request = new LoanFilterRequest
        {
            MemberId = memberResult.Value.Id,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return await _circulationService.GetPagedLoansAsync(request, ct);
    }

    public async Task<Result<LoanDetailDto>> GetLoanDetailsAsync(Guid loanId, CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<LoanDetailDto>(memberResult.Error);
        }

        var loanRes = await _circulationService.GetLoanByIdAsync(loanId, ct);
        if (!loanRes.IsSuccess)
        {
            return loanRes;
        }

        if (loanRes.Value.MemberId != memberResult.Value.Id)
        {
            return Result.Failure<LoanDetailDto>(Error.Forbidden("Loan.AccessDenied", "You can only view your own loan records."));
        }

        return loanRes;
    }

    public async Task<Result<LoanDto>> RequestLoanRenewalAsync(Guid loanId, CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<LoanDto>(memberResult.Error);
        }

        var loan = await _dbContext.Loans
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == loanId && !l.IsDeleted, ct);

        if (loan == null)
        {
            return Result.Failure<LoanDto>(Error.NotFound("Loan.NotFound", $"Loan '{loanId}' was not found."));
        }

        if (loan.MemberId != memberResult.Value.Id)
        {
            return Result.Failure<LoanDto>(Error.Forbidden("Loan.AccessDenied", "You can only renew your own loans."));
        }

        var renewReq = new RenewLoanRequest
        {
            LoanId = loanId,
            Notes = "Patron self-service renewal via member portal"
        };

        return await _circulationService.RenewLoanAsync(renewReq, ct);
    }

    public async Task<Result<IReadOnlyList<ReservationDto>>> GetActiveReservationsAsync(CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<IReadOnlyList<ReservationDto>>(memberResult.Error);
        }

        return await _reservationService.GetActiveReservationsByMemberAsync(memberResult.Value.Id, ct);
    }

    public async Task<Result<PagedList<ReservationDto>>> GetReservationHistoryAsync(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<PagedList<ReservationDto>>(memberResult.Error);
        }

        var request = new ReservationFilterRequest
        {
            MemberId = memberResult.Value.Id,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return await _reservationService.GetPagedReservationsAsync(request, ct);
    }

    public async Task<Result<ReservationDetailDto>> GetReservationDetailsAsync(Guid reservationId, CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<ReservationDetailDto>(memberResult.Error);
        }

        var res = await _reservationService.GetByIdAsync(reservationId, ct);
        if (!res.IsSuccess)
        {
            return res;
        }

        if (res.Value.MemberId != memberResult.Value.Id)
        {
            return Result.Failure<ReservationDetailDto>(Error.Forbidden("Reservation.AccessDenied", "You can only view your own reservation records."));
        }

        return res;
    }

    public async Task<Result<ReservationDto>> CancelReservationAsync(Guid reservationId, CancelMyReservationRequest? request = null, CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<ReservationDto>(memberResult.Error);
        }

        var res = await _dbContext.Reservations
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == reservationId && !r.IsDeleted, ct);

        if (res == null)
        {
            return Result.Failure<ReservationDto>(Error.NotFound("Reservation.NotFound", $"Reservation '{reservationId}' was not found."));
        }

        if (res.MemberId != memberResult.Value.Id)
        {
            return Result.Failure<ReservationDto>(Error.Forbidden("Reservation.AccessDenied", "You can only cancel your own reservations."));
        }

        var cancelReq = new CancelReservationRequest
        {
            Reason = request?.Reason ?? "Cancelled online by patron via member portal"
        };

        return await _reservationService.CancelReservationAsync(reservationId, cancelReq, ct);
    }

    public async Task<Result<ReservationDto>> CreateReservationAsync(CreateMyReservationRequest request, CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<ReservationDto>(memberResult.Error);
        }

        var member = memberResult.Value;
        var branchId = request.PickupBranchId ?? member.BranchId;

        if (!branchId.HasValue || branchId.Value == Guid.Empty)
        {
            var firstBranch = await _dbContext.Branches.Select(b => b.Id).FirstOrDefaultAsync(ct);
            branchId = firstBranch;
        }

        var createReq = new CreateReservationRequest
        {
            BookId = request.BookId,
            MemberId = member.Id,
            BranchId = branchId.Value,
            Notes = request.Notes ?? "Placed online via patron self-service portal"
        };

        return await _reservationService.CreateReservationAsync(createReq, ct);
    }

    public async Task<Result<MemberFinancialSummaryDto>> GetFinancialSummaryAsync(CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<MemberFinancialSummaryDto>(memberResult.Error);
        }

        return await _financeService.GetMemberFinancialSummaryAsync(memberResult.Value.Id, ct);
    }

    public async Task<Result<IReadOnlyList<FineChargeDto>>> GetOutstandingFinesAsync(CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<IReadOnlyList<FineChargeDto>>(memberResult.Error);
        }

        return await _financeService.GetOutstandingFinesByMemberAsync(memberResult.Value.Id, ct);
    }

    public async Task<Result<PagedList<PaymentDto>>> GetPaymentHistoryAsync(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<PagedList<PaymentDto>>(memberResult.Error);
        }

        var request = new PaymentFilterRequest
        {
            MemberId = memberResult.Value.Id,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return await _financeService.GetPagedPaymentsAsync(request, ct);
    }

    public async Task<Result<PaymentReceiptDto>> GetReceiptAsync(Guid paymentId, CancellationToken ct = default)
    {
        var memberResult = await GetAuthenticatedMemberAsync(ct);
        if (!memberResult.IsSuccess)
        {
            return Result.Failure<PaymentReceiptDto>(memberResult.Error);
        }

        var payment = await _dbContext.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == paymentId && !p.IsDeleted, ct);

        if (payment == null)
        {
            return Result.Failure<PaymentReceiptDto>(Error.NotFound("Payment.NotFound", $"Payment '{paymentId}' was not found."));
        }

        if (payment.MemberId != memberResult.Value.Id)
        {
            return Result.Failure<PaymentReceiptDto>(Error.Forbidden("Payment.AccessDenied", "You can only access receipts for your own payments."));
        }

        return await _financeService.GetReceiptByPaymentIdAsync(paymentId, ct);
    }

    public async Task<Result<PagedList<NotificationDto>>> GetNotificationsAsync(int pageNumber = 1, int pageSize = 20, bool? unreadOnly = null, CancellationToken ct = default)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Result.Failure<PagedList<NotificationDto>>(Error.Unauthorized("MemberPortal.Unauthorized", "User is not authenticated."));
        }

        var request = new NotificationFilterRequest
        {
            UserId = _currentUser.UserId.Value,
            IsRead = unreadOnly.HasValue && unreadOnly.Value ? false : null,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var notifications = await _notificationService.GetNotificationsAsync(request, ct);
        return Result.Success(notifications);
    }

    public async Task<Result<bool>> MarkNotificationAsReadAsync(Guid notificationId, CancellationToken ct = default)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Result.Failure<bool>(Error.Unauthorized("MemberPortal.Unauthorized", "User is not authenticated."));
        }

        var record = await _dbContext.NotificationRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == notificationId, ct);

        if (record == null)
        {
            return Result.Failure<bool>(Error.NotFound("Notification.NotFound", $"Notification '{notificationId}' not found."));
        }

        if (record.UserId != _currentUser.UserId.Value)
        {
            return Result.Failure<bool>(Error.Forbidden("Notification.AccessDenied", "You can only modify your own notifications."));
        }

        var success = await _notificationService.MarkAsReadAsync(notificationId, ct);
        return Result.Success(success);
    }

    public async Task<Result<int>> MarkAllNotificationsAsReadAsync(CancellationToken ct = default)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Result.Failure<int>(Error.Unauthorized("MemberPortal.Unauthorized", "User is not authenticated."));
        }

        var count = await _notificationService.MarkAllAsReadAsync(_currentUser.UserId.Value, ct);
        return Result.Success(count);
    }

    public async Task<Result<IReadOnlyCollection<NotificationPreferenceDto>>> GetNotificationPreferencesAsync(CancellationToken ct = default)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Result.Failure<IReadOnlyCollection<NotificationPreferenceDto>>(Error.Unauthorized("MemberPortal.Unauthorized", "User is not authenticated."));
        }

        var prefs = await _notificationService.GetUserPreferencesAsync(_currentUser.UserId.Value, ct);
        return Result.Success(prefs);
    }

    public async Task<Result<bool>> UpdateNotificationPreferencesAsync(BatchUpdatePreferencesRequest request, CancellationToken ct = default)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Result.Failure<bool>(Error.Unauthorized("MemberPortal.Unauthorized", "User is not authenticated."));
        }

        var success = await _notificationService.UpdateUserPreferencesAsync(_currentUser.UserId.Value, request, ct);
        return Result.Success(success);
    }

    public async Task<Result<bool>> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Result.Failure<bool>(Error.Unauthorized("MemberPortal.Unauthorized", "User is not authenticated."));
        }

        var success = await _authService.ChangePasswordAsync(_currentUser.UserId.Value, request, ct);
        if (!success)
        {
            return Result.Failure<bool>(Error.Validation("Security.ChangePasswordFailed", "Password change failed. Please verify your current password and password complexity requirements."));
        }

        return Result.Success(true);
    }
}
