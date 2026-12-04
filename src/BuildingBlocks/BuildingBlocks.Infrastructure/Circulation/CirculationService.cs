using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Circulation;

public class CirculationService : ICirculationService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<CirculationService> _logger;

    public CirculationService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<CirculationService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<LoanDto>> IssueBookAsync(IssueBookRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<LoanDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        // 1. Resolve Member
        Member? member = null;
        if (request.MemberId.HasValue && request.MemberId.Value != Guid.Empty)
        {
            member = await _context.Members
                .Include(m => m.MembershipType)
                .Include(m => m.LibraryCards)
                .FirstOrDefaultAsync(m => m.Id == request.MemberId.Value && !m.IsDeleted, ct);
        }
        else if (!string.IsNullOrWhiteSpace(request.MemberBarcodeOrNumber))
        {
            var search = request.MemberBarcodeOrNumber.Trim();
            member = await _context.Members
                .Include(m => m.MembershipType)
                .Include(m => m.LibraryCards)
                .FirstOrDefaultAsync(m => !m.IsDeleted && (
                    m.MembershipNumber == search ||
                    m.LibraryCards.Any(c => c.Barcode == search && c.Status == "Active")), ct);
        }

        if (member == null)
            return Result.Failure<LoanDto>(Error.NotFound("Member.NotFound", "Member not found."));

        // 2. Validate Member Eligibility
        if (!member.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<LoanDto>(Error.Validation("Member.NotActive", $"Member status is '{member.Status}'. Only active members may borrow items."));

        if (member.MembershipExpiryDate < DateTime.UtcNow)
            return Result.Failure<LoanDto>(Error.Validation("Member.Expired", "Membership has expired. Renewal is required prior to borrowing."));

        if (member.OverdueLoansCount > 0)
            return Result.Failure<LoanDto>(Error.Validation("Member.HasOverdueLoans", $"Member has {member.OverdueLoansCount} overdue loan(s). All overdue items must be returned before new checkouts."));

        var maxFines = member.MembershipType?.MaxFineThreshold ?? 50m;
        if (member.OutstandingFineBalance > maxFines)
            return Result.Failure<LoanDto>(Error.Validation("Member.FineExceeded", $"Member has outstanding fines of {member.OutstandingFineBalance:C}, exceeding the allowed threshold of {maxFines:C}."));

        var maxBooks = member.MembershipType?.MaxSimultaneousLoans ?? 5;
        if (member.TotalActiveLoans >= maxBooks)
            return Result.Failure<LoanDto>(Error.Validation("Member.LoanCapReached", $"Member has reached the maximum borrowing limit of {maxBooks} item(s)."));

        // 3. Resolve BookCopy
        BookCopy? copy = null;
        if (request.BookCopyId.HasValue && request.BookCopyId.Value != Guid.Empty)
        {
            copy = await _context.BookCopies
                .Include(c => c.Book)
                .FirstOrDefaultAsync(c => c.Id == request.BookCopyId.Value && !c.IsDeleted, ct);
        }
        else if (!string.IsNullOrWhiteSpace(request.CopyBarcode))
        {
            var barcode = request.CopyBarcode.Trim();
            copy = await _context.BookCopies
                .Include(c => c.Book)
                .FirstOrDefaultAsync(c => !c.IsDeleted && (c.Barcode == barcode || c.AccessionNumber == barcode), ct);
        }

        if (copy == null)
            return Result.Failure<LoanDto>(Error.NotFound("BookCopy.NotFound", "Physical copy not found."));

        if (!copy.IsActive)
            return Result.Failure<LoanDto>(Error.Validation("BookCopy.Inactive", "Physical copy is marked inactive."));

        // Concurrency-safe check: verify copy availability or reserved hold
        if (copy.Status.Equals("Reserved", StringComparison.OrdinalIgnoreCase))
        {
            var hasActiveHold = await _context.ReservationHolds
                .Include(h => h.Reservation)
                .AnyAsync(h => h.BookCopyId == copy.Id && h.Status == "Active" && h.Reservation != null && h.Reservation.MemberId == member.Id && !h.IsDeleted, ct);

            if (!hasActiveHold)
                return Result.Failure<LoanDto>(Error.Conflict("BookCopy.HeldForAnother", "This physical copy is reserved and on hold for another patron."));
        }
        else if (!copy.Status.Equals("Available", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure<LoanDto>(Error.Conflict("BookCopy.NotAvailable", $"Physical copy is currently '{copy.Status}', not available for loan."));
        }

        // Concurrency-safe check: verify no active loan exists for this copy
        var existingActiveLoan = await _context.Loans
            .AnyAsync(l => l.BookCopyId == copy.Id && (l.Status == "Active" || l.Status == "Overdue"), ct);

        if (existingActiveLoan)
            return Result.Failure<LoanDto>(Error.Conflict("BookCopy.AlreadyLoaned", "This physical copy is currently checked out on an active loan."));

        // 4. Determine Loan Parameters
        var branchId = request.BranchId ?? copy.BranchId;
        var loanPeriodDays = member.MembershipType?.LoanPeriodDays ?? 14;
        var dueDateUtc = request.DueDateOverride.HasValue
            ? request.DueDateOverride.Value.ToUniversalTime()
            : DateTime.UtcNow.AddDays(loanPeriodDays);

        var staffUser = !string.IsNullOrWhiteSpace(_currentUser.Username) ? _currentUser.Username : "System";

        // 5. Atomic State Transitions
        var loanId = Guid.NewGuid();
        var loan = new Loan(loanId, tenantId.Value)
        {
            BookCopyId = copy.Id,
            MemberId = member.Id,
            BranchId = branchId,
            LoanDateUtc = DateTime.UtcNow,
            DueDateUtc = dueDateUtc,
            RenewalCount = 0,
            Status = "Active",
            IssuedBy = staffUser,
            Notes = request.Notes
        };

        copy.Status = "Issued";
        member.TotalActiveLoans++;

        var statusHistory = new CopyStatusHistory(Guid.NewGuid(), tenantId.Value)
        {
            BookCopyId = copy.Id,
            FromStatus = "Available",
            ToStatus = "Issued",
            Reason = $"Issued to {member.FullName} ({member.MembershipNumber})",
            ChangedBy = staffUser,
            ChangedAtUtc = DateTime.UtcNow
        };

        var invTx = new InventoryTransaction(Guid.NewGuid(), tenantId.Value)
        {
            BookCopyId = copy.Id,
            TransactionType = "StatusChange",
            SourceBranchId = copy.BranchId,
            DestinationBranchId = copy.BranchId,
            PreviousStatus = "Available",
            NewStatus = "Issued",
            PerformedBy = staffUser,
            TransactionDateUtc = DateTime.UtcNow,
            Reason = $"Book checkout to loan {loan.Id}"
        };

        await _context.Loans.AddAsync(loan, ct);
        await _context.CopyStatusHistories.AddAsync(statusHistory, ct);
        await _context.InventoryTransactions.AddAsync(invTx, ct);

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Book copy {CopyId} successfully issued to member {MemberId} under loan {LoanId}.",
            copy.Id, member.Id, loan.Id);

        // Fetch Branch for full DTO mapping
        var branch = await _context.Branches.FindAsync(new object[] { branchId }, ct);

        return Result.Success(MapToLoanDto(loan, member, copy, branch?.Name));
    }

    public async Task<Result<LoanDto>> ReturnBookAsync(ReturnBookRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<LoanDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        // 1. Resolve Loan
        Loan? loan = null;
        if (request.LoanId.HasValue && request.LoanId.Value != Guid.Empty)
        {
            loan = await _context.Loans
                .Include(l => l.BookCopy).ThenInclude(c => c!.Book)
                .Include(l => l.Member).ThenInclude(m => m!.MembershipType)
                .Include(l => l.Branch)
                .FirstOrDefaultAsync(l => l.Id == request.LoanId.Value && !l.IsDeleted, ct);
        }
        else if (request.BookCopyId.HasValue || !string.IsNullOrWhiteSpace(request.CopyBarcode))
        {
            Guid? targetCopyId = request.BookCopyId;
            if (!targetCopyId.HasValue && !string.IsNullOrWhiteSpace(request.CopyBarcode))
            {
                var barcode = request.CopyBarcode.Trim();
                var c = await _context.BookCopies.FirstOrDefaultAsync(x => !x.IsDeleted && (x.Barcode == barcode || x.AccessionNumber == barcode), ct);
                targetCopyId = c?.Id;
            }

            if (targetCopyId.HasValue)
            {
                loan = await _context.Loans
                    .Include(l => l.BookCopy).ThenInclude(c => c!.Book)
                    .Include(l => l.Member).ThenInclude(m => m!.MembershipType)
                    .Include(l => l.Branch)
                    .FirstOrDefaultAsync(l => l.BookCopyId == targetCopyId.Value && !l.IsDeleted && (l.Status == "Active" || l.Status == "Overdue"), ct);
            }
        }

        if (loan == null || loan.Status.Equals("Returned", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<LoanDto>(Error.NotFound("Loan.NotFound", "No active or overdue loan found for the specified item."));

        var staffUser = !string.IsNullOrWhiteSpace(_currentUser.Username) ? _currentUser.Username : "System";
        var wasOverdue = loan.Status.Equals("Overdue", StringComparison.OrdinalIgnoreCase) || DateTime.UtcNow > loan.DueDateUtc;

        // 2. Perform Return State Transitions
        loan.Status = "Returned";
        loan.ReturnDateUtc = DateTime.UtcNow;
        loan.ReceivedBy = staffUser;

        // 3. Condition & Inspection
        var condition = string.IsNullOrWhiteSpace(request.ConditionOnReturn) ? "Good" : request.ConditionOnReturn.Trim();
        var isDamaged = request.DamageNoted ||
                        condition.Equals("Damaged", StringComparison.OrdinalIgnoreCase) ||
                        condition.Equals("Poor", StringComparison.OrdinalIgnoreCase) ||
                        request.DamageFee > 0;

        var inspection = new ReturnInspection(Guid.NewGuid(), tenantId.Value)
        {
            LoanId = loan.Id,
            BookCopyId = loan.BookCopyId,
            ConditionOnReturn = condition,
            DamageNoted = isDamaged,
            DamageFeeCharged = request.DamageFee,
            InspectedBy = staffUser,
            InspectedAtUtc = DateTime.UtcNow,
            Notes = request.Notes
        };
        await _context.ReturnInspections.AddAsync(inspection, ct);

        // 4. Update Copy & Reservation Evaluation (FR-RES-03 / 04)
        var copy = loan.BookCopy ?? await _context.BookCopies.FindAsync(new object[] { loan.BookCopyId }, ct);
        if (copy != null)
        {
            var prevStatus = copy.Status;
            var newStatus = isDamaged ? "Damaged" : "Available";

            // If not damaged, check if an eligible reservation is waiting in queue
            if (!isDamaged)
            {
                var waitingReservation = await _context.Reservations
                    .Where(r => r.BookId == copy.BookId && r.Status == "Queued" && !r.IsDeleted)
                    .OrderBy(r => r.QueuePosition)
                    .FirstOrDefaultAsync(ct);

                if (waitingReservation != null)
                {
                    newStatus = "Reserved";
                    waitingReservation.Status = "ReadyForPickup";
                    waitingReservation.PickupDeadlineUtc = DateTime.UtcNow.AddDays(3);

                    var hold = new LMS.BuildingBlocks.Domain.Entities.Reservations.ReservationHold(Guid.NewGuid(), tenantId.Value)
                    {
                        ReservationId = waitingReservation.Id,
                        BookCopyId = copy.Id,
                        HoldPlacedAtUtc = DateTime.UtcNow,
                        HoldExpiresAtUtc = DateTime.UtcNow.AddDays(3),
                        Status = "Active",
                        AllocatedBy = staffUser,
                        Notes = $"Auto-allocated upon return from loan {loan.Id}"
                    };
                    await _context.ReservationHolds.AddAsync(hold, ct);
                }
            }

            copy.Status = newStatus;
            if (isDamaged) copy.Condition = condition;

            var history = new CopyStatusHistory(Guid.NewGuid(), tenantId.Value)
            {
                BookCopyId = copy.Id,
                FromStatus = prevStatus,
                ToStatus = newStatus,
                Reason = isDamaged ? $"Returned damaged ({condition})" : "Returned from loan",
                ChangedBy = staffUser,
                ChangedAtUtc = DateTime.UtcNow
            };
            await _context.CopyStatusHistories.AddAsync(history, ct);

            var invTx = new InventoryTransaction(Guid.NewGuid(), tenantId.Value)
            {
                BookCopyId = copy.Id,
                TransactionType = isDamaged ? "ConditionChange" : "StatusChange",
                SourceBranchId = copy.BranchId,
                DestinationBranchId = copy.BranchId,
                PreviousStatus = prevStatus,
                NewStatus = newStatus,
                PreviousCondition = copy.Condition,
                NewCondition = isDamaged ? condition : copy.Condition,
                PerformedBy = staffUser,
                TransactionDateUtc = DateTime.UtcNow,
                Reason = $"Checkin return from loan {loan.Id}"
            };
            await _context.InventoryTransactions.AddAsync(invTx, ct);
        }

        // 5. Update Member Stats & Assess Fines/Charges (FR-FIN-01 / FR-FIN-03)
        var member = loan.Member ?? await _context.Members.Include(m => m.MembershipType).FirstOrDefaultAsync(m => m.Id == loan.MemberId, ct);
        if (member != null)
        {
            if (member.TotalActiveLoans > 0) member.TotalActiveLoans--;
            if (wasOverdue && member.OverdueLoansCount > 0) member.OverdueLoansCount--;

            if (wasOverdue)
            {
                var overdueDays = Math.Max(0, (int)(DateTime.UtcNow.Date - loan.DueDateUtc.Date).TotalDays);
                var grace = member.MembershipType?.GracePeriodDays ?? 0;
                var chargeable = Math.Max(0, overdueDays - grace);
                var dailyRate = member.MembershipType?.DailyFineAmount ?? 0.50m;
                var maxCap = member.MembershipType?.MaxFineThreshold ?? 20.00m;
                var fineAmt = Math.Min(chargeable * dailyRate, maxCap);

                if (fineAmt > 0)
                {
                    var overdueFine = new LMS.BuildingBlocks.Domain.Entities.Finance.FineCharge(Guid.NewGuid(), tenantId.Value)
                    {
                        MemberId = member.Id,
                        LoanId = loan.Id,
                        Amount = Math.Round(fineAmt, 2),
                        PaidAmount = 0m,
                        WaivedAmount = 0m,
                        Reason = "Overdue",
                        Status = "Unpaid",
                        ChargeDateUtc = DateTime.UtcNow,
                        Description = $"Overdue return: {chargeable} chargeable day(s) @ {dailyRate:C}/day"
                    };
                    await _context.FineCharges.AddAsync(overdueFine, ct);
                    member.OutstandingFineBalance += overdueFine.Amount;
                }
            }

            if (request.DamageFee > 0)
            {
                var damageFine = new LMS.BuildingBlocks.Domain.Entities.Finance.FineCharge(Guid.NewGuid(), tenantId.Value)
                {
                    MemberId = member.Id,
                    LoanId = loan.Id,
                    Amount = Math.Round(request.DamageFee, 2),
                    PaidAmount = 0m,
                    WaivedAmount = 0m,
                    Reason = "Damage",
                    Status = "Unpaid",
                    ChargeDateUtc = DateTime.UtcNow,
                    Description = $"Damage assessment on return ({condition})"
                };
                await _context.FineCharges.AddAsync(damageFine, ct);
                member.OutstandingFineBalance += damageFine.Amount;
            }
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Loan {LoanId} successfully returned. Status: Returned, Damaged: {IsDamaged}.",
            loan.Id, isDamaged);

        return Result.Success(MapToLoanDto(loan, member, copy, loan.Branch?.Name));
    }

    public async Task<Result<LoanDto>> RenewLoanAsync(RenewLoanRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<LoanDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        // 1. Resolve Loan
        Loan? loan = null;
        if (request.LoanId.HasValue && request.LoanId.Value != Guid.Empty)
        {
            loan = await _context.Loans
                .Include(l => l.BookCopy).ThenInclude(c => c!.Book)
                .Include(l => l.Member).ThenInclude(m => m!.MembershipType)
                .Include(l => l.Branch)
                .FirstOrDefaultAsync(l => l.Id == request.LoanId.Value && !l.IsDeleted, ct);
        }
        else if (!string.IsNullOrWhiteSpace(request.CopyBarcode))
        {
            var barcode = request.CopyBarcode.Trim();
            var copy = await _context.BookCopies.FirstOrDefaultAsync(c => !c.IsDeleted && (c.Barcode == barcode || c.AccessionNumber == barcode), ct);
            if (copy != null)
            {
                loan = await _context.Loans
                    .Include(l => l.BookCopy).ThenInclude(c => c!.Book)
                    .Include(l => l.Member).ThenInclude(m => m!.MembershipType)
                    .Include(l => l.Branch)
                    .FirstOrDefaultAsync(l => l.BookCopyId == copy.Id && !l.IsDeleted && (l.Status == "Active" || l.Status == "Overdue"), ct);
            }
        }

        if (loan == null)
            return Result.Failure<LoanDto>(Error.NotFound("Loan.NotFound", "No loan found for renewal."));

        if (loan.Status.Equals("Returned", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<LoanDto>(Error.Conflict("Loan.AlreadyReturned", "Returned loans cannot be renewed."));

        // 2. Validate Renewal Limit
        var maxRenewals = loan.Member?.MembershipType?.MaxRenewalCount ?? 2;
        if (loan.RenewalCount >= maxRenewals)
            return Result.Failure<LoanDto>(Error.Validation("Loan.MaxRenewalsExceeded", $"Loan has reached the maximum allowed renewals ({maxRenewals})."));

        // Validate reservation conflict (BR-08)
        if (loan.BookCopy != null)
        {
            var hasReservationWaiting = await _context.Reservations
                .AnyAsync(r => r.BookId == loan.BookCopy.BookId && r.Status == "Queued" && r.MemberId != loan.MemberId && !r.IsDeleted, ct);

            if (hasReservationWaiting)
                return Result.Failure<LoanDto>(Error.Conflict("Loan.ReservedByAnother", "Cannot renew this book because another patron has placed a reservation on it."));
        }

        // 3. Validate Member Standing
        if (loan.Member != null)
        {
            if (loan.Member.MembershipExpiryDate < DateTime.UtcNow)
                return Result.Failure<LoanDto>(Error.Validation("Member.Expired", "Membership has expired. Cannot renew loans until membership is renewed."));

            if (!loan.Member.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                return Result.Failure<LoanDto>(Error.Validation("Member.NotActive", $"Member status is '{loan.Member.Status}'. Cannot renew loans for non-active members."));
        }

        // 4. Calculate New Due Date
        var loanPeriodDays = loan.Member?.MembershipType?.LoanPeriodDays ?? 14;
        var newDueDate = request.NewDueDateOverride?.ToUniversalTime() ?? loan.DueDateUtc.AddDays(loanPeriodDays);
        if (newDueDate <= loan.DueDateUtc)
            newDueDate = DateTime.UtcNow.AddDays(loanPeriodDays);

        var staffUser = !string.IsNullOrWhiteSpace(_currentUser.Username) ? _currentUser.Username : "System";

        // 5. Atomic Renewal Record
        var renewal = new LoanRenewal(Guid.NewGuid(), tenantId.Value)
        {
            LoanId = loan.Id,
            OldDueDateUtc = loan.DueDateUtc,
            NewDueDateUtc = newDueDate,
            RenewalDateUtc = DateTime.UtcNow,
            RenewedBy = staffUser,
            Notes = request.Notes
        };
        await _context.LoanRenewals.AddAsync(renewal, ct);

        loan.RenewalCount++;
        loan.DueDateUtc = newDueDate;

        // If loan was marked Overdue but extended past current time, restore to Active
        if (loan.Status.Equals("Overdue", StringComparison.OrdinalIgnoreCase) && newDueDate > DateTime.UtcNow)
        {
            loan.Status = "Active";
            if (loan.Member != null && loan.Member.OverdueLoansCount > 0)
                loan.Member.OverdueLoansCount--;
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Loan {LoanId} renewed successfully. New DueDate: {NewDueDate}, Total Renewals: {Count}.",
            loan.Id, newDueDate, loan.RenewalCount);

        return Result.Success(MapToLoanDto(loan, loan.Member, loan.BookCopy, loan.Branch?.Name));
    }

    public async Task<Result<LoanDetailDto>> GetLoanByIdAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<LoanDetailDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var loan = await _context.Loans
            .Include(l => l.BookCopy).ThenInclude(c => c!.Book)
            .Include(l => l.Member).ThenInclude(m => m!.MembershipType)
            .Include(l => l.Branch)
            .Include(l => l.Renewals)
            .Include(l => l.ReturnInspection)
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id && !l.IsDeleted, ct);

        if (loan == null)
            return Result.Failure<LoanDetailDto>(Error.NotFound("Loan.NotFound", "Loan not found."));

        var dto = new LoanDetailDto
        {
            Id = loan.Id,
            TenantId = loan.TenantId,
            MemberId = loan.MemberId,
            MemberName = loan.Member?.FullName ?? string.Empty,
            MembershipNumber = loan.Member?.MembershipNumber ?? string.Empty,
            MemberEmail = loan.Member?.Email ?? string.Empty,
            BookCopyId = loan.BookCopyId,
            CopyBarcode = loan.BookCopy?.Barcode ?? string.Empty,
            AccessionNumber = loan.BookCopy?.AccessionNumber,
            BookTitle = loan.BookCopy?.Book?.Title ?? string.Empty,
            BookIsbn = loan.BookCopy?.Book?.ISBN13,
            BookCoverImageUrl = loan.BookCopy?.Book?.CoverImageUrl,
            BranchId = loan.BranchId,
            BranchName = loan.Branch?.Name ?? string.Empty,
            IssueDateUtc = loan.LoanDateUtc,
            DueDateUtc = loan.DueDateUtc,
            ReturnDateUtc = loan.ReturnDateUtc,
            RenewalCount = loan.RenewalCount,
            MaxRenewalsAllowed = loan.Member?.MembershipType?.MaxRenewalCount ?? 2,
            Status = loan.Status,
            IssuedBy = loan.IssuedBy ?? string.Empty,
            ReceivedBy = loan.ReceivedBy,
            Notes = loan.Notes,
            RowVersion = loan.RowVersion,
            Renewals = loan.Renewals
                .OrderByDescending(r => r.RenewalDateUtc)
                .Select(r => new LoanRenewalDto
                {
                    Id = r.Id,
                    LoanId = r.LoanId,
                    OldDueDateUtc = r.OldDueDateUtc,
                    NewDueDateUtc = r.NewDueDateUtc,
                    RenewalDateUtc = r.RenewalDateUtc,
                    RenewedBy = r.RenewedBy ?? string.Empty,
                    Notes = r.Notes
                }).ToList(),
            ReturnInspection = loan.ReturnInspection == null ? null : new ReturnInspectionDto
            {
                Id = loan.ReturnInspection.Id,
                LoanId = loan.ReturnInspection.LoanId,
                BookCopyId = loan.ReturnInspection.BookCopyId,
                ConditionOnReturn = loan.ReturnInspection.ConditionOnReturn,
                DamageNoted = loan.ReturnInspection.DamageNoted,
                DamageFee = loan.ReturnInspection.DamageFeeCharged,
                InspectedBy = loan.ReturnInspection.InspectedBy ?? string.Empty,
                InspectedAtUtc = loan.ReturnInspection.InspectedAtUtc,
                Notes = loan.ReturnInspection.Notes
            }
        };

        return Result.Success(dto);
    }

    public async Task<Result<PagedList<LoanDto>>> GetPagedLoansAsync(LoanFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PagedList<LoanDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.Loans
            .Include(l => l.BookCopy).ThenInclude(c => c!.Book)
            .Include(l => l.Member).ThenInclude(m => m!.MembershipType)
            .Include(l => l.Branch)
            .AsNoTracking()
            .Where(l => !l.IsDeleted);

        // Branch
        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
            query = query.Where(l => l.BranchId == request.BranchId.Value);

        // Member
        if (request.MemberId.HasValue && request.MemberId.Value != Guid.Empty)
            query = query.Where(l => l.MemberId == request.MemberId.Value);

        // BookCopy
        if (request.BookCopyId.HasValue && request.BookCopyId.Value != Guid.Empty)
            query = query.Where(l => l.BookCopyId == request.BookCopyId.Value);

        // Status
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var stLower = request.Status.Trim().ToLower();
            query = query.Where(l => l.Status.ToLower() == stLower);
        }

        // Overdue
        if (request.IsOverdue == true)
        {
            query = query.Where(l => (l.Status == "Active" && DateTime.UtcNow > l.DueDateUtc) || l.Status == "Overdue");
        }

        // DueDate range
        if (request.DueDateFrom.HasValue)
            query = query.Where(l => l.DueDateUtc >= request.DueDateFrom.Value.ToUniversalTime());

        if (request.DueDateTo.HasValue)
            query = query.Where(l => l.DueDateUtc <= request.DueDateTo.Value.ToUniversalTime());

        // Search term
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(l =>
                (l.BookCopy != null && l.BookCopy.Barcode.ToLower().Contains(term)) ||
                (l.BookCopy != null && l.BookCopy.AccessionNumber.ToLower().Contains(term)) ||
                (l.BookCopy != null && l.BookCopy.Book != null && l.BookCopy.Book.Title.ToLower().Contains(term)) ||
                (l.Member != null && l.Member.MembershipNumber.ToLower().Contains(term)) ||
                (l.Member != null && (l.Member.FirstName.ToLower().Contains(term) || l.Member.LastName.ToLower().Contains(term))));
        }

        query = query.OrderByDescending(l => l.LoanDateUtc);

        var totalCount = await query.CountAsync(ct);
        var page = request.PageNumber > 0 ? request.PageNumber : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 10;

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => MapToLoanDto(l, l.Member, l.BookCopy, l.Branch != null ? l.Branch.Name : null))
            .ToListAsync(ct);

        return Result.Success(new PagedList<LoanDto>(items, totalCount, page, pageSize));
    }

    public async Task<Result<IReadOnlyList<LoanDto>>> GetActiveLoansByMemberAsync(Guid memberId, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<IReadOnlyList<LoanDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var loans = await _context.Loans
            .Include(l => l.BookCopy).ThenInclude(c => c!.Book)
            .Include(l => l.Member).ThenInclude(m => m!.MembershipType)
            .Include(l => l.Branch)
            .AsNoTracking()
            .Where(l => l.MemberId == memberId && !l.IsDeleted && (l.Status == "Active" || l.Status == "Overdue"))
            .OrderByDescending(l => l.LoanDateUtc)
            .Select(l => MapToLoanDto(l, l.Member, l.BookCopy, l.Branch != null ? l.Branch.Name : null))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<LoanDto>>(loans);
    }

    public async Task<Result<PagedList<LoanDto>>> GetOverdueLoansAsync(LoanFilterRequest request, CancellationToken ct = default)
    {
        request.IsOverdue = true;
        return await GetPagedLoansAsync(request, ct);
    }

    public async Task<Result<CirculationStatsDto>> GetCirculationStatsAsync(Guid? branchId = null, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<CirculationStatsDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.Loans.AsNoTracking().Where(l => !l.IsDeleted);
        if (branchId.HasValue && branchId.Value != Guid.Empty)
            query = query.Where(l => l.BranchId == branchId.Value);

        var now = DateTime.UtcNow;
        var startOfToday = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Utc);

        var totalActive = await query.CountAsync(l => l.Status == "Active" && l.DueDateUtc >= now, ct);
        var totalOverdue = await query.CountAsync(l => (l.Status == "Active" && l.DueDateUtc < now) || l.Status == "Overdue", ct);
        var returnedToday = await query.CountAsync(l => l.Status == "Returned" && l.ReturnDateUtc >= startOfToday, ct);
        var issuedToday = await query.CountAsync(l => l.LoanDateUtc >= startOfToday, ct);

        var renewedTodayQuery = _context.LoanRenewals.AsNoTracking().Where(r => r.RenewalDateUtc >= startOfToday);
        var renewedToday = await renewedTodayQuery.CountAsync(ct);

        var stats = new CirculationStatsDto
        {
            TotalActiveLoans = totalActive,
            TotalOverdueLoans = totalOverdue,
            TotalReturnedToday = returnedToday,
            TotalIssuedToday = issuedToday,
            TotalRenewedToday = renewedToday
        };

        return Result.Success(stats);
    }

    public async Task<Result<int>> ProcessOverdueLoansAsync(CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<int>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var now = DateTime.UtcNow;
        var overdueLoans = await _context.Loans
            .Include(l => l.Member)
            .Where(l => !l.IsDeleted && l.Status == "Active" && l.DueDateUtc < now)
            .ToListAsync(ct);

        if (!overdueLoans.Any())
            return Result.Success(0);

        var memberCounts = new Dictionary<Guid, int>();

        foreach (var loan in overdueLoans)
        {
            loan.Status = "Overdue";
            if (!memberCounts.ContainsKey(loan.MemberId))
                memberCounts[loan.MemberId] = 0;
            memberCounts[loan.MemberId]++;
        }

        foreach (var (memberId, count) in memberCounts)
        {
            var member = await _context.Members.FindAsync(new object[] { memberId }, ct);
            if (member != null)
            {
                member.OverdueLoansCount += count;
            }
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Marked {Count} loans as Overdue across {MemberCount} members.",
            overdueLoans.Count, memberCounts.Count);

        return Result.Success(overdueLoans.Count);
    }

    private static LoanDto MapToLoanDto(Loan loan, Member? member, BookCopy? copy, string? branchName = null)
    {
        return new LoanDto
        {
            Id = loan.Id,
            TenantId = loan.TenantId,
            MemberId = loan.MemberId,
            MemberName = member?.FullName ?? string.Empty,
            MembershipNumber = member?.MembershipNumber ?? string.Empty,
            MemberEmail = member?.Email ?? string.Empty,
            BookCopyId = loan.BookCopyId,
            CopyBarcode = copy?.Barcode ?? string.Empty,
            AccessionNumber = copy?.AccessionNumber,
            BookTitle = copy?.Book?.Title ?? string.Empty,
            BookIsbn = copy?.Book?.ISBN13,
            BookCoverImageUrl = copy?.Book?.CoverImageUrl,
            BranchId = loan.BranchId,
            BranchName = branchName ?? loan.Branch?.Name ?? string.Empty,
            IssueDateUtc = loan.LoanDateUtc,
            DueDateUtc = loan.DueDateUtc,
            ReturnDateUtc = loan.ReturnDateUtc,
            RenewalCount = loan.RenewalCount,
            MaxRenewalsAllowed = member?.MembershipType?.MaxRenewalCount ?? 2,
            Status = loan.Status,
            IssuedBy = loan.IssuedBy ?? string.Empty,
            ReceivedBy = loan.ReceivedBy,
            Notes = loan.Notes,
            RowVersion = loan.RowVersion
        };
    }
}
