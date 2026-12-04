using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Inventory;

public interface IBookCopyService
{
    Task<Result<PagedList<BookCopyDto>>> GetPagedAsync(BookCopyFilterRequest request, CancellationToken ct = default);
    Task<Result<BookCopyDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<BookCopyDto>> GetByBarcodeAsync(string barcode, CancellationToken ct = default);
    Task<Result<BookCopyDto>> GetByAccessionNumberAsync(string accessionNumber, CancellationToken ct = default);
    Task<Result<IReadOnlyList<BookCopyDto>>> GetCopiesByBookIdAsync(Guid bookId, CancellationToken ct = default);
    Task<Result<BookCopyDto>> CreateAsync(CreateBookCopyRequest request, CancellationToken ct = default);
    Task<Result<BookCopyDto>> UpdateAsync(Guid id, UpdateBookCopyRequest request, CancellationToken ct = default);
    Task<Result<BookCopyDto>> UpdateStatusAsync(Guid id, UpdateCopyStatusRequest request, CancellationToken ct = default);
    Task<Result<BookCopyDto>> UpdateConditionAsync(Guid id, UpdateCopyConditionRequest request, CancellationToken ct = default);
    Task<Result<BookCopyDto>> MoveCopyAsync(Guid id, MoveCopyRequest request, CancellationToken ct = default);
    Task<Result<BookCopyDto>> WithdrawCopyAsync(Guid id, WithdrawCopyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CopyStatusHistoryDto>>> GetStatusHistoryAsync(Guid copyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<InventoryTransactionDto>>> GetTransactionsAsync(Guid copyId, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IAccessionService
{
    Task<Result<PagedList<AccessionRecordDto>>> GetPagedAccessionsAsync(AccessionFilterRequest request, CancellationToken ct = default);
    Task<Result<AccessionRecordDto>> GetAccessionByNumberAsync(string accessionNumber, CancellationToken ct = default);
    Task<Result<string>> GenerateAccessionNumberAsync(string prefix = "ACC", int? year = null, CancellationToken ct = default);
    Task<Result<BookCopyDto>> RegisterAccessionAsync(RegisterAccessionRequest request, CancellationToken ct = default);
}

public interface IBarcodeService
{
    Task<Result<BarcodeDetailsDto>> GetBarcodeDetailsAsync(string barcode, CancellationToken ct = default);
    Task<Result<BookCopyDto>> AssignBarcodeAsync(AssignBarcodeRequest request, CancellationToken ct = default);
    Task<Result<BarcodePrintLabelDto>> GenerateBarcodeLabelAsync(string barcode, CancellationToken ct = default);
    bool IsValidBarcode(string barcode);
}

public interface IPhysicalLocationService
{
    Task<Result<IReadOnlyList<PhysicalLocationDto>>> GetLocationsAsync(PhysicalLocationFilterRequest request, CancellationToken ct = default);
    Task<Result<PhysicalLocationDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PhysicalLocationDto>> CreateLocationAsync(CreatePhysicalLocationRequest request, CancellationToken ct = default);
    Task<Result<PhysicalLocationDto>> UpdateLocationAsync(Guid id, UpdatePhysicalLocationRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<BookCopyDto>>> GetCopiesAtLocationAsync(Guid locationId, CancellationToken ct = default);
    Task<Result> DeleteLocationAsync(Guid id, CancellationToken ct = default);
}

public interface IInventoryTransactionService
{
    Task<Result<PagedList<InventoryTransactionDto>>> GetTransactionsAsync(InventoryTransactionFilterRequest request, CancellationToken ct = default);
    Task<Result<InventoryTransactionDto>> RecordAdjustmentAsync(CreateInventoryAdjustmentRequest request, CancellationToken ct = default);
    Task<Result<InventorySummaryDto>> GetInventorySummaryAsync(CancellationToken ct = default);
}

public interface IStocktakeService
{
    Task<Result<PagedList<StocktakeSessionDto>>> GetStocktakesAsync(StocktakeFilterRequest request, CancellationToken ct = default);
    Task<Result<StocktakeSessionDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<StocktakeSessionDto>> CreateStocktakeAsync(CreateStocktakeRequest request, CancellationToken ct = default);
    Task<Result<StocktakeItemDto>> ScanItemAsync(Guid sessionId, ScanStocktakeItemRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<StocktakeItemDto>>> GetDiscrepanciesAsync(Guid sessionId, CancellationToken ct = default);
    Task<Result<StocktakeSessionDto>> FinalizeStocktakeAsync(Guid sessionId, FinalizeStocktakeRequest request, CancellationToken ct = default);
}
