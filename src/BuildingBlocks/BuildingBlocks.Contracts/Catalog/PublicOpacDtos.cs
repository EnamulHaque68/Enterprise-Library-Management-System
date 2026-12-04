namespace LMS.BuildingBlocks.Contracts.Catalog;

public class PublicBookSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? ISBN13 { get; set; }
    public string? ISBN10 { get; set; }
    public string? Edition { get; set; }
    public int? PublicationYear { get; set; }
    public string Language { get; set; } = "English";
    public string? CoverImageUrl { get; set; }
    public string? PublisherName { get; set; }
    public string? CategoryName { get; set; }
    public string? ClassificationCode { get; set; }
    public string? ClassificationNumber { get; set; }
    public List<PublicAuthorSummaryDto> Authors { get; set; } = new();
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public bool IsAvailableForLoan => AvailableCopies > 0;
}

public class PublicAuthorSummaryDto
{
    public Guid AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string Role { get; set; } = "Author";
}

public class PublicBookDetailDto : PublicBookSummaryDto
{
    public string? Description { get; set; }
    public int? PageCount { get; set; }
    public Guid? PublisherId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? ClassificationId { get; set; }
    public List<PublicBranchAvailabilityDto> Branches { get; set; } = new();
}

public class PublicBranchAvailabilityDto
{
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string LibraryName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int OnLoanCopies { get; set; }
    public int ReservedCopies { get; set; }
    public int ReferenceOnlyCopies { get; set; }
    public List<PublicCopyItemDto> Copies { get; set; } = new();
}

public class PublicCopyItemDto
{
    public Guid CopyId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string? LocationShelf { get; set; }
    public string Status { get; set; } = "Available"; // Available, On Loan, Reserved, Reference Only
    public string Condition { get; set; } = "Good";
}

public class PublicCatalogSearchRequest
{
    public string? SearchTerm { get; set; }
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? Publisher { get; set; }
    public string? Isbn { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? ClassificationId { get; set; }
    public Guid? BranchId { get; set; }
    public string? Language { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public bool? AvailableOnly { get; set; }
    public string? SortBy { get; set; } = "Relevance"; // Relevance, TitleAsc, TitleDesc, YearDesc, YearAsc, AuthorAsc
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class PublicCatalogHomeDto
{
    public string TenantName { get; set; } = "Library Catalog";
    public int TotalPublishedBooks { get; set; }
    public int TotalAvailableCopies { get; set; }
    public List<PublicBookSummaryDto> FeaturedBooks { get; set; } = new();
    public List<PublicBookSummaryDto> RecentArrivals { get; set; } = new();
    public List<PublicCategorySummaryDto> PopularCategories { get; set; } = new();
    public List<PublicLibrarySummaryDto> Libraries { get; set; } = new();
}

public class PublicCategorySummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int BookCount { get; set; }
}

public class PublicAuthorDetailDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public string? Nationality { get; set; }
    public int? BirthYear { get; set; }
    public int? DeathYear { get; set; }
    public string? Website { get; set; }
    public List<PublicBookSummaryDto> Books { get; set; } = new();
}

public class PublicPublisherDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? Website { get; set; }
    public List<PublicBookSummaryDto> Books { get; set; } = new();
}

public class PublicLibrarySummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Central";
    public string? Address { get; set; }
    public List<PublicBranchSummaryDto> Branches { get; set; } = new();
}

public class PublicBranchSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public List<PublicOperatingHourDto> OperatingHours { get; set; } = new();
}

public class PublicOperatingHourDto
{
    public string DayOfWeek { get; set; } = string.Empty;
    public string OpenTime { get; set; } = string.Empty;
    public string CloseTime { get; set; } = string.Empty;
    public bool IsClosed { get; set; }
}
