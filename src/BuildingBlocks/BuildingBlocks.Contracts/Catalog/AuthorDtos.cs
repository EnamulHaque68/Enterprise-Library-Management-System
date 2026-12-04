namespace LMS.BuildingBlocks.Contracts.Catalog;

public class AuthorDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public string? Nationality { get; set; }
    public int? BirthYear { get; set; }
    public int? DeathYear { get; set; }
    public string? Website { get; set; }
    public string Status { get; set; } = "Active";
    public int BookCount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class CreateAuthorRequest
{
    public string FullName { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public string? Nationality { get; set; }
    public int? BirthYear { get; set; }
    public int? DeathYear { get; set; }
    public string? Website { get; set; }
}

public class UpdateAuthorRequest
{
    public string FullName { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public string? Nationality { get; set; }
    public int? BirthYear { get; set; }
    public int? DeathYear { get; set; }
    public string? Website { get; set; }
    public string? Status { get; set; }
}

public class AuthorFilterRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public string? Nationality { get; set; }
    public string? Status { get; set; }
}
