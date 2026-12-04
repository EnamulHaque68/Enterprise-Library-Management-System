namespace LMS.BuildingBlocks.Contracts.Inventory;

public class PagedList<T>
{
    public IReadOnlyCollection<T> Items { get; set; } = new List<T>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public PagedList() { }

    public PagedList(IReadOnlyCollection<T> items, int count, int pageNumber, int pageSize)
    {
        Items = items;
        TotalCount = count;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }
}

public class BookCopyDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? BookISBN { get; set; }
    public string? BookEdition { get; set; }
    public string? ClassificationNumber { get; set; }
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public Guid? LocationId { get; set; }
    public string? LocationCode { get; set; }
    public string? LocationName { get; set; }
    public string AccessionNumber { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string Status { get; set; } = "Available";
    public string Condition { get; set; } = "Good";
    public decimal Price { get; set; }
    public DateTime AcquisitionDate { get; set; }
    public string? AcquisitionSource { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class CreateBookCopyRequest
{
    public Guid BookId { get; set; }
    public Guid BranchId { get; set; }
    public Guid? LocationId { get; set; }
    public string? AccessionNumber { get; set; }
    public string? Barcode { get; set; }
    public string Condition { get; set; } = "Good";
    public decimal Price { get; set; }
    public DateTime? AcquisitionDate { get; set; }
    public string? AcquisitionSource { get; set; }
    public string? Notes { get; set; }
}

public class UpdateBookCopyRequest
{
    public Guid? LocationId { get; set; }
    public string Condition { get; set; } = "Good";
    public decimal Price { get; set; }
    public string? AcquisitionSource { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateCopyStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? Notes { get; set; }
}

public class UpdateCopyConditionRequest
{
    public string Condition { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? Notes { get; set; }
}

public class MoveCopyRequest
{
    public Guid DestinationBranchId { get; set; }
    public Guid? DestinationLocationId { get; set; }
    public string? Reason { get; set; }
    public string? Notes { get; set; }
}

public class WithdrawCopyRequest
{
    public string Reason { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class BookCopyFilterRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public Guid? BookId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? LocationId { get; set; }
    public string? Status { get; set; }
    public string? Condition { get; set; }
    public string? Barcode { get; set; }
    public string? AccessionNumber { get; set; }
}

public class CopyStatusHistoryDto
{
    public Guid Id { get; set; }
    public Guid BookCopyId { get; set; }
    public string FromStatus { get; set; } = string.Empty;
    public string ToStatus { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? ChangedBy { get; set; }
    public DateTime ChangedAtUtc { get; set; }
}
