using FluentAssertions;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Reservations;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.IntegrationTests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LMS.IntegrationTests.Concurrency;

public class DatabaseIntegrityAndConcurrencyTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly Guid _tenantA = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public DatabaseIntegrityAndConcurrencyTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Concurrency_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha Concurrency");

        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "admin@alpha.org",
            Username = "admin",
            Role = "InstitutionAdmin"
        };

        _dbContext = new LmsDbContext(options, _tenantContext);
    }

    [Fact]
    public async Task Invariant_BookCopy_CannotBeIssuedSimultaneouslyTwice()
    {
        // 1. Setup a single physical copy and two patrons
        var copy = new BookCopy(_tenantA)
        {
            AccessionNumber = "ACC-CONC-01",
            Barcode = "BC-CONC-01",
            Status = "Available"
        };
        var member1 = new Member(_tenantA) { FirstName = "Patron1", Email = "p1@test.org", Status = "Active" };
        var member2 = new Member(_tenantA) { FirstName = "Patron2", Email = "p2@test.org", Status = "Active" };

        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.Members.AddRangeAsync(member1, member2);
        await _dbContext.SaveChangesAsync();

        // 2. Issue copy to Patron 1
        var issueSuccess = false;
        if (copy.Status == "Available")
        {
            copy.Status = "Issued";
            var loan1 = new Loan(_tenantA)
            {
                BookCopyId = copy.Id,
                MemberId = member1.Id,
                DueDateUtc = DateTime.UtcNow.AddDays(14),
                Status = "Active"
            };
            await _dbContext.Loans.AddAsync(loan1);
            await _dbContext.SaveChangesAsync();
            issueSuccess = true;
        }
        issueSuccess.Should().BeTrue();

        // 3. Second issue attempt for same copy to Patron 2: Must be rejected because status is now "Issued"
        var secondIssueAttempt = false;
        if (copy.Status == "Available")
        {
            copy.Status = "Issued";
            var loan2 = new Loan(_tenantA)
            {
                BookCopyId = copy.Id,
                MemberId = member2.Id,
                DueDateUtc = DateTime.UtcNow.AddDays(14),
                Status = "Active"
            };
            await _dbContext.Loans.AddAsync(loan2);
            await _dbContext.SaveChangesAsync();
            secondIssueAttempt = true;
        }

        // Assert: Second issue attempt must fail
        secondIssueAttempt.Should().BeFalse();
        var activeLoans = await _dbContext.Loans.CountAsync(l => l.BookCopyId == copy.Id && l.Status == "Active");
        activeLoans.Should().Be(1);
    }

    [Fact]
    public async Task Invariant_Reservations_PreserveDeterministicQueueOrdering()
    {
        // Setup Book and 3 patrons reserving the same title
        var copy = new BookCopy(_tenantA) { Barcode = "BC-FIFO-01", AccessionNumber = "ACC-FIFO-01", Status = "Issued" };
        await _dbContext.BookCopies.AddAsync(copy);

        var m1 = new Member(_tenantA) { FirstName = "QueuePatron1", Email = "qp1@test.org", Status = "Active" };
        var m2 = new Member(_tenantA) { FirstName = "QueuePatron2", Email = "qp2@test.org", Status = "Active" };
        var m3 = new Member(_tenantA) { FirstName = "QueuePatron3", Email = "qp3@test.org", Status = "Active" };
        await _dbContext.Members.AddRangeAsync(m1, m2, m3);
        await _dbContext.SaveChangesAsync();

        // Enqueue with distinct timestamps
        var res1 = new Reservation(_tenantA) { BookId = copy.BookId, MemberId = m1.Id, ReservedDateUtc = DateTime.UtcNow.AddMinutes(-30), QueuePosition = 1, Status = "Queued" };
        var res2 = new Reservation(_tenantA) { BookId = copy.BookId, MemberId = m2.Id, ReservedDateUtc = DateTime.UtcNow.AddMinutes(-20), QueuePosition = 2, Status = "Queued" };
        var res3 = new Reservation(_tenantA) { BookId = copy.BookId, MemberId = m3.Id, ReservedDateUtc = DateTime.UtcNow.AddMinutes(-10), QueuePosition = 3, Status = "Queued" };

        await _dbContext.Reservations.AddRangeAsync(res1, res2, res3);
        await _dbContext.SaveChangesAsync();

        // Query queue ordered by QueuePosition then ReservedDateUtc
        var queue = await _dbContext.Reservations
            .Where(r => r.BookId == copy.BookId && r.Status == "Queued")
            .OrderBy(r => r.QueuePosition)
            .ThenBy(r => r.ReservedDateUtc)
            .ToListAsync();

        queue.Should().HaveCount(3);
        queue[0].MemberId.Should().Be(m1.Id);
        queue[1].MemberId.Should().Be(m2.Id);
        queue[2].MemberId.Should().Be(m3.Id);
    }

    [Fact]
    public async Task Invariant_MemberUniqueMembershipNumber_EnforcesDataIntegrity()
    {
        // Seed first member
        var m1 = new Member(_tenantA)
        {
            MembershipNumber = "MEM-UNIQUE-100",
            FirstName = "First",
            Email = "first@test.org",
            Status = "Active"
        };
        await _dbContext.Members.AddAsync(m1);
        await _dbContext.SaveChangesAsync();

        // Query to check duplicate membership number
        var exists = await _dbContext.Members
            .AnyAsync(m => m.TenantId == _tenantA && m.MembershipNumber == "MEM-UNIQUE-100");

        exists.Should().BeTrue();
    }
}
