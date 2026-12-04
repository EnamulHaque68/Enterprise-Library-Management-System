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

public class ClassificationService : IClassificationService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<ClassificationService> _logger;

    public ClassificationService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<ClassificationService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<PagedList<ClassificationDto>>> GetClassificationsAsync(ClassificationFilterRequest request, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Classifications
            .AsNoTracking()
            .Include(c => c.ParentClassification)
            .Include(c => c.SubClassifications)
            .Include(c => c.Books)
            .Where(c => !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(c =>
                c.Code.ToLower().Contains(search) ||
                c.Name.ToLower().Contains(search) ||
                (c.Description != null && c.Description.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(request.System))
        {
            query = query.Where(c => c.System == request.System.Trim().ToUpperInvariant());
        }

        if (request.ParentClassificationId.HasValue)
        {
            query = query.Where(c => c.ParentClassificationId == request.ParentClassificationId.Value);
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(c => c.IsActive == request.IsActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.Code)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new ClassificationDto
            {
                Id = c.Id,
                TenantId = c.TenantId,
                System = c.System,
                Code = c.Code,
                Name = c.Name,
                Description = c.Description,
                ParentClassificationId = c.ParentClassificationId,
                ParentClassificationCode = c.ParentClassification != null ? c.ParentClassification.Code : null,
                IsActive = c.IsActive,
                BookCount = c.Books.Count(b => !b.IsDeleted),
                CreatedAtUtc = c.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return Result.Success(new PagedList<ClassificationDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<ClassificationDto>> GetClassificationByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var classification = await _dbContext.Classifications
            .AsNoTracking()
            .Include(c => c.ParentClassification)
            .Include(c => c.SubClassifications)
            .Include(c => c.Books)
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);

        if (classification == null)
        {
            return Result.Failure<ClassificationDto>(Error.NotFound("Classification.NotFound", $"Classification with ID '{id}' was not found."));
        }

        return Result.Success(new ClassificationDto
        {
            Id = classification.Id,
            TenantId = classification.TenantId,
            System = classification.System,
            Code = classification.Code,
            Name = classification.Name,
            Description = classification.Description,
            ParentClassificationId = classification.ParentClassificationId,
            ParentClassificationCode = classification.ParentClassification != null ? classification.ParentClassification.Code : null,
            IsActive = classification.IsActive,
            BookCount = classification.Books.Count(b => !b.IsDeleted),
            CreatedAtUtc = classification.CreatedAtUtc
        });
    }

    public async Task<Result<ClassificationDto>> CreateClassificationAsync(CreateClassificationRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result.Failure<ClassificationDto>(Error.Validation("Classification.CodeRequired", "Classification code is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<ClassificationDto>(Error.Validation("Classification.NameRequired", "Classification name is required."));
        }

        var system = string.IsNullOrWhiteSpace(request.System) ? "DDC" : request.System.Trim().ToUpperInvariant();
        var code = request.Code.Trim();

        var exists = await _dbContext.Classifications
            .AnyAsync(c => c.System == system && c.Code == code && !c.IsDeleted, cancellationToken);

        if (exists)
        {
            return Result.Failure<ClassificationDto>(Error.Conflict("Classification.Duplicate", $"Classification with code '{code}' in system '{system}' already exists in this tenant."));
        }

        if (request.ParentClassificationId.HasValue)
        {
            var parentExists = await _dbContext.Classifications
                .AnyAsync(c => c.Id == request.ParentClassificationId.Value && !c.IsDeleted, cancellationToken);
            if (!parentExists)
            {
                return Result.Failure<ClassificationDto>(Error.NotFound("Classification.ParentNotFound", $"Parent classification with ID '{request.ParentClassificationId.Value}' does not exist."));
            }
        }

        var tenantId = _tenantContext.TenantId ?? Guid.Empty;
        var classification = new Classification(tenantId)
        {
            System = system,
            Code = code,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            ParentClassificationId = request.ParentClassificationId,
            IsActive = true
        };

        await _dbContext.Classifications.AddAsync(classification, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Classification '{System} {Code}' created in tenant {TenantId}.", system, code, tenantId);

        return await GetClassificationByIdAsync(classification.Id, cancellationToken);
    }

    public async Task<Result<ClassificationDto>> UpdateClassificationAsync(Guid id, UpdateClassificationRequest request, CancellationToken cancellationToken = default)
    {
        var classification = await _dbContext.Classifications.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);
        if (classification == null)
        {
            return Result.Failure<ClassificationDto>(Error.NotFound("Classification.NotFound", $"Classification with ID '{id}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result.Failure<ClassificationDto>(Error.Validation("Classification.CodeRequired", "Classification code is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<ClassificationDto>(Error.Validation("Classification.NameRequired", "Classification name is required."));
        }

        var system = string.IsNullOrWhiteSpace(request.System) ? "DDC" : request.System.Trim().ToUpperInvariant();
        var code = request.Code.Trim();

        if (classification.System != system || classification.Code != code)
        {
            var exists = await _dbContext.Classifications
                .AnyAsync(c => c.Id != id && c.System == system && c.Code == code && !c.IsDeleted, cancellationToken);
            if (exists)
            {
                return Result.Failure<ClassificationDto>(Error.Conflict("Classification.Duplicate", $"Classification with code '{code}' in system '{system}' already exists."));
            }
        }

        // Circular hierarchy check
        if (request.ParentClassificationId.HasValue)
        {
            if (request.ParentClassificationId.Value == id)
            {
                return Result.Failure<ClassificationDto>(Error.Validation("Classification.CircularHierarchy", "A classification cannot be its own parent."));
            }

            var currentParentId = request.ParentClassificationId;
            var visited = new HashSet<Guid> { id };

            while (currentParentId.HasValue)
            {
                if (visited.Contains(currentParentId.Value))
                {
                    return Result.Failure<ClassificationDto>(Error.Validation("Classification.CircularHierarchy", "Circular parent-child hierarchy detected."));
                }
                visited.Add(currentParentId.Value);

                var ancestor = await _dbContext.Classifications
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == currentParentId.Value && !c.IsDeleted, cancellationToken);

                if (ancestor == null)
                {
                    return Result.Failure<ClassificationDto>(Error.NotFound("Classification.ParentNotFound", $"Parent classification '{request.ParentClassificationId.Value}' does not exist."));
                }

                currentParentId = ancestor.ParentClassificationId;
            }
        }

        classification.System = system;
        classification.Code = code;
        classification.Name = request.Name.Trim();
        classification.Description = request.Description?.Trim();
        classification.ParentClassificationId = request.ParentClassificationId;
        classification.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Classification '{System} {Code}' updated.", system, code);

        return await GetClassificationByIdAsync(classification.Id, cancellationToken);
    }

    public async Task<Result<bool>> DeleteClassificationAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var classification = await _dbContext.Classifications
            .Include(c => c.SubClassifications)
            .Include(c => c.Books)
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);

        if (classification == null)
        {
            return Result.Failure<bool>(Error.NotFound("Classification.NotFound", $"Classification with ID '{id}' was not found."));
        }

        if (classification.SubClassifications.Any(sc => !sc.IsDeleted))
        {
            return Result.Failure<bool>(Error.Conflict("Classification.HasSubclasses", "Cannot delete classification with active sub-classifications."));
        }

        if (classification.Books.Any(b => !b.IsDeleted))
        {
            return Result.Failure<bool>(Error.Conflict("Classification.HasBooks", "Cannot delete classification associated with existing books."));
        }

        classification.IsDeleted = true;
        classification.DeletedAtUtc = DateTime.UtcNow;
        classification.DeletedBy = _currentUser.UserId?.ToString();
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Classification '{ClassificationId}' soft-deleted.", id);
        return Result.Success(true);
    }
}
