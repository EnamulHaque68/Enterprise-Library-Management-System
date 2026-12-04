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

public class AuthorService : IAuthorService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<AuthorService> _logger;

    public AuthorService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<AuthorService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<PagedList<AuthorDto>>> GetAuthorsAsync(AuthorFilterRequest request, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Authors
            .AsNoTracking()
            .Include(a => a.BookAuthors)
            .Where(a => !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(a =>
                a.FullName.ToLower().Contains(search) ||
                (a.Nationality != null && a.Nationality.ToLower().Contains(search)) ||
                (a.Biography != null && a.Biography.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(request.Nationality))
        {
            query = query.Where(a => a.Nationality == request.Nationality);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(a => a.Status == request.Status);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(a => a.FullName)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(a => new AuthorDto
            {
                Id = a.Id,
                TenantId = a.TenantId,
                FullName = a.FullName,
                Biography = a.Biography,
                Nationality = a.Nationality,
                BirthYear = a.BirthYear,
                DeathYear = a.DeathYear,
                Website = a.Website,
                Status = a.Status,
                BookCount = a.BookAuthors.Count,
                CreatedAtUtc = a.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return Result.Success(new PagedList<AuthorDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<AuthorDto>> GetAuthorByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var author = await _dbContext.Authors
            .AsNoTracking()
            .Include(a => a.BookAuthors)
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, cancellationToken);

        if (author == null)
        {
            return Result.Failure<AuthorDto>(Error.NotFound("Author.NotFound", $"Author with ID '{id}' was not found."));
        }

        return Result.Success(new AuthorDto
        {
            Id = author.Id,
            TenantId = author.TenantId,
            FullName = author.FullName,
            Biography = author.Biography,
            Nationality = author.Nationality,
            BirthYear = author.BirthYear,
            DeathYear = author.DeathYear,
            Website = author.Website,
            Status = author.Status,
            BookCount = author.BookAuthors.Count,
            CreatedAtUtc = author.CreatedAtUtc
        });
    }

    public async Task<Result<AuthorDto>> CreateAuthorAsync(CreateAuthorRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            return Result.Failure<AuthorDto>(Error.Validation("Author.NameRequired", "Author full name is required."));
        }

        var trimmedName = request.FullName.Trim();
        var exists = await _dbContext.Authors
            .AnyAsync(a => a.FullName.ToLower() == trimmedName.ToLower() && !a.IsDeleted, cancellationToken);

        if (exists)
        {
            return Result.Failure<AuthorDto>(Error.Conflict("Author.Duplicate", $"An author named '{trimmedName}' already exists in this tenant."));
        }

        var tenantId = _tenantContext.TenantId ?? Guid.Empty;
        var author = new Author(tenantId)
        {
            FullName = trimmedName,
            Biography = request.Biography?.Trim(),
            Nationality = request.Nationality?.Trim(),
            BirthYear = request.BirthYear,
            DeathYear = request.DeathYear,
            Website = request.Website?.Trim(),
            Status = "Active"
        };

        await _dbContext.Authors.AddAsync(author, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Author '{FullName}' ({AuthorId}) created in tenant {TenantId}.", author.FullName, author.Id, tenantId);

        return await GetAuthorByIdAsync(author.Id, cancellationToken);
    }

    public async Task<Result<AuthorDto>> UpdateAuthorAsync(Guid id, UpdateAuthorRequest request, CancellationToken cancellationToken = default)
    {
        var author = await _dbContext.Authors.FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, cancellationToken);
        if (author == null)
        {
            return Result.Failure<AuthorDto>(Error.NotFound("Author.NotFound", $"Author with ID '{id}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            return Result.Failure<AuthorDto>(Error.Validation("Author.NameRequired", "Author full name is required."));
        }

        var trimmedName = request.FullName.Trim();
        if (!string.Equals(author.FullName, trimmedName, StringComparison.OrdinalIgnoreCase))
        {
            var exists = await _dbContext.Authors
                .AnyAsync(a => a.Id != id && a.FullName.ToLower() == trimmedName.ToLower() && !a.IsDeleted, cancellationToken);
            if (exists)
            {
                return Result.Failure<AuthorDto>(Error.Conflict("Author.Duplicate", $"Another author named '{trimmedName}' already exists."));
            }
        }

        author.FullName = trimmedName;
        author.Biography = request.Biography?.Trim();
        author.Nationality = request.Nationality?.Trim();
        author.BirthYear = request.BirthYear;
        author.DeathYear = request.DeathYear;
        author.Website = request.Website?.Trim();

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            author.Status = request.Status.Trim();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Author '{FullName}' ({AuthorId}) updated.", author.FullName, author.Id);

        return await GetAuthorByIdAsync(author.Id, cancellationToken);
    }

    public async Task<Result<bool>> DeleteAuthorAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var author = await _dbContext.Authors
            .Include(a => a.BookAuthors)
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, cancellationToken);

        if (author == null)
        {
            return Result.Failure<bool>(Error.NotFound("Author.NotFound", $"Author with ID '{id}' was not found."));
        }

        if (author.BookAuthors.Any())
        {
            return Result.Failure<bool>(Error.Conflict("Author.HasBooks", "Cannot delete author associated with existing books. Remove book associations first."));
        }

        author.IsDeleted = true;
        author.DeletedAtUtc = DateTime.UtcNow;
        author.DeletedBy = _currentUser.UserId?.ToString();
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Author '{AuthorId}' soft-deleted.", id);
        return Result.Success(true);
    }
}
