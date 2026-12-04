namespace LMS.BuildingBlocks.Contracts.Search;

public class GlobalSearchRequest
{
    public string Query { get; set; } = string.Empty;
    public string? EntityType { get; set; } // "All", "Books", "Authors", "Members", "Copies", "Events", "Digital"
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class AdvancedSearchRequest
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? Isbn { get; set; }
    public string? Category { get; set; }
    public string? Publisher { get; set; }
    public string? Language { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public Guid? BranchId { get; set; }
    public string? Status { get; set; }
    public bool? AvailabilityOnly { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class SearchResultItemDto
{
    public Guid Id { get; set; }
    public string EntityType { get; set; } = string.Empty; // "Book", "Author", "Member", "Copy", "Event", "Digital"
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? Description { get; set; }
    public string? Badge { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
    public string TargetUrl { get; set; } = string.Empty;
}

public class GlobalSearchResultDto
{
    public string Query { get; set; } = string.Empty;
    public int TotalMatches { get; set; }
    public List<SearchResultItemDto> Results { get; set; } = new();
    public Dictionary<string, int> FacetCounts { get; set; } = new();
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalMatches / PageSize) : 0;
    public bool HasNextPage => PageNumber < TotalPages;
    public bool HasPreviousPage => PageNumber > 1;
}
