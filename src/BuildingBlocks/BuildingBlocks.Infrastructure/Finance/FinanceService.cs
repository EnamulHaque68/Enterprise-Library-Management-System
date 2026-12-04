using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Finance;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Finance;

public class FinanceService : IFinanceService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<FinanceService> _logger;

    public FinanceService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<FinanceService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<FineChargeDto>> AssessFineAsync(AssessFineRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<FineChargeDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        if (request.Amount <= 0)
            return Result.Failure<FineChargeDto>(Error.Validation("Fine.InvalidAmount", "Fine amount must be strictly greater than zero."));

        // 1. Resolve Member
        LMS.BuildingBlocks.Domain.Entities.Members.Member? member = null;
        if (request.MemberId.HasValue && request.MemberId.Value != Guid.Empty)
        {
            member = await _context.Members
                .Include(m => m.MembershipType)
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
            return Result.Failure<FineChargeDto>(Error.NotFound("Member.NotFound", "Member not found."));

        // 2. Resolve Loan if provided
        LMS.BuildingBlocks.Domain.Entities.Circulation.Loan? loan = null;
        if (request.LoanId.HasValue && request.LoanId.Value != Guid.Empty)
        {
            loan = await _context.Loans
                .Include(l => l.BookCopy)!.ThenInclude(c => c!.Book)
                .FirstOrDefaultAsync(l => l.Id == request.LoanId.Value && !l.IsDeleted, ct);

            if (loan == null)
                return Result.Failure<FineChargeDto>(Error.NotFound("Loan.NotFound", "Referenced loan not found."));

            if (loan.MemberId != member.Id)
                return Result.Failure<FineChargeDto>(Error.Validation("Loan.MemberMismatch", "Referenced loan does not belong to the specified member."));
        }

        // 3. Create FineCharge entity
        var fineCharge = new FineCharge(Guid.NewGuid(), tenantId.Value)
        {
            MemberId = member.Id,
            LoanId = loan?.Id,
            Amount = Math.Round(request.Amount, 2),
            PaidAmount = 0m,
            WaivedAmount = 0m,
            Reason = string.IsNullOrWhiteSpace(request.Reason) ? "Overdue" : request.Reason.Trim(),
            Status = "Unpaid",
            ChargeDateUtc = DateTime.UtcNow,
            Description = request.Description,
            Notes = request.Notes
        };

        await _context.FineCharges.AddAsync(fineCharge, ct);

        // 4. Update Member Outstanding Fine Balance
        member.OutstandingFineBalance += fineCharge.Amount;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Assessed fine {FineId} of amount {Amount} for Member {MemberId} (Reason: {Reason})",
            fineCharge.Id, fineCharge.Amount, member.Id, fineCharge.Reason);

        return Result.Success(MapToDto(fineCharge, member, loan));
    }

    public async Task<Result<FineChargeDto>> WaiveFineAsync(Guid fineChargeId, WaiveFineRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<FineChargeDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var fine = await _context.FineCharges
            .Include(f => f.Member)
            .Include(f => f.Loan)!.ThenInclude(l => l!.BookCopy)!.ThenInclude(c => c!.Book)
            .FirstOrDefaultAsync(f => f.Id == fineChargeId && !f.IsDeleted, ct);

        if (fine == null)
            return Result.Failure<FineChargeDto>(Error.NotFound("Fine.NotFound", "Fine charge record not found."));

        if (fine.Status == "Paid" || fine.Status == "Waived" || fine.Status == "Cancelled")
            return Result.Failure<FineChargeDto>(Error.Conflict("Fine.AlreadySettled", $"Fine is already {fine.Status} and cannot be waived."));

        var remainingAmount = fine.RemainingAmount;
        if (remainingAmount <= 0)
            return Result.Failure<FineChargeDto>(Error.Validation("Fine.NoBalance", "Fine has no remaining balance to waive."));

        decimal amountToWaive;
        if (request.Amount.HasValue && request.Amount.Value > 0)
        {
            if (request.Amount.Value > remainingAmount)
                return Result.Failure<FineChargeDto>(Error.Validation("Fine.ExcessiveWaiver", $"Requested waiver of {request.Amount.Value:C} exceeds the remaining balance of {remainingAmount:C}."));

            amountToWaive = Math.Round(request.Amount.Value, 2);
        }
        else
        {
            amountToWaive = remainingAmount;
        }

        if (string.IsNullOrWhiteSpace(request.Reason))
            return Result.Failure<FineChargeDto>(Error.Validation("Fine.ReasonRequired", "A documented justification reason is required for waivers and adjustments."));

        // Create FineAdjustment audit entity
        var adjustment = new FineAdjustment(Guid.NewGuid(), tenantId.Value)
        {
            FineChargeId = fine.Id,
            AdjustmentType = string.IsNullOrWhiteSpace(request.AdjustmentType) ? "Waiver" : request.AdjustmentType.Trim(),
            Amount = amountToWaive,
            Reason = request.Reason.Trim(),
            AdjustedBy = _currentUser.Username ?? "staff",
            AdjustedAtUtc = DateTime.UtcNow
        };

        await _context.FineAdjustments.AddAsync(adjustment, ct);

        // Update FineCharge amounts & status
        fine.WaivedAmount += amountToWaive;
        if (fine.PaidAmount + fine.WaivedAmount >= fine.Amount)
        {
            fine.Status = fine.PaidAmount > 0 ? "Paid" : "Waived";
        }
        else
        {
            fine.Status = "PartiallyPaid";
        }

        // Update Member outstanding fine balance
        if (fine.Member != null)
        {
            fine.Member.OutstandingFineBalance = Math.Max(0m, fine.Member.OutstandingFineBalance - amountToWaive);
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Waived {Amount} on Fine {FineId} for Member {MemberId} (Reason: {Reason})",
            amountToWaive, fine.Id, fine.MemberId, request.Reason);

        return Result.Success(MapToDto(fine, fine.Member, fine.Loan));
    }

    public async Task<Result<PaymentDto>> RecordPaymentAsync(RecordPaymentRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PaymentDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        if (request.Amount <= 0)
            return Result.Failure<PaymentDto>(Error.Validation("Payment.InvalidAmount", "Payment amount must be strictly greater than zero."));

        // 1. Resolve Member
        LMS.BuildingBlocks.Domain.Entities.Members.Member? member = null;
        if (request.MemberId.HasValue && request.MemberId.Value != Guid.Empty)
        {
            member = await _context.Members
                .Include(m => m.MembershipType)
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
            return Result.Failure<PaymentDto>(Error.NotFound("Member.NotFound", "Member not found."));

        // 2. Fetch outstanding charges
        var outstandingCharges = await _context.FineCharges
            .Where(f => f.MemberId == member.Id && (f.Status == "Unpaid" || f.Status == "PartiallyPaid") && !f.IsDeleted)
            .OrderBy(f => f.ChargeDateUtc)
            .ToListAsync(ct);

        if (!outstandingCharges.Any())
            return Result.Failure<PaymentDto>(Error.Validation("Payment.NoOutstandingCharges", "Member has no unpaid or outstanding fines to pay."));

        var totalOutstanding = outstandingCharges.Sum(c => c.RemainingAmount);
        var paymentAmount = Math.Round(request.Amount, 2);

        if (paymentAmount > totalOutstanding)
            return Result.Failure<PaymentDto>(Error.Validation("Payment.ExceedsBalance", $"Payment amount ({paymentAmount:C}) exceeds total outstanding balance ({totalOutstanding:C}). Overpayment is not supported."));

        // 3. Generate unique Receipt Number
        var receiptNumber = $"REC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

        // 4. Create Payment entity
        var payment = new Payment(Guid.NewGuid(), tenantId.Value)
        {
            MemberId = member.Id,
            Amount = paymentAmount,
            PaymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "Cash" : request.PaymentMethod.Trim(),
            TransactionReference = request.TransactionReference,
            PaymentDateUtc = DateTime.UtcNow,
            ReceivedBy = _currentUser.Username ?? "staff",
            Status = "Completed",
            ReceiptNumber = receiptNumber,
            Notes = request.Notes
        };

        await _context.Payments.AddAsync(payment, ct);

        // 5. Order charges (if specific charge requested, prioritize it)
        var orderedCharges = outstandingCharges.ToList();
        if (request.SpecificFineChargeId.HasValue)
        {
            var targeted = orderedCharges.FirstOrDefault(c => c.Id == request.SpecificFineChargeId.Value);
            if (targeted != null)
            {
                orderedCharges.Remove(targeted);
                orderedCharges.Insert(0, targeted);
            }
        }

        // 6. Allocate payment across charges FIFO
        decimal unallocated = paymentAmount;
        foreach (var charge in orderedCharges)
        {
            if (unallocated <= 0)
                break;

            var remainingOnCharge = charge.RemainingAmount;
            if (remainingOnCharge <= 0)
                continue;

            var allocate = Math.Min(unallocated, remainingOnCharge);

            var allocation = new PaymentAllocation(Guid.NewGuid(), tenantId.Value)
            {
                PaymentId = payment.Id,
                FineChargeId = charge.Id,
                AllocatedAmount = allocate,
                AllocatedAtUtc = DateTime.UtcNow
            };

            await _context.PaymentAllocations.AddAsync(allocation, ct);

            charge.PaidAmount += allocate;
            if (charge.PaidAmount + charge.WaivedAmount >= charge.Amount)
            {
                charge.Status = "Paid";
            }
            else
            {
                charge.Status = "PartiallyPaid";
            }

            unallocated -= allocate;
        }

        // 7. Update Member balance
        member.OutstandingFineBalance = Math.Max(0m, member.OutstandingFineBalance - paymentAmount);

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Recorded payment {PaymentId} ({Receipt}) of {Amount} via {Method} for Member {MemberId}",
            payment.Id, payment.ReceiptNumber, payment.Amount, payment.PaymentMethod, member.Id);

        return Result.Success(MapToPaymentDto(payment, member));
    }

    public async Task<Result<FineChargeDetailDto>> GetFineByIdAsync(Guid id, CancellationToken ct = default)
    {
        var fine = await _context.FineCharges
            .Include(f => f.Member)
            .Include(f => f.Loan)!.ThenInclude(l => l!.BookCopy)!.ThenInclude(c => c!.Book)
            .Include(f => f.Allocations)
            .Include(f => f.Adjustments)
            .FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted, ct);

        if (fine == null)
            return Result.Failure<FineChargeDetailDto>(Error.NotFound("Fine.NotFound", "Fine charge record not found."));

        var dto = new FineChargeDetailDto
        {
            Id = fine.Id,
            TenantId = fine.TenantId,
            MemberId = fine.MemberId,
            MemberName = fine.Member != null ? $"{fine.Member.FirstName} {fine.Member.LastName}".Trim() : string.Empty,
            MembershipNumber = fine.Member?.MembershipNumber ?? string.Empty,
            MemberEmail = fine.Member?.Email ?? string.Empty,
            LoanId = fine.LoanId,
            BookTitle = fine.Loan?.BookCopy?.Book?.Title,
            CopyBarcode = fine.Loan?.BookCopy?.Barcode,
            Amount = fine.Amount,
            PaidAmount = fine.PaidAmount,
            WaivedAmount = fine.WaivedAmount,
            Reason = fine.Reason,
            Status = fine.Status,
            ChargeDateUtc = fine.ChargeDateUtc,
            Description = fine.Description,
            Notes = fine.Notes,
            RowVersion = fine.RowVersion,
            Allocations = fine.Allocations.Select(a => new PaymentAllocationDto
            {
                Id = a.Id,
                PaymentId = a.PaymentId,
                FineChargeId = a.FineChargeId,
                AllocatedAmount = a.AllocatedAmount,
                AllocatedAtUtc = a.AllocatedAtUtc,
                FineReason = fine.Reason,
                BookTitle = fine.Loan?.BookCopy?.Book?.Title
            }).ToList(),
            Adjustments = fine.Adjustments.Select(adj => new FineAdjustmentDto
            {
                Id = adj.Id,
                FineChargeId = adj.FineChargeId,
                AdjustmentType = adj.AdjustmentType,
                Amount = adj.Amount,
                Reason = adj.Reason,
                AdjustedBy = adj.AdjustedBy,
                AdjustedAtUtc = adj.AdjustedAtUtc
            }).ToList()
        };

        return Result.Success(dto);
    }

    public async Task<Result<PagedList<FineChargeDto>>> GetPagedFinesAsync(FineFilterRequest request, CancellationToken ct = default)
    {
        var query = _context.FineCharges
            .Include(f => f.Member)
            .Include(f => f.Loan)!.ThenInclude(l => l!.BookCopy)!.ThenInclude(c => c!.Book)
            .Where(f => !f.IsDeleted);

        if (request.MemberId.HasValue && request.MemberId.Value != Guid.Empty)
            query = query.Where(f => f.MemberId == request.MemberId.Value);

        if (request.LoanId.HasValue && request.LoanId.Value != Guid.Empty)
            query = query.Where(f => f.LoanId == request.LoanId.Value);

        if (!string.IsNullOrWhiteSpace(request.Reason))
            query = query.Where(f => f.Reason == request.Reason);

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(f => f.Status == request.Status);

        if (request.UnpaidOnly == true)
            query = query.Where(f => f.Status == "Unpaid" || f.Status == "PartiallyPaid");

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm.Trim().ToLower();
            query = query.Where(f =>
                (f.Member != null && (f.Member.FirstName.ToLower().Contains(search) || f.Member.LastName.ToLower().Contains(search) || f.Member.MembershipNumber.ToLower().Contains(search))) ||
                (f.Loan != null && f.Loan.BookCopy != null && f.Loan.BookCopy.Book != null && f.Loan.BookCopy.Book.Title.ToLower().Contains(search)) ||
                f.Reason.ToLower().Contains(search));
        }

        query = query.OrderByDescending(f => f.ChargeDateUtc);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(f => MapToDto(f, f.Member, f.Loan))
            .ToListAsync(ct);

        return Result.Success(new PagedList<FineChargeDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<IReadOnlyList<FineChargeDto>>> GetOutstandingFinesByMemberAsync(Guid memberId, CancellationToken ct = default)
    {
        var items = await _context.FineCharges
            .Include(f => f.Member)
            .Include(f => f.Loan)!.ThenInclude(l => l!.BookCopy)!.ThenInclude(c => c!.Book)
            .Where(f => f.MemberId == memberId && (f.Status == "Unpaid" || f.Status == "PartiallyPaid") && !f.IsDeleted)
            .OrderBy(f => f.ChargeDateUtc)
            .Select(f => MapToDto(f, f.Member, f.Loan))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<FineChargeDto>>(items);
    }

    public async Task<Result<MemberFinancialSummaryDto>> GetMemberFinancialSummaryAsync(Guid memberId, CancellationToken ct = default)
    {
        var member = await _context.Members
            .Include(m => m.MembershipType)
            .FirstOrDefaultAsync(m => m.Id == memberId && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<MemberFinancialSummaryDto>(Error.NotFound("Member.NotFound", "Member not found."));

        var charges = await _context.FineCharges
            .Where(f => f.MemberId == memberId && !f.IsDeleted)
            .ToListAsync(ct);

        var totalOutstanding = charges.Where(c => c.Status == "Unpaid" || c.Status == "PartiallyPaid").Sum(c => c.RemainingAmount);
        var totalPaid = charges.Sum(c => c.PaidAmount);
        var totalWaived = charges.Sum(c => c.WaivedAmount);
        var unpaidCount = charges.Count(c => c.Status == "Unpaid" || c.Status == "PartiallyPaid");
        var maxThreshold = member.MembershipType?.MaxFineThreshold ?? 20.00m;

        var summary = new MemberFinancialSummaryDto
        {
            MemberId = member.Id,
            MemberName = $"{member.FirstName} {member.LastName}".Trim(),
            MembershipNumber = member.MembershipNumber,
            TotalOutstandingBalance = totalOutstanding,
            TotalPaidAmount = totalPaid,
            TotalWaivedAmount = totalWaived,
            UnpaidFinesCount = unpaidCount,
            MaxFineThreshold = maxThreshold
        };

        return Result.Success(summary);
    }

    public async Task<Result<PaymentDetailDto>> GetPaymentByIdAsync(Guid id, CancellationToken ct = default)
    {
        var payment = await _context.Payments
            .Include(p => p.Member)
            .Include(p => p.Allocations)!.ThenInclude(a => a.FineCharge)!.ThenInclude(f => f!.Loan)!.ThenInclude(l => l!.BookCopy)!.ThenInclude(c => c!.Book)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, ct);

        if (payment == null)
            return Result.Failure<PaymentDetailDto>(Error.NotFound("Payment.NotFound", "Payment record not found."));

        var dto = new PaymentDetailDto
        {
            Id = payment.Id,
            TenantId = payment.TenantId,
            MemberId = payment.MemberId,
            MemberName = payment.Member != null ? $"{payment.Member.FirstName} {payment.Member.LastName}".Trim() : string.Empty,
            MembershipNumber = payment.Member?.MembershipNumber ?? string.Empty,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            TransactionReference = payment.TransactionReference,
            PaymentDateUtc = payment.PaymentDateUtc,
            ReceivedBy = payment.ReceivedBy,
            Status = payment.Status,
            ReceiptNumber = payment.ReceiptNumber,
            Notes = payment.Notes,
            RowVersion = payment.RowVersion,
            Allocations = payment.Allocations.Select(a => new PaymentAllocationDto
            {
                Id = a.Id,
                PaymentId = a.PaymentId,
                FineChargeId = a.FineChargeId,
                AllocatedAmount = a.AllocatedAmount,
                AllocatedAtUtc = a.AllocatedAtUtc,
                FineReason = a.FineCharge?.Reason ?? "Fee",
                BookTitle = a.FineCharge?.Loan?.BookCopy?.Book?.Title
            }).ToList()
        };

        return Result.Success(dto);
    }

    public async Task<Result<PagedList<PaymentDto>>> GetPagedPaymentsAsync(PaymentFilterRequest request, CancellationToken ct = default)
    {
        var query = _context.Payments
            .Include(p => p.Member)
            .Where(p => !p.IsDeleted);

        if (request.MemberId.HasValue && request.MemberId.Value != Guid.Empty)
            query = query.Where(p => p.MemberId == request.MemberId.Value);

        if (!string.IsNullOrWhiteSpace(request.PaymentMethod))
            query = query.Where(p => p.PaymentMethod == request.PaymentMethod);

        if (request.StartDateUtc.HasValue)
            query = query.Where(p => p.PaymentDateUtc >= request.StartDateUtc.Value);

        if (request.EndDateUtc.HasValue)
            query = query.Where(p => p.PaymentDateUtc <= request.EndDateUtc.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm.Trim().ToLower();
            query = query.Where(p =>
                p.ReceiptNumber.ToLower().Contains(search) ||
                (p.Member != null && (p.Member.FirstName.ToLower().Contains(search) || p.Member.LastName.ToLower().Contains(search) || p.Member.MembershipNumber.ToLower().Contains(search))));
        }

        query = query.OrderByDescending(p => p.PaymentDateUtc);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => MapToPaymentDto(p, p.Member))
            .ToListAsync(ct);

        return Result.Success(new PagedList<PaymentDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<PaymentReceiptDto>> GetReceiptByPaymentIdAsync(Guid paymentId, CancellationToken ct = default)
    {
        var payment = await _context.Payments
            .Include(p => p.Member)
            .Include(p => p.Allocations)!.ThenInclude(a => a.FineCharge)!.ThenInclude(f => f!.Loan)!.ThenInclude(l => l!.BookCopy)!.ThenInclude(c => c!.Book)
            .FirstOrDefaultAsync(p => p.Id == paymentId && !p.IsDeleted, ct);

        if (payment == null)
            return Result.Failure<PaymentReceiptDto>(Error.NotFound("Payment.NotFound", "Payment record not found."));

        return Result.Success(MapToReceiptDto(payment));
    }

    public async Task<Result<PaymentReceiptDto>> GetReceiptByNumberAsync(string receiptNumber, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(receiptNumber))
            return Result.Failure<PaymentReceiptDto>(Error.Validation("Receipt.Required", "Receipt number is required."));

        var payment = await _context.Payments
            .Include(p => p.Member)
            .Include(p => p.Allocations)!.ThenInclude(a => a.FineCharge)!.ThenInclude(f => f!.Loan)!.ThenInclude(l => l!.BookCopy)!.ThenInclude(c => c!.Book)
            .FirstOrDefaultAsync(p => p.ReceiptNumber == receiptNumber.Trim() && !p.IsDeleted, ct);

        if (payment == null)
            return Result.Failure<PaymentReceiptDto>(Error.NotFound("Receipt.NotFound", $"Receipt '{receiptNumber}' not found."));

        return Result.Success(MapToReceiptDto(payment));
    }

    public async Task<Result<FinanceStatsDto>> GetStatsAsync(CancellationToken ct = default)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        var activeFines = await _context.FineCharges
            .Where(f => !f.IsDeleted && (f.Status == "Unpaid" || f.Status == "PartiallyPaid"))
            .ToListAsync(ct);

        var totalOutstanding = activeFines.Sum(f => f.RemainingAmount);
        var unpaidCount = activeFines.Count;

        var todayPayments = await _context.Payments
            .Where(p => !p.IsDeleted && p.PaymentDateUtc >= today && p.PaymentDateUtc < tomorrow && p.Status == "Completed")
            .ToListAsync(ct);

        var totalCollectedToday = todayPayments.Sum(p => p.Amount);
        var paymentsCountToday = todayPayments.Count;

        var todayWaivers = await _context.FineAdjustments
            .Where(a => !a.IsDeleted && a.AdjustedAtUtc >= today && a.AdjustedAtUtc < tomorrow)
            .SumAsync(a => a.Amount, ct);

        return Result.Success(new FinanceStatsDto
        {
            TotalOutstandingFines = totalOutstanding,
            TotalCollectedToday = totalCollectedToday,
            TotalWaivedToday = todayWaivers,
            TotalUnpaidChargesCount = unpaidCount,
            TotalPaymentsTodayCount = paymentsCountToday
        });
    }

    public async Task<Result<FineCalculationResultDto>> CalculateOverdueFineAsync(Guid loanId, DateTime? returnDateUtc = null, CancellationToken ct = default)
    {
        var loan = await _context.Loans
            .Include(l => l.Member)!.ThenInclude(m => m!.MembershipType)
            .FirstOrDefaultAsync(l => l.Id == loanId && !l.IsDeleted, ct);

        if (loan == null)
            return Result.Failure<FineCalculationResultDto>(Error.NotFound("Loan.NotFound", "Loan not found."));

        var effectiveReturnDate = returnDateUtc ?? loan.ReturnDateUtc ?? DateTime.UtcNow;
        if (effectiveReturnDate <= loan.DueDateUtc)
        {
            return Result.Success(new FineCalculationResultDto
            {
                LoanId = loan.Id,
                DaysOverdue = 0,
                GracePeriodDays = loan.Member?.MembershipType?.GracePeriodDays ?? 0,
                ChargeableDays = 0,
                DailyRate = loan.Member?.MembershipType?.DailyFineAmount ?? 0.50m,
                MaxFineAmount = loan.Member?.MembershipType?.MaxFineThreshold ?? 20.00m,
                CalculatedFineAmount = 0m
            });
        }

        var totalDaysOverdue = Math.Max(0, (int)(effectiveReturnDate.Date - loan.DueDateUtc.Date).TotalDays);
        var gracePeriodDays = loan.Member?.MembershipType?.GracePeriodDays ?? 0;
        var chargeableDays = Math.Max(0, totalDaysOverdue - gracePeriodDays);
        var dailyRate = loan.Member?.MembershipType?.DailyFineAmount ?? 0.50m;
        var maxFine = loan.Member?.MembershipType?.MaxFineThreshold ?? 20.00m;
        var calculatedFine = Math.Min(chargeableDays * dailyRate, maxFine);

        return Result.Success(new FineCalculationResultDto
        {
            LoanId = loan.Id,
            DaysOverdue = totalDaysOverdue,
            GracePeriodDays = gracePeriodDays,
            ChargeableDays = chargeableDays,
            DailyRate = dailyRate,
            MaxFineAmount = maxFine,
            CalculatedFineAmount = Math.Round(calculatedFine, 2)
        });
    }

    private static FineChargeDto MapToDto(FineCharge fine, LMS.BuildingBlocks.Domain.Entities.Members.Member? member, LMS.BuildingBlocks.Domain.Entities.Circulation.Loan? loan)
    {
        return new FineChargeDto
        {
            Id = fine.Id,
            TenantId = fine.TenantId,
            MemberId = fine.MemberId,
            MemberName = member != null ? $"{member.FirstName} {member.LastName}".Trim() : string.Empty,
            MembershipNumber = member?.MembershipNumber ?? string.Empty,
            MemberEmail = member?.Email ?? string.Empty,
            LoanId = fine.LoanId,
            BookTitle = loan?.BookCopy?.Book?.Title,
            CopyBarcode = loan?.BookCopy?.Barcode,
            Amount = fine.Amount,
            PaidAmount = fine.PaidAmount,
            WaivedAmount = fine.WaivedAmount,
            Reason = fine.Reason,
            Status = fine.Status,
            ChargeDateUtc = fine.ChargeDateUtc,
            Description = fine.Description,
            Notes = fine.Notes,
            RowVersion = fine.RowVersion
        };
    }

    private static PaymentDto MapToPaymentDto(Payment payment, LMS.BuildingBlocks.Domain.Entities.Members.Member? member)
    {
        return new PaymentDto
        {
            Id = payment.Id,
            TenantId = payment.TenantId,
            MemberId = payment.MemberId,
            MemberName = member != null ? $"{member.FirstName} {member.LastName}".Trim() : string.Empty,
            MembershipNumber = member?.MembershipNumber ?? string.Empty,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            TransactionReference = payment.TransactionReference,
            PaymentDateUtc = payment.PaymentDateUtc,
            ReceivedBy = payment.ReceivedBy,
            Status = payment.Status,
            ReceiptNumber = payment.ReceiptNumber,
            Notes = payment.Notes,
            RowVersion = payment.RowVersion
        };
    }

    private static PaymentReceiptDto MapToReceiptDto(Payment payment)
    {
        return new PaymentReceiptDto
        {
            ReceiptNumber = payment.ReceiptNumber,
            TenantName = "Institution Library",
            PaymentDateUtc = payment.PaymentDateUtc,
            MemberId = payment.MemberId,
            MemberName = payment.Member != null ? $"{payment.Member.FirstName} {payment.Member.LastName}".Trim() : string.Empty,
            MembershipNumber = payment.Member?.MembershipNumber ?? string.Empty,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            TransactionReference = payment.TransactionReference,
            ReceivedBy = payment.ReceivedBy,
            Notes = payment.Notes,
            MemberRemainingBalance = payment.Member?.OutstandingFineBalance ?? 0m,
            Lines = payment.Allocations.Select(a => new PaymentReceiptLineDto
            {
                FineChargeId = a.FineChargeId,
                Reason = a.FineCharge?.Reason ?? "Fee",
                BookTitle = a.FineCharge?.Loan?.BookCopy?.Book?.Title,
                ChargeTotalAmount = a.FineCharge?.Amount ?? a.AllocatedAmount,
                AmountAllocated = a.AllocatedAmount,
                RemainingOnCharge = a.FineCharge?.RemainingAmount ?? 0m
            }).ToList()
        };
    }
}
