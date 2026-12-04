namespace LMS.BuildingBlocks.Contracts.Catalog;

public class BookDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? ISBN13 { get; set; }
    public string? ISBN10 { get; set; }
    public string? Edition { get; set; }
    public int? PublicationYear { get; set; }
    public string Language { get; set; } = "English";
    public string? Description { get; set; }
    public int? PageCount { get; set; }
    public string? CoverImageUrl { get; set; }
    public Guid? PublisherId { get; set; }
    public string? PublisherName { get; set; }
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public Guid? ClassificationId { get; set; }
    public string? ClassificationCode { get; set; }
    public string? ClassificationNumber { get; set; }
    public string Status { get; set; } = "Active";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public List<BookAuthorDto> Authors { get; set; } = new();
}

public class BookAuthorDto
{
    public Guid AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string Role { get; set; } = "Primary";
    public int OrderIndex { get; set; } = 1;
}

public class CreateBookRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? ISBN13 { get; set; }
    public string? ISBN10 { get; set; }
    public string? Edition { get; set; }
    public int? PublicationYear { get; set; }
    public string Language { get; set; } = "English";
    public string? Description { get; set; }
    public int? PageCount { get; set; }
    public string? CoverImageUrl { get; set; }
    public Guid? PublisherId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? ClassificationId { get; set; }
    public string? ClassificationNumber { get; set; }
    public List<AssignAuthorRequest> Authors { get; set; } = new();
}

public class UpdateBookRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? ISBN13 { get; set; }
    public string? ISBN10 { get; set; }
    public string? Edition { get; set; }
    public int? PublicationYear { get; set; }
    public string Language { get; set; } = "English";
    public string? Description { get; set; }
    public int? PageCount { get; set; }
    public string? CoverImageUrl { get; set; }
    public Guid? PublisherId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? ClassificationId { get; set; }
    public string? ClassificationNumber { get; set; }
    public string? Status { get; set; }
    public List<AssignAuthorRequest> Authors { get; set; } = new();
}

public class AssignAuthorRequest
{
    public Guid AuthorId { get; set; }
    public string Role { get; set; } = "Primary";
    public int OrderIndex { get; set; } = 1;
}

public class BookFilterRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public Guid? PublisherId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? ClassificationId { get; set; }
    public string? Language { get; set; }
    public int? PublicationYear { get; set; }
    public string? Status { get; set; }
    public string? Isbn { get; set; }
}
