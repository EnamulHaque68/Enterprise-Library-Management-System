namespace LMS.BuildingBlocks.Contracts.Organization;

public class OperatingHourDto
{
    public Guid Id { get; set; }
    public Guid BranchId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan OpenTime { get; set; }
    public TimeSpan CloseTime { get; set; }
    public bool IsClosed { get; set; }
    public string? SpecialNotes { get; set; }
}

public class CreateOperatingHourRequest
{
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan OpenTime { get; set; }
    public TimeSpan CloseTime { get; set; }
    public bool IsClosed { get; set; }
    public string? SpecialNotes { get; set; }
}

public class BranchDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid InstitutionId { get; set; }
    public string InstitutionName { get; set; } = string.Empty;
    public Guid LibraryId { get; set; }
    public string LibraryName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public bool IsMainBranch { get; set; }
    public string Status { get; set; } = "Active";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public List<OperatingHourDto> OperatingHours { get; set; } = new();
}

public class CreateBranchRequest
{
    public Guid LibraryId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public bool IsMainBranch { get; set; }
    public List<CreateOperatingHourRequest>? OperatingHours { get; set; }
}

public class UpdateBranchRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public bool IsMainBranch { get; set; }
}

public class UpdateBranchStatusRequest
{
    public string Status { get; set; } = "Active";
}

public class BranchFilterRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SearchTerm { get; set; }
    public Guid? InstitutionId { get; set; }
    public Guid? LibraryId { get; set; }
    public string? Status { get; set; }
    public bool? IsActive { get; set; }
}
