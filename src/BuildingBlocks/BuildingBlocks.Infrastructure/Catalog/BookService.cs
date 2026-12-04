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

public class BookService : IBookService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IIsbnValidator _isbnValidator;
    private readonly ILogger<BookService> _logger;

    public BookService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IIsbnValidator isbnValidator,
        ILogger<BookService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _isbnValidator = isbnValidator;
        _logger = logger;
    }

    public async Task<Result<PagedList<BookDto>>> GetBooksAsync(BookFilterRequest request, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Books
            .AsNoTracking()
            .Include(b => b.Publisher)
            .Include(b => b.Category)
            .Include(b => b.Classification)
            .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
            .Where(b => !b.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(search) ||
                (b.Subtitle != null && b.Subtitle.ToLower().Contains(search)) ||
                (b.ISBN13 != null && b.ISBN13.Contains(search)) ||
                (b.ISBN10 != null && b.ISBN10.Contains(search)) ||
                (b.Description != null && b.Description.ToLower().Contains(search)) ||
                (b.ClassificationNumber != null && b.ClassificationNumber.ToLower().Contains(search)) ||
                b.BookAuthors.Any(ba => ba.Author.FullName.ToLower().Contains(search)));
        }

        if (request.PublisherId.HasValue)
        {
            query = query.Where(b => b.PublisherId == request.PublisherId.Value);
        }

        if (request.CategoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == request.CategoryId.Value);
        }

        if (request.ClassificationId.HasValue)
        {
            query = query.Where(b => b.ClassificationId == request.ClassificationId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Language))
        {
            query = query.Where(b => b.Language == request.Language);
        }

        if (request.PublicationYear.HasValue)
        {
            query = query.Where(b => b.PublicationYear == request.PublicationYear.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(b => b.Status == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.Isbn))
        {
            var normalizedIsbn = _isbnValidator.Normalize(request.Isbn);
            query = query.Where(b => b.ISBN13 == normalizedIsbn || b.ISBN10 == normalizedIsbn);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(b => b.Title)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(b => MapToDto(b))
            .ToListAsync(cancellationToken);

        return Result.Success(new PagedList<BookDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<BookDto>> GetBookByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await _dbContext.Books
            .AsNoTracking()
            .Include(b => b.Publisher)
            .Include(b => b.Category)
            .Include(b => b.Classification)
            .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
            .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted, cancellationToken);

        if (book == null)
        {
            return Result.Failure<BookDto>(Error.NotFound("Book.NotFound", $"Book with ID '{id}' was not found."));
        }

        return Result.Success(MapToDto(book));
    }

    public async Task<Result<BookDto>> CreateBookAsync(CreateBookRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result.Failure<BookDto>(Error.Validation("Book.TitleRequired", "Book title is required."));
        }

        // Validate ISBN-13 if provided
        string? normalizedIsbn13 = null;
        if (!string.IsNullOrWhiteSpace(request.ISBN13))
        {
            var result13 = _isbnValidator.Validate(request.ISBN13);
            if (!result13.IsValid || result13.IsbnType != "ISBN-13")
            {
                return Result.Failure<BookDto>(Error.Validation("Book.InvalidISBN13", result13.ErrorMessage ?? "Invalid ISBN-13 format or check digit."));
            }
            normalizedIsbn13 = result13.NormalizedIsbn;
        }

        // Validate ISBN-10 if provided
        string? normalizedIsbn10 = null;
        if (!string.IsNullOrWhiteSpace(request.ISBN10))
        {
            var result10 = _isbnValidator.Validate(request.ISBN10);
            if (!result10.IsValid || result10.IsbnType != "ISBN-10")
            {
                return Result.Failure<BookDto>(Error.Validation("Book.InvalidISBN10", result10.ErrorMessage ?? "Invalid ISBN-10 format or check digit."));
            }
            normalizedIsbn10 = result10.NormalizedIsbn;
        }

        // Validate Publisher if provided
        if (request.PublisherId.HasValue)
        {
            var publisherExists = await _dbContext.Publishers
                .AnyAsync(p => p.Id == request.PublisherId.Value && !p.IsDeleted, cancellationToken);
            if (!publisherExists)
            {
                return Result.Failure<BookDto>(Error.NotFound("Book.PublisherNotFound", $"Publisher with ID '{request.PublisherId.Value}' was not found in active tenant."));
            }
        }

        // Validate Category if provided
        if (request.CategoryId.HasValue)
        {
            var categoryExists = await _dbContext.Categories
                .AnyAsync(c => c.Id == request.CategoryId.Value && !c.IsDeleted, cancellationToken);
            if (!categoryExists)
            {
                return Result.Failure<BookDto>(Error.NotFound("Book.CategoryNotFound", $"Category with ID '{request.CategoryId.Value}' was not found in active tenant."));
            }
        }

        // Validate Classification if provided
        if (request.ClassificationId.HasValue)
        {
            var classExists = await _dbContext.Classifications
                .AnyAsync(c => c.Id == request.ClassificationId.Value && !c.IsDeleted, cancellationToken);
            if (!classExists)
            {
                return Result.Failure<BookDto>(Error.NotFound("Book.ClassificationNotFound", $"Classification with ID '{request.ClassificationId.Value}' was not found in active tenant."));
            }
        }

        // Validate Authors if provided
        if (request.Authors.Any())
        {
            var authorIds = request.Authors.Select(a => a.AuthorId).Distinct().ToList();
            var existingAuthorCount = await _dbContext.Authors
                .CountAsync(a => authorIds.Contains(a.Id) && !a.IsDeleted, cancellationToken);
            if (existingAuthorCount != authorIds.Count)
            {
                return Result.Failure<BookDto>(Error.NotFound("Book.AuthorNotFound", "One or more assigned authors do not exist in the active tenant."));
            }
        }

        // Duplicate detection
        var duplicateExists = await _dbContext.Books.AnyAsync(b =>
            !b.IsDeleted &&
            ((normalizedIsbn13 != null && b.ISBN13 == normalizedIsbn13) ||
             (normalizedIsbn10 != null && b.ISBN10 == normalizedIsbn10) ||
             (b.Title.ToLower() == request.Title.Trim().ToLower() &&
              b.PublicationYear == request.PublicationYear &&
              b.PublisherId == request.PublisherId)), cancellationToken);

        if (duplicateExists)
        {
            return Result.Failure<BookDto>(Error.Conflict("Book.Duplicate", "A book with the same ISBN or title, publication year, and publisher already exists in this tenant."));
        }

        var tenantId = _tenantContext.TenantId ?? Guid.Empty;
        var book = new Book(tenantId)
        {
            Title = request.Title.Trim(),
            Subtitle = request.Subtitle?.Trim(),
            ISBN13 = normalizedIsbn13,
            ISBN10 = normalizedIsbn10,
            Edition = request.Edition?.Trim(),
            PublicationYear = request.PublicationYear,
            Language = string.IsNullOrWhiteSpace(request.Language) ? "English" : request.Language.Trim(),
            Description = request.Description?.Trim(),
            PageCount = request.PageCount,
            CoverImageUrl = request.CoverImageUrl?.Trim(),
            PublisherId = request.PublisherId,
            CategoryId = request.CategoryId,
            ClassificationId = request.ClassificationId,
            ClassificationNumber = request.ClassificationNumber?.Trim(),
            Status = "Active",
            IsActive = true
        };

        foreach (var authorReq in request.Authors)
        {
            book.BookAuthors.Add(new BookAuthor
            {
                BookId = book.Id,
                AuthorId = authorReq.AuthorId,
                Role = string.IsNullOrWhiteSpace(authorReq.Role) ? "Primary" : authorReq.Role.Trim(),
                OrderIndex = authorReq.OrderIndex
            });
        }

        await _dbContext.Books.AddAsync(book, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Book '{Title}' ({BookId}) created in tenant {TenantId}.", book.Title, book.Id, tenantId);

        return await GetBookByIdAsync(book.Id, cancellationToken);
    }

    public async Task<Result<BookDto>> UpdateBookAsync(Guid id, UpdateBookRequest request, CancellationToken cancellationToken = default)
    {
        var book = await _dbContext.Books
            .Include(b => b.BookAuthors)
            .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted, cancellationToken);

        if (book == null)
        {
            return Result.Failure<BookDto>(Error.NotFound("Book.NotFound", $"Book with ID '{id}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result.Failure<BookDto>(Error.Validation("Book.TitleRequired", "Book title is required."));
        }

        // Validate ISBN-13
        string? normalizedIsbn13 = null;
        if (!string.IsNullOrWhiteSpace(request.ISBN13))
        {
            var result13 = _isbnValidator.Validate(request.ISBN13);
            if (!result13.IsValid || result13.IsbnType != "ISBN-13")
            {
                return Result.Failure<BookDto>(Error.Validation("Book.InvalidISBN13", result13.ErrorMessage ?? "Invalid ISBN-13 format or check digit."));
            }
            normalizedIsbn13 = result13.NormalizedIsbn;
        }

        // Validate ISBN-10
        string? normalizedIsbn10 = null;
        if (!string.IsNullOrWhiteSpace(request.ISBN10))
        {
            var result10 = _isbnValidator.Validate(request.ISBN10);
            if (!result10.IsValid || result10.IsbnType != "ISBN-10")
            {
                return Result.Failure<BookDto>(Error.Validation("Book.InvalidISBN10", result10.ErrorMessage ?? "Invalid ISBN-10 format or check digit."));
            }
            normalizedIsbn10 = result10.NormalizedIsbn;
        }

        // Scope validation
        if (request.PublisherId.HasValue)
        {
            var publisherExists = await _dbContext.Publishers
                .AnyAsync(p => p.Id == request.PublisherId.Value && !p.IsDeleted, cancellationToken);
            if (!publisherExists)
            {
                return Result.Failure<BookDto>(Error.NotFound("Book.PublisherNotFound", $"Publisher with ID '{request.PublisherId.Value}' was not found in active tenant."));
            }
        }

        if (request.CategoryId.HasValue)
        {
            var categoryExists = await _dbContext.Categories
                .AnyAsync(c => c.Id == request.CategoryId.Value && !c.IsDeleted, cancellationToken);
            if (!categoryExists)
            {
                return Result.Failure<BookDto>(Error.NotFound("Book.CategoryNotFound", $"Category with ID '{request.CategoryId.Value}' was not found in active tenant."));
            }
        }

        if (request.ClassificationId.HasValue)
        {
            var classExists = await _dbContext.Classifications
                .AnyAsync(c => c.Id == request.ClassificationId.Value && !c.IsDeleted, cancellationToken);
            if (!classExists)
            {
                return Result.Failure<BookDto>(Error.NotFound("Book.ClassificationNotFound", $"Classification with ID '{request.ClassificationId.Value}' was not found in active tenant."));
            }
        }

        // Duplicate check if ISBN changed
        if (normalizedIsbn13 != null && normalizedIsbn13 != book.ISBN13)
        {
            var duplicate13 = await _dbContext.Books.AnyAsync(b => b.Id != id && !b.IsDeleted && b.ISBN13 == normalizedIsbn13, cancellationToken);
            if (duplicate13)
            {
                return Result.Failure<BookDto>(Error.Conflict("Book.DuplicateISBN13", $"Another book with ISBN-13 '{normalizedIsbn13}' already exists."));
            }
        }

        book.Title = request.Title.Trim();
        book.Subtitle = request.Subtitle?.Trim();
        book.ISBN13 = normalizedIsbn13;
        book.ISBN10 = normalizedIsbn10;
        book.Edition = request.Edition?.Trim();
        book.PublicationYear = request.PublicationYear;
        book.Language = string.IsNullOrWhiteSpace(request.Language) ? "English" : request.Language.Trim();
        book.Description = request.Description?.Trim();
        book.PageCount = request.PageCount;
        book.CoverImageUrl = request.CoverImageUrl?.Trim();
        book.PublisherId = request.PublisherId;
        book.CategoryId = request.CategoryId;
        book.ClassificationId = request.ClassificationId;
        book.ClassificationNumber = request.ClassificationNumber?.Trim();

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            book.Status = request.Status.Trim();
            book.IsActive = string.Equals(book.Status, "Active", StringComparison.OrdinalIgnoreCase);
        }

        // Update Authors
        book.BookAuthors.Clear();
        foreach (var authorReq in request.Authors)
        {
            book.BookAuthors.Add(new BookAuthor
            {
                BookId = book.Id,
                AuthorId = authorReq.AuthorId,
                Role = string.IsNullOrWhiteSpace(authorReq.Role) ? "Primary" : authorReq.Role.Trim(),
                OrderIndex = authorReq.OrderIndex
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Book '{Title}' ({BookId}) updated.", book.Title, book.Id);

        return await GetBookByIdAsync(book.Id, cancellationToken);
    }

    public async Task<Result<bool>> ArchiveBookAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted, cancellationToken);
        if (book == null)
        {
            return Result.Failure<bool>(Error.NotFound("Book.NotFound", $"Book with ID '{id}' was not found."));
        }

        book.Status = "Archived";
        book.IsActive = false;
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Book '{BookId}' archived.", id);
        return Result.Success(true);
    }

    public async Task<Result<bool>> RestoreBookAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted, cancellationToken);
        if (book == null)
        {
            return Result.Failure<bool>(Error.NotFound("Book.NotFound", $"Book with ID '{id}' was not found."));
        }

        book.Status = "Active";
        book.IsActive = true;
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Book '{BookId}' restored.", id);
        return Result.Success(true);
    }

    public async Task<Result<bool>> DeleteBookAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted, cancellationToken);
        if (book == null)
        {
            return Result.Failure<bool>(Error.NotFound("Book.NotFound", $"Book with ID '{id}' was not found."));
        }

        book.IsDeleted = true;
        book.DeletedAtUtc = DateTime.UtcNow;
        book.DeletedBy = _currentUser.UserId?.ToString();
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Book '{BookId}' soft-deleted.", id);
        return Result.Success(true);
    }

    private static BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            TenantId = book.TenantId,
            Title = book.Title,
            Subtitle = book.Subtitle,
            ISBN13 = book.ISBN13,
            ISBN10 = book.ISBN10,
            Edition = book.Edition,
            PublicationYear = book.PublicationYear,
            Language = book.Language,
            Description = book.Description,
            PageCount = book.PageCount,
            CoverImageUrl = book.CoverImageUrl,
            PublisherId = book.PublisherId,
            PublisherName = book.Publisher?.Name,
            CategoryId = book.CategoryId,
            CategoryName = book.Category?.Name,
            ClassificationId = book.ClassificationId,
            ClassificationCode = book.Classification?.Code,
            ClassificationNumber = book.ClassificationNumber,
            Status = book.Status,
            IsActive = book.IsActive,
            CreatedAtUtc = book.CreatedAtUtc,
            Authors = book.BookAuthors
                .OrderBy(ba => ba.OrderIndex)
                .Select(ba => new BookAuthorDto
                {
                    AuthorId = ba.AuthorId,
                    AuthorName = ba.Author?.FullName ?? string.Empty,
                    Role = ba.Role,
                    OrderIndex = ba.OrderIndex
                }).ToList()
        };
    }
}
