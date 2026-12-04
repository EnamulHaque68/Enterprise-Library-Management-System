using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Finance;

public interface IFinanceService
{
    Task<Result<FineChargeDto>> AssessFineAsync(AssessFineRequest request, CancellationToken ct = default);
    Task<Result<FineChargeDto>> WaiveFineAsync(Guid fineChargeId, WaiveFineRequest request, CancellationToken ct = default);
    Task<Result<PaymentDto>> RecordPaymentAsync(RecordPaymentRequest request, CancellationToken ct = default);
    Task<Result<FineChargeDetailDto>> GetFineByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedList<FineChargeDto>>> GetPagedFinesAsync(FineFilterRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<FineChargeDto>>> GetOutstandingFinesByMemberAsync(Guid memberId, CancellationToken ct = default);
    Task<Result<MemberFinancialSummaryDto>> GetMemberFinancialSummaryAsync(Guid memberId, CancellationToken ct = default);
    Task<Result<PaymentDetailDto>> GetPaymentByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedList<PaymentDto>>> GetPagedPaymentsAsync(PaymentFilterRequest request, CancellationToken ct = default);
    Task<Result<PaymentReceiptDto>> GetReceiptByPaymentIdAsync(Guid paymentId, CancellationToken ct = default);
    Task<Result<PaymentReceiptDto>> GetReceiptByNumberAsync(string receiptNumber, CancellationToken ct = default);
    Task<Result<FinanceStatsDto>> GetStatsAsync(CancellationToken ct = default);
    Task<Result<FineCalculationResultDto>> CalculateOverdueFineAsync(Guid loanId, DateTime? returnDateUtc = null, CancellationToken ct = default);
}
