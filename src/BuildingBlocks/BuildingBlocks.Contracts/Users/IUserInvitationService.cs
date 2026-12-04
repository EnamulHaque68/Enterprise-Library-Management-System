using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Users;

public interface IUserInvitationService
{
    Task<Result<IReadOnlyCollection<UserInvitationDto>>> GetInvitationsAsync(CancellationToken cancellationToken = default);
    Task<Result<UserInvitationDto>> CreateInvitationAsync(CreateInvitationRequest request, CancellationToken cancellationToken = default);
    Task<Result<UserDetailDto>> AcceptInvitationAsync(AcceptInvitationRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> RevokeInvitationAsync(Guid id, CancellationToken cancellationToken = default);
}
