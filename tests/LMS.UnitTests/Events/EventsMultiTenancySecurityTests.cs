using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Events;
using LMS.BuildingBlocks.Domain.Entities.Events;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Events;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Events;

public class EventsMultiTenancySecurityTests
{
    private readonly Guid _tenantAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Guid _tenantBId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    private readonly DbContextOptions<LmsDbContext> _sharedDbOptions;

    public EventsMultiTenancySecurityTests()
    {
        _sharedDbOptions = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Events_Security_{Guid.NewGuid()}")
            .Options;
    }

    private (LibraryEventService eventService, ReadingProgramService programService, LmsDbContext dbContext, FakeNotificationService fakeNotifications)
        CreateTenantEnvironment(Guid tenantId, string email, string role)
    {
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, $"CODE_{tenantId:N}"[..8], $"Tenant {tenantId}");

        var currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = email,
            Username = email.Split('@')[0],
            Role = role
        };

        var dbContext = new LmsDbContext(_sharedDbOptions, tenantContext);
        var fakeNotifications = new FakeNotificationService();

        var eventService = new LibraryEventService(
            dbContext,
            tenantContext,
            currentUser,
            fakeNotifications,
            NullLogger<LibraryEventService>.Instance);

        var programService = new ReadingProgramService(
            dbContext,
            tenantContext,
            currentUser,
            fakeNotifications,
            NullLogger<ReadingProgramService>.Instance);

        return (eventService, programService, dbContext, fakeNotifications);
    }

    [Fact]
    public async Task GetEventByIdAsync_WhenCalledByAnotherTenant_ReturnsNotFound()
    {
        // Arrange
        var (eventServiceA, _, dbA, _) = CreateTenantEnvironment(_tenantAId, "adminA@tenantA.com", "LibraryAdmin");
        var (eventServiceB, _, _, _) = CreateTenantEnvironment(_tenantBId, "adminB@tenantB.com", "LibraryAdmin");

        var createResult = await eventServiceA.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Confidential Tenant A Summit",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(7),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(7).AddHours(2),
            MaxCapacity = 50
        });
        createResult.IsSuccess.Should().BeTrue();
        var eventAId = createResult.Value.Id;

        // Act - Tenant B tries to retrieve Tenant A's event by ID
        var accessResult = await eventServiceB.GetEventByIdAsync(eventAId);

        // Assert - Strict data isolation
        accessResult.IsFailure.Should().BeTrue();
        accessResult.Error.Code.Should().Be("Event.NotFound");
    }

    [Fact]
    public async Task GetEventsAsync_WhenCalledByTenantB_DoesNotExposeTenantAEvents()
    {
        // Arrange
        var (eventServiceA, _, _, _) = CreateTenantEnvironment(_tenantAId, "adminA@tenantA.com", "LibraryAdmin");
        var (eventServiceB, _, _, _) = CreateTenantEnvironment(_tenantBId, "adminB@tenantB.com", "LibraryAdmin");

        await eventServiceA.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Tenant A Only Event",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(3),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(3).AddHours(1),
            MaxCapacity = 20
        });

        // Act - Tenant B lists all events
        var listResult = await eventServiceB.GetEventsAsync(new LibraryEventFilterRequest { PageNumber = 1, PageSize = 10 });

        // Assert
        listResult.IsSuccess.Should().BeTrue();
        listResult.Value.Items.Should().NotContain(e => e.Title == "Tenant A Only Event");
    }

    [Fact]
    public async Task UpdateEventAsync_WhenCalledByAnotherTenant_ReturnsNotFound()
    {
        // Arrange
        var (eventServiceA, _, _, _) = CreateTenantEnvironment(_tenantAId, "adminA@tenantA.com", "LibraryAdmin");
        var (eventServiceB, _, _, _) = CreateTenantEnvironment(_tenantBId, "adminB@tenantB.com", "LibraryAdmin");

        var createResult = await eventServiceA.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Original Tenant A Event",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(5),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(5).AddHours(1),
            MaxCapacity = 30
        });
        var eventAId = createResult.Value.Id;

        // Act - Tenant B attempts malicious edit
        var maliciousEdit = await eventServiceB.UpdateEventAsync(eventAId, new UpdateLibraryEventRequest
        {
            Title = "Hijacked Event Title",
            EventType = "Virtual",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(5),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(5).AddHours(1),
            MaxCapacity = 999
        });

        // Assert - Blocked by tenant filter
        maliciousEdit.IsFailure.Should().BeTrue();
        maliciousEdit.Error.Code.Should().Be("Event.NotFound");

        // Verify original remains unmodified
        var original = await eventServiceA.GetEventByIdAsync(eventAId);
        original.Value.Title.Should().Be("Original Tenant A Event");
    }

    [Fact]
    public async Task RegisterForEventAsync_CrossTenantRegistration_IsBlocked()
    {
        // Arrange
        var (eventServiceA, _, dbA, _) = CreateTenantEnvironment(_tenantAId, "adminA@tenantA.com", "LibraryAdmin");
        var (eventServiceB, _, dbB, _) = CreateTenantEnvironment(_tenantBId, "memberB@tenantB.com", "Member");

        var createResult = await eventServiceA.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Exclusive Tenant A Workshop",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(10),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(10).AddHours(2),
            MaxCapacity = 10,
            IsRegistrationRequired = true
        });
        var eventAId = createResult.Value.Id;
        await eventServiceA.PublishEventAsync(eventAId);

        // Seed Member in Tenant B
        var memberBId = Guid.NewGuid();
        var memberB = new Member(memberBId, _tenantBId)
        {
            UserId = Guid.NewGuid(),
            FirstName = "Malicious",
            LastName = "Actor",
            Email = "memberB@tenantB.com",
            MembershipNumber = "MEM-B-001",
            Status = "Active"
        };
        dbB.Members.Add(memberB);
        await dbB.SaveChangesAsync();

        // Act - Tenant B member attempts to register for Tenant A's event
        var regResult = await eventServiceB.RegisterForEventAsync(eventAId, new RegisterForEventRequest
        {
            MemberId = memberB.Id
        });

        // Assert
        regResult.IsFailure.Should().BeTrue();
        regResult.Error.Code.Should().Be("Event.NotFound");
    }

    [Fact]
    public async Task ReadingProgram_CrossTenantAccessAndEnrollment_IsStrictlyIsolated()
    {
        // Arrange
        var (_, programServiceA, dbA, _) = CreateTenantEnvironment(_tenantAId, "adminA@tenantA.com", "LibraryAdmin");
        var (_, programServiceB, dbB, _) = CreateTenantEnvironment(_tenantBId, "memberB@tenantB.com", "Member");

        var createResult = await programServiceA.CreateReadingProgramAsync(new CreateReadingProgramRequest
        {
            Title = "Tenant A Summer Readers Club",
            GoalType = "BooksCount",
            TargetGoal = 15,
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddDays(90)
        });
        var programAId = createResult.Value.Id;
        await programServiceA.ActivateReadingProgramAsync(programAId);

        // Seed Member in Tenant B
        var memberBId = Guid.NewGuid();
        var memberB = new Member(memberBId, _tenantBId)
        {
            UserId = Guid.NewGuid(),
            FirstName = "TenantB",
            LastName = "Reader",
            Email = "memberB@tenantB.com",
            MembershipNumber = "MEM-B-002",
            Status = "Active"
        };
        dbB.Members.Add(memberB);
        await dbB.SaveChangesAsync();

        // Act 1: Tenant B tries to get program A details
        var accessResult = await programServiceB.GetReadingProgramByIdAsync(programAId);

        // Assert 1: Forbidden / Not Found
        accessResult.IsFailure.Should().BeTrue();
        accessResult.Error.Code.Should().Be("ReadingProgram.NotFound");

        // Act 2: Tenant B tries to enroll in program A
        var enrollResult = await programServiceB.EnrollMemberAsync(programAId, new EnrollInReadingProgramRequest
        {
            MemberId = memberB.Id
        });

        // Assert 2: Enrollment blocked
        enrollResult.IsFailure.Should().BeTrue();
        enrollResult.Error.Code.Should().Be("ReadingProgram.NotFound");
    }
}
