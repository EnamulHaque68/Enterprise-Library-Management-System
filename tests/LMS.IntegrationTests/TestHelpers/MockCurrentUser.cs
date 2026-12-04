using LMS.BuildingBlocks.Contracts.Users;

namespace LMS.IntegrationTests.TestHelpers;

public class MockCurrentUser : ICurrentUser
{
    public Guid? UserId { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }
    public Guid? BranchId { get; set; }
    public bool IsAuthenticated { get; set; } = true;
    public IReadOnlyCollection<string> Permissions { get; set; } = new List<string>();
}
