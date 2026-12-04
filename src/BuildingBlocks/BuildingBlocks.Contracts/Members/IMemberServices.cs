using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Members;

public interface IMemberService
{
    Task<Result<PagedList<MemberDto>>> GetPagedMembersAsync(MemberFilterRequest request, CancellationToken ct = default);
    Task<Result<MemberDetailDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<MemberDetailDto>> GetByMembershipNumberAsync(string membershipNumber, CancellationToken ct = default);
    Task<Result<MemberDetailDto>> GetByBarcodeAsync(string barcode, CancellationToken ct = default);
    Task<Result<MemberDto>> CreateAsync(CreateMemberRequest request, CancellationToken ct = default);
    Task<Result<MemberDto>> UpdateAsync(Guid id, UpdateMemberRequest request, CancellationToken ct = default);
    Task<Result<bool>> ChangeStatusAsync(Guid id, ChangeMemberStatusRequest request, CancellationToken ct = default);
    Task<Result<bool>> LinkUserAccountAsync(Guid id, LinkUserAccountRequest request, CancellationToken ct = default);
    Task<Result<bool>> UnlinkUserAccountAsync(Guid id, CancellationToken ct = default);
    Task<Result<MemberEligibilityDto>> ValidateEligibilityAsync(Guid id, CancellationToken ct = default);
    Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface ILibraryCardService
{
    Task<Result<IReadOnlyList<LibraryCardDto>>> GetCardsByMemberIdAsync(Guid memberId, CancellationToken ct = default);
    Task<Result<LibraryCardDto>> IssueCardAsync(IssueLibraryCardRequest request, CancellationToken ct = default);
    Task<Result<bool>> UpdateCardStatusAsync(Guid cardId, UpdateLibraryCardStatusRequest request, CancellationToken ct = default);
    Task<Result<LibraryCardDto>> GetCardByBarcodeAsync(string barcode, CancellationToken ct = default);
}

public interface IMembershipTypeService
{
    Task<Result<IReadOnlyList<MembershipTypeDto>>> GetMembershipTypesAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<Result<MembershipTypeDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<MembershipTypeDto>> CreateAsync(CreateMembershipTypeRequest request, CancellationToken ct = default);
    Task<Result<MembershipTypeDto>> UpdateAsync(Guid id, UpdateMembershipTypeRequest request, CancellationToken ct = default);
    Task<Result<bool>> ToggleStatusAsync(Guid id, CancellationToken ct = default);
}

public interface IMembershipLifecycleService
{
    Task<Result<MembershipRenewalDto>> RenewMembershipAsync(Guid memberId, RenewMembershipRequest request, CancellationToken ct = default);
    Task<Result<int>> ProcessExpiredMembershipsAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<MembershipRenewalDto>>> GetRenewalHistoryAsync(Guid memberId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<MemberStatusHistoryDto>>> GetStatusHistoryAsync(Guid memberId, CancellationToken ct = default);
}

public interface IMemberIdGenerator
{
    Task<string> GenerateMembershipNumberAsync(string prefix = "MEM", int? year = null, CancellationToken ct = default);
    Task<string> GenerateCardBarcodeAsync(string prefix = "CARD", CancellationToken ct = default);
}
