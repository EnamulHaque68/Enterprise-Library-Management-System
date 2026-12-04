using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Procurement;

public interface IProcurementService
{
    // Vendors
    Task<Result<PagedList<VendorDto>>> GetVendorsPagedAsync(VendorFilterRequest request, CancellationToken ct = default);
    Task<Result<VendorDto>> GetVendorByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<VendorDto>> CreateVendorAsync(CreateVendorRequest request, CancellationToken ct = default);
    Task<Result<VendorDto>> UpdateVendorAsync(Guid id, UpdateVendorRequest request, CancellationToken ct = default);
    Task<Result> DeactivateVendorAsync(Guid id, CancellationToken ct = default);

    // Acquisition / Purchase Requests
    Task<Result<PagedList<PurchaseRequestDto>>> GetPurchaseRequestsPagedAsync(PurchaseRequestFilterRequest request, CancellationToken ct = default);
    Task<Result<PurchaseRequestDto>> GetPurchaseRequestByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PurchaseRequestDto>> CreatePurchaseRequestAsync(CreatePurchaseRequestRequest request, CancellationToken ct = default);
    Task<Result<PurchaseRequestDto>> UpdatePurchaseRequestAsync(Guid id, UpdatePurchaseRequestRequest request, CancellationToken ct = default);
    Task<Result<PurchaseRequestDto>> ReviewPurchaseRequestAsync(Guid id, ReviewPurchaseRequestRequest request, CancellationToken ct = default);

    // Purchase Orders
    Task<Result<PagedList<PurchaseOrderDto>>> GetPurchaseOrdersPagedAsync(PurchaseOrderFilterRequest request, CancellationToken ct = default);
    Task<Result<PurchaseOrderDto>> GetPurchaseOrderByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PurchaseOrderDto>> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, CancellationToken ct = default);
    Task<Result<PurchaseOrderDto>> UpdatePurchaseOrderAsync(Guid id, UpdatePurchaseOrderRequest request, CancellationToken ct = default);
    Task<Result<PurchaseOrderDto>> SubmitPurchaseOrderAsync(Guid id, CancellationToken ct = default);
    Task<Result<PurchaseOrderDto>> ApprovePurchaseOrderAsync(Guid id, CancellationToken ct = default);
    Task<Result<PurchaseOrderDto>> IssuePurchaseOrderAsync(Guid id, CancellationToken ct = default);
    Task<Result<PurchaseOrderDto>> CancelPurchaseOrderAsync(Guid id, string? reason = null, CancellationToken ct = default);

    // Goods Receiving & Accessioning
    Task<Result<GoodsReceiptDto>> ReceivePurchaseOrderAsync(Guid purchaseOrderId, ReceivePurchaseOrderRequest request, CancellationToken ct = default);
    Task<Result<PagedList<GoodsReceiptDto>>> GetGoodsReceiptsPagedAsync(GoodsReceiptFilterRequest request, CancellationToken ct = default);
    Task<Result<GoodsReceiptDto>> GetGoodsReceiptByIdAsync(Guid id, CancellationToken ct = default);

    // Dashboard
    Task<Result<ProcurementDashboardDto>> GetDashboardSummaryAsync(CancellationToken ct = default);
}
