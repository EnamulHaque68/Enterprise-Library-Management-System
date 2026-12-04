using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Catalog;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Catalog;

public class SubjectService : ISubjectService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<SubjectService> _logger;

    public SubjectService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<SubjectService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<PagedList<SubjectDto>>> GetSubjectsAsync(SubjectFilterRequest request, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Subjects
            .AsNoTracking()
            .Where(s => !s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(s =>
                s.Name.ToLower().Contains(search) ||
                s.Code.ToLower().Contains(search) ||
                (s.Description != null && s.Description.ToLower().Contains(search)));
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(s => s.IsActive == request.IsActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(s => s.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(s => new SubjectDto
            {
                Id = s.Id,
                TenantId = s.TenantId,
                Name = s.Name,
                Code = s.Code,
                Description = s.Description,
                IsActive = s.IsActive,
                CreatedAtUtc = s.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return Result.Success(new PagedList<SubjectDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<SubjectDto>> GetSubjectByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var subject = await _dbContext.Subjects
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, cancellationToken);

        if (subject == null)
        {
            return Result.Failure<SubjectDto>(Error.NotFound("Subject.NotFound", $"Subject with ID '{id}' was not found."));
        }

        return Result.Success(new SubjectDto
        {
            Id = subject.Id,
            TenantId = subject.TenantId,
            Name = subject.Name,
            Code = subject.Code,
            Description = subject.Description,
            IsActive = subject.IsActive,
            CreatedAtUtc = subject.CreatedAtUtc
        });
    }

    public async Task<Result<SubjectDto>> CreateSubjectAsync(CreateSubjectRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<SubjectDto>(Error.Validation("Subject.NameRequired", "Subject name is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result.Failure<SubjectDto>(Error.Validation("Subject.CodeRequired", "Subject code is required."));
        }

        var code = request.Code.Trim();
        var exists = await _dbContext.Subjects
            .AnyAsync(s => s.Code.ToLower() == code.ToLower() && !s.IsDeleted, cancellationToken);

        if (exists)
        {
            return Result.Failure<SubjectDto>(Error.Conflict("Subject.DuplicateCode", $"Subject code '{code}' already exists in this tenant."));
        }

        var tenantId = _tenantContext.TenantId ?? Guid.Empty;
        var subject = new Subject(tenantId)
        {
            Name = request.Name.Trim(),
            Code = code,
            Description = request.Description?.Trim(),
            IsActive = true
        };

        await _dbContext.Subjects.AddAsync(subject, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Subject '{Name}' ({Code}) created in tenant {TenantId}.", subject.Name, subject.Code, tenantId);

        return await GetSubjectByIdAsync(subject.Id, cancellationToken);
    }

    public async Task<Result<SubjectDto>> UpdateSubjectAsync(Guid id, UpdateSubjectRequest request, CancellationToken cancellationToken = default)
    {
        var subject = await _dbContext.Subjects.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, cancellationToken);
        if (subject == null)
        {
            return Result.Failure<SubjectDto>(Error.NotFound("Subject.NotFound", $"Subject with ID '{id}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<SubjectDto>(Error.Validation("Subject.NameRequired", "Subject name is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result.Failure<SubjectDto>(Error.Validation("Subject.CodeRequired", "Subject code is required."));
        }

        var code = request.Code.Trim();
        if (!string.Equals(subject.Code, code, StringComparison.OrdinalIgnoreCase))
        {
            var exists = await _dbContext.Subjects
                .AnyAsync(s => s.Id != id && s.Code.ToLower() == code.ToLower() && !s.IsDeleted, cancellationToken);
            if (exists)
            {
                return Result.Failure<SubjectDto>(Error.Conflict("Subject.DuplicateCode", $"Subject code '{code}' already exists."));
            }
        }

        subject.Name = request.Name.Trim();
        subject.Code = code;
        subject.Description = request.Description?.Trim();
        subject.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Subject '{Name}' ({Code}) updated.", subject.Name, subject.Code);

        return await GetSubjectByIdAsync(subject.Id, cancellationToken);
    }

    public async Task<Result<bool>> DeleteSubjectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var subject = await _dbContext.Subjects.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, cancellationToken);
        if (subject == null)
        {
            return Result.Failure<bool>(Error.NotFound("Subject.NotFound", $"Subject with ID '{id}' was not found."));
        }

        subject.IsDeleted = true;
        subject.DeletedAtUtc = DateTime.UtcNow;
        subject.DeletedBy = _currentUser.UserId?.ToString();
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Subject '{SubjectId}' soft-deleted.", id);
        return Result.Success(true);
    }
}
