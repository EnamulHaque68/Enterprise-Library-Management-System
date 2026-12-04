using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Contracts.Catalog;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Catalog;

public class PublicOpacService : IPublicOpacService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<PublicOpacService> _logger;

    public PublicOpacService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ILogger<PublicOpacService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    public async Task<PublicCatalogHomeDto> GetOpacHomeAsync(CancellationToken ct = default)
    {
        string tenantName = "Library Catalog";
        if (_tenantContext.TenantId.HasValue && _tenantContext.TenantId.Value != Guid.Empty)
        {
            var tenant = await _dbContext.Tenants
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == _tenantContext.TenantId.Value, ct);

            if (tenant != null && !string.IsNullOrWhiteSpace(tenant.Name))
            {
                tenantName = tenant.Name;
            }
        }

        var publishedBooksQuery = _dbContext.Books
            .AsNoTracking()
            .Where(b => b.Status == "Active" && b.IsActive && !b.IsDeleted);

        var totalPublishedBooks = await publishedBooksQuery.CountAsync(ct);

        var totalAvailableCopies = await _dbContext.BookCopies
            .AsNoTracking()
            .Where(c => c.Status == "Available" && c.IsActive && !c.IsDeleted)
            .CountAsync(ct);

        var featuredBooksEntities = await publishedBooksQuery
            .Include(b => b.Publisher)
            .Include(b => b.Category)
            .Include(b => b.Classification)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .Include(b => b.Copies)
            .OrderByDescending(b => b.CreatedAtUtc)
            .Take(8)
            .ToListAsync(ct);

        var featuredBooks = featuredBooksEntities.Select(MapToPublicBookSummary).ToList();

        var recentArrivalsEntities = await publishedBooksQuery
            .Include(b => b.Publisher)
            .Include(b => b.Category)
            .Include(b => b.Classification)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .Include(b => b.Copies)
            .OrderByDescending(b => b.CreatedAtUtc)
            .Take(8)
            .ToListAsync(ct);

        var recentArrivals = recentArrivalsEntities.Select(MapToPublicBookSummary).ToList();

        var popularCategories = await _dbContext.Categories
            .AsNoTracking()
            .Where(c => c.IsActive && !c.IsDeleted)
            .Select(c => new PublicCategorySummaryDto
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                Description = c.Description,
                BookCount = c.Books.Count(b => b.Status == "Active" && b.IsActive && !b.IsDeleted)
            })
            .OrderByDescending(c => c.BookCount)
            .Take(6)
            .ToListAsync(ct);

        var libraries = await _dbContext.Libraries
            .AsNoTracking()
            .Where(l => l.Status == "Active" && l.IsActive && !l.IsDeleted)
            .Include(l => l.Branches.Where(br => br.Status == "Active" && br.IsActive && !br.IsDeleted))
                .ThenInclude(br => br.OperatingHours)
            .Select(l => new PublicLibrarySummaryDto
            {
                Id = l.Id,
                Name = l.Name,
                Type = l.Type,
                Address = l.Address,
                Branches = l.Branches.Select(br => new PublicBranchSummaryDto
                {
                    Id = br.Id,
                    Name = br.Name,
                    Address = br.Address,
                    PhoneNumber = br.PhoneNumber,
                    Email = br.Email,
                    OperatingHours = br.OperatingHours
                        .OrderBy(oh => oh.DayOfWeek)
                        .Select(oh => new PublicOperatingHourDto
                        {
                            DayOfWeek = oh.DayOfWeek.ToString(),
                            OpenTime = oh.OpenTime.ToString(@"hh\:mm"),
                            CloseTime = oh.CloseTime.ToString(@"hh\:mm"),
                            IsClosed = oh.IsClosed
                        }).ToList()
                }).ToList()
            })
            .OrderBy(l => l.Name)
            .ToListAsync(ct);

        return new PublicCatalogHomeDto
        {
            TenantName = tenantName,
            TotalPublishedBooks = totalPublishedBooks,
            TotalAvailableCopies = totalAvailableCopies,
            FeaturedBooks = featuredBooks,
            RecentArrivals = recentArrivals,
            PopularCategories = popularCategories,
            Libraries = libraries
        };
    }

    public async Task<PagedList<PublicBookSummaryDto>> SearchCatalogAsync(PublicCatalogSearchRequest request, CancellationToken ct = default)
    {
        var query = _dbContext.Books
            .AsNoTracking()
            .Include(b => b.Publisher)
            .Include(b => b.Category)
            .Include(b => b.Classification)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .Include(b => b.Copies)
            .Where(b => b.Status == "Active" && b.IsActive && !b.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(term) ||
                (b.Subtitle != null && b.Subtitle.ToLower().Contains(term)) ||
                (b.ISBN13 != null && b.ISBN13.Contains(term)) ||
                (b.ISBN10 != null && b.ISBN10.Contains(term)) ||
                (b.Publisher != null && b.Publisher.Name.ToLower().Contains(term)) ||
                (b.Category != null && b.Category.Name.ToLower().Contains(term)) ||
                (b.Classification != null && b.Classification.Name.ToLower().Contains(term)) ||
                b.BookAuthors.Any(ba => ba.Author.FullName.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(request.Title))
        {
            var title = request.Title.Trim().ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(title) || (b.Subtitle != null && b.Subtitle.ToLower().Contains(title)));
        }

        if (!string.IsNullOrWhiteSpace(request.Author))
        {
            var author = request.Author.Trim().ToLower();
            query = query.Where(b => b.BookAuthors.Any(ba => ba.Author.FullName.ToLower().Contains(author)));
        }

        if (!string.IsNullOrWhiteSpace(request.Publisher))
        {
            var pub = request.Publisher.Trim().ToLower();
            query = query.Where(b => b.Publisher != null && b.Publisher.Name.ToLower().Contains(pub));
        }

        if (!string.IsNullOrWhiteSpace(request.Isbn))
        {
            var isbn = request.Isbn.Trim();
            query = query.Where(b => (b.ISBN13 != null && b.ISBN13.Contains(isbn)) || (b.ISBN10 != null && b.ISBN10.Contains(isbn)));
        }

        if (request.CategoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == request.CategoryId.Value);
        }

        if (request.ClassificationId.HasValue)
        {
            query = query.Where(b => b.ClassificationId == request.ClassificationId.Value);
        }

        if (request.BranchId.HasValue)
        {
            query = query.Where(b => b.Copies.Any(c => c.BranchId == request.BranchId.Value && c.IsActive && !c.IsDeleted));
        }

        if (!string.IsNullOrWhiteSpace(request.Language))
        {
            var lang = request.Language.Trim().ToLower();
            query = query.Where(b => b.Language.ToLower() == lang);
        }

        if (request.YearFrom.HasValue)
        {
            query = query.Where(b => b.PublicationYear >= request.YearFrom.Value);
        }

        if (request.YearTo.HasValue)
        {
            query = query.Where(b => b.PublicationYear <= request.YearTo.Value);
        }

        if (request.AvailableOnly == true)
        {
            query = query.Where(b => b.Copies.Any(c => c.Status == "Available" && c.IsActive && !c.IsDeleted));
        }

        // Sorting
        query = (request.SortBy?.ToLowerInvariant()) switch
        {
            "titleasc" => query.OrderBy(b => b.Title),
            "titledesc" => query.OrderByDescending(b => b.Title),
            "yeardesc" => query.OrderByDescending(b => b.PublicationYear ?? 0).ThenByDescending(b => b.CreatedAtUtc),
            "yearasc" => query.OrderBy(b => b.PublicationYear ?? 0).ThenBy(b => b.Title),
            "authorasc" => query.OrderBy(b => b.BookAuthors.OrderBy(ba => ba.OrderIndex).Select(ba => ba.Author.FullName).FirstOrDefault()).ThenBy(b => b.Title),
            _ => query.OrderByDescending(b => b.CreatedAtUtc)
        };

        var totalCount = await query.CountAsync(ct);
        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 20 : Math.Min(request.PageSize, 100);

        var books = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var items = books.Select(MapToPublicBookSummary).ToList();
        return new PagedList<PublicBookSummaryDto>(items, totalCount, pageNumber, pageSize);
    }

    public async Task<PublicBookDetailDto?> GetBookDetailsAsync(Guid bookId, CancellationToken ct = default)
    {
        var book = await _dbContext.Books
            .AsNoTracking()
            .Include(b => b.Publisher)
            .Include(b => b.Category)
            .Include(b => b.Classification)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .FirstOrDefaultAsync(b => b.Id == bookId && b.Status == "Active" && b.IsActive && !b.IsDeleted, ct);

        if (book == null)
        {
            return null;
        }

        var activeCopies = await _dbContext.BookCopies
            .AsNoTracking()
            .Include(c => c.Location)
            .Where(c => c.BookId == bookId && c.IsActive && !c.IsDeleted)
            .ToListAsync(ct);

        var branchIds = activeCopies.Select(c => c.BranchId).Distinct().ToList();
        var branches = await _dbContext.Branches
            .AsNoTracking()
            .Include(b => b.Library)
            .Where(b => branchIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, ct);

        // Group copies by Branch
        var branchGroups = activeCopies
            .GroupBy(c => c.BranchId)
            .Select(g =>
            {
                branches.TryGetValue(g.Key, out var branch);
                var branchCopies = g.ToList();

                var total = branchCopies.Count;
                var available = branchCopies.Count(c => c.Status == "Available");
                var onLoan = branchCopies.Count(c => c.Status is "Issued" or "OnLoan");
                var reserved = branchCopies.Count(c => c.Status == "Reserved");
                var referenceOnly = branchCopies.Count(c => c.Condition == "Reference" || c.Status == "ReferenceOnly");

                var copyItems = branchCopies.Select(c => new PublicCopyItemDto
                {
                    CopyId = c.Id,
                    Barcode = c.Barcode,
                    LocationShelf = c.Location != null
                        ? (!string.IsNullOrEmpty(c.Location.Aisle) ? $"{c.Location.Name} ({c.Location.Aisle})" : c.Location.Name)
                        : null,
                    Status = c.Status,
                    Condition = c.Condition
                }).ToList();

                return new PublicBranchAvailabilityDto
                {
                    BranchId = g.Key,
                    BranchName = branch?.Name ?? "Main Branch",
                    LibraryName = branch?.Library?.Name ?? "Main Library",
                    Address = branch?.Address,
                    PhoneNumber = branch?.PhoneNumber,
                    Email = branch?.Email,
                    TotalCopies = total,
                    AvailableCopies = available,
                    OnLoanCopies = onLoan,
                    ReservedCopies = reserved,
                    ReferenceOnlyCopies = referenceOnly,
                    Copies = copyItems
                };
            }).ToList();

        var summary = MapToPublicBookSummary(book);
        summary.TotalCopies = activeCopies.Count;
        summary.AvailableCopies = activeCopies.Count(c => c.Status == "Available");

        return new PublicBookDetailDto
        {
            Id = summary.Id,
            Title = summary.Title,
            Subtitle = summary.Subtitle,
            ISBN13 = summary.ISBN13,
            ISBN10 = summary.ISBN10,
            Edition = summary.Edition,
            PublicationYear = summary.PublicationYear,
            Language = summary.Language,
            CoverImageUrl = summary.CoverImageUrl,
            PublisherName = summary.PublisherName,
            CategoryName = summary.CategoryName,
            ClassificationCode = summary.ClassificationCode,
            ClassificationNumber = summary.ClassificationNumber,
            Authors = summary.Authors,
            TotalCopies = summary.TotalCopies,
            AvailableCopies = summary.AvailableCopies,
            Description = book.Description,
            PageCount = book.PageCount,
            PublisherId = book.PublisherId,
            CategoryId = book.CategoryId,
            ClassificationId = book.ClassificationId,
            Branches = branchGroups
        };
    }

    public async Task<PublicAuthorDetailDto?> GetAuthorDetailsAsync(Guid authorId, CancellationToken ct = default)
    {
        var author = await _dbContext.Authors
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == authorId && a.Status == "Active" && !a.IsDeleted, ct);

        if (author == null)
        {
            return null;
        }

        var books = await _dbContext.Books
            .AsNoTracking()
            .Include(b => b.Publisher)
            .Include(b => b.Category)
            .Include(b => b.Classification)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .Include(b => b.Copies)
            .Where(b => b.BookAuthors.Any(ba => ba.AuthorId == authorId) && b.Status == "Active" && b.IsActive && !b.IsDeleted)
            .OrderByDescending(b => b.PublicationYear ?? 0).ThenByDescending(b => b.CreatedAtUtc)
            .ToListAsync(ct);

        return new PublicAuthorDetailDto
        {
            Id = author.Id,
            FullName = author.FullName,
            Biography = author.Biography,
            Nationality = author.Nationality,
            BirthYear = author.BirthYear,
            DeathYear = author.DeathYear,
            Website = author.Website,
            Books = books.Select(MapToPublicBookSummary).ToList()
        };
    }

    public async Task<PublicPublisherDetailDto?> GetPublisherDetailsAsync(Guid publisherId, CancellationToken ct = default)
    {
        var publisher = await _dbContext.Publishers
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == publisherId && p.Status == "Active" && !p.IsDeleted, ct);

        if (publisher == null)
        {
            return null;
        }

        var books = await _dbContext.Books
            .AsNoTracking()
            .Include(b => b.Publisher)
            .Include(b => b.Category)
            .Include(b => b.Classification)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .Include(b => b.Copies)
            .Where(b => b.PublisherId == publisherId && b.Status == "Active" && b.IsActive && !b.IsDeleted)
            .OrderByDescending(b => b.PublicationYear ?? 0).ThenByDescending(b => b.CreatedAtUtc)
            .ToListAsync(ct);

        return new PublicPublisherDetailDto
        {
            Id = publisher.Id,
            Name = publisher.Name,
            Address = publisher.Address,
            City = publisher.City,
            Country = publisher.Country,
            Website = publisher.Website,
            Books = books.Select(MapToPublicBookSummary).ToList()
        };
    }

    public async Task<IReadOnlyCollection<PublicCategorySummaryDto>> GetCategoriesAsync(CancellationToken ct = default)
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .Where(c => c.IsActive && !c.IsDeleted)
            .Select(c => new PublicCategorySummaryDto
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                Description = c.Description,
                BookCount = c.Books.Count(b => b.Status == "Active" && b.IsActive && !b.IsDeleted)
            })
            .OrderBy(c => c.Name)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyCollection<PublicLibrarySummaryDto>> GetLibrariesAsync(CancellationToken ct = default)
    {
        return await _dbContext.Libraries
            .AsNoTracking()
            .Where(l => l.Status == "Active" && l.IsActive && !l.IsDeleted)
            .Include(l => l.Branches.Where(br => br.Status == "Active" && br.IsActive && !br.IsDeleted))
                .ThenInclude(br => br.OperatingHours)
            .Select(l => new PublicLibrarySummaryDto
            {
                Id = l.Id,
                Name = l.Name,
                Type = l.Type,
                Address = l.Address,
                Branches = l.Branches.Select(br => new PublicBranchSummaryDto
                {
                    Id = br.Id,
                    Name = br.Name,
                    Address = br.Address,
                    PhoneNumber = br.PhoneNumber,
                    Email = br.Email,
                    OperatingHours = br.OperatingHours
                        .OrderBy(oh => oh.DayOfWeek)
                        .Select(oh => new PublicOperatingHourDto
                        {
                            DayOfWeek = oh.DayOfWeek.ToString(),
                            OpenTime = oh.OpenTime.ToString(@"hh\:mm"),
                            CloseTime = oh.CloseTime.ToString(@"hh\:mm"),
                            IsClosed = oh.IsClosed
                        }).ToList()
                }).ToList()
            })
            .OrderBy(l => l.Name)
            .ToListAsync(ct);
    }

    private static PublicBookSummaryDto MapToPublicBookSummary(Book b)
    {
        var activeCopies = b.Copies.Where(c => c.IsActive && !c.IsDeleted).ToList();
        return new PublicBookSummaryDto
        {
            Id = b.Id,
            Title = b.Title,
            Subtitle = b.Subtitle,
            ISBN13 = b.ISBN13,
            ISBN10 = b.ISBN10,
            Edition = b.Edition,
            PublicationYear = b.PublicationYear,
            Language = b.Language,
            CoverImageUrl = b.CoverImageUrl,
            PublisherName = b.Publisher?.Name,
            CategoryName = b.Category?.Name,
            ClassificationCode = b.Classification?.Code,
            ClassificationNumber = b.ClassificationNumber,
            Authors = b.BookAuthors
                .OrderBy(ba => ba.OrderIndex)
                .Select(ba => new PublicAuthorSummaryDto
                {
                    AuthorId = ba.AuthorId,
                    AuthorName = ba.Author?.FullName ?? string.Empty,
                    Role = ba.Role
                }).ToList(),
            TotalCopies = activeCopies.Count,
            AvailableCopies = activeCopies.Count(c => c.Status == "Available")
        };
    }
}
