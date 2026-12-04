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

public class LibraryEventManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly FakeNotificationService _fakeNotifications;
    private readonly LibraryEventService _eventService;
    private readonly Guid _tenantId = Guid.Parse("11111111-2222-3333-4444-555555555555");
    private readonly Guid _staffUserId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");

    public LibraryEventManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Events_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "EVENT_TENANT", "Event Test Tenant");

        _currentUser = new MockCurrentUser
        {
            UserId = _staffUserId,
            Email = "events.admin@library.org",
            Username = "eventadmin",
            Role = "LibraryAdmin"
        };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _fakeNotifications = new FakeNotificationService();
        _eventService = new LibraryEventService(
            _dbContext,
            _tenantContext,
            _currentUser,
            _fakeNotifications,
            NullLogger<LibraryEventService>.Instance);
    }

    private async Task<Member> SeedMemberAsync(string email, string firstName, string lastName)
    {
        var memberId = Guid.NewGuid();
        var member = new Member(memberId, _tenantId)
        {
            UserId = Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            MembershipNumber = $"MEM-{Guid.NewGuid():N}"[..10],
            Status = "Active"
        };
        _dbContext.Members.Add(member);
        await _dbContext.SaveChangesAsync();
        return member;
    }

    [Fact]
    public async Task CreateEventAsync_WithValidData_CreatesDraftEvent()
    {
        // Arrange
        var request = new CreateLibraryEventRequest
        {
            Title = "Summer Author Talk & Book Signing",
            Description = "Meet best-selling authors in person.",
            Category = "Adult",
            EventType = "InPerson",
            Venue = "Central Library Auditorium A",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(7),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(7).AddHours(2),
            RegistrationOpenDateUtc = DateTime.UtcNow.AddDays(1),
            RegistrationCloseDateUtc = DateTime.UtcNow.AddDays(6),
            MaxCapacity = 50,
            IsRegistrationRequired = true,
            AllowWaitlist = true,
            IsPublic = true
        };

        // Act
        var result = await _eventService.CreateEventAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Title.Should().Be("Summer Author Talk & Book Signing");
        result.Value.Status.Should().Be("Draft");
        result.Value.IsPublished.Should().BeFalse();
        result.Value.MaxCapacity.Should().Be(50);
        result.Value.CurrentRegisteredCount.Should().Be(0);

        var saved = await _dbContext.LibraryEvents.FirstOrDefaultAsync(e => e.Id == result.Value.Id);
        saved.Should().NotBeNull();
        saved!.Status.Should().Be("Draft");
        saved.TenantId.Should().Be(_tenantId);
    }

    [Fact]
    public async Task UpdateEventAsync_WithValidChanges_UpdatesEventRecord()
    {
        // Arrange
        var createResult = await _eventService.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Original Event Title",
            EventType = "InPerson",
            Category = "General",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(5),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(5).AddHours(1),
            MaxCapacity = 30
        });
        var eventId = createResult.Value.Id;

        // Act
        var updateResult = await _eventService.UpdateEventAsync(eventId, new UpdateLibraryEventRequest
        {
            Title = "Updated Masterclass Series",
            Description = "Updated comprehensive session notes.",
            Category = "Teens",
            EventType = "Virtual",
            Venue = "https://meet.library.org/class",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(6),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(6).AddHours(2),
            MaxCapacity = 40,
            IsRegistrationRequired = true,
            AllowWaitlist = true,
            IsPublic = true
        });

        // Assert
        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.Title.Should().Be("Updated Masterclass Series");
        updateResult.Value.MaxCapacity.Should().Be(40);
        updateResult.Value.EventType.Should().Be("Virtual");
    }

    [Fact]
    public async Task PublishEventAsync_DraftEvent_TransitionsToPublished()
    {
        // Arrange
        var createResult = await _eventService.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "STEM Robotics for Kids",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(3),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(3).AddHours(2),
            MaxCapacity = 20
        });
        var eventId = createResult.Value.Id;

        // Act
        var pubResult = await _eventService.PublishEventAsync(eventId);

        // Assert
        pubResult.IsSuccess.Should().BeTrue();
        pubResult.Value.Status.Should().Be("Published");
        pubResult.Value.IsPublished.Should().BeTrue();
    }

    [Fact]
    public async Task CancelEventAsync_PublishedEvent_TransitionsToCancelled()
    {
        // Arrange
        var createResult = await _eventService.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Coding Bootcamp",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(4),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(4).AddHours(3),
            MaxCapacity = 25
        });
        var eventId = createResult.Value.Id;
        await _eventService.PublishEventAsync(eventId);

        // Act
        var cancelResult = await _eventService.CancelEventAsync(eventId, "Speaker unavailable");

        // Assert
        cancelResult.IsSuccess.Should().BeTrue();
        cancelResult.Value.Status.Should().Be("Cancelled");
        cancelResult.Value.IsPublished.Should().BeFalse();
    }

    [Fact]
    public async Task RegisterForEventAsync_AvailableCapacity_SucceedsAndIncrementsCount()
    {
        // Arrange
        var member = await SeedMemberAsync("alice@test.org", "Alice", "Smith");
        var createResult = await _eventService.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Poetry Workshop",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(5),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(5).AddHours(2),
            MaxCapacity = 10,
            IsRegistrationRequired = true,
            AllowWaitlist = true
        });
        var eventId = createResult.Value.Id;
        await _eventService.PublishEventAsync(eventId);

        // Act
        var regResult = await _eventService.RegisterForEventAsync(eventId, new RegisterForEventRequest
        {
            MemberId = member.Id
        });

        // Assert
        regResult.IsSuccess.Should().BeTrue();
        regResult.Value.Status.Should().Be("Registered");
        regResult.Value.MemberName.Should().Be("Alice Smith");

        var evt = await _dbContext.LibraryEvents.FindAsync(eventId);
        evt!.CurrentRegisteredCount.Should().Be(1);

        _fakeNotifications.CreatedNotifications.Should().ContainSingle(n => n.Type == "EventRegistration");
    }

    [Fact]
    public async Task RegisterForEventAsync_DuplicateRegistration_FailsWithConflict()
    {
        // Arrange
        var member = await SeedMemberAsync("bob@test.org", "Bob", "Jones");
        var createResult = await _eventService.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Creative Writing Class",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(3),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(3).AddHours(1),
            MaxCapacity = 15,
            IsRegistrationRequired = true
        });
        var eventId = createResult.Value.Id;
        await _eventService.PublishEventAsync(eventId);

        await _eventService.RegisterForEventAsync(eventId, new RegisterForEventRequest { MemberId = member.Id });

        // Act - Second registration attempt
        var dupResult = await _eventService.RegisterForEventAsync(eventId, new RegisterForEventRequest { MemberId = member.Id });

        // Assert
        dupResult.IsFailure.Should().BeTrue();
        dupResult.Error.Code.Should().Be("Event.AlreadyRegistered");
    }

    [Fact]
    public async Task RegisterForEventAsync_CapacityFullWithWaitlist_PlacesOnWaitlist()
    {
        // Arrange
        var member1 = await SeedMemberAsync("user1@test.org", "User", "One");
        var member2 = await SeedMemberAsync("user2@test.org", "User", "Two");

        var createResult = await _eventService.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Exclusive VIP Book Club",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(2),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(2).AddHours(1),
            MaxCapacity = 1, // Only 1 seat
            IsRegistrationRequired = true,
            AllowWaitlist = true
        });
        var eventId = createResult.Value.Id;
        await _eventService.PublishEventAsync(eventId);

        // Register member 1 (fills capacity)
        var reg1 = await _eventService.RegisterForEventAsync(eventId, new RegisterForEventRequest { MemberId = member1.Id });
        reg1.Value.Status.Should().Be("Registered");

        // Act - Register member 2 when capacity is full
        var reg2 = await _eventService.RegisterForEventAsync(eventId, new RegisterForEventRequest { MemberId = member2.Id });

        // Assert
        reg2.IsSuccess.Should().BeTrue();
        reg2.Value.Status.Should().Be("Waitlisted");

        var evt = await _dbContext.LibraryEvents.FindAsync(eventId);
        evt!.CurrentRegisteredCount.Should().Be(1);

        var waitlistedReg = await _dbContext.EventRegistrations
            .FirstOrDefaultAsync(r => r.LibraryEventId == eventId && r.Status == "Waitlisted");
        waitlistedReg.Should().NotBeNull();
    }

    [Fact]
    public async Task RegisterForEventAsync_CapacityFullNoWaitlist_RejectsRegistration()
    {
        // Arrange
        var member1 = await SeedMemberAsync("person1@test.org", "Person", "One");
        var member2 = await SeedMemberAsync("person2@test.org", "Person", "Two");

        var createResult = await _eventService.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Limited Workshop",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(2),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(2).AddHours(1),
            MaxCapacity = 1,
            IsRegistrationRequired = true,
            AllowWaitlist = false // Waitlist disabled
        });
        var eventId = createResult.Value.Id;
        await _eventService.PublishEventAsync(eventId);

        await _eventService.RegisterForEventAsync(eventId, new RegisterForEventRequest { MemberId = member1.Id });

        // Act
        var reg2 = await _eventService.RegisterForEventAsync(eventId, new RegisterForEventRequest { MemberId = member2.Id });

        // Assert
        reg2.IsFailure.Should().BeTrue();
        reg2.Error.Code.Should().Be("Event.EventIsFull");
    }

    [Fact]
    public async Task CancelRegistrationAsync_WhenWaitlistExists_PromotesEarliestWaitlistedMember()
    {
        // Arrange
        var member1 = await SeedMemberAsync("first@test.org", "First", "Attendee");
        var member2 = await SeedMemberAsync("second@test.org", "Second", "Waitlisted");

        var createResult = await _eventService.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Photography Class",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(5),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(5).AddHours(2),
            MaxCapacity = 1,
            IsRegistrationRequired = true,
            AllowWaitlist = true
        });
        var eventId = createResult.Value.Id;
        await _eventService.PublishEventAsync(eventId);

        var reg1 = await _eventService.RegisterForEventAsync(eventId, new RegisterForEventRequest { MemberId = member1.Id });
        var reg2 = await _eventService.RegisterForEventAsync(eventId, new RegisterForEventRequest { MemberId = member2.Id });

        reg1.Value.Status.Should().Be("Registered");
        reg2.Value.Status.Should().Be("Waitlisted");

        // Act - Member 1 cancels registration
        var cancelResult = await _eventService.CancelRegistrationAsync(reg1.Value.Id, new CancelEventRegistrationRequest
        {
            CancellationReason = "Schedule conflict"
        });

        // Assert
        cancelResult.IsSuccess.Should().BeTrue();

        // Verify reg2 is now promoted to Registered
        var promotedReg = await _dbContext.EventRegistrations.FindAsync(reg2.Value.Id);
        promotedReg!.Status.Should().Be("Registered");

        var evt = await _dbContext.LibraryEvents.FindAsync(eventId);
        evt!.CurrentRegisteredCount.Should().Be(1);
    }

    [Fact]
    public async Task MarkAttendanceAsync_And_GetEventAttendance_TracksPresenceAccurately()
    {
        // Arrange
        var member1 = await SeedMemberAsync("attendee1@test.org", "Present", "Student");
        var member2 = await SeedMemberAsync("attendee2@test.org", "Absent", "Student");

        var createResult = await _eventService.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "History Seminar",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(1),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(1).AddHours(2),
            MaxCapacity = 10,
            IsRegistrationRequired = true
        });
        var eventId = createResult.Value.Id;
        await _eventService.PublishEventAsync(eventId);

        var reg1 = await _eventService.RegisterForEventAsync(eventId, new RegisterForEventRequest { MemberId = member1.Id });
        var reg2 = await _eventService.RegisterForEventAsync(eventId, new RegisterForEventRequest { MemberId = member2.Id });

        // Act - Mark member 1 present
        var markPresent = await _eventService.MarkAttendanceAsync(eventId, new MarkAttendanceRequest
        {
            MemberId = member1.Id,
            EventRegistrationId = reg1.Value.Id,
            IsPresent = true,
            Notes = "Arrived on time"
        });

        // Mark member 2 absent
        var markAbsent = await _eventService.MarkAttendanceAsync(eventId, new MarkAttendanceRequest
        {
            MemberId = member2.Id,
            EventRegistrationId = reg2.Value.Id,
            IsPresent = false,
            Notes = "Did not attend"
        });

        // Assert
        markPresent.IsSuccess.Should().BeTrue();
        markPresent.Value.IsPresent.Should().BeTrue();
        markAbsent.IsSuccess.Should().BeTrue();
        markAbsent.Value.IsPresent.Should().BeFalse();

        // Check attendance list
        var attendanceList = await _eventService.GetEventAttendanceAsync(eventId);
        attendanceList.IsSuccess.Should().BeTrue();
        attendanceList.Value.Should().HaveCount(2);
        attendanceList.Value.Should().ContainSingle(a => a.MemberId == member1.Id && a.IsPresent);
        attendanceList.Value.Should().ContainSingle(a => a.MemberId == member2.Id && !a.IsPresent);
    }

    [Fact]
    public async Task GetEventsDashboardStatsAsync_CalculatesKeyMetrics()
    {
        // Arrange
        var createResult = await _eventService.CreateEventAsync(new CreateLibraryEventRequest
        {
            Title = "Upcoming Science Fair",
            EventType = "InPerson",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(10),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(10).AddHours(4),
            MaxCapacity = 100
        });
        await _eventService.PublishEventAsync(createResult.Value.Id);

        // Act
        var stats = await _eventService.GetEventsDashboardStatsAsync();

        // Assert
        stats.IsSuccess.Should().BeTrue();
        stats.Value.TotalEvents.Should().BeGreaterThanOrEqualTo(1);
        stats.Value.UpcomingEvents.Should().BeGreaterThanOrEqualTo(1);
    }
}
