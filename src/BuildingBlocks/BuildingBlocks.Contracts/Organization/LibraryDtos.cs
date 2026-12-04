namespace LMS.BuildingBlocks.Contracts.Organization;

public class LibraryDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid InstitutionId { get; set; }
    public string InstitutionName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Central";
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string Status { get; set; } = "Active";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public int BranchCount { get; set; }
}

public class CreateLibraryRequest
{
    public Guid InstitutionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Central";
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
}

public class UpdateLibraryRequest
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Central";
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
}

public class UpdateLibraryStatusRequest
{
    public string Status { get; set; } = "Active";
}

public class LibraryFilterRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SearchTerm { get; set; }
    public Guid? InstitutionId { get; set; }
    public string? Type { get; set; }
    public string? Status { get; set; }
    public bool? IsActive { get; set; }
}
