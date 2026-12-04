namespace LMS.BuildingBlocks.Contracts.Procurement;

public class ProcurementDashboardDto
{
    public int ActiveVendorsCount { get; set; }
    public int PendingRequestsCount { get; set; }
    public int OpenOrdersCount { get; set; }
    public int CompletedOrdersCount { get; set; }
    public decimal TotalSpentThisMonth { get; set; }
    public decimal TotalSpentAllTime { get; set; }
    public IReadOnlyList<PurchaseOrderDto> RecentOrders { get; set; } = new List<PurchaseOrderDto>();
    public IReadOnlyList<GoodsReceiptDto> RecentReceipts { get; set; } = new List<GoodsReceiptDto>();
}
