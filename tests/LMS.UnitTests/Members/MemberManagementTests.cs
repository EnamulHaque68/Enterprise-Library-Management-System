using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Domain.Entities.Library;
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

public class MemberManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly MemberIdGenerator _idGenerator;
    private readonly MemberService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _membershipTypeId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public MemberManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Members_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");
        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "librarian" };
        _dbContext = new LmsDbContext(options, _tenantContext);

        _idGenerator = new MemberIdGenerator(_dbContext, _tenantContext, NullLogger<MemberIdGenerator>.Instance);
        _service = new MemberService(_dbContext, _tenantContext, _currentUser, _idGenerator, NullLogger<MemberService>.Instance);

        // Seed membership type
        _dbContext.MembershipTypes.Add(new MembershipType(_membershipTypeId, _tenantId)
        {
            Name = "Standard Patron",
            Code = "STANDARD",
            DurationMonths = 12,
            MaxSimultaneousLoans = 5,
            MaxFineThreshold = 20.00m,
            IsActive = true
        });
        _dbContext.SaveChanges();
    }

    [Fact]
    public async Task CreateMemberAsync_WithValidData_ReturnsSuccess()
    {
        var request = new CreateMemberRequest
        {
            FirstName = "Grace",
            LastName = "Hopper",
            Email = "grace.hopper@navy.mil",
            MembershipTypeId = _membershipTypeId,
            MemberCategory = "Faculty"
        };

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.MembershipNumber.Should().StartWith("MEM-");
        result.Value.FullName.Should().Be("Grace Hopper");
        result.Value.Status.Should().Be("Active");
        result.Value.MembershipExpiryDate.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public async Task CreateMemberAsync_WithDuplicateEmail_ReturnsConflict()
    {
        var req1 = new CreateMemberRequest
        {
            FirstName = "Ada",
            LastName = "Lovelace",
            Email = "ada@computing.org",
            MembershipTypeId = _membershipTypeId
        };
        await _service.CreateAsync(req1);

        var req2 = new CreateMemberRequest
        {
            FirstName = "Augusta",
            LastName = "King",
            Email = "ada@computing.org", // duplicate
            MembershipTypeId = _membershipTypeId
        };
        var result = await _service.CreateAsync(req2);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.DuplicateEmail");
    }

    [Fact]
    public async Task CreateMemberAsync_WithInitialCardBarcode_IssuesPrimaryCard()
    {
        var request = new CreateMemberRequest
        {
            FirstName = "Alan",
            LastName = "Turing",
            Email = "alan@enigma.org",
            MembershipTypeId = _membershipTypeId,
            InitialCardBarcode = "CARD-ALAN-01"
        };

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.PrimaryCardBarcode.Should().Be("CARD-ALAN-01");

        var card = await _dbContext.LibraryCards.FirstOrDefaultAsync(c => c.Barcode == "CARD-ALAN-01");
        card.Should().NotBeNull();
        card!.IsPrimary.Should().BeTrue();
        card.Status.Should().Be("Active");
    }

    [Fact]
    public async Task UpdateMemberAsync_WithValidData_UpdatesProperties()
    {
        var created = await _service.CreateAsync(new CreateMemberRequest
        {
            FirstName = "Claude",
            LastName = "Shannon",
            Email = "claude@bell.com",
            MembershipTypeId = _membershipTypeId
        });

        var updateReq = new UpdateMemberRequest
        {
            FirstName = "Claude Elwood",
            LastName = "Shannon",
            Email = "claude.shannon@mit.edu",
            PhoneNumber = "+1555123456",
            MemberCategory = "Faculty",
            MembershipTypeId = _membershipTypeId
        };

        var result = await _service.UpdateAsync(created.Value.Id, updateReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.FirstName.Should().Be("Claude Elwood");
        result.Value.Email.Should().Be("claude.shannon@mit.edu");
        result.Value.PhoneNumber.Should().Be("+1555123456");
    }

    [Fact]
    public async Task ChangeStatusAsync_WithValidStatus_RecordsStatusHistory()
    {
        var created = await _service.CreateAsync(new CreateMemberRequest
        {
            FirstName = "Donald",
            LastName = "Knuth",
            Email = "knuth@stanford.edu",
            MembershipTypeId = _membershipTypeId
        });

        var result = await _service.ChangeStatusAsync(created.Value.Id, new ChangeMemberStatusRequest
        {
            NewStatus = "Suspended",
            Reason = "Investigation into unreturned historical manuscripts"
        });

        result.IsSuccess.Should().BeTrue();

        var member = await _dbContext.Members
            .Include(m => m.StatusHistories)
            .FirstOrDefaultAsync(m => m.Id == created.Value.Id);

        member!.Status.Should().Be("Suspended");
        member.StatusHistories.Should().Contain(sh => sh.NewStatus == "Suspended" && sh.Reason.Contains("manuscripts"));
    }

    [Fact]
    public async Task ChangeStatusAsync_WithInvalidStatus_ReturnsValidationError()
    {
        var created = await _service.CreateAsync(new CreateMemberRequest
        {
            FirstName = "Edsger",
            LastName = "Dijkstra",
            Email = "dijkstra@utexas.edu",
            MembershipTypeId = _membershipTypeId
        });

        var result = await _service.ChangeStatusAsync(created.Value.Id, new ChangeMemberStatusRequest
        {
            NewStatus = "BogusStatus",
            Reason = "Test"
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Status.Invalid");
    }

    [Fact]
    public async Task LinkUserAccountAsync_WhenValidUser_LinksAccount()
    {
        var user = new User { TenantId = _tenantId, Username = "aturing", Email = "alan@cambridge.edu" };
        await _dbContext.Users.AddAsync(user);

        var member = await _service.CreateAsync(new CreateMemberRequest
        {
            FirstName = "Alan",
            LastName = "Turing",
            Email = "alan@cambridge.edu",
            MembershipTypeId = _membershipTypeId
        });
        await _dbContext.SaveChangesAsync();

        var linkResult = await _service.LinkUserAccountAsync(member.Value.Id, new LinkUserAccountRequest { UserId = user.Id });

        linkResult.IsSuccess.Should().BeTrue();

        var updated = await _service.GetByIdAsync(member.Value.Id);
        updated.Value.HasPortalAccess.Should().BeTrue();
        updated.Value.UserId.Should().Be(user.Id);
    }

    [Fact]
    public async Task DeleteMemberAsync_WhenActiveLoans_PreventsDeletion()
    {
        var member = new Member(_tenantId)
        {
            FirstName = "John",
            LastName = "von Neumann",
            Email = "jvn@ias.edu",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-2026-JVN",
            TotalActiveLoans = 2
        };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        var result = await _service.DeleteAsync(member.Id);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.HasActiveLoans");
    }

    [Fact]
    public async Task DeleteMemberAsync_WhenNoObligations_SoftDeletesMemberAndCards()
    {
        var created = await _service.CreateAsync(new CreateMemberRequest
        {
            FirstName = "Tim",
            LastName = "Berners-Lee",
            Email = "timbl@w3c.org",
            MembershipTypeId = _membershipTypeId,
            InitialCardBarcode = "CARD-TIMBL"
        });

        var result = await _service.DeleteAsync(created.Value.Id);

        result.IsSuccess.Should().BeTrue();

        var deleted = await _dbContext.Members.IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Id == created.Value.Id);
        deleted!.IsDeleted.Should().BeTrue();

        var deletedCard = await _dbContext.LibraryCards.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Barcode == "CARD-TIMBL");
        deletedCard!.IsDeleted.Should().BeTrue();
    }
}
