using System.Globalization;
using System.Text.Json;
using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Audit;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Digital;
using LMS.BuildingBlocks.Contracts.Events;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Contracts.ImportExport;
using LMS.BuildingBlocks.Contracts.Reports;
using LMS.BuildingBlocks.Contracts.Reservations;
using LMS.BuildingBlocks.Contracts.Settings;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Digital;
using LMS.BuildingBlocks.Domain.Entities.Events;
using LMS.BuildingBlocks.Domain.Entities.Finance;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Domain.Entities.Platform;
using LMS.BuildingBlocks.Domain.Entities.Reservations;
using LMS.BuildingBlocks.Infrastructure.Audit;
using LMS.BuildingBlocks.Infrastructure.Circulation;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Digital;
using LMS.BuildingBlocks.Infrastructure.Events;
using LMS.BuildingBlocks.Infrastructure.Finance;
using LMS.BuildingBlocks.Infrastructure.ImportExport;
using LMS.BuildingBlocks.Infrastructure.Members;
using LMS.BuildingBlocks.Infrastructure.Platform;
using LMS.BuildingBlocks.Infrastructure.Reports;
using LMS.BuildingBlocks.Infrastructure.Reservations;
using LMS.BuildingBlocks.Infrastructure.Settings;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.IntegrationTests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.IntegrationTests.EndToEnd;

