using System.Text;
using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Reports;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Reports;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Reports;

public class ReportServiceTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly ReportService _service;
    private readonly Guid _tenantA = Guid.Parse("11111111-2222-3333-4444-555555555555");
    private readonly Guid _tenantB = Guid.Parse("99999999-8888-7777-6666-555555555555");

    public ReportServiceTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Reports_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "librarian@alpha.org",
            Username = "librarian",
            Role = "Librarian"
        };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new ReportService(
            _dbContext,
            _tenantContext,
            _currentUser,
            NullLogger<ReportService>.Instance);
    }

    [Fact]
    public async Task GetReportCatalogueAsync_ReturnsAll15StandardReports()
    {
        // Act
        var result = await _service.GetReportCatalogueAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        var catalogue = result.Value;
        catalogue.Should().NotBeNull();
        catalogue.Should().HaveCount(15);
        catalogue.Select(r => r.ReportKey).Should().Contain(new[]
        {
            "daily-circulation",
            "issue-return",
            "overdue-books",
            "active-loans",
            "reservations",
            "available-copies",
            "lost-damaged",
            "membership-status",
            "new-members",
            "event-participation",
            "reading-programs",
            "collection-growth",
            "financial-reconciliation",
            "acquisition-summary",
            "digital-usage"
        });
    }

    [Fact]
    public async Task GenerateReportAsync_DailyCirculation_CalculatesMetricsAndRows()
    {
        // Arrange
        var branch = new Branch(_tenantA) { Name = "North Branch", Code = "NB-01" };
        await _dbContext.Branches.AddAsync(branch);

        var book = new Book(_tenantA) { Title = "Clean Architecture", ISBN13 = "9780134494166" };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantA) { BookId = book.Id, BranchId = branch.Id, Barcode = "BAR-CA-01" };
        await _dbContext.BookCopies.AddAsync(copy);

        var member = new Member(_tenantA) { FirstName = "Alice", LastName = "Walker", MembershipNumber = "MEM-01", Email = "alice@test.com", Status = "Active" };
        await _dbContext.Members.AddAsync(member);

        var loan = new Loan(_tenantA)
        {
            BookCopyId = copy.Id,
            MemberId = member.Id,
            BranchId = branch.Id,
            LoanDateUtc = DateTime.UtcNow.AddDays(-2),
            DueDateUtc = DateTime.UtcNow.AddDays(12),
            Status = "Active"
        };
        await _dbContext.Loans.AddAsync(loan);
        await _dbContext.SaveChangesAsync();

        var request = new ReportFilterRequest
        {
            ReportKey = "daily-circulation",
            PageNumber = 1,
            PageSize = 10
        };

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var report = result.Value;
        report.Should().NotBeNull();
        report.ReportKey.Should().Be("daily-circulation");
        report.TotalRecords.Should().Be(1);
        report.Rows.Should().HaveCount(1);
        report.Rows.First()["IssuesCount"].Should().Be("1");
        report.SummaryMetrics.Should().ContainKey("Total Loans in Range");
    }

    [Fact]
    public async Task GenerateReportAsync_OverdueBooks_CalculatesDaysOverdue()
    {
        // Arrange
        var branch = new Branch(_tenantA) { Name = "Main Branch", Code = "MB-01" };
        await _dbContext.Branches.AddAsync(branch);

        var book = new Book(_tenantA) { Title = "The Pragmatic Programmer", ISBN13 = "9780201616224" };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantA) { BookId = book.Id, BranchId = branch.Id, Barcode = "BAR-PP-01" };
        await _dbContext.BookCopies.AddAsync(copy);

        var member = new Member(_tenantA) { FirstName = "Bob", LastName = "Smith", MembershipNumber = "MEM-02", Email = "bob@test.com", Status = "Active" };
        await _dbContext.Members.AddAsync(member);

        var loan = new Loan(_tenantA)
        {
            BookCopyId = copy.Id,
            MemberId = member.Id,
            BranchId = branch.Id,
            LoanDateUtc = DateTime.UtcNow.AddDays(-20),
            DueDateUtc = DateTime.UtcNow.AddDays(-5),
            Status = "Active"
        };
        await _dbContext.Loans.AddAsync(loan);
        await _dbContext.SaveChangesAsync();

        var request = new ReportFilterRequest
        {
            ReportKey = "overdue-books",
            PageNumber = 1,
            PageSize = 10
        };

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var report = result.Value;
        report.Should().NotBeNull();
        report.TotalRecords.Should().Be(1);
        var row = report.Rows.First();
        row["BookTitle"].Should().Be("The Pragmatic Programmer");
        int.Parse(row["DaysOverdue"]).Should().BeGreaterOrEqualTo(4);
    }

    [Fact]
    public async Task ExportReportToCsvAsync_NeutralizesCsvFormulaInjection()
    {
        // Arrange: Available copies with potential malicious formula injection payload in book title
        var branch = new Branch(_tenantA) { Name = "Security Branch", Code = "SB-01" };
        await _dbContext.Branches.AddAsync(branch);

        var book = new Book(_tenantA) { Title = "=cmd|' /C calc'!A0", ISBN13 = "9781234567890" };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantA) { BookId = book.Id, BranchId = branch.Id, Barcode = "BAR-FORMULA-01", Status = "Available" };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        var request = new ReportFilterRequest
        {
            ReportKey = "available-copies",
            PageNumber = 1,
            PageSize = 10
        };

        // Act
        var result = await _service.ExportReportToCsvAsync(request);

        // Assert: CSV should sanitize formula characters or wrap them safely
        result.IsSuccess.Should().BeTrue();
        result.Value.FileBytes.Should().NotBeEmpty();
        var csvText = Encoding.UTF8.GetString(result.Value.FileBytes);
        csvText.Should().Contain("BookTitle");
        // OWASP formula protection neutralizes leading =, +, -, @ by prefixing with a single quote or space
        csvText.Should().NotMatchRegex(@"\n[=+\-@]");
    }

    [Fact]
    public async Task GenerateReportAsync_EnforcesTenantIsolation()
    {
        // Arrange: Seed under Tenant A
        var branchA = new Branch(_tenantA) { Name = "Branch Alpha", Code = "BA-01" };
        await _dbContext.Branches.AddAsync(branchA);
        var bookA = new Book(_tenantA) { Title = "Alpha Book", ISBN13 = "1111111111" };
        await _dbContext.Books.AddAsync(bookA);
        var copyA = new BookCopy(_tenantA) { BookId = bookA.Id, BranchId = branchA.Id, Barcode = "BAR-A-01", Status = "Available" };
        await _dbContext.BookCopies.AddAsync(copyA);
        await _dbContext.SaveChangesAsync();

        // Seed under Tenant B
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var branchB = new Branch(_tenantB) { Name = "Branch Beta", Code = "BB-01" };
        await _dbContext.Branches.AddAsync(branchB);
        var bookB = new Book(_tenantB) { Title = "Beta Book", ISBN13 = "2222222222" };
        await _dbContext.Books.AddAsync(bookB);
        var copyB = new BookCopy(_tenantB) { BookId = bookB.Id, BranchId = branchB.Id, Barcode = "BAR-B-01", Status = "Available" };
        await _dbContext.BookCopies.AddAsync(copyB);
        await _dbContext.SaveChangesAsync();

        // Switch back to Tenant A
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        var request = new ReportFilterRequest
        {
            ReportKey = "available-copies",
            PageNumber = 1,
            PageSize = 100
        };

        // Act (User is under Tenant A context)
        var result = await _service.GenerateReportAsync(request);

        // Assert: Must contain Alpha copy and zero Beta copies
        result.IsSuccess.Should().BeTrue();
        var report = result.Value;
        report.TotalRecords.Should().Be(1);
        report.Rows.First()["Barcode"].Should().Be("BAR-A-01");
    }
}
