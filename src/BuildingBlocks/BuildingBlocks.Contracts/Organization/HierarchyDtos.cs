namespace LMS.BuildingBlocks.Contracts.Organization;

public class BranchHierarchyNode
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsMainBranch { get; set; }
    public string Status { get; set; } = "Active";
    public bool IsActive { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
}

public class LibraryHierarchyNode
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Central";
    public string Status { get; set; } = "Active";
    public bool IsActive { get; set; }
    public List<BranchHierarchyNode> Branches { get; set; } = new();
}

public class InstitutionHierarchyNode
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "University";
    public string Status { get; set; } = "Active";
    public bool IsActive { get; set; }
    public List<LibraryHierarchyNode> Libraries { get; set; } = new();
}

public class OrganizationalHierarchyDto
{
    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public List<InstitutionHierarchyNode> Institutions { get; set; } = new();
}
