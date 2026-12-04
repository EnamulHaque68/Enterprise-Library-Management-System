using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Members;

public class MemberService : IMemberService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IMemberIdGenerator _idGenerator;
    private readonly ILogger<MemberService> _logger;

    public MemberService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IMemberIdGenerator idGenerator,
        ILogger<MemberService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _idGenerator = idGenerator;
        _logger = logger;
    }

    public async Task<Result<PagedList<MemberDto>>> GetPagedMembersAsync(MemberFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PagedList<MemberDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.Members
            .Include(m => m.Branch)
            .Include(m => m.Institution)
            .Include(m => m.MembershipType)
            .Include(m => m.LibraryCards)
            .AsNoTracking()
            .Where(m => !m.IsDeleted);

        // Branch filtering
        if (request.BranchId.HasValue)
        {
            query = query.Where(m => m.BranchId == request.BranchId.Value);
        }

        // Institution filtering
        if (request.InstitutionId.HasValue)
        {
            query = query.Where(m => m.InstitutionId == request.InstitutionId.Value);
        }

        // Status filtering
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var statusLower = request.Status.Trim().ToLower();
            query = query.Where(m => m.Status.ToLower() == statusLower);
        }

        // Category filtering
        if (!string.IsNullOrWhiteSpace(request.MemberCategory))
        {
            var catLower = request.MemberCategory.Trim().ToLower();
            query = query.Where(m => m.MemberCategory.ToLower() == catLower);
        }

        // MembershipType filtering
        if (request.MembershipTypeId.HasValue)
        {
            query = query.Where(m => m.MembershipTypeId == request.MembershipTypeId.Value);
        }

        // Expired filtering
        if (request.IsExpired.HasValue)
        {
            var now = DateTime.UtcNow;
            if (request.IsExpired.Value)
            {
                query = query.Where(m => m.MembershipExpiryDate < now);
            }
            else
            {
                query = query.Where(m => m.MembershipExpiryDate >= now);
            }
        }

        // SearchTerm across name, number, email, phone, card barcode
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm.Trim().ToLower();
            query = query.Where(m =>
                m.FirstName.ToLower().Contains(search) ||
                m.LastName.ToLower().Contains(search) ||
                m.MembershipNumber.ToLower().Contains(search) ||
                m.Email.ToLower().Contains(search) ||
                (m.PhoneNumber != null && m.PhoneNumber.ToLower().Contains(search)) ||
                m.LibraryCards.Any(c => c.Barcode.ToLower().Contains(search)));
        }

        var totalCount = await query.CountAsync(ct);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : (request.PageSize > 100 ? 100 : request.PageSize);

        var items = await query
            .OrderByDescending(m => m.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new MemberDto
            {
                Id = m.Id,
                TenantId = m.TenantId,
                UserId = m.UserId,
                InstitutionId = m.InstitutionId,
                InstitutionName = m.Institution != null ? m.Institution.Name : null,
                BranchId = m.BranchId,
                BranchName = m.Branch != null ? m.Branch.Name : null,
                MembershipTypeId = m.MembershipTypeId,
                MembershipTypeName = m.MembershipType != null ? m.MembershipType.Name : string.Empty,
                MembershipTypeCode = m.MembershipType != null ? m.MembershipType.Code : string.Empty,
                MembershipNumber = m.MembershipNumber,
                FirstName = m.FirstName,
                LastName = m.LastName,
                Email = m.Email,
                PhoneNumber = m.PhoneNumber,
                Address = m.Address,
                DateOfBirth = m.DateOfBirth,
                MemberCategory = m.MemberCategory,
                Status = m.Status,
                MembershipStartDate = m.MembershipStartDate,
                MembershipExpiryDate = m.MembershipExpiryDate,
                TotalActiveLoans = m.TotalActiveLoans,
                OverdueLoansCount = m.OverdueLoansCount,
                OutstandingFineBalance = m.OutstandingFineBalance,
                Notes = m.Notes,
                PrimaryCardBarcode = m.LibraryCards.Where(c => c.IsPrimary && c.Status == "Active").Select(c => c.Barcode).FirstOrDefault(),
                CreatedAtUtc = m.CreatedAtUtc,
                LastModifiedAtUtc = m.LastModifiedAtUtc,
                RowVersion = m.RowVersion
            })
            .ToListAsync(ct);

        return Result.Success(new PagedList<MemberDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<MemberDetailDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var member = await _context.Members
            .Include(m => m.Institution)
            .Include(m => m.Branch)
            .Include(m => m.MembershipType)
            .Include(m => m.User)
            .Include(m => m.LibraryCards)
            .Include(m => m.StatusHistories)
            .Include(m => m.Renewals)
                .ThenInclude(r => r.MembershipType)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<MemberDetailDto>(Error.NotFound("Member.NotFound", $"Member with ID '{id}' was not found."));

        return Result.Success(MapToDetailDto(member));
    }

    public async Task<Result<MemberDetailDto>> GetByMembershipNumberAsync(string membershipNumber, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(membershipNumber))
            return Result.Failure<MemberDetailDto>(Error.Validation("Member.NumberRequired", "Membership number is required."));

        var normalized = membershipNumber.Trim().ToUpperInvariant();
        var member = await _context.Members
            .Include(m => m.Institution)
            .Include(m => m.Branch)
            .Include(m => m.MembershipType)
            .Include(m => m.User)
            .Include(m => m.LibraryCards)
            .Include(m => m.StatusHistories)
            .Include(m => m.Renewals)
                .ThenInclude(r => r.MembershipType)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.MembershipNumber.ToUpper() == normalized && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<MemberDetailDto>(Error.NotFound("Member.NotFound", $"Member with number '{normalized}' was not found."));

        return Result.Success(MapToDetailDto(member));
    }

    public async Task<Result<MemberDetailDto>> GetByBarcodeAsync(string barcode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return Result.Failure<MemberDetailDto>(Error.Validation("Card.BarcodeRequired", "Card barcode is required."));

        var normalized = barcode.Trim();
        var card = await _context.LibraryCards
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Barcode == normalized && !c.IsDeleted, ct);

        if (card == null)
            return Result.Failure<MemberDetailDto>(Error.NotFound("Card.NotFound", $"Library card with barcode '{normalized}' was not found."));

        return await GetByIdAsync(card.MemberId, ct);
    }

    public async Task<Result<MemberDto>> CreateAsync(CreateMemberRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<MemberDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        // Validation
        if (string.IsNullOrWhiteSpace(request.FirstName))
            return Result.Failure<MemberDto>(Error.Validation("Member.FirstNameRequired", "First name is required."));

        if (string.IsNullOrWhiteSpace(request.LastName))
            return Result.Failure<MemberDto>(Error.Validation("Member.LastNameRequired", "Last name is required."));

        if (string.IsNullOrWhiteSpace(request.Email))
            return Result.Failure<MemberDto>(Error.Validation("Member.EmailRequired", "Email is required."));

        if (!IsValidEmail(request.Email))
            return Result.Failure<MemberDto>(Error.Validation("Member.InvalidEmail", "Email format is invalid."));

        // Validate MembershipType
        var membershipType = await _context.MembershipTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(mt => mt.Id == request.MembershipTypeId && !mt.IsDeleted, ct);

        if (membershipType == null)
            return Result.Failure<MemberDto>(Error.NotFound("MembershipType.NotFound", "The specified membership type does not exist."));

        if (!membershipType.IsActive)
            return Result.Failure<MemberDto>(Error.Validation("MembershipType.Inactive", "The specified membership type is inactive."));

        // Check duplicate email in tenant
        var emailNormalized = request.Email.Trim().ToLowerInvariant();
        var emailExists = await _context.Members
            .AnyAsync(m => m.Email.ToLower() == emailNormalized && !m.IsDeleted, ct);

        if (emailExists)
            return Result.Failure<MemberDto>(Error.Conflict("Member.DuplicateEmail", $"A member with email '{request.Email}' already exists in this tenant."));

        // Validate Branch if provided
        if (request.BranchId.HasValue)
        {
            var branchExists = await _context.Branches
                .AnyAsync(b => b.Id == request.BranchId.Value && !b.IsDeleted, ct);
            if (!branchExists)
                return Result.Failure<MemberDto>(Error.NotFound("Branch.NotFound", "The specified home branch does not exist."));
        }

        // Validate Institution if provided
        if (request.InstitutionId.HasValue)
        {
            var instExists = await _context.Institutions
                .AnyAsync(i => i.Id == request.InstitutionId.Value && !i.IsDeleted, ct);
            if (!instExists)
                return Result.Failure<MemberDto>(Error.NotFound("Institution.NotFound", "The specified institution does not exist."));
        }

        // Concurrency-safe MembershipNumber generation or uniqueness check
        string membershipNumber;
        if (!string.IsNullOrWhiteSpace(request.MembershipNumber))
        {
            membershipNumber = request.MembershipNumber.Trim().ToUpperInvariant();
            var numberExists = await _context.Members
                .AnyAsync(m => m.MembershipNumber.ToUpper() == membershipNumber && !m.IsDeleted, ct);
            if (numberExists)
                return Result.Failure<MemberDto>(Error.Conflict("Member.DuplicateNumber", $"A member with number '{membershipNumber}' already exists."));
        }
        else
        {
            membershipNumber = await _idGenerator.GenerateMembershipNumberAsync("MEM", DateTime.UtcNow.Year, ct);
        }

        // Optional User link validation
        if (request.LinkToUserId.HasValue)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.LinkToUserId.Value && !u.IsDeleted, ct);
            if (user == null)
                return Result.Failure<MemberDto>(Error.NotFound("User.NotFound", "The user to link was not found."));

            var userAlreadyLinked = await _context.Members
                .AnyAsync(m => m.UserId == request.LinkToUserId.Value && !m.IsDeleted, ct);
            if (userAlreadyLinked)
                return Result.Failure<MemberDto>(Error.Conflict("Member.UserAlreadyLinked", "The specified user account is already linked to another member profile."));
        }

        var startDate = request.MembershipStartDate ?? DateTime.UtcNow;
        var durationMonths = membershipType.DurationMonths > 0 ? membershipType.DurationMonths : 12;
        var expiryDate = startDate.AddMonths(durationMonths);

        var member = new Member(tenantId.Value)
        {
            InstitutionId = request.InstitutionId,
            BranchId = request.BranchId,
            MembershipTypeId = request.MembershipTypeId,
            MembershipNumber = membershipNumber,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = emailNormalized,
            PhoneNumber = request.PhoneNumber?.Trim(),
            Address = request.Address?.Trim(),
            DateOfBirth = request.DateOfBirth,
            MemberCategory = string.IsNullOrWhiteSpace(request.MemberCategory) ? "Student" : request.MemberCategory.Trim(),
            Status = "Active",
            MembershipStartDate = startDate,
            MembershipExpiryDate = expiryDate,
            UserId = request.LinkToUserId,
            Notes = request.Notes?.Trim()
        };

        // Add initial status history
        member.StatusHistories.Add(new MemberStatusHistory(tenantId.Value)
        {
            PreviousStatus = "None",
            NewStatus = "Active",
            Reason = "Initial member registration",
            ChangedAtUtc = DateTime.UtcNow,
            ChangedBy = _currentUser.Username ?? _currentUser.UserId?.ToString() ?? "System"
        });

        // Optional initial library card
        if (!string.IsNullOrWhiteSpace(request.InitialCardBarcode))
        {
            var barcode = request.InitialCardBarcode.Trim();
            var barcodeExists = await _context.LibraryCards
                .AnyAsync(c => c.Barcode == barcode && !c.IsDeleted, ct);
            if (barcodeExists)
                return Result.Failure<MemberDto>(Error.Conflict("Card.DuplicateBarcode", $"A library card with barcode '{barcode}' already exists."));

            member.LibraryCards.Add(new LibraryCard(tenantId.Value)
            {
                CardNumber = barcode,
                Barcode = barcode,
                IssueDate = startDate,
                ExpiryDate = expiryDate,
                Status = "Active",
                IsPrimary = true
            });
        }

        await _context.Members.AddAsync(member, ct);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Member '{MembershipNumber}' ({FullName}) created successfully in tenant '{TenantId}'.",
            member.MembershipNumber, member.FirstName + " " + member.LastName, tenantId.Value);

        return await GetByIdAsync(member.Id, ct).ContinueWith(t => 
            t.Result.IsSuccess ? Result.Success((MemberDto)t.Result.Value) : Result.Failure<MemberDto>(t.Result.Error));
    }

    public async Task<Result<MemberDto>> UpdateAsync(Guid id, UpdateMemberRequest request, CancellationToken ct = default)
    {
        var member = await _context.Members
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<MemberDto>(Error.NotFound("Member.NotFound", $"Member with ID '{id}' was not found."));

        if (string.IsNullOrWhiteSpace(request.FirstName))
            return Result.Failure<MemberDto>(Error.Validation("Member.FirstNameRequired", "First name is required."));

        if (string.IsNullOrWhiteSpace(request.LastName))
            return Result.Failure<MemberDto>(Error.Validation("Member.LastNameRequired", "Last name is required."));

        if (string.IsNullOrWhiteSpace(request.Email))
            return Result.Failure<MemberDto>(Error.Validation("Member.EmailRequired", "Email is required."));

        if (!IsValidEmail(request.Email))
            return Result.Failure<MemberDto>(Error.Validation("Member.InvalidEmail", "Email format is invalid."));

        var emailNormalized = request.Email.Trim().ToLowerInvariant();
        if (emailNormalized != member.Email.ToLowerInvariant())
        {
            var emailExists = await _context.Members
                .AnyAsync(m => m.Email.ToLower() == emailNormalized && m.Id != id && !m.IsDeleted, ct);
            if (emailExists)
                return Result.Failure<MemberDto>(Error.Conflict("Member.DuplicateEmail", $"Email '{request.Email}' is already registered to another member."));
        }

        if (request.MembershipTypeId != member.MembershipTypeId)
        {
            var membershipTypeExists = await _context.MembershipTypes
                .AnyAsync(mt => mt.Id == request.MembershipTypeId && !mt.IsDeleted, ct);
            if (!membershipTypeExists)
                return Result.Failure<MemberDto>(Error.NotFound("MembershipType.NotFound", "The specified membership type does not exist."));

            member.MembershipTypeId = request.MembershipTypeId;
        }

        if (request.BranchId.HasValue && request.BranchId != member.BranchId)
        {
            var branchExists = await _context.Branches
                .AnyAsync(b => b.Id == request.BranchId.Value && !b.IsDeleted, ct);
            if (!branchExists)
                return Result.Failure<MemberDto>(Error.NotFound("Branch.NotFound", "The specified branch does not exist."));

            member.BranchId = request.BranchId;
        }

        member.FirstName = request.FirstName.Trim();
        member.LastName = request.LastName.Trim();
        member.Email = emailNormalized;
        member.PhoneNumber = request.PhoneNumber?.Trim();
        member.Address = request.Address?.Trim();
        member.DateOfBirth = request.DateOfBirth;
        member.MemberCategory = string.IsNullOrWhiteSpace(request.MemberCategory) ? member.MemberCategory : request.MemberCategory.Trim();
        member.Notes = request.Notes?.Trim();

        await _context.SaveChangesAsync(ct);
        return await GetByIdAsync(member.Id, ct).ContinueWith(t => 
            t.Result.IsSuccess ? Result.Success((MemberDto)t.Result.Value) : Result.Failure<MemberDto>(t.Result.Error));
    }

    public async Task<Result<bool>> ChangeStatusAsync(Guid id, ChangeMemberStatusRequest request, CancellationToken ct = default)
    {
        var member = await _context.Members
            .Include(m => m.StatusHistories)
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<bool>(Error.NotFound("Member.NotFound", $"Member with ID '{id}' was not found."));

        if (string.IsNullOrWhiteSpace(request.NewStatus))
            return Result.Failure<bool>(Error.Validation("Status.Required", "New status is required."));

        var validStatuses = new[] { "Active", "Inactive", "Suspended", "Expired", "Blacklisted" };
        var normalizedStatus = validStatuses.FirstOrDefault(s => s.Equals(request.NewStatus.Trim(), StringComparison.OrdinalIgnoreCase));
        if (normalizedStatus == null)
            return Result.Failure<bool>(Error.Validation("Status.Invalid", $"Invalid status '{request.NewStatus}'. Allowed: {string.Join(", ", validStatuses)}"));

        if (member.Status.Equals(normalizedStatus, StringComparison.OrdinalIgnoreCase))
            return Result.Failure<bool>(Error.Validation("Status.Unchanged", $"Member is already in '{normalizedStatus}' status."));

        var previousStatus = member.Status;
        member.Status = normalizedStatus;

        var statusHistory = new MemberStatusHistory(member.TenantId)
        {
            MemberId = member.Id,
            PreviousStatus = previousStatus,
            NewStatus = normalizedStatus,
            Reason = string.IsNullOrWhiteSpace(request.Reason) ? $"Status changed from {previousStatus} to {normalizedStatus}" : request.Reason.Trim(),
            ChangedAtUtc = DateTime.UtcNow,
            ChangedBy = _currentUser.Username ?? _currentUser.UserId?.ToString() ?? "System"
        };
        await _context.MemberStatusHistories.AddAsync(statusHistory, ct);

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Member '{MembershipNumber}' status changed from '{Prev}' to '{New}'.", member.MembershipNumber, previousStatus, normalizedStatus);

        return Result.Success(true);
    }

    public async Task<Result<bool>> LinkUserAccountAsync(Guid id, LinkUserAccountRequest request, CancellationToken ct = default)
    {
        var member = await _context.Members
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<bool>(Error.NotFound("Member.NotFound", $"Member with ID '{id}' was not found."));

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId && !u.IsDeleted, ct);

        if (user == null)
            return Result.Failure<bool>(Error.NotFound("User.NotFound", "The specified user account was not found."));

        // Validate user belongs to same tenant
        if (user.TenantId.HasValue && user.TenantId != member.TenantId)
            return Result.Failure<bool>(Error.Forbidden("Tenant.CrossAccess", "Cannot link user from another tenant."));

        // Validate user not already linked to another member
        var alreadyLinked = await _context.Members
            .AnyAsync(m => m.UserId == request.UserId && m.Id != id && !m.IsDeleted, ct);

        if (alreadyLinked)
            return Result.Failure<bool>(Error.Conflict("Member.UserAlreadyLinked", "This user account is already linked to another member profile."));

        member.UserId = request.UserId;
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Member '{MembershipNumber}' linked to User ID '{UserId}'.", member.MembershipNumber, request.UserId);
        return Result.Success(true);
    }

    public async Task<Result<bool>> UnlinkUserAccountAsync(Guid id, CancellationToken ct = default)
    {
        var member = await _context.Members
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<bool>(Error.NotFound("Member.NotFound", $"Member with ID '{id}' was not found."));

        member.UserId = null;
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Member '{MembershipNumber}' user account unlinked.", member.MembershipNumber);
        return Result.Success(true);
    }

    public async Task<Result<MemberEligibilityDto>> ValidateEligibilityAsync(Guid id, CancellationToken ct = default)
    {
        var member = await _context.Members
            .Include(m => m.MembershipType)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<MemberEligibilityDto>(Error.NotFound("Member.NotFound", $"Member with ID '{id}' was not found."));

        var mt = member.MembershipType;
        var maxLoans = mt?.MaxSimultaneousLoans ?? 5;
        var maxFine = mt?.MaxFineThreshold ?? 20.00m;
        var now = DateTime.UtcNow;
        var isExpired = member.MembershipExpiryDate < now;

        var reasons = new List<string>();

        if (!member.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
        {
            reasons.Add($"Member status is '{member.Status}', only 'Active' members are eligible for loans.");
        }

        if (isExpired)
        {
            reasons.Add($"Membership expired on {member.MembershipExpiryDate:yyyy-MM-dd}. Please renew membership.");
        }

        if (member.OutstandingFineBalance > maxFine)
        {
            reasons.Add($"Outstanding fine balance of ${member.OutstandingFineBalance:F2} exceeds permitted threshold of ${maxFine:F2}.");
        }

        if (member.TotalActiveLoans >= maxLoans)
        {
            reasons.Add($"Member has reached maximum simultaneous loan limit ({member.TotalActiveLoans}/{maxLoans}).");
        }

        if (member.OverdueLoansCount > 0)
        {
            reasons.Add($"Member has {member.OverdueLoansCount} overdue loan(s) that must be returned first.");
        }

        return Result.Success(new MemberEligibilityDto
        {
            MemberId = member.Id,
            MembershipNumber = member.MembershipNumber,
            FullName = $"{member.FirstName} {member.LastName}".Trim(),
            Status = member.Status,
            IsEligible = reasons.Count == 0,
            MaxAllowedLoans = maxLoans,
            CurrentActiveLoans = member.TotalActiveLoans,
            OverdueLoansCount = member.OverdueLoansCount,
            OutstandingFineBalance = member.OutstandingFineBalance,
            MaxFineThreshold = maxFine,
            MembershipExpiryDate = member.MembershipExpiryDate,
            IsExpired = isExpired,
            IneligibilityReasons = reasons
        });
    }

    public async Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var member = await _context.Members
            .Include(m => m.LibraryCards)
            .Include(m => m.StatusHistories)
            .Include(m => m.Renewals)
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<bool>(Error.NotFound("Member.NotFound", $"Member with ID '{id}' was not found."));

        if (member.TotalActiveLoans > 0)
            return Result.Failure<bool>(Error.Validation("Member.HasActiveLoans", $"Cannot delete member with {member.TotalActiveLoans} active loans."));

        if (member.OutstandingFineBalance > 0)
            return Result.Failure<bool>(Error.Validation("Member.HasOutstandingFines", $"Cannot delete member with outstanding fine balance of ${member.OutstandingFineBalance:F2}."));

        member.IsDeleted = true;
        member.DeletedAtUtc = DateTime.UtcNow;
        member.DeletedBy = _currentUser.Username ?? _currentUser.UserId?.ToString() ?? "System";

        foreach (var card in member.LibraryCards)
        {
            card.IsDeleted = true;
            card.DeletedAtUtc = DateTime.UtcNow;
            card.DeletedBy = member.DeletedBy;
        }

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Member '{MembershipNumber}' soft-deleted.", member.MembershipNumber);

        return Result.Success(true);
    }

    private static MemberDetailDto MapToDetailDto(Member m)
    {
        return new MemberDetailDto
        {
            Id = m.Id,
            TenantId = m.TenantId,
            UserId = m.UserId,
            UserEmail = m.User?.Email,
            UserUsername = m.User?.Username,
            InstitutionId = m.InstitutionId,
            InstitutionName = m.Institution?.Name,
            BranchId = m.BranchId,
            BranchName = m.Branch?.Name,
            MembershipTypeId = m.MembershipTypeId,
            MembershipTypeName = m.MembershipType?.Name ?? string.Empty,
            MembershipTypeCode = m.MembershipType?.Code ?? string.Empty,
            MembershipNumber = m.MembershipNumber,
            FirstName = m.FirstName,
            LastName = m.LastName,
            Email = m.Email,
            PhoneNumber = m.PhoneNumber,
            Address = m.Address,
            DateOfBirth = m.DateOfBirth,
            MemberCategory = m.MemberCategory,
            Status = m.Status,
            MembershipStartDate = m.MembershipStartDate,
            MembershipExpiryDate = m.MembershipExpiryDate,
            TotalActiveLoans = m.TotalActiveLoans,
            OverdueLoansCount = m.OverdueLoansCount,
            OutstandingFineBalance = m.OutstandingFineBalance,
            Notes = m.Notes,
            PrimaryCardBarcode = m.LibraryCards.Where(c => c.IsPrimary && c.Status == "Active").Select(c => c.Barcode).FirstOrDefault(),
            CreatedAtUtc = m.CreatedAtUtc,
            LastModifiedAtUtc = m.LastModifiedAtUtc,
            RowVersion = m.RowVersion,
            LibraryCards = m.LibraryCards.Where(c => !c.IsDeleted).OrderByDescending(c => c.CreatedAtUtc).Select(c => new LibraryCardDto
            {
                Id = c.Id,
                TenantId = c.TenantId,
                MemberId = c.MemberId,
                MemberName = $"{m.FirstName} {m.LastName}".Trim(),
                CardNumber = c.CardNumber,
                Barcode = c.Barcode,
                IssueDate = c.IssueDate,
                ExpiryDate = c.ExpiryDate,
                Status = c.Status,
                IsPrimary = c.IsPrimary,
                Notes = c.Notes,
                CreatedAtUtc = c.CreatedAtUtc
            }).ToList(),
            StatusHistories = m.StatusHistories.Where(sh => !sh.IsDeleted).OrderByDescending(sh => sh.ChangedAtUtc).Select(sh => new MemberStatusHistoryDto
            {
                Id = sh.Id,
                MemberId = sh.MemberId,
                PreviousStatus = sh.PreviousStatus,
                NewStatus = sh.NewStatus,
                Reason = sh.Reason,
                ChangedAtUtc = sh.ChangedAtUtc,
                ChangedBy = sh.ChangedBy
            }).ToList(),
            Renewals = m.Renewals.Where(r => !r.IsDeleted).OrderByDescending(r => r.RenewalDate).Select(r => new MembershipRenewalDto
            {
                Id = r.Id,
                TenantId = r.TenantId,
                MemberId = r.MemberId,
                MemberName = $"{m.FirstName} {m.LastName}".Trim(),
                MembershipTypeId = r.MembershipTypeId,
                MembershipTypeName = r.MembershipType?.Name ?? string.Empty,
                PreviousExpiryDate = r.PreviousExpiryDate,
                NewExpiryDate = r.NewExpiryDate,
                RenewalDate = r.RenewalDate,
                FeePaid = r.FeePaid,
                PaymentReference = r.PaymentReference,
                ProcessedBy = r.ProcessedBy,
                Notes = r.Notes,
                CreatedAtUtc = r.CreatedAtUtc
            }).ToList()
        };
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email.Trim();
        }
        catch
        {
            return false;
        }
    }
}
