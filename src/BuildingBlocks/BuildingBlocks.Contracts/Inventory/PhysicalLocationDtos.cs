namespace LMS.BuildingBlocks.Contracts.Inventory;

public class PhysicalLocationDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Floor { get; set; }
    public string? Aisle { get; set; }
    public string? Room { get; set; }
    public int CopyCount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class CreatePhysicalLocationRequest
{
    public Guid BranchId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Floor { get; set; }
    public string? Aisle { get; set; }
    public string? Room { get; set; }
}

public class UpdatePhysicalLocationRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Floor { get; set; }
    public string? Aisle { get; set; }
    public string? Room { get; set; }
}

public class PhysicalLocationFilterRequest
{
    public Guid? BranchId { get; set; }
    public string? Search { get; set; }
    public string? Floor { get; set; }
}
