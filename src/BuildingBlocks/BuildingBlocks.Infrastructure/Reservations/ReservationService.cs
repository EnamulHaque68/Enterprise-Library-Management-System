using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Reservations;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Reservations;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Reservations;

public class ReservationService : IReservationService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<ReservationService> _logger;

    public ReservationService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<ReservationService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<ReservationDto>> CreateReservationAsync(CreateReservationRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<ReservationDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        // 1. Resolve Member
        LMS.BuildingBlocks.Domain.Entities.Members.Member? member = null;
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
            return Result.Failure<ReservationDto>(Error.NotFound("Member.NotFound", "Member not found."));

        // 2. Validate Member Standing
        if (!member.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<ReservationDto>(Error.Validation("Member.NotActive", $"Member status is '{member.Status}'. Only active members may place reservations."));

        if (member.MembershipExpiryDate < DateTime.UtcNow)
            return Result.Failure<ReservationDto>(Error.Validation("Member.Expired", "Membership has expired. Renewal is required prior to reserving books."));

        if (member.OverdueLoansCount > 0)
            return Result.Failure<ReservationDto>(Error.Validation("Member.HasOverdueLoans", $"Member has {member.OverdueLoansCount} overdue loan(s). All overdue items must be returned before placing reservations."));

        var maxFines = member.MembershipType?.MaxFineThreshold ?? 50m;
        if (member.OutstandingFineBalance > maxFines)
            return Result.Failure<ReservationDto>(Error.Validation("Member.FineExceeded", $"Member has outstanding fines of {member.OutstandingFineBalance:C}, exceeding the allowed threshold of {maxFines:C}."));

        // 3. Resolve Book
        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == request.BookId && !b.IsDeleted, ct);

        if (book == null)
            return Result.Failure<ReservationDto>(Error.NotFound("Book.NotFound", "Book not found."));

        if (!book.IsActive || book.Status.Equals("Archived", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<ReservationDto>(Error.Validation("Book.NotActive", "Book is not active for borrowing or reservations."));

        // 4. Duplicate Active Reservation Check (BR-13)
        var duplicateExists = await _context.Reservations
            .AnyAsync(r => r.BookId == book.Id && r.MemberId == member.Id && !r.IsDeleted &&
                           (r.Status == "Queued" || r.Status == "Allocated" || r.Status == "ReadyForPickup"), ct);

        if (duplicateExists)
            return Result.Failure<ReservationDto>(Error.Conflict("Reservation.DuplicateActive", "Member already has an active reservation for this title."));

        // 5. Existing Active Loan Check
        var alreadyBorrowed = await _context.Loans
            .AnyAsync(l => l.MemberId == member.Id && l.BookCopy != null && l.BookCopy.BookId == book.Id && !l.IsDeleted &&
                           (l.Status == "Active" || l.Status == "Overdue"), ct);

        if (alreadyBorrowed)
            return Result.Failure<ReservationDto>(Error.Conflict("Reservation.AlreadyBorrowed", "Member currently has an active loan for this title."));

        // 6. Queue Position Calculation
        var branchId = request.BranchId ?? member.BranchId ?? (await _context.Branches.Select(b => b.Id).FirstOrDefaultAsync(ct));
        var currentQueueCount = await _context.Reservations
            .CountAsync(r => r.BookId == book.Id && r.Status == "Queued" && !r.IsDeleted, ct);

        var queuePosition = currentQueueCount + 1;

        // 7. Create Reservation
        var reservationId = Guid.NewGuid();
        var reservation = new Reservation(reservationId, tenantId.Value)
        {
            BookId = book.Id,
            MemberId = member.Id,
            BranchId = branchId,
            ReservedDateUtc = DateTime.UtcNow,
            QueuePosition = queuePosition,
            Status = "Queued",
            Notes = request.Notes
        };

        await _context.Reservations.AddAsync(reservation, ct);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Reservation {ReservationId} placed for member {MemberId} on book {BookId} at queue position {Position}.",
            reservation.Id, member.Id, book.Id, queuePosition);

        // Fetch Branch for full DTO mapping
        var branch = await _context.Branches.FindAsync(new object[] { branchId }, ct);

        return Result.Success(MapToDto(reservation, book, member, branch?.Name));
    }

    public async Task<Result<ReservationDto>> CancelReservationAsync(Guid reservationId, CancelReservationRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<ReservationDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var reservation = await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Include(r => r.Branch)
            .Include(r => r.Holds)
            .FirstOrDefaultAsync(r => r.Id == reservationId && !r.IsDeleted, ct);

        if (reservation == null)
            return Result.Failure<ReservationDto>(Error.NotFound("Reservation.NotFound", "Reservation not found."));

        if (reservation.Status.Equals("Fulfilled", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<ReservationDto>(Error.Validation("Reservation.AlreadyFulfilled", "Fulfilled reservations cannot be cancelled."));

        if (reservation.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<ReservationDto>(Error.Validation("Reservation.AlreadyCancelled", "Reservation is already cancelled."));

        if (reservation.Status.Equals("Expired", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<ReservationDto>(Error.Validation("Reservation.AlreadyExpired", "Expired reservations cannot be cancelled."));

        var currentUser = !string.IsNullOrWhiteSpace(_currentUser.Username) ? _currentUser.Username : "System";
        var previousQueuePosition = reservation.QueuePosition;

        reservation.Status = "Cancelled";
        reservation.CancellationReason = request.Reason;
        reservation.CancelledBy = currentUser;
        reservation.CancelledAtUtc = DateTime.UtcNow;

        // Release allocation hold if active
        var activeHold = reservation.Holds.FirstOrDefault(h => h.Status == "Active");
        if (activeHold != null)
        {
            activeHold.Status = "Cancelled";
            var copy = await _context.BookCopies.FindAsync(new object[] { activeHold.BookCopyId }, ct);
            if (copy != null)
            {
                // Check if next waiting reservation can receive this copy
                var nextReservation = await _context.Reservations
                    .Include(r => r.Member)
                    .Where(r => r.BookId == reservation.BookId && r.Status == "Queued" && r.Id != reservation.Id && !r.IsDeleted)
                    .OrderBy(r => r.QueuePosition)
                    .FirstOrDefaultAsync(ct);

                if (nextReservation != null)
                {
                    await AllocateCopyInternalAsync(nextReservation, copy, 3, "Reallocated following reservation cancellation", currentUser, ct);
                }
                else
                {
                    copy.Status = "Available";
                    await RecordCopyStatusChangeAsync(copy, "Reserved", "Available", "Released from cancelled reservation", currentUser, ct);
                }
            }
        }

        // Reorder queue for remaining waiting reservations for this title
        var remainingQueue = await _context.Reservations
            .Where(r => r.BookId == reservation.BookId && r.Status == "Queued" && r.QueuePosition > previousQueuePosition && !r.IsDeleted)
            .OrderBy(r => r.QueuePosition)
            .ToListAsync(ct);

        foreach (var waiting in remainingQueue)
        {
            waiting.QueuePosition--;
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Reservation {ReservationId} cancelled by {User}. Reason: {Reason}.",
            reservation.Id, currentUser, request.Reason);

        return Result.Success(MapToDto(reservation, reservation.Book, reservation.Member, reservation.Branch?.Name));
    }

    public async Task<Result<ReservationDto>> AllocateCopyAsync(Guid reservationId, AllocateReservationRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<ReservationDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var reservation = await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Include(r => r.Branch)
            .Include(r => r.Holds)
            .FirstOrDefaultAsync(r => r.Id == reservationId && !r.IsDeleted, ct);

        if (reservation == null)
            return Result.Failure<ReservationDto>(Error.NotFound("Reservation.NotFound", "Reservation not found."));

        if (!reservation.Status.Equals("Queued", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<ReservationDto>(Error.Conflict("Reservation.NotQueued", $"Reservation status is '{reservation.Status}'. Only queued reservations may be allocated a physical copy."));

        // Resolve BookCopy
        BookCopy? copy = null;
        if (request.BookCopyId.HasValue && request.BookCopyId.Value != Guid.Empty)
        {
            copy = await _context.BookCopies
                .FirstOrDefaultAsync(c => c.Id == request.BookCopyId.Value && !c.IsDeleted, ct);
        }
        else if (!string.IsNullOrWhiteSpace(request.CopyBarcode))
        {
            var barcode = request.CopyBarcode.Trim();
            copy = await _context.BookCopies
                .FirstOrDefaultAsync(c => !c.IsDeleted && (c.Barcode == barcode || c.AccessionNumber == barcode), ct);
        }
        else
        {
            // Auto-pick first available copy for this book
            copy = await _context.BookCopies
                .FirstOrDefaultAsync(c => c.BookId == reservation.BookId && c.Status == "Available" && !c.IsDeleted && c.IsActive, ct);
        }

        if (copy == null)
            return Result.Failure<ReservationDto>(Error.NotFound("BookCopy.NotFound", "No available physical copy found for allocation."));

        if (copy.BookId != reservation.BookId)
            return Result.Failure<ReservationDto>(Error.Validation("BookCopy.Mismatch", "The selected physical copy does not belong to the reserved title."));

        if (!copy.Status.Equals("Available", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<ReservationDto>(Error.Conflict("BookCopy.NotAvailable", $"Physical copy is currently '{copy.Status}', not available for reservation allocation."));

        // Check active hold exclusivity
        var activeHoldExists = await _context.ReservationHolds
            .AnyAsync(h => h.BookCopyId == copy.Id && h.Status == "Active", ct);

        if (activeHoldExists)
            return Result.Failure<ReservationDto>(Error.Conflict("BookCopy.AlreadyHeld", "This physical copy is already held for another active reservation."));

        var currentUser = !string.IsNullOrWhiteSpace(_currentUser.Username) ? _currentUser.Username : "System";
        var holdDuration = request.HoldDurationDays > 0 ? request.HoldDurationDays : 3;

        await AllocateCopyInternalAsync(reservation, copy, holdDuration, request.Notes, currentUser, ct);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Reservation {ReservationId} allocated to copy {CopyId} with hold expiring at {Expiry}.",
            reservation.Id, copy.Id, reservation.PickupDeadlineUtc);

        return Result.Success(MapToDto(reservation, reservation.Book, reservation.Member, reservation.Branch?.Name, copy));
    }

    public async Task<Result<ReservationDto?>> AutoAllocateAvailableCopyAsync(Guid bookCopyId, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<ReservationDto?>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var copy = await _context.BookCopies
            .FirstOrDefaultAsync(c => c.Id == bookCopyId && !c.IsDeleted, ct);

        if (copy == null || !copy.Status.Equals("Available", StringComparison.OrdinalIgnoreCase))
            return Result.Success<ReservationDto?>(null);

        // Find top waiting reservation in queue
        var nextReservation = await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Include(r => r.Branch)
            .Include(r => r.Holds)
            .Where(r => r.BookId == copy.BookId && r.Status == "Queued" && !r.IsDeleted)
            .OrderBy(r => r.QueuePosition)
            .FirstOrDefaultAsync(ct);

        if (nextReservation == null)
            return Result.Success<ReservationDto?>(null);

        var currentUser = !string.IsNullOrWhiteSpace(_currentUser.Username) ? _currentUser.Username : "System";
        await AllocateCopyInternalAsync(nextReservation, copy, 3, "Auto-allocated on copy check-in", currentUser, ct);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Copy {CopyId} automatically allocated to waiting reservation {ReservationId}.",
            copy.Id, nextReservation.Id);

        return Result.Success<ReservationDto?>(MapToDto(nextReservation, nextReservation.Book, nextReservation.Member, nextReservation.Branch?.Name, copy));
    }

    public async Task<Result<LoanDto>> FulfillReservationAsync(Guid reservationId, FulfillReservationRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<LoanDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var reservation = await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member).ThenInclude(m => m!.MembershipType)
            .Include(r => r.Branch)
            .Include(r => r.Holds)
            .FirstOrDefaultAsync(r => r.Id == reservationId && !r.IsDeleted, ct);

        if (reservation == null)
            return Result.Failure<LoanDto>(Error.NotFound("Reservation.NotFound", "Reservation not found."));

        if (!reservation.Status.Equals("ReadyForPickup", StringComparison.OrdinalIgnoreCase) &&
            !reservation.Status.Equals("Allocated", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure<LoanDto>(Error.Validation("Reservation.NotReadyForPickup", $"Reservation status is '{reservation.Status}'. Only ready-for-pickup reservations may be fulfilled."));
        }

        var activeHold = reservation.Holds.FirstOrDefault(h => h.Status == "Active");
        if (activeHold == null)
            return Result.Failure<LoanDto>(Error.Validation("Reservation.NoActiveHold", "No active physical copy hold found for this reservation."));

        var copy = await _context.BookCopies
            .Include(c => c.Book)
            .FirstOrDefaultAsync(c => c.Id == activeHold.BookCopyId && !c.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<LoanDto>(Error.NotFound("BookCopy.NotFound", "The allocated physical copy was not found."));

        var member = reservation.Member;
        if (member == null)
            return Result.Failure<LoanDto>(Error.NotFound("Member.NotFound", "Patron not found."));

        // Validate Member Standing at pickup time
        if (!member.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<LoanDto>(Error.Validation("Member.NotActive", $"Member status is '{member.Status}'. Cannot check out items to non-active patrons."));

        if (member.MembershipExpiryDate < DateTime.UtcNow)
            return Result.Failure<LoanDto>(Error.Validation("Member.Expired", "Membership has expired. Renewal required prior to checkout."));

        var maxBooks = member.MembershipType?.MaxSimultaneousLoans ?? 5;
        if (member.TotalActiveLoans >= maxBooks)
            return Result.Failure<LoanDto>(Error.Validation("Member.LoanCapReached", $"Member has reached the maximum borrowing limit of {maxBooks} item(s)."));

        var staff = !string.IsNullOrWhiteSpace(_currentUser.Username) ? _currentUser.Username : "System";
        var loanPeriodDays = member.MembershipType?.LoanPeriodDays ?? 14;
        var dueDateUtc = request.DueDateOverride.HasValue
            ? request.DueDateOverride.Value.ToUniversalTime()
            : DateTime.UtcNow.AddDays(loanPeriodDays);

        // 1. Mark Hold Collected
        activeHold.Status = "Collected";
        activeHold.CollectedAtUtc = DateTime.UtcNow;

        // 2. Mark Reservation Fulfilled
        reservation.Status = "Fulfilled";
        reservation.FulfilledAtUtc = DateTime.UtcNow;

        // 3. Create Loan in Circulation
        var loanId = Guid.NewGuid();
        var loan = new Loan(loanId, tenantId.Value)
        {
            BookCopyId = copy.Id,
            MemberId = member.Id,
            BranchId = reservation.BranchId,
            LoanDateUtc = DateTime.UtcNow,
            DueDateUtc = dueDateUtc,
            RenewalCount = 0,
            Status = "Active",
            IssuedBy = staff,
            Notes = $"Fulfilled from reservation {reservation.Id}. {request.Notes}".Trim()
        };
        await _context.Loans.AddAsync(loan, ct);

        // 4. Update Copy & Member
        copy.Status = "Issued";
        member.TotalActiveLoans++;

        await RecordCopyStatusChangeAsync(copy, "Reserved", "Issued", $"Fulfilled reservation {reservation.Id} checkout", staff, ct);

        // 5. Reorder queue for remaining waiting reservations for this title
        var remainingQueue = await _context.Reservations
            .Where(r => r.BookId == reservation.BookId && r.Status == "Queued" && r.QueuePosition > reservation.QueuePosition && !r.IsDeleted)
            .OrderBy(r => r.QueuePosition)
            .ToListAsync(ct);

        foreach (var waiting in remainingQueue)
        {
            waiting.QueuePosition--;
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Reservation {ReservationId} successfully fulfilled to member {MemberId} via loan {LoanId}.",
            reservation.Id, member.Id, loan.Id);

        return Result.Success(new LoanDto
        {
            Id = loan.Id,
            TenantId = loan.TenantId,
            MemberId = loan.MemberId,
            MemberName = member.FullName,
            MembershipNumber = member.MembershipNumber,
            MemberEmail = member.Email,
            BookCopyId = copy.Id,
            CopyBarcode = copy.Barcode,
            AccessionNumber = copy.AccessionNumber,
            BookTitle = copy.Book?.Title ?? reservation.Book?.Title ?? string.Empty,
            BookIsbn = copy.Book?.ISBN13 ?? reservation.Book?.ISBN13,
            BranchId = loan.BranchId,
            BranchName = reservation.Branch?.Name ?? string.Empty,
            IssueDateUtc = loan.LoanDateUtc,
            DueDateUtc = loan.DueDateUtc,
            RenewalCount = 0,
            MaxRenewalsAllowed = member.MembershipType?.MaxRenewalCount ?? 2,
            Status = "Active",
            IssuedBy = staff,
            Notes = loan.Notes,
            RowVersion = loan.RowVersion
        });
    }

    public async Task<Result<ReservationDetailDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<ReservationDetailDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var reservation = await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Include(r => r.Branch)
            .Include(r => r.Holds).ThenInclude(h => h.BookCopy)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, ct);

        if (reservation == null)
            return Result.Failure<ReservationDetailDto>(Error.NotFound("Reservation.NotFound", "Reservation not found."));

        var activeHold = reservation.Holds.FirstOrDefault(h => h.Status == "Active");

        var dto = new ReservationDetailDto
        {
            Id = reservation.Id,
            TenantId = reservation.TenantId,
            BookId = reservation.BookId,
            BookTitle = reservation.Book?.Title ?? string.Empty,
            BookIsbn = reservation.Book?.ISBN13,
            BookCoverImageUrl = reservation.Book?.CoverImageUrl,
            MemberId = reservation.MemberId,
            MemberName = reservation.Member?.FullName ?? string.Empty,
            MembershipNumber = reservation.Member?.MembershipNumber ?? string.Empty,
            MemberEmail = reservation.Member?.Email ?? string.Empty,
            BranchId = reservation.BranchId,
            BranchName = reservation.Branch?.Name ?? string.Empty,
            ReservedDateUtc = reservation.ReservedDateUtc,
            QueuePosition = reservation.QueuePosition,
            Status = reservation.Status,
            ExpiryDateUtc = reservation.ExpiryDateUtc,
            PickupDeadlineUtc = reservation.PickupDeadlineUtc,
            CancellationReason = reservation.CancellationReason,
            CancelledBy = reservation.CancelledBy,
            CancelledAtUtc = reservation.CancelledAtUtc,
            FulfilledAtUtc = reservation.FulfilledAtUtc,
            Notes = reservation.Notes,
            AllocatedBookCopyId = activeHold?.BookCopyId,
            AllocatedCopyBarcode = activeHold?.BookCopy?.Barcode,
            HoldExpiresAtUtc = activeHold?.HoldExpiresAtUtc,
            RowVersion = reservation.RowVersion,
            Holds = reservation.Holds
                .OrderByDescending(h => h.HoldPlacedAtUtc)
                .Select(h => new ReservationHoldDto
                {
                    Id = h.Id,
                    ReservationId = h.ReservationId,
                    BookCopyId = h.BookCopyId,
                    CopyBarcode = h.BookCopy?.Barcode ?? string.Empty,
                    HoldPlacedAtUtc = h.HoldPlacedAtUtc,
                    HoldExpiresAtUtc = h.HoldExpiresAtUtc,
                    NotifiedAtUtc = h.NotifiedAtUtc,
                    CollectedAtUtc = h.CollectedAtUtc,
                    Status = h.Status,
                    AllocatedBy = h.AllocatedBy,
                    Notes = h.Notes
                }).ToList()
        };

        return Result.Success(dto);
    }

    public async Task<Result<PagedList<ReservationDto>>> GetPagedReservationsAsync(ReservationFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PagedList<ReservationDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Include(r => r.Branch)
            .Include(r => r.Holds).ThenInclude(h => h.BookCopy)
            .AsNoTracking()
            .Where(r => !r.IsDeleted);

        if (request.BookId.HasValue && request.BookId.Value != Guid.Empty)
            query = query.Where(r => r.BookId == request.BookId.Value);

        if (request.MemberId.HasValue && request.MemberId.Value != Guid.Empty)
            query = query.Where(r => r.MemberId == request.MemberId.Value);

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
            query = query.Where(r => r.BranchId == request.BranchId.Value);

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var stLower = request.Status.Trim().ToLower();
            query = query.Where(r => r.Status.ToLower() == stLower);
        }

        if (request.ActiveOnly == true)
        {
            query = query.Where(r => r.Status == "Queued" || r.Status == "Allocated" || r.Status == "ReadyForPickup");
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(r =>
                (r.Book != null && r.Book.Title.ToLower().Contains(term)) ||
                (r.Member != null && r.Member.MembershipNumber.ToLower().Contains(term)) ||
                (r.Member != null && (r.Member.FirstName.ToLower().Contains(term) || r.Member.LastName.ToLower().Contains(term))));
        }

        query = query.OrderByDescending(r => r.ReservedDateUtc);

        var totalCount = await query.CountAsync(ct);
        var page = request.PageNumber > 0 ? request.PageNumber : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 10;

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => MapToDto(r, r.Book, r.Member, r.Branch != null ? r.Branch.Name : null, r.Holds.FirstOrDefault(h => h.Status == "Active") != null ? r.Holds.FirstOrDefault(h => h.Status == "Active")!.BookCopy : null))
            .ToListAsync(ct);

        return Result.Success(new PagedList<ReservationDto>(items, totalCount, page, pageSize));
    }

    public async Task<Result<IReadOnlyList<ReservationDto>>> GetActiveReservationsByMemberAsync(Guid memberId, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<IReadOnlyList<ReservationDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var reservations = await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Include(r => r.Branch)
            .Include(r => r.Holds).ThenInclude(h => h.BookCopy)
            .AsNoTracking()
            .Where(r => r.MemberId == memberId && !r.IsDeleted &&
                        (r.Status == "Queued" || r.Status == "Allocated" || r.Status == "ReadyForPickup"))
            .OrderBy(r => r.QueuePosition)
            .Select(r => MapToDto(r, r.Book, r.Member, r.Branch != null ? r.Branch.Name : null, r.Holds.FirstOrDefault(h => h.Status == "Active") != null ? r.Holds.FirstOrDefault(h => h.Status == "Active")!.BookCopy : null))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<ReservationDto>>(reservations);
    }

    public async Task<Result<ReservationQueueSummaryDto>> GetQueueByBookIdAsync(Guid bookId, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<ReservationQueueSummaryDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var book = await _context.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == bookId && !b.IsDeleted, ct);

        if (book == null)
            return Result.Failure<ReservationQueueSummaryDto>(Error.NotFound("Book.NotFound", "Book not found."));

        var waitingList = await _context.Reservations
            .Include(r => r.Member)
            .Include(r => r.Branch)
            .Include(r => r.Holds).ThenInclude(h => h.BookCopy)
            .AsNoTracking()
            .Where(r => r.BookId == bookId && !r.IsDeleted &&
                        (r.Status == "Queued" || r.Status == "Allocated" || r.Status == "ReadyForPickup"))
            .OrderBy(r => r.QueuePosition)
            .Select(r => MapToDto(r, book, r.Member, r.Branch != null ? r.Branch.Name : null, r.Holds.FirstOrDefault(h => h.Status == "Active") != null ? r.Holds.FirstOrDefault(h => h.Status == "Active")!.BookCopy : null))
            .ToListAsync(ct);

        var summary = new ReservationQueueSummaryDto
        {
            BookId = book.Id,
            BookTitle = book.Title,
            BookIsbn = book.ISBN13,
            TotalWaitingInQueue = waitingList.Count(r => r.Status == "Queued"),
            TotalAllocated = waitingList.Count(r => r.Status == "ReadyForPickup" || r.Status == "Allocated"),
            WaitingReservations = waitingList
        };

        return Result.Success(summary);
    }

    public async Task<Result<IReadOnlyList<ReservationDto>>> GetReadyForPickupAsync(Guid? branchId = null, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<IReadOnlyList<ReservationDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Include(r => r.Branch)
            .Include(r => r.Holds).ThenInclude(h => h.BookCopy)
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.Status == "ReadyForPickup");

        if (branchId.HasValue && branchId.Value != Guid.Empty)
            query = query.Where(r => r.BranchId == branchId.Value);

        var list = await query
            .OrderBy(r => r.PickupDeadlineUtc)
            .Select(r => MapToDto(r, r.Book, r.Member, r.Branch != null ? r.Branch.Name : null, r.Holds.FirstOrDefault(h => h.Status == "Active") != null ? r.Holds.FirstOrDefault(h => h.Status == "Active")!.BookCopy : null))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<ReservationDto>>(list);
    }

    public async Task<Result<int>> ProcessExpiredHoldsAsync(CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<int>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var now = DateTime.UtcNow;
        var expiredHolds = await _context.ReservationHolds
            .Include(h => h.Reservation)
            .Include(h => h.BookCopy)
            .Where(h => !h.IsDeleted && h.Status == "Active" && h.HoldExpiresAtUtc < now)
            .ToListAsync(ct);

        if (!expiredHolds.Any())
            return Result.Success(0);

        var staff = !string.IsNullOrWhiteSpace(_currentUser.Username) ? _currentUser.Username : "System";

        foreach (var hold in expiredHolds)
        {
            hold.Status = "Expired";
            if (hold.Reservation != null)
            {
                hold.Reservation.Status = "Expired";
            }

            var copy = hold.BookCopy;
            if (copy != null)
            {
                // Check if another reservation is waiting in queue for this title
                var nextReservation = await _context.Reservations
                    .Include(r => r.Member)
                    .Where(r => r.BookId == copy.BookId && r.Status == "Queued" && !r.IsDeleted)
                    .OrderBy(r => r.QueuePosition)
                    .FirstOrDefaultAsync(ct);

                if (nextReservation != null)
                {
                    await AllocateCopyInternalAsync(nextReservation, copy, 3, "Reallocated after previous hold expired", staff, ct);
                }
                else
                {
                    copy.Status = "Available";
                    await RecordCopyStatusChangeAsync(copy, "Reserved", "Available", "Released from expired reservation hold", staff, ct);
                }
            }
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Processed {Count} expired reservation holds.", expiredHolds.Count);
        return Result.Success(expiredHolds.Count);
    }

    public async Task<Result<ReservationStatsDto>> GetStatsAsync(Guid? branchId = null, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<ReservationStatsDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.Reservations.AsNoTracking().Where(r => !r.IsDeleted);
        if (branchId.HasValue && branchId.Value != Guid.Empty)
            query = query.Where(r => r.BranchId == branchId.Value);

        var now = DateTime.UtcNow;
        var startOfToday = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Utc);

        var totalQueued = await query.CountAsync(r => r.Status == "Queued", ct);
        var totalReady = await query.CountAsync(r => r.Status == "ReadyForPickup" || r.Status == "Allocated", ct);
        var fulfilledToday = await query.CountAsync(r => r.Status == "Fulfilled" && r.FulfilledAtUtc >= startOfToday, ct);
        var cancelled = await query.CountAsync(r => r.Status == "Cancelled", ct);
        var expired = await query.CountAsync(r => r.Status == "Expired", ct);

        var stats = new ReservationStatsDto
        {
            TotalQueued = totalQueued,
            TotalReadyForPickup = totalReady,
            TotalFulfilledToday = fulfilledToday,
            TotalCancelled = cancelled,
            TotalExpired = expired
        };

        return Result.Success(stats);
    }

    private async Task AllocateCopyInternalAsync(Reservation reservation, BookCopy copy, int holdDurationDays, string? notes, string staffUser, CancellationToken ct)
    {
        var expiresAtUtc = DateTime.UtcNow.AddDays(holdDurationDays);

        reservation.Status = "ReadyForPickup";
        reservation.PickupDeadlineUtc = expiresAtUtc;

        var hold = new ReservationHold(Guid.NewGuid(), reservation.TenantId)
        {
            ReservationId = reservation.Id,
            BookCopyId = copy.Id,
            HoldPlacedAtUtc = DateTime.UtcNow,
            HoldExpiresAtUtc = expiresAtUtc,
            Status = "Active",
            AllocatedBy = staffUser,
            Notes = notes
        };

        copy.Status = "Reserved";

        await _context.ReservationHolds.AddAsync(hold, ct);
        await RecordCopyStatusChangeAsync(copy, "Available", "Reserved", $"Allocated to reservation {reservation.Id}", staffUser, ct);
    }

    private async Task RecordCopyStatusChangeAsync(BookCopy copy, string fromStatus, string toStatus, string reason, string staffUser, CancellationToken ct)
    {
        var history = new CopyStatusHistory(Guid.NewGuid(), copy.TenantId)
        {
            BookCopyId = copy.Id,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            Reason = reason,
            ChangedBy = staffUser,
            ChangedAtUtc = DateTime.UtcNow
        };

        var invTx = new InventoryTransaction(Guid.NewGuid(), copy.TenantId)
        {
            BookCopyId = copy.Id,
            TransactionType = "StatusChange",
            SourceBranchId = copy.BranchId,
            DestinationBranchId = copy.BranchId,
            PreviousStatus = fromStatus,
            NewStatus = toStatus,
            PerformedBy = staffUser,
            TransactionDateUtc = DateTime.UtcNow,
            Reason = reason
        };

        await _context.CopyStatusHistories.AddAsync(history, ct);
        await _context.InventoryTransactions.AddAsync(invTx, ct);
    }

    private static ReservationDto MapToDto(Reservation reservation, LMS.BuildingBlocks.Domain.Entities.Catalog.Book? book, LMS.BuildingBlocks.Domain.Entities.Members.Member? member, string? branchName, BookCopy? copy = null)
    {
        var activeHold = reservation.Holds?.FirstOrDefault(h => h.Status == "Active");
        return new ReservationDto
        {
            Id = reservation.Id,
            TenantId = reservation.TenantId,
            BookId = reservation.BookId,
            BookTitle = book?.Title ?? string.Empty,
            BookIsbn = book?.ISBN13,
            BookCoverImageUrl = book?.CoverImageUrl,
            MemberId = reservation.MemberId,
            MemberName = member?.FullName ?? string.Empty,
            MembershipNumber = member?.MembershipNumber ?? string.Empty,
            MemberEmail = member?.Email ?? string.Empty,
            BranchId = reservation.BranchId,
            BranchName = branchName ?? reservation.Branch?.Name ?? string.Empty,
            ReservedDateUtc = reservation.ReservedDateUtc,
            QueuePosition = reservation.QueuePosition,
            Status = reservation.Status,
            ExpiryDateUtc = reservation.ExpiryDateUtc,
            PickupDeadlineUtc = reservation.PickupDeadlineUtc,
            CancellationReason = reservation.CancellationReason,
            CancelledBy = reservation.CancelledBy,
            CancelledAtUtc = reservation.CancelledAtUtc,
            FulfilledAtUtc = reservation.FulfilledAtUtc,
            Notes = reservation.Notes,
            AllocatedBookCopyId = copy?.Id ?? activeHold?.BookCopyId,
            AllocatedCopyBarcode = copy?.Barcode ?? activeHold?.BookCopy?.Barcode,
            HoldExpiresAtUtc = activeHold?.HoldExpiresAtUtc,
            RowVersion = reservation.RowVersion
        };
    }
}
