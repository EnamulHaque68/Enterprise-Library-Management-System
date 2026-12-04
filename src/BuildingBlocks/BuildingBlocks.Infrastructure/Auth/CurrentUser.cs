using System.Security.Claims;
using LMS.BuildingBlocks.Contracts.Users;
using Microsoft.AspNetCore.Http;

namespace LMS.BuildingBlocks.Infrastructure.Auth;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public Guid? UserId
    {
        get
        {
            var idClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                       ?? User?.FindFirst("sub")?.Value;
            return Guid.TryParse(idClaim, out var id) ? id : null;
        }
    }

    public string? Username => User?.FindFirst(ClaimTypes.Name)?.Value 
                            ?? User?.FindFirst("name")?.Value;

    public string? Email => User?.FindFirst(ClaimTypes.Email)?.Value 
                         ?? User?.FindFirst("email")?.Value;

    public string? Role => User?.FindFirst(ClaimTypes.Role)?.Value 
                        ?? User?.FindFirst("role")?.Value;

    public Guid? BranchId
    {
        get
        {
            var branchClaim = User?.FindFirst("branch_id")?.Value;
            return Guid.TryParse(branchClaim, out var id) ? id : null;
        }
    }

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public IReadOnlyCollection<string> Permissions =>
        User?.FindAll("permission").Select(c => c.Value).Distinct(StringComparer.OrdinalIgnoreCase).ToList() 
        ?? new List<string>();
}
