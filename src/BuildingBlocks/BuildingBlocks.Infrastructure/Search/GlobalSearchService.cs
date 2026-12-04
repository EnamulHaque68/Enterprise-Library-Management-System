using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Search;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Search;

public class GlobalSearchService : IGlobalSearchService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<GlobalSearchService> _logger;

    private Guid CurrentTenantId => _tenantContext.TenantId ?? Guid.Empty;

    public GlobalSearchService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<GlobalSearchService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<GlobalSearchResultDto>> SearchAsync(
        GlobalSearchRequest request,
        CancellationToken ct = default)
    {
        var rawTerm = (request.Query ?? string.Empty).Trim();
        var term = rawTerm.ToLower();
        var filterType = (request.EntityType ?? "All").Trim();

        var result = new GlobalSearchResultDto
        {
            Query = rawTerm,
            PageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber,
            PageSize = request.PageSize <= 0 ? 20 : request.PageSize
        };

        if (string.IsNullOrWhiteSpace(rawTerm))
        {
            return Result.Success(result);
        }

        var canViewMembers = _currentUser.Permissions.Contains(Permissions.Members.View) ||
                             string.Equals(_currentUser.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(_currentUser.Role, "InstitutionAdmin", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(_currentUser.Role, "Librarian", StringComparison.OrdinalIgnoreCase);

        var allMatches = new List<SearchResultItemDto>();

        // 1. Books
        if (filterType.Equals("All", StringComparison.OrdinalIgnoreCase) || filterType.Equals("Books", StringComparison.OrdinalIgnoreCase))
        {
            var bookQuery = _dbContext.Books
                .AsNoTracking()
                .Where(b => b.TenantId == CurrentTenantId &&
                           (b.Title.ToLower().Contains(term) ||
                            (b.ISBN13 != null && b.ISBN13.ToLower().Contains(term)) ||
                            (b.ISBN10 != null && b.ISBN10.ToLower().Contains(term)) ||
                            (b.Description != null && b.Description.ToLower().Contains(term))));

            var booksCount = await bookQuery.CountAsync(ct);
            result.FacetCounts["Books"] = booksCount;

            var books = await bookQuery
                .OrderBy(b => b.Title)
                .Take(50)
                .Select(b => new SearchResultItemDto
                {
                    Id = b.Id,
                    EntityType = "Book",
                    Title = b.Title,
                    Subtitle = $"ISBN: {b.ISBN13 ?? b.ISBN10 ?? "N/A"} | Year: {b.PublicationYear}",
                    Description = b.Description,
                    Badge = b.Status,
                    Metadata = new Dictionary<string, string>
                    {
                        { "ISBN", b.ISBN13 ?? b.ISBN10 ?? string.Empty },
                        { "Language", b.Language },
                        { "Category", b.Category != null ? b.Category.Name : "General" }
                    },
                    TargetUrl = $"/catalog/books/{b.Id}"
                })
                .ToListAsync(ct);

            allMatches.AddRange(books);
        }

        // 2. Authors
        if (filterType.Equals("All", StringComparison.OrdinalIgnoreCase) || filterType.Equals("Authors", StringComparison.OrdinalIgnoreCase))
        {
            var authorQuery = _dbContext.Authors
                .AsNoTracking()
                .Where(a => a.TenantId == CurrentTenantId &&
                           (a.FullName.ToLower().Contains(term) ||
                            (a.Biography != null && a.Biography.ToLower().Contains(term))));

            var authorsCount = await authorQuery.CountAsync(ct);
            result.FacetCounts["Authors"] = authorsCount;

            var authors = await authorQuery
                .OrderBy(a => a.FullName)
                .Take(30)
                .Select(a => new SearchResultItemDto
                {
                    Id = a.Id,
                    EntityType = "Author",
                    Title = a.FullName,
                    Subtitle = a.Nationality,
                    Description = a.Biography,
                    Badge = "Author",
                    TargetUrl = $"/catalog/authors"
                })
                .ToListAsync(ct);

            allMatches.AddRange(authors);
        }

        // 3. Physical Copies (Barcodes & Accession Numbers)
        if (filterType.Equals("All", StringComparison.OrdinalIgnoreCase) || filterType.Equals("Copies", StringComparison.OrdinalIgnoreCase))
        {
            var copyQuery = _dbContext.BookCopies
                .AsNoTracking()
                .Where(c => c.TenantId == CurrentTenantId &&
                           (c.Barcode.ToLower().Contains(term) ||
                            c.AccessionNumber.ToLower().Contains(term)));

            var copiesCount = await copyQuery.CountAsync(ct);
            result.FacetCounts["Copies"] = copiesCount;

            var copies = await copyQuery
                .OrderBy(c => c.Barcode)
                .Take(30)
                .Select(c => new SearchResultItemDto
                {
                    Id = c.Id,
                    EntityType = "Copy",
                    Title = c.Barcode,
                    Subtitle = $"Accession: {c.AccessionNumber} | Condition: {c.Condition}",
                    Description = $"Status: {c.Status}",
                    Badge = c.Status,
                    Metadata = new Dictionary<string, string>
                    {
                        { "Barcode", c.Barcode },
                        { "AccessionNumber", c.AccessionNumber },
                        { "Status", c.Status }
                    },
                    TargetUrl = $"/inventory/copies"
                })
                .ToListAsync(ct);

            allMatches.AddRange(copies);
        }

        // 4. Members (Strictly Permission Guarded)
        if (canViewMembers && (filterType.Equals("All", StringComparison.OrdinalIgnoreCase) || filterType.Equals("Members", StringComparison.OrdinalIgnoreCase)))
        {
            var memberQuery = _dbContext.Members
                .AsNoTracking()
                .Where(m => m.TenantId == CurrentTenantId &&
                           (m.MembershipNumber.ToLower().Contains(term) ||
                            m.FirstName.ToLower().Contains(term) ||
                            m.LastName.ToLower().Contains(term) ||
                            m.Email.ToLower().Contains(term) ||
                            (m.PhoneNumber != null && m.PhoneNumber.Contains(term))));

            var membersCount = await memberQuery.CountAsync(ct);
            result.FacetCounts["Members"] = membersCount;

            var members = await memberQuery
                .OrderBy(m => m.LastName)
                .Take(30)
                .Select(m => new SearchResultItemDto
                {
                    Id = m.Id,
                    EntityType = "Member",
                    Title = m.FullName,
                    Subtitle = $"Membership #: {m.MembershipNumber} | Email: {m.Email}",
                    Description = $"Category: {m.MemberCategory} | Active Loans: {m.TotalActiveLoans}",
                    Badge = m.Status,
                    Metadata = new Dictionary<string, string>
                    {
                        { "MembershipNumber", m.MembershipNumber },
                        { "Email", m.Email },
                        { "Status", m.Status }
                    },
                    TargetUrl = $"/members/{m.Id}"
                })
                .ToListAsync(ct);

            allMatches.AddRange(members);
        }

        // 5. Events
        if (filterType.Equals("All", StringComparison.OrdinalIgnoreCase) || filterType.Equals("Events", StringComparison.OrdinalIgnoreCase))
        {
            var eventQuery = _dbContext.LibraryEvents
                .AsNoTracking()
                .Where(e => e.TenantId == CurrentTenantId &&
                           (e.Title.ToLower().Contains(term) ||
                            (e.Description != null && e.Description.ToLower().Contains(term)) ||
                            (e.Venue != null && e.Venue.ToLower().Contains(term))));

            var eventsCount = await eventQuery.CountAsync(ct);
            result.FacetCounts["Events"] = eventsCount;

            var events = await eventQuery
                .OrderBy(e => e.StartDateTimeUtc)
                .Take(30)
                .Select(e => new SearchResultItemDto
                {
                    Id = e.Id,
                    EntityType = "Event",
                    Title = e.Title,
                    Subtitle = $"Starts: {e.StartDateTimeUtc:yyyy-MM-dd HH:mm} | Venue: {e.Venue}",
                    Description = e.Description,
                    Badge = e.Status,
                    Metadata = new Dictionary<string, string>
                    {
                        { "Venue", e.Venue ?? "TBA" },
                        { "Capacity", e.MaxCapacity.ToString() },
                        { "Status", e.Status }
                    },
                    TargetUrl = $"/events"
                })
                .ToListAsync(ct);

            allMatches.AddRange(events);
        }

        // 6. Digital Resources
        if (filterType.Equals("All", StringComparison.OrdinalIgnoreCase) || filterType.Equals("Digital", StringComparison.OrdinalIgnoreCase))
        {
            var digitalQuery = _dbContext.DigitalResources
                .AsNoTracking()
                .Where(d => d.TenantId == CurrentTenantId &&
                           (d.Title.ToLower().Contains(term) ||
                            (d.Description != null && d.Description.ToLower().Contains(term)) ||
                            (d.AuthorName != null && d.AuthorName.ToLower().Contains(term))));

            var digitalCount = await digitalQuery.CountAsync(ct);
            result.FacetCounts["Digital"] = digitalCount;

            var digitals = await digitalQuery
                .OrderBy(d => d.Title)
                .Take(30)
                .Select(d => new SearchResultItemDto
                {
                    Id = d.Id,
                    EntityType = "Digital",
                    Title = d.Title,
                    Subtitle = $"Type: {d.ResourceType} | Format: {d.FileFormat} | Author: {d.AuthorName}",
                    Description = d.Description,
                    Badge = d.AccessPolicy,
                    Metadata = new Dictionary<string, string>
                    {
                        { "Format", d.FileFormat },
                        { "ResourceType", d.ResourceType },
                        { "AccessPolicy", d.AccessPolicy }
                    },
                    TargetUrl = $"/digital-library"
                })
                .ToListAsync(ct);

            allMatches.AddRange(digitals);
        }

        result.TotalMatches = allMatches.Count;

        // Apply pagination over combined results
        var skip = (result.PageNumber - 1) * result.PageSize;
        result.Results = allMatches.Skip(skip).Take(result.PageSize).ToList();

        return Result.Success(result);
    }

    public async Task<Result<GlobalSearchResultDto>> AdvancedSearchAsync(
        AdvancedSearchRequest request,
        CancellationToken ct = default)
    {
        var query = _dbContext.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .Where(b => b.TenantId == CurrentTenantId);

        if (!string.IsNullOrWhiteSpace(request.Title))
        {
            var t = request.Title.Trim().ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(request.Isbn))
        {
            var isbn = request.Isbn.Trim().ToLower();
            query = query.Where(b => (b.ISBN13 != null && b.ISBN13.ToLower().Contains(isbn)) ||
                                     (b.ISBN10 != null && b.ISBN10.ToLower().Contains(isbn)));
        }

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            var cat = request.Category.Trim().ToLower();
            query = query.Where(b => b.Category != null && b.Category.Name.ToLower().Contains(cat));
        }

        if (!string.IsNullOrWhiteSpace(request.Publisher))
        {
            var pub = request.Publisher.Trim().ToLower();
            query = query.Where(b => b.Publisher != null && b.Publisher.Name.ToLower().Contains(pub));
        }

        if (!string.IsNullOrWhiteSpace(request.Language))
        {
            var lang = request.Language.Trim().ToLower();
            query = query.Where(b => b.Language.ToLower().Contains(lang));
        }

        if (request.YearFrom.HasValue)
        {
            query = query.Where(b => b.PublicationYear >= request.YearFrom.Value);
        }

        if (request.YearTo.HasValue)
        {
            query = query.Where(b => b.PublicationYear <= request.YearTo.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Author))
        {
            var author = request.Author.Trim().ToLower();
            query = query.Where(b => b.BookAuthors.Any(ba => ba.Author != null && ba.Author.FullName.ToLower().Contains(author)));
        }

        var total = await query.CountAsync(ct);

        var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
        var pageSize = request.PageSize <= 0 ? 20 : request.PageSize;

        var items = await query
            .OrderBy(b => b.Title)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new SearchResultItemDto
            {
                Id = b.Id,
                EntityType = "Book",
                Title = b.Title,
                Subtitle = $"ISBN: {b.ISBN13 ?? b.ISBN10 ?? "N/A"} | Publisher: {(b.Publisher != null ? b.Publisher.Name : "N/A")} | Year: {b.PublicationYear}",
                Description = b.Description,
                Badge = b.Status,
                Metadata = new Dictionary<string, string>
                {
                    { "ISBN", b.ISBN13 ?? b.ISBN10 ?? string.Empty },
                    { "Language", b.Language },
                    { "Category", b.Category != null ? b.Category.Name : "General" }
                },
                TargetUrl = $"/catalog/books/{b.Id}"
            })
            .ToListAsync(ct);

        var result = new GlobalSearchResultDto
        {
            Query = request.Title ?? string.Empty,
            TotalMatches = total,
            Results = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            FacetCounts = new Dictionary<string, int> { { "Books", total } }
        };

        return Result.Success(result);
    }
}
