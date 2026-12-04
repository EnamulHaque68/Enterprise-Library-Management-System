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

public class PublisherService : IPublisherService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<PublisherService> _logger;

    public PublisherService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<PublisherService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<PagedList<PublisherDto>>> GetPublishersAsync(PublisherFilterRequest request, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Publishers
            .AsNoTracking()
            .Include(p => p.Books)
            .Where(p => !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(search) ||
                (p.Code != null && p.Code.ToLower().Contains(search)) ||
                (p.City != null && p.City.ToLower().Contains(search)) ||
                (p.Country != null && p.Country.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(request.Country))
        {
            query = query.Where(p => p.Country == request.Country);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(p => p.Status == request.Status);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new PublisherDto
            {
                Id = p.Id,
                TenantId = p.TenantId,
                Name = p.Name,
                Code = p.Code,
                Address = p.Address,
                City = p.City,
                Country = p.Country,
                ContactEmail = p.ContactEmail,
                PhoneNumber = p.PhoneNumber,
                Website = p.Website,
                Status = p.Status,
                BookCount = p.Books.Count(b => !b.IsDeleted),
                CreatedAtUtc = p.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return Result.Success(new PagedList<PublisherDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<PublisherDto>> GetPublisherByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var publisher = await _dbContext.Publishers
            .AsNoTracking()
            .Include(p => p.Books)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);

        if (publisher == null)
        {
            return Result.Failure<PublisherDto>(Error.NotFound("Publisher.NotFound", $"Publisher with ID '{id}' was not found."));
        }

        return Result.Success(new PublisherDto
        {
            Id = publisher.Id,
            TenantId = publisher.TenantId,
            Name = publisher.Name,
            Code = publisher.Code,
            Address = publisher.Address,
            City = publisher.City,
            Country = publisher.Country,
            ContactEmail = publisher.ContactEmail,
            PhoneNumber = publisher.PhoneNumber,
            Website = publisher.Website,
            Status = publisher.Status,
            BookCount = publisher.Books.Count(b => !b.IsDeleted),
            CreatedAtUtc = publisher.CreatedAtUtc
        });
    }

    public async Task<Result<PublisherDto>> CreatePublisherAsync(CreatePublisherRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<PublisherDto>(Error.Validation("Publisher.NameRequired", "Publisher name is required."));
        }

        var trimmedName = request.Name.Trim();
        var exists = await _dbContext.Publishers
            .AnyAsync(p => p.Name.ToLower() == trimmedName.ToLower() && !p.IsDeleted, cancellationToken);

        if (exists)
        {
            return Result.Failure<PublisherDto>(Error.Conflict("Publisher.Duplicate", $"A publisher named '{trimmedName}' already exists in this tenant."));
        }

        var tenantId = _tenantContext.TenantId ?? Guid.Empty;
        var publisher = new Publisher(tenantId)
        {
            Name = trimmedName,
            Code = request.Code?.Trim(),
            Address = request.Address?.Trim(),
            City = request.City?.Trim(),
            Country = request.Country?.Trim(),
            ContactEmail = request.ContactEmail?.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            Website = request.Website?.Trim(),
            Status = "Active"
        };

        await _dbContext.Publishers.AddAsync(publisher, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Publisher '{Name}' ({PublisherId}) created in tenant {TenantId}.", publisher.Name, publisher.Id, tenantId);

        return await GetPublisherByIdAsync(publisher.Id, cancellationToken);
    }

    public async Task<Result<PublisherDto>> UpdatePublisherAsync(Guid id, UpdatePublisherRequest request, CancellationToken cancellationToken = default)
    {
        var publisher = await _dbContext.Publishers.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);
        if (publisher == null)
        {
            return Result.Failure<PublisherDto>(Error.NotFound("Publisher.NotFound", $"Publisher with ID '{id}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<PublisherDto>(Error.Validation("Publisher.NameRequired", "Publisher name is required."));
        }

        var trimmedName = request.Name.Trim();
        if (!string.Equals(publisher.Name, trimmedName, StringComparison.OrdinalIgnoreCase))
        {
            var exists = await _dbContext.Publishers
                .AnyAsync(p => p.Id != id && p.Name.ToLower() == trimmedName.ToLower() && !p.IsDeleted, cancellationToken);
            if (exists)
            {
                return Result.Failure<PublisherDto>(Error.Conflict("Publisher.Duplicate", $"Another publisher named '{trimmedName}' already exists."));
            }
        }

        publisher.Name = trimmedName;
        publisher.Code = request.Code?.Trim();
        publisher.Address = request.Address?.Trim();
        publisher.City = request.City?.Trim();
        publisher.Country = request.Country?.Trim();
        publisher.ContactEmail = request.ContactEmail?.Trim();
        publisher.PhoneNumber = request.PhoneNumber?.Trim();
        publisher.Website = request.Website?.Trim();

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            publisher.Status = request.Status.Trim();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Publisher '{Name}' ({PublisherId}) updated.", publisher.Name, publisher.Id);

        return await GetPublisherByIdAsync(publisher.Id, cancellationToken);
    }

    public async Task<Result<bool>> DeletePublisherAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var publisher = await _dbContext.Publishers
            .Include(p => p.Books)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);

        if (publisher == null)
        {
            return Result.Failure<bool>(Error.NotFound("Publisher.NotFound", $"Publisher with ID '{id}' was not found."));
        }

        if (publisher.Books.Any(b => !b.IsDeleted))
        {
            return Result.Failure<bool>(Error.Conflict("Publisher.HasBooks", "Cannot delete publisher with associated books. Reassign or delete books first."));
        }

        publisher.IsDeleted = true;
        publisher.DeletedAtUtc = DateTime.UtcNow;
        publisher.DeletedBy = _currentUser.UserId?.ToString();
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Publisher '{PublisherId}' soft-deleted.", id);
        return Result.Success(true);
    }
}
