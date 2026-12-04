using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Analytics;

public interface IAnalyticsService
{
    Task<Result<CirculationAnalyticsDto>> GetCirculationAnalyticsAsync(DateTime? fromDate = null, DateTime? toDate = null, Guid? branchId = null, CancellationToken ct = default);
    Task<Result<CatalogAnalyticsDto>> GetCatalogAnalyticsAsync(Guid? branchId = null, CancellationToken ct = default);
    Task<Result<MemberAnalyticsDto>> GetMemberAnalyticsAsync(CancellationToken ct = default);
    Task<Result<FinancialAnalyticsDto>> GetFinancialAnalyticsAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken ct = default);
    Task<Result<DigitalAndEventsAnalyticsDto>> GetDigitalAndEventsAnalyticsAsync(CancellationToken ct = default);
    Task<Result<ComprehensiveAnalyticsDto>> GetComprehensiveAnalyticsAsync(DateTime? fromDate = null, DateTime? toDate = null, Guid? branchId = null, CancellationToken ct = default);
}
