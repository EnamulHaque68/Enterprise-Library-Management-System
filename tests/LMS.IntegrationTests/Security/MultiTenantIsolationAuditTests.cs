using FluentAssertions;
using LMS.BuildingBlocks.Domain.Entities.Audit;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Digital;
using LMS.BuildingBlocks.Domain.Entities.Events;
using LMS.BuildingBlocks.Domain.Entities.Finance;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Reservations;
using LMS.BuildingBlocks.Domain.Entities.Settings;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.BuildingBlocks.MultiTenancy.Exceptions;
using LMS.IntegrationTests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LMS.IntegrationTests.Security;

public class MultiTenantIsolationAuditTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly Guid _tenantA = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _tenantB = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public MultiTenantIsolationAuditTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_TenantAudit_{Guid.NewGuid()}")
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
    }

    [Fact]
    public async Task CrossTenant_Members_CannotBeQueriedByOtherTenant()
    {
        // Seed TenantB member while context is set to TenantB
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var memberB = new Member(_tenantB) { FirstName = "SecretPatronB", Email = "patronB@beta.org", Status = "Active" };
        await _dbContext.Members.AddAsync(memberB);
        await _dbContext.SaveChangesAsync();

        // Switch context to TenantA
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");
        var visibleMembers = await _dbContext.Members.ToListAsync();

        visibleMembers.Should().NotContain(m => m.Email == "patronB@beta.org");
    }

    [Fact]
    public async Task CrossTenant_BooksAndCopies_CannotBeQueriedByOtherTenant()
    {
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var bookB = new Book(_tenantB) { Title = "Beta Proprietary Research", ISBN13 = "978-0000000002" };
        await _dbContext.Books.AddAsync(bookB);
        var copyB = new BookCopy(_tenantB) { BookId = bookB.Id, Barcode = "BC-BETA-99", AccessionNumber = "ACC-BETA-99", Status = "Available" };
        await _dbContext.BookCopies.AddAsync(copyB);
        await _dbContext.SaveChangesAsync();

        // Switch context to TenantA
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");
        var visibleBooks = await _dbContext.Books.ToListAsync();
        var visibleCopies = await _dbContext.BookCopies.ToListAsync();

        visibleBooks.Should().NotContain(b => b.Title == "Beta Proprietary Research");
        visibleCopies.Should().NotContain(c => c.Barcode == "BC-BETA-99");
    }

    [Fact]
    public async Task CrossTenant_LoansAndCirculation_CannotBeQueriedByOtherTenant()
    {
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var loanB = new Loan(_tenantB)
        {
            BookCopyId = Guid.NewGuid(),
            MemberId = Guid.NewGuid(),
            DueDateUtc = DateTime.UtcNow.AddDays(7),
            Status = "Active"
        };
        await _dbContext.Loans.AddAsync(loanB);
        await _dbContext.SaveChangesAsync();

        // Switch context to TenantA
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");
        var visibleLoans = await _dbContext.Loans.ToListAsync();

        visibleLoans.Should().NotContain(l => l.Id == loanB.Id);
    }

    [Fact]
    public async Task CrossTenant_FinancialFinesAndPayments_CannotBeQueriedByOtherTenant()
    {
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var fineB = new FineCharge(_tenantB) { MemberId = Guid.NewGuid(), Amount = 100m, PaidAmount = 0m, Status = "Unpaid" };
        var paymentB = new Payment(_tenantB) { MemberId = Guid.NewGuid(), Amount = 50m, Status = "Completed", ReceiptNumber = "RCP-BETA-1" };
        await _dbContext.FineCharges.AddAsync(fineB);
        await _dbContext.Payments.AddAsync(paymentB);
        await _dbContext.SaveChangesAsync();

        // Switch context to TenantA
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");
        var visibleFines = await _dbContext.FineCharges.ToListAsync();
        var visiblePayments = await _dbContext.Payments.ToListAsync();

        visibleFines.Should().NotContain(f => f.Id == fineB.Id);
        visiblePayments.Should().NotContain(p => p.Id == paymentB.Id);
    }

    [Fact]
    public async Task CrossTenant_DigitalResources_CannotBeQueriedByOtherTenant()
    {
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var digitalB = new DigitalResource(_tenantB)
        {
            Title = "Confidential Beta Thesis",
            ResourceType = "EBook",
            FileFormat = "PDF",
            ContentType = "application/pdf",
            StorageKey = "digital/beta/thesis.pdf"
        };
        await _dbContext.DigitalResources.AddAsync(digitalB);
        await _dbContext.SaveChangesAsync();

        // Switch context to TenantA
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");
        var visibleDigital = await _dbContext.DigitalResources.ToListAsync();

        visibleDigital.Should().NotContain(d => d.Title == "Confidential Beta Thesis");
    }

    [Fact]
    public async Task CrossTenant_EventsAndRegistrations_CannotBeQueriedByOtherTenant()
    {
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var eventB = new LibraryEvent(_tenantB) { Title = "Beta Private Workshop", MaxCapacity = 20, Status = "Published" };
        await _dbContext.LibraryEvents.AddAsync(eventB);
        await _dbContext.SaveChangesAsync();

        // Switch context to TenantA
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");
        var visibleEvents = await _dbContext.LibraryEvents.ToListAsync();

        visibleEvents.Should().NotContain(e => e.Title == "Beta Private Workshop");
    }

    [Fact]
    public async Task CrossTenant_SettingsAndAuditLogs_CannotBeQueriedByOtherTenant()
    {
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var settingB = new SystemSetting
        {
            TenantId = _tenantB,
            SettingKey = "Security.SecretKeyBeta",
            SettingValue = "SuperSecretValBeta",
            DataType = "String"
        };
        await _dbContext.SystemSettings.AddAsync(settingB);
        await _dbContext.SaveChangesAsync();

        // Switch context to TenantA
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");
        var visibleSettings = await _dbContext.SystemSettings.ToListAsync();

        visibleSettings.Should().NotContain(s => s.SettingKey == "Security.SecretKeyBeta");
    }

    [Fact]
    public async Task CrossTenant_SaveValidation_ThrowsWhenAttemptingToInjectForeignTenantId()
    {
        // Context is TenantA, but an attacker attempts to add an entity stamped with TenantB
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        var maliciousBook = new Book(_tenantB)
        {
            Title = "Illegitimate Injection Title",
            ISBN13 = "978-1111111111"
        };

        await _dbContext.Books.AddAsync(maliciousBook);

        // Act & Assert: SaveChangesAsync must block the cross-tenant operation
        var act = async () => await _dbContext.SaveChangesAsync();
        await act.Should().ThrowAsync<CrossTenantAccessException>();
    }
}
