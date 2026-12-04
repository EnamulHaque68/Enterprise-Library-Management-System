namespace LMS.BuildingBlocks.Contracts.Inventory;

public class AccessionRecordDto
{
    public Guid BookCopyId { get; set; }
    public string AccessionNumber { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public Guid BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? BookISBN { get; set; }
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public Guid? LocationId { get; set; }
    public string? LocationName { get; set; }
    public string Status { get; set; } = "Available";
    public string Condition { get; set; } = "Good";
    public decimal Price { get; set; }
    public DateTime AcquisitionDate { get; set; }
    public string? AcquisitionSource { get; set; }
    public DateTime RegisteredAtUtc { get; set; }
}

public class AccessionFilterRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public Guid? BranchId { get; set; }
    public int? Year { get; set; }
    public string? Prefix { get; set; }
}

public class GenerateAccessionNumberRequest
{
    public string Prefix { get; set; } = "ACC";
    public int? Year { get; set; }
}

public class RegisterAccessionRequest
{
    public Guid BookId { get; set; }
    public Guid BranchId { get; set; }
    public Guid? LocationId { get; set; }
    public string? CustomAccessionNumber { get; set; }
    public string? CustomBarcode { get; set; }
    public decimal Price { get; set; }
    public string? AcquisitionSource { get; set; }
    public string Condition { get; set; } = "Good";
    public string? Notes { get; set; }
}
