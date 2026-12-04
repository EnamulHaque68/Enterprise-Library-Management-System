using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Infrastructure.Auth;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Identity;
using LMS.BuildingBlocks.MultiTenancy.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace LMS.UnitTests.Identity;

public class UserInvitationTests
{
    private readonly PasswordHasherService _passwordHasher;

    public UserInvitationTests()
    {
        var passwordOptions = Options.Create(new PasswordPolicyOptions());
        _passwordHasher = new PasswordHasherService(passwordOptions);
    }

    private LmsDbContext CreateContext(string dbName, TenantContext? tenantContext = null)
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new LmsDbContext(options, tenantContext);
    }

    [Fact]
    public async Task CreateInvitationAsync_ShouldGenerateValidTokenWithSevenDayExpiry()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "INST01", "Institution 1");

        var roleId = Guid.NewGuid();
        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Roles.AddAsync(new Role(roleId)
            {
                Name = "Librarian",
                NormalizedName = "LIBRARIAN",
                Scope = "Branch",
                TenantId = tenantId
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var service = new UserInvitationService(context, tenantContext, mockUser, _passwordHasher, NullLogger<UserInvitationService>.Instance);

        var request = new CreateInvitationRequest
        {
            Email = "invitee@inst.edu",
            RoleId = roleId
        };

        var result = await service.CreateInvitationAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Token.Should().NotBeNullOrWhiteSpace();
        result.Value.ExpiresAtUtc.Should().BeAfter(DateTime.UtcNow.AddDays(6));
        result.Value.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task AcceptInvitationAsync_ShouldCreateUserAndMarkInvitationUsed()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "INST01", "Institution 1");

        var roleId = Guid.NewGuid();
        var token = "secret_invite_token_1234567890";

        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Roles.AddAsync(new Role(roleId)
            {
                Name = "Member",
                NormalizedName = "MEMBER",
                Scope = "Branch",
                TenantId = tenantId
            });

            await seedContext.UserInvitations.AddAsync(new UserInvitation
            {
                TenantId = tenantId,
                Email = "patron@inst.edu",
                NormalizedEmail = "PATRON@INST.EDU",
                RoleId = roleId,
                Token = token,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(3),
                IsAccepted = false,
                IsRevoked = false
            });

            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser();
        var service = new UserInvitationService(context, tenantContext, mockUser, _passwordHasher, NullLogger<UserInvitationService>.Instance);

        var acceptRequest = new AcceptInvitationRequest
        {
            Token = token,
            Username = "patron01",
            Password = "Password123!",
            FirstName = "Patron",
            LastName = "User",
            PhoneNumber = "+1555987654"
        };

        var result = await service.AcceptInvitationAsync(acceptRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.Username.Should().Be("patron01");
        result.Value.Email.Should().Be("patron@inst.edu");
        result.Value.Roles.Should().Contain("Member");

        // Verify invitation cannot be reused
        var secondAttempt = await service.AcceptInvitationAsync(acceptRequest);
        secondAttempt.IsSuccess.Should().BeFalse();
        secondAttempt.Error.Code.Should().Be("Invitation.Invalid");
    }

    [Fact]
    public async Task RevokeInvitationAsync_ShouldPreventAcceptance()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "INST01", "Institution 1");

        var inviteId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var token = "revokable_token_abc";

        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Roles.AddAsync(new Role(roleId) { Name = "Librarian", NormalizedName = "LIBRARIAN", Scope = "Branch", TenantId = tenantId });
            await seedContext.UserInvitations.AddAsync(new UserInvitation(inviteId)
            {
                TenantId = tenantId,
                Email = "revoked@inst.edu",
                NormalizedEmail = "REVOKED@INST.EDU",
                RoleId = roleId,
                Token = token,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(2),
                IsAccepted = false,
                IsRevoked = false
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var service = new UserInvitationService(context, tenantContext, mockUser, _passwordHasher, NullLogger<UserInvitationService>.Instance);

        var revokeResult = await service.RevokeInvitationAsync(inviteId);
        revokeResult.IsSuccess.Should().BeTrue();

        var acceptResult = await service.AcceptInvitationAsync(new AcceptInvitationRequest
        {
            Token = token,
            Username = "revokeduser",
            Password = "Password123!",
            FirstName = "Revoked",
            LastName = "User"
        });

        acceptResult.IsSuccess.Should().BeFalse();
        acceptResult.Error.Code.Should().Be("Invitation.Invalid");
    }
}
