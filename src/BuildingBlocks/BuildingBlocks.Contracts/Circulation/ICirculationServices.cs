using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Circulation;

public interface ICirculationService
{
    Task<Result<LoanDto>> IssueBookAsync(IssueBookRequest request, CancellationToken ct = default);
    Task<Result<LoanDto>> ReturnBookAsync(ReturnBookRequest request, CancellationToken ct = default);
    Task<Result<LoanDto>> RenewLoanAsync(RenewLoanRequest request, CancellationToken ct = default);
    Task<Result<LoanDetailDto>> GetLoanByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedList<LoanDto>>> GetPagedLoansAsync(LoanFilterRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<LoanDto>>> GetActiveLoansByMemberAsync(Guid memberId, CancellationToken ct = default);
    Task<Result<PagedList<LoanDto>>> GetOverdueLoansAsync(LoanFilterRequest request, CancellationToken ct = default);
    Task<Result<CirculationStatsDto>> GetCirculationStatsAsync(Guid? branchId = null, CancellationToken ct = default);
    Task<Result<int>> ProcessOverdueLoansAsync(CancellationToken ct = default);
}
