using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Members;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Members;

public class MemberMultiTenancySecurityTests
{
    private readonly LmsDbContext _dbContextTenantA;
    private readonly LmsDbContext _dbContextTenantB;
    private readonly TenantContext _tenantContextA;
    private readonly TenantContext _tenantContextB;
    private readonly MockCurrentUser _currentUser;
    private readonly MemberService _serviceA;
    private readonly MemberService _serviceB;
    private readonly Guid _tenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Guid _tenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public MemberMultiTenancySecurityTests()
    {
        var dbName = $"LmsTestDb_TenantSecurity_{Guid.NewGuid()}";
        var optionsA = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        var optionsB = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        _tenantContextA = new TenantContext();
        _tenantContextA.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        _tenantContextB = new TenantContext();
        _tenantContextB.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "admin" };

        _dbContextTenantA = new LmsDbContext(optionsA, _tenantContextA);
        _dbContextTenantB = new LmsDbContext(optionsB, _tenantContextB);

        var idGenA = new MemberIdGenerator(_dbContextTenantA, _tenantContextA, NullLogger<MemberIdGenerator>.Instance);
        var idGenB = new MemberIdGenerator(_dbContextTenantB, _tenantContextB, NullLogger<MemberIdGenerator>.Instance);

        _serviceA = new MemberService(_dbContextTenantA, _tenantContextA, _currentUser, idGenA, NullLogger<MemberService>.Instance);
        _serviceB = new MemberService(_dbContextTenantB, _tenantContextB, _currentUser, idGenB, NullLogger<MemberService>.Instance);
    }

    [Fact]
    public async Task TenantIsolation_TenantACannotReadTenantBMembers()
    {
        var mtB = new MembershipType(_tenantB) { Name = "Beta Type", Code = "BETA_STD" };
        _dbContextTenantB.MembershipTypes.Add(mtB);
        var memberB = new Member(_tenantB)
        {
            FirstName = "Alice",
            LastName = "Beta",
            Email = "alice@beta.org",
            MembershipNumber = "MEM-BETA-01",
            MembershipTypeId = mtB.Id
        };
        _dbContextTenantB.Members.Add(memberB);
        await _dbContextTenantB.SaveChangesAsync();

        // Tenant A tries to read Tenant B's member by ID
        var result = await _serviceA.GetByIdAsync(memberB.Id);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.NotFound");
    }

    [Fact]
    public async Task TenantIsolation_TenantACannotUpdateTenantBMembers()
    {
        var mtB = new MembershipType(_tenantB) { Name = "Beta Type", Code = "BETA_STD" };
        _dbContextTenantB.MembershipTypes.Add(mtB);
        var memberB = new Member(_tenantB)
        {
            FirstName = "Bob",
            LastName = "Beta",
            Email = "bob@beta.org",
            MembershipNumber = "MEM-BETA-02",
            MembershipTypeId = mtB.Id
        };
        _dbContextTenantB.Members.Add(memberB);
        await _dbContextTenantB.SaveChangesAsync();

        // Tenant A tries to update Tenant B's member
        var updateResult = await _serviceA.UpdateAsync(memberB.Id, new UpdateMemberRequest
        {
            FirstName = "Hacked Bob",
            LastName = "Beta",
            Email = "hacked@alpha.com",
            MembershipTypeId = mtB.Id
        });

        updateResult.IsFailure.Should().BeTrue();
        updateResult.Error.Code.Should().Be("Member.NotFound");
    }

    [Fact]
    public async Task TenantIsolation_TenantACannotLinkTenantBUser()
    {
        // Seed user in Tenant B
        var userB = new User { TenantId = _tenantB, Username = "userb", Email = "userb@beta.org" };
        _dbContextTenantB.Users.Add(userB);

        // Seed member in Tenant A
        var mtA = new MembershipType(_tenantA) { Name = "Alpha Type", Code = "ALPHA_STD" };
        _dbContextTenantA.MembershipTypes.Add(mtA);
        var memberA = new Member(_tenantA)
        {
            FirstName = "Charlie",
            LastName = "Alpha",
            Email = "charlie@alpha.org",
            MembershipNumber = "MEM-ALPHA-01",
            MembershipTypeId = mtA.Id
        };
        _dbContextTenantA.Members.Add(memberA);
        await _dbContextTenantA.SaveChangesAsync();
        await _dbContextTenantB.SaveChangesAsync();

        // Tenant A tries to link Tenant B's user
        var linkResult = await _serviceA.LinkUserAccountAsync(memberA.Id, new LinkUserAccountRequest { UserId = userB.Id });

        linkResult.IsFailure.Should().BeTrue();
        linkResult.Error.Code.Should().Be("Tenant.CrossAccess");
    }

    [Fact]
    public async Task TenantIsolation_UniqueConstraintsAreScopedPerTenant()
    {
        var mtA = new MembershipType(_tenantA) { Name = "Alpha Type", Code = "SHARED_CODE" };
        var mtB = new MembershipType(_tenantB) { Name = "Beta Type", Code = "SHARED_CODE" };

        _dbContextTenantA.MembershipTypes.Add(mtA);
        _dbContextTenantB.MembershipTypes.Add(mtB);

        var memberA = new Member(_tenantA)
        {
            FirstName = "Shared",
            LastName = "Email",
            Email = "patron@university.edu",
            MembershipNumber = "MEM-2026-0001",
            MembershipTypeId = mtA.Id
        };
        var memberB = new Member(_tenantB)
        {
            FirstName = "Shared",
            LastName = "Email",
            Email = "patron@university.edu", // Identical email in Tenant B
            MembershipNumber = "MEM-2026-0001", // Identical number in Tenant B
            MembershipTypeId = mtB.Id
        };

        _dbContextTenantA.Members.Add(memberA);
        _dbContextTenantB.Members.Add(memberB);

        // Both tenants can coexist with the same membership number and email
        var saveA = await _dbContextTenantA.SaveChangesAsync();
        var saveB = await _dbContextTenantB.SaveChangesAsync();

        saveA.Should().BeGreaterThan(0);
        saveB.Should().BeGreaterThan(0);
    }
}
