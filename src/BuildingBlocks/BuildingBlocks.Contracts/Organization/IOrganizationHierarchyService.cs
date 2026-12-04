using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Organization;

public interface IOrganizationHierarchyService
{
    Task<Result<OrganizationalHierarchyDto>> GetHierarchyAsync(CancellationToken cancellationToken = default);
}
