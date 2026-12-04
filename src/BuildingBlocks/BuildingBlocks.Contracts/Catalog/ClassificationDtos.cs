namespace LMS.BuildingBlocks.Contracts.Catalog;

public class ClassificationDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string System { get; set; } = "DDC";
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentClassificationId { get; set; }
    public string? ParentClassificationCode { get; set; }
    public bool IsActive { get; set; } = true;
    public int BookCount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class CreateClassificationRequest
{
    public string System { get; set; } = "DDC";
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentClassificationId { get; set; }
}

public class UpdateClassificationRequest
{
    public string System { get; set; } = "DDC";
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentClassificationId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ClassificationFilterRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public string? System { get; set; }
    public Guid? ParentClassificationId { get; set; }
    public bool? IsActive { get; set; }
}
