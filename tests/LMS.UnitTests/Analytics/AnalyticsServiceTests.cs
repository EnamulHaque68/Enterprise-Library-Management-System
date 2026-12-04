using FluentAssertions;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Digital;
using LMS.BuildingBlocks.Domain.Entities.Events;
using LMS.BuildingBlocks.Domain.Entities.Finance;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Analytics;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Analytics;

public class AnalyticsServiceTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly AnalyticsService _service;
    private readonly Guid _tenantA = Guid.Parse("11111111-3333-5555-7777-999999999999");
    private readonly Guid _tenantB = Guid.Parse("22222222-4444-6666-8888-000000000000");

    public AnalyticsServiceTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Analytics_{Guid.NewGuid()}")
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
        _service = new AnalyticsService(
            _dbContext,
            _tenantContext,
            _currentUser,
            NullLogger<AnalyticsService>.Instance);
    }

    [Fact]
    public async Task GetCirculationAnalyticsAsync_CalculatesKPIsAndTrends()
    {
        // Arrange
        var branch = new Branch(_tenantA) { Name = "Main Branch", Code = "MB-01" };
        await _dbContext.Branches.AddAsync(branch);

        var cat = new Category(_tenantA) { Name = "Computer Science", Code = "CS-01" };
        await _dbContext.Categories.AddAsync(cat);

        var book = new Book(_tenantA)
        {
            Title = "C# in Depth",
            ISBN13 = "9781617294532",
            CategoryId = cat.Id,
            Edition = "4th",
            Language = "English"
        };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantA) { BookId = book.Id, BranchId = branch.Id, Barcode = "BAR-CS-01" };
        await _dbContext.BookCopies.AddAsync(copy);

        var member = new Member(_tenantA) { FirstName = "Grace", LastName = "Hopper", MembershipNumber = "MEM-003", Email = "grace@navy.mil", Status = "Active" };
        await _dbContext.Members.AddAsync(member);

        // Loan issued 5 days ago, returned today (duration 5 days)
        var loan = new Loan(_tenantA)
        {
            BookCopyId = copy.Id,
            MemberId = member.Id,
            BranchId = branch.Id,
            LoanDateUtc = DateTime.UtcNow.AddDays(-5),
            DueDateUtc = DateTime.UtcNow.AddDays(9),
            ReturnDateUtc = DateTime.UtcNow,
            Status = "Returned"
        };
        await _dbContext.Loans.AddAsync(loan);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetCirculationAnalyticsAsync(DateTime.UtcNow.AddDays(-30), DateTime.UtcNow.AddDays(1));

        // Assert
        result.IsSuccess.Should().BeTrue();
        var analytics = result.Value;
        analytics.Should().NotBeNull();
        analytics.TotalLoansInPeriod.Should().Be(1);
        analytics.TotalReturnsInPeriod.Should().Be(1);
        analytics.AverageLoanDurationDays.Should().BeInRange(4.9, 5.1);
        analytics.OnTimeReturnRatePercentage.Should().Be(100);
        analytics.LoansByCategory.Should().Contain(c => c.Label == "Computer Science" && c.Count == 1);
        analytics.LoanStatusBreakdown.Should().Contain(s => s.Label == "Returned" && s.Count == 1);
        analytics.TopBorrowedBooks.Should().HaveCount(1);
        analytics.TopBorrowedBooks.First().Title.Should().Be("C# in Depth");
    }

    [Fact]
    public async Task GetCatalogAnalyticsAsync_CalculatesFormatAndLanguageBreakdown()
    {
        // Arrange
        var branch = new Branch(_tenantA) { Name = "Central", Code = "C-01" };
        await _dbContext.Branches.AddAsync(branch);

        var book1 = new Book(_tenantA) { Title = "English Hardcover", ISBN13 = "111", Language = "English", Edition = "Hardcover" };
        var book2 = new Book(_tenantA) { Title = "French Paperback", ISBN13 = "222", Language = "French", Edition = "Paperback" };
        await _dbContext.Books.AddRangeAsync(book1, book2);

        var copy1 = new BookCopy(_tenantA) { BookId = book1.Id, BranchId = branch.Id, Barcode = "BAR-1" };
        var copy2 = new BookCopy(_tenantA) { BookId = book1.Id, BranchId = branch.Id, Barcode = "BAR-2" };
        var copy3 = new BookCopy(_tenantA) { BookId = book2.Id, BranchId = branch.Id, Barcode = "BAR-3" };
        await _dbContext.BookCopies.AddRangeAsync(copy1, copy2, copy3);

        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetCatalogAnalyticsAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        var analytics = result.Value;
        analytics.Should().NotBeNull();
        analytics.TotalUniqueTitles.Should().Be(2);
        analytics.TotalCopies.Should().Be(3);
        analytics.LanguageBreakdown.Should().Contain(l => l.Label == "English" && l.Count == 1);
        analytics.LanguageBreakdown.Should().Contain(l => l.Label == "French" && l.Count == 1);
        analytics.FormatBreakdown.Should().Contain(f => f.Label == "Hardcover" && f.Count == 1);
    }

    [Fact]
    public async Task GetMemberAnalyticsAsync_CalculatesMemberRatiosAndTierDistribution()
    {
        // Arrange
        var m1 = new Member(_tenantA) { FirstName = "User1", LastName = "Active", MembershipNumber = "U1", Email = "u1@test.com", Status = "Active", MemberCategory = "Student" };
        var m2 = new Member(_tenantA) { FirstName = "User2", LastName = "Active", MembershipNumber = "U2", Email = "u2@test.com", Status = "Active", MemberCategory = "Faculty" };
        var m3 = new Member(_tenantA) { FirstName = "User3", LastName = "Suspended", MembershipNumber = "U3", Email = "u3@test.com", Status = "Suspended", MemberCategory = "Student" };
        await _dbContext.Members.AddRangeAsync(m1, m2, m3);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetMemberAnalyticsAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        var analytics = result.Value;
        analytics.Should().NotBeNull();
        analytics.TotalMembers.Should().Be(3);
        analytics.ActiveMembers.Should().Be(2);
        analytics.ActivePercentage.Should().BeInRange(66.0, 67.0);
        analytics.MembershipTypeBreakdown.Should().Contain(t => t.Label == "Student" && t.Count == 2);
        analytics.MembershipTypeBreakdown.Should().Contain(t => t.Label == "Faculty" && t.Count == 1);
    }

    [Fact]
    public async Task GetFinancialAnalyticsAsync_CalculatesAgingAndReasonBreakdown()
    {
        // Arrange
        var member = new Member(_tenantA) { FirstName = "Payer", LastName = "Patron", MembershipNumber = "P1", Email = "p@test.com" };
        await _dbContext.Members.AddAsync(member);

        var fine1 = new FineCharge(_tenantA)
        {
            MemberId = member.Id,
            Amount = 20.00m,
            PaidAmount = 20.00m,
            Status = "Paid",
            Reason = "Overdue",
            ChargeDateUtc = DateTime.UtcNow.AddDays(-10)
        };
        var fine2 = new FineCharge(_tenantA)
        {
            MemberId = member.Id,
            Amount = 35.00m,
            PaidAmount = 0m,
            Status = "Unpaid",
            Reason = "Damage",
            ChargeDateUtc = DateTime.UtcNow.AddDays(-40) // 31-60 days aging bucket
        };
        var fine3 = new FineCharge(_tenantA)
        {
            MemberId = member.Id,
            Amount = 10.00m,
            WaivedAmount = 10.00m,
            Status = "Waived",
            Reason = "LostBook",
            ChargeDateUtc = DateTime.UtcNow.AddDays(-5)
        };
        await _dbContext.FineCharges.AddRangeAsync(fine1, fine2, fine3);

        var payment = new Payment(_tenantA)
        {
            MemberId = member.Id,
            Amount = 20.00m,
            PaymentDateUtc = DateTime.UtcNow.AddDays(-10),
            Status = "Completed",
            ReceiptNumber = "REC-001"
        };
        await _dbContext.Payments.AddAsync(payment);

        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetFinancialAnalyticsAsync(DateTime.UtcNow.AddDays(-60), DateTime.UtcNow.AddDays(1));

        // Assert
        result.IsSuccess.Should().BeTrue();
        var analytics = result.Value;
        analytics.Should().NotBeNull();
        analytics.TotalAssessedAmount.Should().Be(65.00m);
        analytics.TotalCollectedAmount.Should().Be(20.00m);
        analytics.TotalWaivedAmount.Should().Be(10.00m);
        analytics.TotalOutstandingAmount.Should().Be(35.00m);
        analytics.AgingBreakdown.Should().Contain(a => a.Label == "31-60 Days" && a.Count == 1);
    }

    [Fact]
    public async Task GetDigitalAndEventsAnalyticsAsync_CalculatesTurnoutAndCompletions()
    {
        // Arrange
        var resource = new DigitalResource(_tenantA)
        {
            Title = "Research Paper",
            OriginalFileName = "paper.pdf",
            FileFormat = "PDF",
            FileSizeBytes = 1024,
            StorageKey = "storage/path"
        };
        await _dbContext.DigitalResources.AddAsync(resource);

        var log1 = new DigitalAccessLog(_tenantA) { DigitalResourceId = resource.Id, Action = "Download", AccessTimeUtc = DateTime.UtcNow };
        var log2 = new DigitalAccessLog(_tenantA) { DigitalResourceId = resource.Id, Action = "View", AccessTimeUtc = DateTime.UtcNow };
        await _dbContext.DigitalAccessLogs.AddRangeAsync(log1, log2);

        var evt = new LibraryEvent(_tenantA)
        {
            Title = "Author Book Signing",
            Category = "General",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(2),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(2).AddHours(2),
            CurrentAttendedCount = 40,
            CurrentRegisteredCount = 50,
            Status = "Completed"
        };
        await _dbContext.LibraryEvents.AddAsync(evt);

        var reg1 = new EventRegistration(_tenantA) { LibraryEventId = evt.Id, MemberId = Guid.NewGuid() };
        var reg2 = new EventRegistration(_tenantA) { LibraryEventId = evt.Id, MemberId = Guid.NewGuid() };
        await _dbContext.EventRegistrations.AddRangeAsync(reg1, reg2);

        var prog = new ReadingProgram(_tenantA)
        {
            Title = "Summer Reading 2026",
            GoalType = "BooksCount",
            TargetGoal = 10,
            StartDateUtc = DateTime.UtcNow.AddDays(-30),
            EndDateUtc = DateTime.UtcNow.AddDays(30),
            EnrolledMembersCount = 100,
            CompletedMembersCount = 35
        };
        await _dbContext.ReadingPrograms.AddAsync(prog);

        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetDigitalAndEventsAnalyticsAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        var analytics = result.Value;
        analytics.Should().NotBeNull();
        analytics.TotalDigitalDownloads.Should().Be(1);
        analytics.TotalEventRegistrations.Should().Be(50);
        analytics.ReadingProgramEnrollments.Should().Be(100);
        analytics.ReadingProgramCompletions.Should().Be(35);
    }

    [Fact]
    public async Task Analytics_EnforcesStrictTenantIsolation()
    {
        // Arrange: Seed under Tenant A
        var bookA = new Book(_tenantA) { Title = "Title Tenant A", ISBN13 = "111" };
        await _dbContext.Books.AddAsync(bookA);
        await _dbContext.SaveChangesAsync();

        // Seed under Tenant B
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var bookB = new Book(_tenantB) { Title = "Title Tenant B", ISBN13 = "222" };
        await _dbContext.Books.AddAsync(bookB);
        await _dbContext.SaveChangesAsync();

        // Switch back to Tenant A
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        // Act
        var result = await _service.GetCatalogAnalyticsAsync();

        // Assert: Must only count Tenant A's title
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalUniqueTitles.Should().Be(1);
    }
}
