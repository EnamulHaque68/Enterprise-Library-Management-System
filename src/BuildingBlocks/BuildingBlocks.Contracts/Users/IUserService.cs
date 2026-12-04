using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Users;

public interface IUserService
{
    Task<Result<PagedList<UserSummaryDto>>> GetUsersAsync(UserFilterRequest request, CancellationToken cancellationToken = default);
    Task<Result<UserDetailDto>> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<UserDetailDto>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<Result<UserDetailDto>> UpdateUserAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateUserStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default);
    Task<Result<bool>> AssignRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default);
    Task<Result<bool>> RemoveRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyCollection<string>>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default);
}
