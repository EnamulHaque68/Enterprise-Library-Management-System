using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Settings;

public interface ILibraryPolicyService
{
    Task<Result<LibraryPolicyDto>> GetPolicyAsync(Guid? branchId = null, CancellationToken ct = default);
    Task<Result<LibraryPolicyDto>> UpdatePolicyAsync(UpdateLibraryPolicyRequest request, Guid? branchId = null, CancellationToken ct = default);
}
