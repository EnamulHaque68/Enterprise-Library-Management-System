using LMS.BuildingBlocks.Domain.Entities;

namespace LMS.BuildingBlocks.Domain.Entities.Integrations;

public class ImportRowError : BaseTenantEntity
{
    public Guid ImportJobId { get; set; }
    public int RowNumber { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string? RawValue { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public string Severity { get; set; } = "Error"; // Error, Warning

    public ImportJob? ImportJob { get; set; }

    public ImportRowError() : base() { }
    public ImportRowError(Guid tenantId) : base(tenantId) { }
    public ImportRowError(Guid id, Guid tenantId) : base(id, tenantId) { }
}
