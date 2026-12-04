using FluentAssertions;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Finance;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Platform;
using LMS.BuildingBlocks.Domain.Entities.Reservations;
using LMS.BuildingBlocks.Infrastructure.Dashboards;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Dashboards;

public class DashboardServiceTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly DashboardService _service;
    private readonly Guid _tenantA = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _tenantB = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public DashboardServiceTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Dashboard_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "admin@alpha.org",
            Username = "admin",
            Role = "InstitutionAdmin"
        };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new DashboardService(
            _dbContext,
            _tenantContext,
            _currentUser,
            NullLogger<DashboardService>.Instance);
    }

    [Fact]
    public async Task GetPlatformAdminDashboardAsync_WhenUserIsSuperAdmin_ReturnsCrossTenantMetrics()
    {
        // Arrange
        _currentUser.Role = "SuperAdmin";

        var tenant1 = new Tenant { Code = "TEN_1", Name = "University of Tech", AdminEmail = "admin1@test.com", Status = "Active" };
        var tenant2 = new Tenant { Code = "TEN_2", Name = "City Public Library", AdminEmail = "admin2@test.com", Status = "Suspended" };
        await _dbContext.Tenants.AddRangeAsync(tenant1, tenant2);

        var inst1 = new Institution(_tenantA) { Name = "College of Science", Code = "COS-01" };
        await _dbContext.Institutions.AddAsync(inst1);
        await _dbContext.SaveChangesAsync();

        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var inst2 = new Institution(_tenantB) { Name = "Metro Library", Code = "MET-01" };
        await _dbContext.Institutions.AddAsync(inst2);
        await _dbContext.SaveChangesAsync();

        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        // Act
        var result = await _service.GetPlatformAdminDashboardAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalTenants.Should().BeGreaterOrEqualTo(2);
        result.Value.ActiveTenants.Should().BeGreaterOrEqualTo(1);
        result.Value.RecentTenants.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetPlatformAdminDashboardAsync_WhenUserIsNotSuperAdmin_ReturnsUnauthorizedFailure()
    {
        // Arrange
        _currentUser.Role = "Librarian";

        // Act
        var result = await _service.GetPlatformAdminDashboardAsync();

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Dashboard.Unauthorized");
    }

    [Fact]
    public async Task GetInstitutionAdminDashboardAsync_CalculatesTenantScopedKpis()
    {
        // Arrange
        var branch = new Branch(_tenantA) { Name = "Central Branch", Code = "BR-01" };
        await _dbContext.Branches.AddAsync(branch);

        var book = new Book(_tenantA) { Title = "Domain-Driven Design", ISBN13 = "9780321125217" };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantA) { BookId = book.Id, BranchId = branch.Id, Barcode = "BARCODE-001" };
        await _dbContext.BookCopies.AddAsync(copy);

        var member = new Member(_tenantA) { FirstName = "John", LastName = "Doe", MembershipNumber = "MEM-001", Email = "john@test.com", Status = "Active" };
        await _dbContext.Members.AddAsync(member);

        var fine = new FineCharge(_tenantA) { MemberId = member.Id, Amount = 15.00m, Reason = "Overdue", Status = "Unpaid" };
        await _dbContext.FineCharges.AddAsync(fine);

        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetInstitutionAdminDashboardAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCatalogTitles.Should().Be(1);
        result.Value.TotalPhysicalCopies.Should().Be(1);
        result.Value.TotalMembers.Should().Be(1);
        result.Value.TotalOutstandingFines.Should().Be(15.00m);
        result.Value.BranchSummaries.Should().HaveCount(1);
        result.Value.BranchSummaries.First().BranchName.Should().Be("Central Branch");
    }

    [Fact]
    public async Task GetLibrarianDashboardAsync_ReturnsBranchScopedDeskOperations()
    {
        // Arrange
        var branch = new Branch(_tenantA) { Name = "North Wing", Code = "NW-01" };
        await _dbContext.Branches.AddAsync(branch);

        _currentUser.Role = "Librarian";
        _currentUser.BranchId = branch.Id;

        var book = new Book(_tenantA) { Title = "Refactoring", ISBN13 = "9780201485677" };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantA) { BookId = book.Id, BranchId = branch.Id, Barcode = "BAR-REFACT-01" };
        await _dbContext.BookCopies.AddAsync(copy);

        var member = new Member(_tenantA) { FirstName = "Alice", LastName = "Smith", MembershipNumber = "MEM-002", Email = "alice@test.com", Status = "Active" };
        await _dbContext.Members.AddAsync(member);

        // Active overdue loan
        var loan = new Loan(_tenantA)
        {
            BookCopyId = copy.Id,
            MemberId = member.Id,
            BranchId = branch.Id,
            LoanDateUtc = DateTime.UtcNow.AddDays(-14),
            DueDateUtc = DateTime.UtcNow.AddDays(-3),
            Status = "Active"
        };
        await _dbContext.Loans.AddAsync(loan);

        // Ready hold on shelf
        var res = new Reservation(_tenantA)
        {
            BookId = book.Id,
            MemberId = member.Id,
            BranchId = branch.Id,
            Status = "ReadyForPickup",
            PickupDeadlineUtc = DateTime.UtcNow.AddDays(2)
        };
        await _dbContext.Reservations.AddAsync(res);

        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetLibrarianDashboardAsync(branch.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.OverdueLoansCount.Should().Be(1);
        result.Value.ReadyHoldsCount.Should().Be(1);
        result.Value.TopOverdueAlerts.Should().HaveCount(1);
        result.Value.TopOverdueAlerts.First().MemberName.Should().Be("Alice Smith");
        result.Value.ReadyHoldShelfItems.Should().HaveCount(1);
        result.Value.ReadyHoldShelfItems.First().BookTitle.Should().Be("Refactoring");
    }

    [Fact]
    public async Task InstitutionDashboard_EnforcesStrictTenantIsolation()
    {
        // Arrange: Seed data in Tenant A
        var bookA = new Book(_tenantA) { Title = "Tenant A Book", ISBN13 = "1111111111" };
        await _dbContext.Books.AddAsync(bookA);
        await _dbContext.SaveChangesAsync();

        // Seed data in Tenant B
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var bookB = new Book(_tenantB) { Title = "Tenant B Book", ISBN13 = "2222222222" };
        await _dbContext.Books.AddAsync(bookB);
        await _dbContext.SaveChangesAsync();

        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        // Act (User is under Tenant A context)
        var result = await _service.GetInstitutionAdminDashboardAsync();

        // Assert: Must only see Tenant A's title
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCatalogTitles.Should().Be(1);
    }
}
