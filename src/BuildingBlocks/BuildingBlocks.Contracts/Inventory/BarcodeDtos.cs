namespace LMS.BuildingBlocks.Contracts.Inventory;

public class BarcodeDetailsDto
{
    public string Barcode { get; set; } = string.Empty;
    public Guid BookCopyId { get; set; }
    public string AccessionNumber { get; set; } = string.Empty;
    public Guid BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? BookISBN { get; set; }
    public string? ClassificationNumber { get; set; }
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string? LocationName { get; set; }
    public string Status { get; set; } = "Available";
    public string Condition { get; set; } = "Good";
}

public class AssignBarcodeRequest
{
    public Guid BookCopyId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public class BarcodePrintLabelDto
{
    public string Barcode { get; set; } = string.Empty;
    public string AccessionNumber { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public string? AuthorName { get; set; }
    public string? ClassificationNumber { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string Symbology { get; set; } = "Code128";
    public DateTime PrintedAtUtc { get; set; } = DateTime.UtcNow;
}
