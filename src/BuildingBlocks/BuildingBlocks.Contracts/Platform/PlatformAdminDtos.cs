namespace LMS.BuildingBlocks.Contracts.Platform;

public class PlatformTenantDetailDto
{
    public Guid TenantId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string SubscriptionPlan { get; set; } = "Standard";
    public string Status { get; set; } = "Active"; // Active, Suspended, Archived
    public string AdminEmail { get; set; } = string.Empty;
    public string? CustomDomain { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public int InstitutionsCount { get; set; }
    public int LibrariesCount { get; set; }
    public int BranchesCount { get; set; }
    public int UsersCount { get; set; }
    public int BooksCount { get; set; }
    public int CopiesCount { get; set; }
}

public class UpdateTenantStatusRequest
{
    public string Status { get; set; } = "Active"; // Active, Suspended, Archived
    public string Reason { get; set; } = string.Empty;
}

public class PlatformSystemDiagnosticsDto
{
    public string RuntimeVersion { get; set; } = string.Empty;
    public string FrameworkDescription { get; set; } = string.Empty;
    public string MachineName { get; set; } = string.Empty;
    public string OsArchitecture { get; set; } = string.Empty;
    public TimeSpan ServerUptime { get; set; }
    public double DatabaseLatencyMs { get; set; }
    public int TotalTenants { get; set; }
    public int ActiveTenants { get; set; }
    public int SuspendedTenants { get; set; }
    public int TotalInstitutions { get; set; }
    public int TotalPlatformUsers { get; set; }
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