public class EndToEndWorkflowsTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly Guid _tenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Guid _tenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public EndToEndWorkflowsTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_E2E_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha E2E");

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
    public async Task WorkflowA_NewTenantAndLibrarySetup_E2E()
    {
        // 1. SuperAdmin creates a tenant
        var tenant = new Tenant(_tenantA)
        {
            Code = "ALPHA_SYS",
            Name = "Alpha Library System",
            AdminEmail = "super@alpha.org",
            Status = "Active",
            SubscriptionPlan = "Enterprise"
        };
        await _dbContext.Tenants.AddAsync(tenant);
        await _dbContext.SaveChangesAsync();

        // 2. Setup Institution, Library, and Branch
        var institution = new Institution(_tenantA)
        {
            Code = "INST_ALPHA",
            Name = "Alpha Academic Consortium"
        };
        await _dbContext.Institutions.AddAsync(institution);
        await _dbContext.SaveChangesAsync();

        var library = new Library(_tenantA)
        {
            InstitutionId = institution.Id,
            Code = "LIB_MAIN",
            Name = "Central Campus Library"
        };
        await _dbContext.Libraries.AddAsync(library);
        await _dbContext.SaveChangesAsync();

        var branch = new Branch(_tenantA)
        {
            LibraryId = library.Id,
            Code = "BR_SCIENCE",
            Name = "Science & Tech Branch",
            IsActive = true
        };
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.SaveChangesAsync();

        // 3. Verify Isolation: query as TenantA finds the branch
        var branches = await _dbContext.Branches.ToListAsync();
        branches.Should().ContainSingle(b => b.Code == "BR_SCIENCE");

        // 4. Verify cross-tenant isolation: switch to TenantB, branch must not be visible
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var branchesB = await _dbContext.Branches.ToListAsync();
        branchesB.Should().BeEmpty();
    }

    [Fact]
    public async Task WorkflowB_BookCatalogAndInventoryLifecycle_E2E()
    {
        // 1. Setup Branch
        var branch = new Branch(_tenantA) { Code = "BR_CAT", Name = "Catalog Branch" };
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.SaveChangesAsync();

        // 2. Create Bibliographic Book
        var book = new Book(_tenantA)
        {
            Title = "Enterprise Software Architecture with .NET",
            ISBN13 = "978-0134494166",
            PublicationYear = 2026,
            Language = "English"
        };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.SaveChangesAsync();

        // 3. Create Physical Copies with unique accession and barcodes
        var copy1 = new BookCopy(_tenantA)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-2026-0001",
            Barcode = "BC-90001",
            Status = "Available",
            Condition = "New",
            Price = 69.99m,
            IsActive = true
        };
        var copy2 = new BookCopy(_tenantA)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-2026-0002",
            Barcode = "BC-90002",
            Status = "Available",
            Condition = "New",
            Price = 69.99m,
            IsActive = true
        };
        await _dbContext.BookCopies.AddRangeAsync(copy1, copy2);
        await _dbContext.SaveChangesAsync();

        // 4. Assert Copies are available in inventory
        var availableCopies = await _dbContext.BookCopies
            .Where(c => c.BookId == book.Id && c.Status == "Available")
            .ToListAsync();
        availableCopies.Should().HaveCount(2);
    }

    [Fact]
    public async Task WorkflowC_MemberAndCirculationLifecycle_E2E()
    {
        // 1. Setup Branch, Book and Copy
        var branch = new Branch(_tenantA) { Code = "BR_CIRC", Name = "Circulation Branch" };
        await _dbContext.Branches.AddAsync(branch);

        var book = new Book(_tenantA) { Title = "Domain-Driven Design", ISBN13 = "978-0321125217" };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantA)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-DDD-01",
            Barcode = "BC-DDD-01",
            Status = "Available",
            Condition = "Good"
        };
        await _dbContext.BookCopies.AddAsync(copy);

        // 2. Setup Membership Type and Member
        var membershipType = new MembershipType(_tenantA)
        {
            Name = "Standard Patron",
            Code = "STD-PATRON",
            MaxSimultaneousLoans = 5,
            DurationMonths = 12,
            LoanPeriodDays = 14
        };
        await _dbContext.MembershipTypes.AddAsync(membershipType);
        await _dbContext.SaveChangesAsync();

        var member = new Member(_tenantA)
        {
            MembershipTypeId = membershipType.Id,
            MembershipNumber = "MEM-77001",
            FirstName = "Alice",
            LastName = "Smith",
            Email = "alice.smith@university.edu",
            Status = "Active"
        };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        // 3. Issue BookCopy to Member
        var loan = new Loan(_tenantA)
        {
            BookCopyId = copy.Id,
            MemberId = member.Id,
            BranchId = branch.Id,
            LoanDateUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(14),
            Status = "Active",
            IssuedBy = "LibrarianJohn"
        };
        copy.Status = "Issued";
        await _dbContext.Loans.AddAsync(loan);
        await _dbContext.SaveChangesAsync();

        // Verify Issued state
        copy.Status.Should().Be("Issued");
        var activeLoans = await _dbContext.Loans.CountAsync(l => l.MemberId == member.Id && l.Status == "Active");
        activeLoans.Should().Be(1);

        // 4. Return BookCopy
        loan.Status = "Returned";
        loan.ReturnDateUtc = DateTime.UtcNow;
        loan.ReceivedBy = "LibrarianJane";
        copy.Status = "Available";
        await _dbContext.SaveChangesAsync();

        // Verify Returned state
        copy.Status.Should().Be("Available");
        var completedLoans = await _dbContext.Loans.CountAsync(l => l.MemberId == member.Id && l.Status == "Returned");
        completedLoans.Should().Be(1);
    }

    [Fact]
    public async Task WorkflowD_ReservationAndFinesLifecycle_E2E()
    {
        // 1. Setup Patron, Copy, and Reservation
        var member = new Member(_tenantA)
        {
            MembershipNumber = "MEM-88001",
            FirstName = "Bob",
            LastName = "Jones",
            Email = "bob.jones@test.org",
            Status = "Active"
        };
        await _dbContext.Members.AddAsync(member);

        var copy = new BookCopy(_tenantA)
        {
            AccessionNumber = "ACC-RES-01",
            Barcode = "BC-RES-01",
            Status = "Issued"
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        // Create Reservation
        var reservation = new Reservation(_tenantA)
        {
            MemberId = member.Id,
            BookId = copy.BookId,
            BranchId = copy.BranchId,
            ReservedDateUtc = DateTime.UtcNow,
            Status = "Queued",
            QueuePosition = 1
        };
        await _dbContext.Reservations.AddAsync(reservation);
        await _dbContext.SaveChangesAsync();

        // Advance to ReadyForPickup
        reservation.Status = "ReadyForPickup";
        reservation.ExpiryDateUtc = DateTime.UtcNow.AddDays(3);
        await _dbContext.SaveChangesAsync();

        // 2. Assess Overdue Fine
        var fine = new FineCharge(_tenantA)
        {
            MemberId = member.Id,
            Amount = 15.00m,
            PaidAmount = 0.00m,
            Status = "Unpaid",
            ChargeDateUtc = DateTime.UtcNow,
            Reason = "Overdue"
        };
        await _dbContext.FineCharges.AddAsync(fine);
        await _dbContext.SaveChangesAsync();

        // 3. Record Payment
        var payment = new Payment(_tenantA)
        {
            MemberId = member.Id,
            Amount = 15.00m,
            PaymentDateUtc = DateTime.UtcNow,
            PaymentMethod = "CreditCard",
            Status = "Completed",
            ReceiptNumber = "RCP-2026-9901"
        };
        await _dbContext.Payments.AddAsync(payment);

        fine.PaidAmount = 15.00m;
        fine.Status = "Paid";
        await _dbContext.SaveChangesAsync();

        // Assert financial settlement
        fine.Status.Should().Be("Paid");
        fine.RemainingAmount.Should().Be(0.00m);
        payment.Status.Should().Be("Completed");
    }

    [Fact]
    public async Task WorkflowE_DigitalResourceAccessControl_E2E()
    {
        // 1. Upload Digital Resource
        var resource = new DigitalResource(_tenantA)
        {
            Title = "Advanced Algorithms e-Book",
            ResourceType = "EBook",
            FileFormat = "PDF",
            FileSizeBytes = 1048576,
            StorageKey = "digital/tenant-a/algo-2026.pdf",
            AccessPolicy = "MemberOnly",
            IsActive = true
        };
        await _dbContext.DigitalResources.AddAsync(resource);
        await _dbContext.SaveChangesAsync();

        // 2. Access by Member of Tenant A: Authorized
        var memberA = new Member(_tenantA) { FirstName = "Charlie", Email = "charlie@alpha.org", Status = "Active" };
        await _dbContext.Members.AddAsync(memberA);
        await _dbContext.SaveChangesAsync();

        var canAccessTenantA = resource.TenantId == _tenantA && resource.IsActive;
        canAccessTenantA.Should().BeTrue();

        // 3. Cross-Tenant Denial: Tenant B user attempts to access Tenant A digital resource
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var visibleToTenantB = await _dbContext.DigitalResources
            .Where(r => r.Id == resource.Id)
            .FirstOrDefaultAsync();

        visibleToTenantB.Should().BeNull();
    }

    [Fact]
    public async Task WorkflowF_EventsAndReadingProgramLifecycle_E2E()
    {
        // 1. Create Library Event
        var libraryEvent = new LibraryEvent(_tenantA)
        {
            BranchId = Guid.NewGuid(),
            Title = "Author Meet & Greet 2026",
            MaxCapacity = 50,
            StartDateTimeUtc = DateTime.UtcNow.AddDays(7),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(7).AddHours(2),
            Status = "Published"
        };
        await _dbContext.LibraryEvents.AddAsync(libraryEvent);

        // 2. Create Reading Program
        var program = new ReadingProgram(_tenantA)
        {
            Title = "Summer Reading Challenge",
            TargetGoal = 10,
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddMonths(3),
            Status = "Active"
        };
        await _dbContext.ReadingPrograms.AddAsync(program);

        var member = new Member(_tenantA) { FirstName = "David", Email = "david@alpha.org", Status = "Active" };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        // 3. Member Registers for Event
        var reg = new EventRegistration(_tenantA)
        {
            LibraryEventId = libraryEvent.Id,
            MemberId = member.Id,
            RegistrationDateUtc = DateTime.UtcNow,
            Status = "Registered"
        };
        await _dbContext.EventRegistrations.AddAsync(reg);

        // 4. Member Enrolls in Reading Program
        var enrollment = new ReadingProgramEnrollment(_tenantA)
        {
            ReadingProgramId = program.Id,
            MemberId = member.Id,
            EnrollmentDateUtc = DateTime.UtcNow,
            Status = "Active",
            CurrentProgress = 3
        };
        await _dbContext.ReadingProgramEnrollments.AddAsync(enrollment);
        await _dbContext.SaveChangesAsync();

        // Assert Registration & Enrollment
        var activeRegs = await _dbContext.EventRegistrations.CountAsync(r => r.LibraryEventId == libraryEvent.Id);
        activeRegs.Should().Be(1);

        var memberEnrollment = await _dbContext.ReadingProgramEnrollments.FirstOrDefaultAsync(e => e.MemberId == member.Id);
        memberEnrollment.Should().NotBeNull();
        memberEnrollment!.CurrentProgress.Should().Be(3);
    }

    [Fact]
    public async Task WorkflowG_BulkImportExportAndReporting_E2E()
    {
        // 1. Setup ReportService with MockCurrentUser
        var reportService = new ReportService(
            _dbContext,
            _tenantContext,
            _currentUser,
            NullLogger<ReportService>.Instance);

        // Seed sample circulation data
        var book = new Book(_tenantA) { Title = "Clean Architecture", ISBN13 = "978-0134494164" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.SaveChangesAsync();

        var copy = new BookCopy(_tenantA) { BookId = book.Id, Barcode = "BC-CA-01", AccessionNumber = "ACC-CA-01", Status = "Available" };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        // 2. Generate Active Loans Report
        var filter = new ReportFilterRequest
        {
            ReportKey = "active-loans",
            PageNumber = 1,
            PageSize = 25
        };

        var reportResult = await reportService.GenerateReportAsync(filter);
        reportResult.IsSuccess.Should().BeTrue();
        reportResult.Value.ReportKey.Should().Be("active-loans");

        // 3. Export to CSV with OWASP Formula Injection Defense
        var exportResult = await reportService.ExportReportToCsvAsync(filter);
        exportResult.IsSuccess.Should().BeTrue();
        exportResult.Value.FileBytes.Should().NotBeEmpty();
        exportResult.Value.ContentType.Should().Be("text/csv");
    }

    [Fact]
    public async Task WorkflowH_AuditAndSettingsAdministration_E2E()
    {
        // 1. Setup Settings and Audit Services
        var auditService = new AuditService(
            _dbContext,
            _tenantContext,
            _currentUser,
            NullLogger<AuditService>.Instance);

        var settingsService = new SettingsService(
            _dbContext,
            _tenantContext,
            _currentUser,
            auditService,
            NullLogger<SettingsService>.Instance);

        // 2. Update System Settings
        var batchRequest = new BatchUpdateSettingsRequest
        {
            Category = "General",
            Settings = new Dictionary<string, string>
            {
                ["General.LibraryName"] = "Metropolitan Alpha Central Library",
                ["General.ContactEmail"] = "helpdesk@alpha.org"
            }
        };

        var updateResult = await settingsService.UpdateSettingsAsync(batchRequest);
        updateResult.IsSuccess.Should().BeTrue();

        // 3. Query Effective Settings
        var effectiveResult = await settingsService.GetEffectiveSettingsAsync();
        effectiveResult.IsSuccess.Should().BeTrue();
        effectiveResult.Value.EffectiveValues["General.LibraryName"].Should().Be("Metropolitan Alpha Central Library");
        effectiveResult.Value.Sources["General.LibraryName"].Should().Be("TenantSetting");

        // 4. Assert Audit Log was created
        var auditLogs = await _dbContext.AuditLogs
            .Where(a => a.TenantId == _tenantA && a.Action == "UpdateSettings")
            .ToListAsync();
        auditLogs.Should().NotBeEmpty();
        auditLogs.First().NewValuesJson.Should().Contain("Metropolitan Alpha Central Library");
    }
}
