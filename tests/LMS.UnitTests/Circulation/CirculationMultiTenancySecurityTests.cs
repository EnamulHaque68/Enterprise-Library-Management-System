using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Infrastructure.Circulation;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Circulation;

public class CirculationMultiTenancySecurityTests
{
    private readonly LmsDbContext _dbContextTenantA;
    private readonly LmsDbContext _dbContextTenantB;
    private readonly TenantContext _tenantContextA;
    private readonly TenantContext _tenantContextB;
    private readonly MockCurrentUser _currentUser;
    private readonly CirculationService _serviceA;
    private readonly CirculationService _serviceB;
    private readonly Guid _tenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Guid _tenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public CirculationMultiTenancySecurityTests()
    {
        var dbName = $"LmsTestDb_Circ_TenantSec_{Guid.NewGuid()}";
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

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "librarian" };

        _dbContextTenantA = new LmsDbContext(optionsA, _tenantContextA);
        _dbContextTenantB = new LmsDbContext(optionsB, _tenantContextB);

        _serviceA = new CirculationService(_dbContextTenantA, _tenantContextA, _currentUser, NullLogger<CirculationService>.Instance);
        _serviceB = new CirculationService(_dbContextTenantB, _tenantContextB, _currentUser, NullLogger<CirculationService>.Instance);
    }

    private static async Task<(Branch branch, Member member, BookCopy copy)> SeedTenantFixturesAsync(LmsDbContext dbContext, Guid tenantId, string prefix)
    {
        var branch = new Branch(tenantId) { Name = $"Branch {prefix}", Code = $"BR-{prefix}" };
        var mt = new MembershipType(tenantId) { Name = $"Tier {prefix}", Code = $"TIER-{prefix}", IsActive = true };
        var book = new Book(tenantId) { Title = $"Title {prefix}", ISBN13 = $"97800000000{prefix}" };
        await dbContext.Branches.AddAsync(branch);
        await dbContext.MembershipTypes.AddAsync(mt);
        await dbContext.Books.AddAsync(book);

        var member = new Member(tenantId)
        {
            FirstName = $"First{prefix}",
            LastName = $"Last{prefix}",
            Email = $"user{prefix}@example.com",
            MembershipNumber = $"MEM-{prefix}-01",
            MembershipTypeId = mt.Id,
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(6)
        };
        await dbContext.Members.AddAsync(member);

        var copy = new BookCopy(tenantId)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            Barcode = $"BAR-{prefix}-01",
            AccessionNumber = $"ACC-{prefix}-01",
            Status = "Available",
            Condition = "Good",
            IsActive = true
        };
        await dbContext.BookCopies.AddAsync(copy);
        await dbContext.SaveChangesAsync();

        return (branch, member, copy);
    }

    [Fact]
    public async Task IssueBookAsync_WithoutTenantContext_ReturnsValidationFailure()
    {
        _tenantContextA.Clear();

        var request = new IssueBookRequest
        {
            MemberId = Guid.NewGuid(),
            BookCopyId = Guid.NewGuid()
        };

        var result = await _serviceA.IssueBookAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Tenant.Required");
    }

    [Fact]
    public async Task IssueBookAsync_WhenAttemptingCrossTenantBorrowing_ReturnsNotFound()
    {
        // Seed Tenant B member and copy via Tenant B's DbContext
        var (_, memberB, copyB) = await SeedTenantFixturesAsync(_dbContextTenantB, _tenantB, "B");

        // While in Tenant A context, try to issue Tenant B's copy or member
        var request = new IssueBookRequest
        {
            MemberId = memberB.Id,
            BookCopyId = copyB.Id
        };

        var result = await _serviceA.IssueBookAsync(request);

        // Under tenant isolation query filters, Tenant B records are invisible to Tenant A
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.NotFound");
    }

    [Fact]
    public async Task ReturnBookAsync_CrossTenantLoan_ReturnsNotFoundDueToIsolation()
    {
        var (branchB, memberB, copyB) = await SeedTenantFixturesAsync(_dbContextTenantB, _tenantB, "B");

        var loanB = new Loan(_tenantB)
        {
            BookCopyId = copyB.Id,
            MemberId = memberB.Id,
            BranchId = branchB.Id,
            Status = "Active",
            LoanDateUtc = DateTime.UtcNow.AddDays(-2),
            DueDateUtc = DateTime.UtcNow.AddDays(12)
        };
        await _dbContextTenantB.Loans.AddAsync(loanB);
        await _dbContextTenantB.SaveChangesAsync();

        // Acting as Tenant A
        var request = new ReturnBookRequest
        {
            LoanId = loanB.Id
        };

        var result = await _serviceA.ReturnBookAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Loan.NotFound");
    }

    [Fact]
    public async Task GetPagedLoansAsync_OnlyReturnsLoansForCurrentTenant()
    {
        var (branchA, memberA, copyA) = await SeedTenantFixturesAsync(_dbContextTenantA, _tenantA, "A");
        var loanA = new Loan(_tenantA)
        {
            BookCopyId = copyA.Id,
            MemberId = memberA.Id,
            BranchId = branchA.Id,
            Status = "Active",
            LoanDateUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(14)
        };
        await _dbContextTenantA.Loans.AddAsync(loanA);
        await _dbContextTenantA.SaveChangesAsync();

        var (branchB, memberB, copyB) = await SeedTenantFixturesAsync(_dbContextTenantB, _tenantB, "B");
        var loanB = new Loan(_tenantB)
        {
            BookCopyId = copyB.Id,
            MemberId = memberB.Id,
            BranchId = branchB.Id,
            Status = "Active",
            LoanDateUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(14)
        };
        await _dbContextTenantB.Loans.AddAsync(loanB);
        await _dbContextTenantB.SaveChangesAsync();

        var result = await _serviceA.GetPagedLoansAsync(new LoanFilterRequest());

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().ContainSingle(l => l.Id == loanA.Id);
        result.Value.Items.Should().NotContain(l => l.Id == loanB.Id);
    }
}
