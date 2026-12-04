using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Contracts.Events;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Events;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Events;

public class ReadingProgramService : IReadingProgramService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly INotificationService _notificationService;
    private readonly ILogger<ReadingProgramService> _logger;

    private Guid CurrentTenantId => _tenantContext.TenantId ?? Guid.Empty;

    public ReadingProgramService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        INotificationService notificationService,
        ILogger<ReadingProgramService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<Result<PagedList<ReadingProgramDto>>> GetReadingProgramsAsync(
        ReadingProgramFilterRequest request,
        CancellationToken ct = default)
    {
        var query = _dbContext.ReadingPrograms
            .AsNoTracking()
            .Where(p => p.TenantId == CurrentTenantId);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(p =>
                p.Title.ToLower().Contains(term) ||
                (p.Description != null && p.Description.ToLower().Contains(term)) ||
                p.GoalType.ToLower().Contains(term));
        }

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
        {
            query = query.Where(p => p.BranchId == request.BranchId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(p => p.Status == request.Status);
        }

        if (request.ActiveOnly == true)
        {
            var now = DateTime.UtcNow;
            query = query.Where(p => p.Status == "Active" && p.StartDateUtc <= now && p.EndDateUtc >= now);
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(p => p.StartDateUtc)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => MapToDto(p))
            .ToListAsync(ct);

        var branchIds = items.Where(i => i.BranchId.HasValue).Select(i => i.BranchId!.Value).Distinct().ToList();
        var branches = await _dbContext.Branches
            .AsNoTracking()
            .Where(b => branchIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, b => b.Name, ct);

        foreach (var item in items)
        {
            if (item.BranchId.HasValue && branches.TryGetValue(item.BranchId.Value, out var bName))
            {
                item.BranchName = bName;
            }
        }

        return Result.Success(new PagedList<ReadingProgramDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<ReadingProgramDetailDto>> GetReadingProgramByIdAsync(Guid id, CancellationToken ct = default)
    {
        var program = await _dbContext.ReadingPrograms
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == CurrentTenantId, ct);

        if (program == null)
        {
            return Result.Failure<ReadingProgramDetailDto>(
                Error.NotFound("ReadingProgram.NotFound", $"Reading program '{id}' was not found."));
        }

        string? branchName = null;
        if (program.BranchId.HasValue)
        {
            branchName = await _dbContext.Branches
                .Where(b => b.Id == program.BranchId.Value && b.TenantId == CurrentTenantId)
                .Select(b => b.Name)
                .FirstOrDefaultAsync(ct);
        }

        var detail = MapToDetailDto(program, branchName);

        var recentEnrollments = await _dbContext.ReadingProgramEnrollments
            .AsNoTracking()
            .Where(e => e.ReadingProgramId == program.Id && e.TenantId == CurrentTenantId)
            .OrderByDescending(e => e.EnrollmentDateUtc)
            .Take(10)
            .ToListAsync(ct);

        var memberIds = recentEnrollments.Select(e => e.MemberId).Distinct().ToList();
        var members = await _dbContext.Members
            .AsNoTracking()
            .Where(m => memberIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => new { m.FullName, m.MembershipNumber }, ct);

        detail.RecentEnrollments = recentEnrollments.Select(e => new ReadingProgramEnrollmentDto
        {
            Id = e.Id,
            TenantId = e.TenantId,
            ReadingProgramId = e.ReadingProgramId,
            ProgramTitle = program.Title,
            GoalType = program.GoalType,
            MemberId = e.MemberId,
            MemberName = members.TryGetValue(e.MemberId, out var mem) ? mem.FullName : "Unknown",
            MembershipNumber = mem?.MembershipNumber ?? string.Empty,
            EnrollmentDateUtc = e.EnrollmentDateUtc,
            Status = e.Status,
            CurrentProgress = e.CurrentProgress,
            TargetGoal = e.TargetGoal,
            ProgressPercentage = e.ProgressPercentage,
            CompletedAtUtc = e.CompletedAtUtc
        }).ToList();

        return Result.Success(detail);
    }

    public async Task<Result<ReadingProgramDetailDto>> CreateReadingProgramAsync(
        CreateReadingProgramRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result.Failure<ReadingProgramDetailDto>(
                Error.Validation("ReadingProgram.InvalidTitle", "Reading program title is required."));
        }

        if (request.EndDateUtc <= request.StartDateUtc)
        {
            return Result.Failure<ReadingProgramDetailDto>(
                Error.Validation("ReadingProgram.InvalidDates", "Program end date must be after the start date."));
        }

        if (request.TargetGoal < 1)
        {
            return Result.Failure<ReadingProgramDetailDto>(
                Error.Validation("ReadingProgram.InvalidGoal", "Target goal must be at least 1."));
        }

        var program = new ReadingProgram(Guid.NewGuid(), CurrentTenantId)
        {
            BranchId = request.BranchId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            GoalType = string.IsNullOrWhiteSpace(request.GoalType) ? "BooksCount" : request.GoalType.Trim(),
            TargetGoal = request.TargetGoal,
            StartDateUtc = request.StartDateUtc,
            EndDateUtc = request.EndDateUtc,
            Status = "Draft",
            EnrolledMembersCount = 0,
            CompletedMembersCount = 0,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.ReadingPrograms.Add(program);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Reading program '{Title}' ({Id}) created in Draft state.", program.Title, program.Id);

        return await GetReadingProgramByIdAsync(program.Id, ct);
    }

    public async Task<Result<ReadingProgramDetailDto>> UpdateReadingProgramAsync(
        Guid id,
        UpdateReadingProgramRequest request,
        CancellationToken ct = default)
    {
        var program = await _dbContext.ReadingPrograms
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == CurrentTenantId, ct);

        if (program == null)
        {
            return Result.Failure<ReadingProgramDetailDto>(
                Error.NotFound("ReadingProgram.NotFound", $"Reading program '{id}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result.Failure<ReadingProgramDetailDto>(
                Error.Validation("ReadingProgram.InvalidTitle", "Reading program title is required."));
        }

        if (request.EndDateUtc <= request.StartDateUtc)
        {
            return Result.Failure<ReadingProgramDetailDto>(
                Error.Validation("ReadingProgram.InvalidDates", "Program end date must be after the start date."));
        }

        program.BranchId = request.BranchId;
        program.Title = request.Title.Trim();
        program.Description = request.Description?.Trim();
        program.GoalType = string.IsNullOrWhiteSpace(request.GoalType) ? "BooksCount" : request.GoalType.Trim();
        program.TargetGoal = request.TargetGoal < 1 ? 1 : request.TargetGoal;
        program.StartDateUtc = request.StartDateUtc;
        program.EndDateUtc = request.EndDateUtc;
        program.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Reading program '{Title}' ({Id}) updated.", program.Title, program.Id);

        return await GetReadingProgramByIdAsync(program.Id, ct);
    }

    public async Task<Result<bool>> DeleteReadingProgramAsync(Guid id, CancellationToken ct = default)
    {
        var program = await _dbContext.ReadingPrograms
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == CurrentTenantId, ct);

        if (program == null)
        {
            return Result.Failure<bool>(
                Error.NotFound("ReadingProgram.NotFound", $"Reading program '{id}' was not found."));
        }

        _dbContext.ReadingPrograms.Remove(program);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Reading program ({Id}) deleted.", id);
        return Result.Success(true);
    }

    public async Task<Result<ReadingProgramDetailDto>> ActivateReadingProgramAsync(Guid id, CancellationToken ct = default)
    {
        var program = await _dbContext.ReadingPrograms
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == CurrentTenantId, ct);

        if (program == null)
        {
            return Result.Failure<ReadingProgramDetailDto>(
                Error.NotFound("ReadingProgram.NotFound", $"Reading program '{id}' was not found."));
        }

        program.Status = "Active";
        program.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Reading program '{Title}' ({Id}) activated.", program.Title, program.Id);

        return await GetReadingProgramByIdAsync(program.Id, ct);
    }

    public async Task<Result<ReadingProgramDetailDto>> CloseReadingProgramAsync(Guid id, CancellationToken ct = default)
    {
        var program = await _dbContext.ReadingPrograms
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == CurrentTenantId, ct);

        if (program == null)
        {
            return Result.Failure<ReadingProgramDetailDto>(
                Error.NotFound("ReadingProgram.NotFound", $"Reading program '{id}' was not found."));
        }

        program.Status = "Completed";
        program.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return await GetReadingProgramByIdAsync(program.Id, ct);
    }

    public async Task<Result<ReadingProgramEnrollmentDto>> EnrollMemberAsync(
        Guid programId,
        EnrollInReadingProgramRequest request,
        CancellationToken ct = default)
    {
        var program = await _dbContext.ReadingPrograms
            .FirstOrDefaultAsync(p => p.Id == programId && p.TenantId == CurrentTenantId, ct);

        if (program == null)
        {
            return Result.Failure<ReadingProgramEnrollmentDto>(
                Error.NotFound("ReadingProgram.NotFound", $"Reading program '{programId}' was not found."));
        }

        if (program.Status != "Active")
        {
            return Result.Failure<ReadingProgramEnrollmentDto>(
                Error.Validation("ReadingProgram.NotActive", "This reading program is not currently active for enrollment."));
        }

        // Resolve member
        var targetMemberId = request.MemberId;
        if (!targetMemberId.HasValue || targetMemberId.Value == Guid.Empty)
        {
            if (_currentUser.UserId.HasValue)
            {
                var resolved = await _dbContext.Members
                    .Where(m => m.TenantId == CurrentTenantId &&
                               (m.UserId == _currentUser.UserId.Value || (!string.IsNullOrEmpty(_currentUser.Email) && m.Email == _currentUser.Email)))
                    .Select(m => m.Id)
                    .FirstOrDefaultAsync(ct);

                if (resolved != Guid.Empty)
                {
                    targetMemberId = resolved;
                }
            }
        }

        if (!targetMemberId.HasValue || targetMemberId.Value == Guid.Empty)
        {
            return Result.Failure<ReadingProgramEnrollmentDto>(
                Error.Validation("ReadingProgram.MemberRequired", "A valid library member record is required to enroll."));
        }

        var member = await _dbContext.Members
            .FirstOrDefaultAsync(m => m.Id == targetMemberId.Value && m.TenantId == CurrentTenantId, ct);

        if (member == null)
        {
            return Result.Failure<ReadingProgramEnrollmentDto>(
                Error.NotFound("Member.NotFound", "Member not found."));
        }

        // Duplicate enrollment check
        var existingEnrollment = await _dbContext.ReadingProgramEnrollments
            .FirstOrDefaultAsync(e => e.ReadingProgramId == program.Id &&
                                      e.MemberId == member.Id &&
                                      e.TenantId == CurrentTenantId &&
                                      e.Status == "Active", ct);

        if (existingEnrollment != null)
        {
            return Result.Failure<ReadingProgramEnrollmentDto>(
                Error.Conflict("ReadingProgram.AlreadyEnrolled", "You are already actively enrolled in this reading program."));
        }

        var enrollment = new ReadingProgramEnrollment(Guid.NewGuid(), CurrentTenantId)
        {
            ReadingProgramId = program.Id,
            MemberId = member.Id,
            EnrollmentDateUtc = DateTime.UtcNow,
            Status = "Active",
            CurrentProgress = 0,
            TargetGoal = program.TargetGoal
        };

        program.EnrolledMembersCount++;
        _dbContext.ReadingProgramEnrollments.Add(enrollment);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Member {MemberName} ({MemberId}) enrolled in reading program '{Title}' ({ProgramId}).",
            member.FullName, member.Id, program.Title, program.Id);

        // Send in-app notification
        try
        {
            await _notificationService.CreateNotificationAsync(new CreateNotificationRequest
            {
                UserId = member.UserId,
                MemberId = member.Id,
                Type = "ReadingProgram",
                Channel = "InApp",
                Subject = $"Enrolled in {program.Title}",
                Body = $"Welcome to '{program.Title}'! Your goal is {program.TargetGoal} {program.GoalType}. Track your progress anytime in the patron portal.",
                ReferenceId = enrollment.Id.ToString(),
                NavigationUrl = "/member/reading-programs"
            }, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send notification for reading program enrollment {EnrollId}.", enrollment.Id);
        }

        return Result.Success(new ReadingProgramEnrollmentDto
        {
            Id = enrollment.Id,
            TenantId = enrollment.TenantId,
            ReadingProgramId = program.Id,
            ProgramTitle = program.Title,
            GoalType = program.GoalType,
            MemberId = member.Id,
            MemberName = member.FullName,
            MembershipNumber = member.MembershipNumber,
            EnrollmentDateUtc = enrollment.EnrollmentDateUtc,
            Status = enrollment.Status,
            CurrentProgress = enrollment.CurrentProgress,
            TargetGoal = enrollment.TargetGoal,
            ProgressPercentage = enrollment.ProgressPercentage
        });
    }

    public async Task<Result<ReadingProgressLogDto>> LogProgressAsync(
        LogReadingProgressRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.BookTitle))
        {
            return Result.Failure<ReadingProgressLogDto>(
                Error.Validation("ReadingLog.InvalidTitle", "Book title is required for reading progress."));
        }

        if (request.ProgressUnits < 1)
        {
            return Result.Failure<ReadingProgressLogDto>(
                Error.Validation("ReadingLog.InvalidUnits", "Progress units must be at least 1."));
        }

        ReadingProgramEnrollment? enrollment = null;

        if (request.ReadingProgramEnrollmentId.HasValue && request.ReadingProgramEnrollmentId.Value != Guid.Empty)
        {
            enrollment = await _dbContext.ReadingProgramEnrollments
                .Include(e => e.ReadingProgram)
                .FirstOrDefaultAsync(e => e.Id == request.ReadingProgramEnrollmentId.Value && e.TenantId == CurrentTenantId, ct);
        }
        else if (request.ReadingProgramId.HasValue && request.ReadingProgramId.Value != Guid.Empty)
        {
            var targetMemberId = request.MemberId;
            if (!targetMemberId.HasValue || targetMemberId.Value == Guid.Empty)
            {
                if (_currentUser.UserId.HasValue)
                {
                    targetMemberId = await _dbContext.Members
                        .Where(m => m.TenantId == CurrentTenantId &&
                                   (m.UserId == _currentUser.UserId.Value || (!string.IsNullOrEmpty(_currentUser.Email) && m.Email == _currentUser.Email)))
                        .Select(m => m.Id)
                        .FirstOrDefaultAsync(ct);
                }
            }

            if (targetMemberId.HasValue && targetMemberId.Value != Guid.Empty)
            {
                enrollment = await _dbContext.ReadingProgramEnrollments
                    .Include(e => e.ReadingProgram)
                    .FirstOrDefaultAsync(e => e.ReadingProgramId == request.ReadingProgramId.Value &&
                                              e.MemberId == targetMemberId.Value &&
                                              e.Status == "Active" &&
                                              e.TenantId == CurrentTenantId, ct);
            }
        }

        var memberId = enrollment?.MemberId ?? request.MemberId;
        if (!memberId.HasValue || memberId.Value == Guid.Empty)
        {
            if (_currentUser.UserId.HasValue)
            {
                memberId = await _dbContext.Members
                    .Where(m => m.TenantId == CurrentTenantId &&
                               (m.UserId == _currentUser.UserId.Value || (!string.IsNullOrEmpty(_currentUser.Email) && m.Email == _currentUser.Email)))
                    .Select(m => m.Id)
                    .FirstOrDefaultAsync(ct);
            }
        }

        if (!memberId.HasValue || memberId.Value == Guid.Empty)
        {
            return Result.Failure<ReadingProgressLogDto>(
                Error.Validation("ReadingLog.MemberRequired", "A valid member is required to log reading progress."));
        }

        var log = new ReadingProgressLog(Guid.NewGuid(), CurrentTenantId)
        {
            ReadingProgramEnrollmentId = enrollment?.Id,
            ReadingProgramId = enrollment?.ReadingProgramId ?? request.ReadingProgramId,
            MemberId = memberId.Value,
            BookId = request.BookId,
            BookTitle = request.BookTitle.Trim(),
            AuthorName = request.AuthorName?.Trim(),
            LogDateUtc = DateTime.UtcNow,
            ProgressUnits = request.ProgressUnits,
            Notes = request.Notes?.Trim()
        };

        _dbContext.ReadingProgressLogs.Add(log);

        if (enrollment != null)
        {
            enrollment.CurrentProgress += request.ProgressUnits;
            if (enrollment.CurrentProgress >= enrollment.TargetGoal && enrollment.Status != "Completed")
            {
                enrollment.Status = "Completed";
                enrollment.CompletedAtUtc = DateTime.UtcNow;
                if (enrollment.ReadingProgram != null)
                {
                    enrollment.ReadingProgram.CompletedMembersCount++;
                }

                _logger.LogInformation("Member {MemberId} completed reading program {ProgramId}!", enrollment.MemberId, enrollment.ReadingProgramId);
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Reading progress logged for member {MemberId}: '{BookTitle}' ({Units} units).",
            memberId.Value, log.BookTitle, log.ProgressUnits);

        return Result.Success(new ReadingProgressLogDto
        {
            Id = log.Id,
            TenantId = log.TenantId,
            ReadingProgramEnrollmentId = log.ReadingProgramEnrollmentId,
            ReadingProgramId = log.ReadingProgramId,
            MemberId = log.MemberId,
            BookId = log.BookId,
            BookTitle = log.BookTitle,
            AuthorName = log.AuthorName,
            LogDateUtc = log.LogDateUtc,
            ProgressUnits = log.ProgressUnits,
            Notes = log.Notes
        });
    }

    public async Task<Result<List<ReadingProgramEnrollmentDto>>> GetMemberEnrollmentsAsync(
        Guid memberId,
        CancellationToken ct = default)
    {
        var enrollments = await _dbContext.ReadingProgramEnrollments
            .AsNoTracking()
            .Include(e => e.ReadingProgram)
            .Include(e => e.ProgressLogs)
            .Where(e => e.MemberId == memberId && e.TenantId == CurrentTenantId)
            .OrderByDescending(e => e.EnrollmentDateUtc)
            .ToListAsync(ct);

        var member = await _dbContext.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == memberId && m.TenantId == CurrentTenantId, ct);

        var dtos = enrollments.Select(e => new ReadingProgramEnrollmentDto
        {
            Id = e.Id,
            TenantId = e.TenantId,
            ReadingProgramId = e.ReadingProgramId,
            ProgramTitle = e.ReadingProgram?.Title ?? "Reading Program",
            GoalType = e.ReadingProgram?.GoalType ?? "BooksCount",
            MemberId = e.MemberId,
            MemberName = member?.FullName ?? "Member",
            MembershipNumber = member?.MembershipNumber ?? string.Empty,
            EnrollmentDateUtc = e.EnrollmentDateUtc,
            Status = e.Status,
            CurrentProgress = e.CurrentProgress,
            TargetGoal = e.TargetGoal,
            ProgressPercentage = e.ProgressPercentage,
            CompletedAtUtc = e.CompletedAtUtc,
            ProgressLogs = e.ProgressLogs
                .OrderByDescending(l => l.LogDateUtc)
                .Select(l => new ReadingProgressLogDto
                {
                    Id = l.Id,
                    TenantId = l.TenantId,
                    ReadingProgramEnrollmentId = l.ReadingProgramEnrollmentId,
                    ReadingProgramId = l.ReadingProgramId,
                    MemberId = l.MemberId,
                    BookId = l.BookId,
                    BookTitle = l.BookTitle,
                    AuthorName = l.AuthorName,
                    LogDateUtc = l.LogDateUtc,
                    ProgressUnits = l.ProgressUnits,
                    Notes = l.Notes
                }).ToList()
        }).ToList();

        return Result.Success(dtos);
    }

    public async Task<Result<ReadingProgramEnrollmentDto>> GetEnrollmentDetailsAsync(
        Guid enrollmentId,
        CancellationToken ct = default)
    {
        var e = await _dbContext.ReadingProgramEnrollments
            .AsNoTracking()
            .Include(e => e.ReadingProgram)
            .Include(e => e.ProgressLogs)
            .FirstOrDefaultAsync(e => e.Id == enrollmentId && e.TenantId == CurrentTenantId, ct);

        if (e == null)
        {
            return Result.Failure<ReadingProgramEnrollmentDto>(
                Error.NotFound("Enrollment.NotFound", $"Enrollment '{enrollmentId}' was not found."));
        }

        var member = await _dbContext.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == e.MemberId && m.TenantId == CurrentTenantId, ct);

        var dto = new ReadingProgramEnrollmentDto
        {
            Id = e.Id,
            TenantId = e.TenantId,
            ReadingProgramId = e.ReadingProgramId,
            ProgramTitle = e.ReadingProgram?.Title ?? "Reading Program",
            GoalType = e.ReadingProgram?.GoalType ?? "BooksCount",
            MemberId = e.MemberId,
            MemberName = member?.FullName ?? "Member",
            MembershipNumber = member?.MembershipNumber ?? string.Empty,
            EnrollmentDateUtc = e.EnrollmentDateUtc,
            Status = e.Status,
            CurrentProgress = e.CurrentProgress,
            TargetGoal = e.TargetGoal,
            ProgressPercentage = e.ProgressPercentage,
            CompletedAtUtc = e.CompletedAtUtc,
            ProgressLogs = e.ProgressLogs
                .OrderByDescending(l => l.LogDateUtc)
                .Select(l => new ReadingProgressLogDto
                {
                    Id = l.Id,
                    TenantId = l.TenantId,
                    ReadingProgramEnrollmentId = l.ReadingProgramEnrollmentId,
                    ReadingProgramId = l.ReadingProgramId,
                    MemberId = l.MemberId,
                    BookId = l.BookId,
                    BookTitle = l.BookTitle,
                    AuthorName = l.AuthorName,
                    LogDateUtc = l.LogDateUtc,
                    ProgressUnits = l.ProgressUnits,
                    Notes = l.Notes
                }).ToList()
        };

        return Result.Success(dto);
    }

    public async Task<Result<PagedList<ReadingProgramEnrollmentDto>>> GetProgramEnrollmentsAsync(
        Guid programId,
        int pageNumber = 1,
        int pageSize = 50,
        CancellationToken ct = default)
    {
        var program = await _dbContext.ReadingPrograms
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == programId && p.TenantId == CurrentTenantId, ct);

        if (program == null)
        {
            return Result.Failure<PagedList<ReadingProgramEnrollmentDto>>(
                Error.NotFound("ReadingProgram.NotFound", $"Reading program '{programId}' was not found."));
        }

        var query = _dbContext.ReadingProgramEnrollments
            .AsNoTracking()
            .Where(e => e.ReadingProgramId == programId && e.TenantId == CurrentTenantId);

        var totalCount = await query.CountAsync(ct);

        var paged = await query
            .OrderByDescending(e => e.EnrollmentDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var memberIds = paged.Select(e => e.MemberId).Distinct().ToList();
        var members = await _dbContext.Members
            .AsNoTracking()
            .Where(m => memberIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => new { m.FullName, m.MembershipNumber }, ct);

        var dtos = paged.Select(e => new ReadingProgramEnrollmentDto
        {
            Id = e.Id,
            TenantId = e.TenantId,
            ReadingProgramId = e.ReadingProgramId,
            ProgramTitle = program.Title,
            GoalType = program.GoalType,
            MemberId = e.MemberId,
            MemberName = members.TryGetValue(e.MemberId, out var mem) ? mem.FullName : "Unknown",
            MembershipNumber = mem?.MembershipNumber ?? string.Empty,
            EnrollmentDateUtc = e.EnrollmentDateUtc,
            Status = e.Status,
            CurrentProgress = e.CurrentProgress,
            TargetGoal = e.TargetGoal,
            ProgressPercentage = e.ProgressPercentage,
            CompletedAtUtc = e.CompletedAtUtc
        }).ToList();

        return Result.Success(new PagedList<ReadingProgramEnrollmentDto>(dtos, totalCount, pageNumber, pageSize));
    }

    private static ReadingProgramDto MapToDto(ReadingProgram p)
    {
        return new ReadingProgramDto
        {
            Id = p.Id,
            TenantId = p.TenantId,
            BranchId = p.BranchId,
            Title = p.Title,
            Description = p.Description,
            GoalType = p.GoalType,
            TargetGoal = p.TargetGoal,
            StartDateUtc = p.StartDateUtc,
            EndDateUtc = p.EndDateUtc,
            Status = p.Status,
            IsActive = p.IsActive,
            EnrolledMembersCount = p.EnrolledMembersCount,
            CompletedMembersCount = p.CompletedMembersCount,
            CreatedAtUtc = p.CreatedAtUtc
        };
    }

    private static ReadingProgramDetailDto MapToDetailDto(ReadingProgram p, string? branchName)
    {
        return new ReadingProgramDetailDto
        {
            Id = p.Id,
            TenantId = p.TenantId,
            BranchId = p.BranchId,
            BranchName = branchName,
            Title = p.Title,
            Description = p.Description,
            GoalType = p.GoalType,
            TargetGoal = p.TargetGoal,
            StartDateUtc = p.StartDateUtc,
            EndDateUtc = p.EndDateUtc,
            Status = p.Status,
            IsActive = p.IsActive,
            EnrolledMembersCount = p.EnrolledMembersCount,
            CompletedMembersCount = p.CompletedMembersCount,
            CreatedAtUtc = p.CreatedAtUtc
        };
    }

    public async Task<Result<List<ReadingProgramEnrollmentDto>>> GetMyEnrollmentsAsync(CancellationToken ct = default)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Result.Success(new List<ReadingProgramEnrollmentDto>());
        }

        var memberId = await _dbContext.Members
            .AsNoTracking()
            .Where(m => m.TenantId == CurrentTenantId &&
                        (m.UserId == _currentUser.UserId.Value ||
                         (!string.IsNullOrEmpty(_currentUser.Email) && m.Email == _currentUser.Email)))
            .Select(m => m.Id)
            .FirstOrDefaultAsync(ct);

        if (memberId == Guid.Empty)
        {
            return Result.Success(new List<ReadingProgramEnrollmentDto>());
        }

        return await GetMemberEnrollmentsAsync(memberId, ct);
    }
}
