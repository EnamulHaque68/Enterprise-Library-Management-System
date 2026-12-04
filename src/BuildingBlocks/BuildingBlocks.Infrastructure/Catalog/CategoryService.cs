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

public class CategoryService : ICategoryService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<CategoryService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<PagedList<CategoryDto>>> GetCategoriesAsync(CategoryFilterRequest request, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Categories
            .AsNoTracking()
            .Include(c => c.ParentCategory)
            .Include(c => c.SubCategories)
            .Include(c => c.Books)
            .Where(c => !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(search) ||
                c.Code.ToLower().Contains(search) ||
                (c.Description != null && c.Description.ToLower().Contains(search)));
        }

        if (request.ParentCategoryId.HasValue)
        {
            query = query.Where(c => c.ParentCategoryId == request.ParentCategoryId.Value);
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(c => c.IsActive == request.IsActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                TenantId = c.TenantId,
                Name = c.Name,
                Code = c.Code,
                ParentCategoryId = c.ParentCategoryId,
                ParentCategoryName = c.ParentCategory != null ? c.ParentCategory.Name : null,
                Description = c.Description,
                IsActive = c.IsActive,
                SubCategoryCount = c.SubCategories.Count(sc => !sc.IsDeleted),
                BookCount = c.Books.Count(b => !b.IsDeleted),
                CreatedAtUtc = c.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return Result.Success(new PagedList<CategoryDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<CategoryDto>> GetCategoryByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _dbContext.Categories
            .AsNoTracking()
            .Include(c => c.ParentCategory)
            .Include(c => c.SubCategories)
            .Include(c => c.Books)
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);

        if (category == null)
        {
            return Result.Failure<CategoryDto>(Error.NotFound("Category.NotFound", $"Category with ID '{id}' was not found."));
        }

        return Result.Success(new CategoryDto
        {
            Id = category.Id,
            TenantId = category.TenantId,
            Name = category.Name,
            Code = category.Code,
            ParentCategoryId = category.ParentCategoryId,
            ParentCategoryName = category.ParentCategory != null ? category.ParentCategory.Name : null,
            Description = category.Description,
            IsActive = category.IsActive,
            SubCategoryCount = category.SubCategories.Count(sc => !sc.IsDeleted),
            BookCount = category.Books.Count(b => !b.IsDeleted),
            CreatedAtUtc = category.CreatedAtUtc
        });
    }

    public async Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<CategoryDto>(Error.Validation("Category.NameRequired", "Category name is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result.Failure<CategoryDto>(Error.Validation("Category.CodeRequired", "Category code is required."));
        }

        var trimmedCode = request.Code.Trim();
        var codeExists = await _dbContext.Categories
            .AnyAsync(c => c.Code.ToLower() == trimmedCode.ToLower() && !c.IsDeleted, cancellationToken);

        if (codeExists)
        {
            return Result.Failure<CategoryDto>(Error.Conflict("Category.DuplicateCode", $"Category code '{trimmedCode}' already exists in this tenant."));
        }

        if (request.ParentCategoryId.HasValue)
        {
            var parentExists = await _dbContext.Categories
                .AnyAsync(c => c.Id == request.ParentCategoryId.Value && !c.IsDeleted, cancellationToken);
            if (!parentExists)
            {
                return Result.Failure<CategoryDto>(Error.NotFound("Category.ParentNotFound", $"Parent category with ID '{request.ParentCategoryId.Value}' does not exist."));
            }
        }

        var tenantId = _tenantContext.TenantId ?? Guid.Empty;
        var category = new Category(tenantId)
        {
            Name = request.Name.Trim(),
            Code = trimmedCode,
            ParentCategoryId = request.ParentCategoryId,
            Description = request.Description?.Trim(),
            IsActive = true
        };

        await _dbContext.Categories.AddAsync(category, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Category '{Name}' ({Code}) created in tenant {TenantId}.", category.Name, category.Code, tenantId);

        return await GetCategoryByIdAsync(category.Id, cancellationToken);
    }

    public async Task<Result<CategoryDto>> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);
        if (category == null)
        {
            return Result.Failure<CategoryDto>(Error.NotFound("Category.NotFound", $"Category with ID '{id}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<CategoryDto>(Error.Validation("Category.NameRequired", "Category name is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result.Failure<CategoryDto>(Error.Validation("Category.CodeRequired", "Category code is required."));
        }

        var trimmedCode = request.Code.Trim();
        if (!string.Equals(category.Code, trimmedCode, StringComparison.OrdinalIgnoreCase))
        {
            var codeExists = await _dbContext.Categories
                .AnyAsync(c => c.Id != id && c.Code.ToLower() == trimmedCode.ToLower() && !c.IsDeleted, cancellationToken);
            if (codeExists)
            {
                return Result.Failure<CategoryDto>(Error.Conflict("Category.DuplicateCode", $"Category code '{trimmedCode}' already exists."));
            }
        }

        // Circular hierarchy check
        if (request.ParentCategoryId.HasValue)
        {
            if (request.ParentCategoryId.Value == id)
            {
                return Result.Failure<CategoryDto>(Error.Validation("Category.CircularHierarchy", "A category cannot be its own parent."));
            }

            var currentParentId = request.ParentCategoryId;
            var visited = new HashSet<Guid> { id };

            while (currentParentId.HasValue)
            {
                if (visited.Contains(currentParentId.Value))
                {
                    return Result.Failure<CategoryDto>(Error.Validation("Category.CircularHierarchy", "Circular parent-child relationship detected."));
                }
                visited.Add(currentParentId.Value);

                var ancestor = await _dbContext.Categories
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == currentParentId.Value && !c.IsDeleted, cancellationToken);

                if (ancestor == null)
                {
                    return Result.Failure<CategoryDto>(Error.NotFound("Category.ParentNotFound", $"Parent category '{request.ParentCategoryId.Value}' does not exist."));
                }

                currentParentId = ancestor.ParentCategoryId;
            }
        }

        category.Name = request.Name.Trim();
        category.Code = trimmedCode;
        category.ParentCategoryId = request.ParentCategoryId;
        category.Description = request.Description?.Trim();
        category.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Category '{Name}' ({Code}) updated.", category.Name, category.Code);

        return await GetCategoryByIdAsync(category.Id, cancellationToken);
    }

    public async Task<Result<bool>> DeleteCategoryAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _dbContext.Categories
            .Include(c => c.SubCategories)
            .Include(c => c.Books)
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);

        if (category == null)
        {
            return Result.Failure<bool>(Error.NotFound("Category.NotFound", $"Category with ID '{id}' was not found."));
        }

        if (category.SubCategories.Any(sc => !sc.IsDeleted))
        {
            return Result.Failure<bool>(Error.Conflict("Category.HasSubcategories", "Cannot delete category with active subcategories."));
        }

        if (category.Books.Any(b => !b.IsDeleted))
        {
            return Result.Failure<bool>(Error.Conflict("Category.HasBooks", "Cannot delete category associated with existing books."));
        }

        category.IsDeleted = true;
        category.DeletedAtUtc = DateTime.UtcNow;
        category.DeletedBy = _currentUser.UserId?.ToString();
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Category '{CategoryId}' soft-deleted.", id);
        return Result.Success(true);
    }
}
