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

public class ReadingProgramManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly FakeNotificationService _fakeNotifications;
    private readonly ReadingProgramService _programService;
    private readonly Guid _tenantId = Guid.Parse("22222222-3333-4444-5555-666666666666");
    private readonly Guid _staffUserId = Guid.Parse("ffffffff-1111-2222-3333-444444444444");

    public ReadingProgramManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_ReadingProg_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "READING_TENANT", "Reading Test Tenant");

        _currentUser = new MockCurrentUser
        {
            UserId = _staffUserId,
            Email = "program.coord@library.org",
            Username = "progcoord",
            Role = "LibraryAdmin"
        };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _fakeNotifications = new FakeNotificationService();
        _programService = new ReadingProgramService(
            _dbContext,
            _tenantContext,
            _currentUser,
            _fakeNotifications,
            NullLogger<ReadingProgramService>.Instance);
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
    public async Task CreateReadingProgramAsync_WithValidData_CreatesDraftProgram()
    {
        // Arrange
        var request = new CreateReadingProgramRequest
        {
            Title = "Summer Reading Challenge 2026",
            Description = "Read 10 books during summer vacation to win badges and certificates.",
            GoalType = "BooksCount",
            TargetGoal = 10,
            StartDateUtc = DateTime.UtcNow.AddDays(1),
            EndDateUtc = DateTime.UtcNow.AddDays(60)
        };

        // Act
        var result = await _programService.CreateReadingProgramAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Summer Reading Challenge 2026");
        result.Value.Status.Should().Be("Draft");
        result.Value.GoalType.Should().Be("BooksCount");
        result.Value.TargetGoal.Should().Be(10);
        result.Value.EnrolledMembersCount.Should().Be(0);

        var saved = await _dbContext.ReadingPrograms.FindAsync(result.Value.Id);
        saved.Should().NotBeNull();
        saved!.TenantId.Should().Be(_tenantId);
    }

    [Fact]
    public async Task ActivateReadingProgramAsync_TransitionsStatusToActive()
    {
        // Arrange
        var createResult = await _programService.CreateReadingProgramAsync(new CreateReadingProgramRequest
        {
            Title = "Winter Reading Blitz",
            GoalType = "PagesCount",
            TargetGoal = 1000,
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddDays(30)
        });
        var programId = createResult.Value.Id;

        // Act
        var activateResult = await _programService.ActivateReadingProgramAsync(programId);

        // Assert
        activateResult.IsSuccess.Should().BeTrue();
        activateResult.Value.Status.Should().Be("Active");

        var program = await _dbContext.ReadingPrograms.FindAsync(programId);
        program!.Status.Should().Be("Active");
    }

    [Fact]
    public async Task EnrollMemberAsync_InActiveProgram_SucceedsAndIncrementsEnrolledCount()
    {
        // Arrange
        var member = await SeedMemberAsync("reader1@test.org", "Lucy", "Pevensie");
        var createResult = await _programService.CreateReadingProgramAsync(new CreateReadingProgramRequest
        {
            Title = "Fantasy Book Quest",
            GoalType = "BooksCount",
            TargetGoal = 5,
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddDays(45)
        });
        var programId = createResult.Value.Id;
        await _programService.ActivateReadingProgramAsync(programId);

        // Act
        var enrollResult = await _programService.EnrollMemberAsync(programId, new EnrollInReadingProgramRequest
        {
            MemberId = member.Id
        });

        // Assert
        enrollResult.IsSuccess.Should().BeTrue();
        enrollResult.Value.Status.Should().Be("Active");
        enrollResult.Value.CurrentProgress.Should().Be(0);
        enrollResult.Value.ProgressPercentage.Should().Be(0);

        var program = await _dbContext.ReadingPrograms.FindAsync(programId);
        program!.EnrolledMembersCount.Should().Be(1);

        _fakeNotifications.CreatedNotifications.Should().ContainSingle(n => n.Type == "ReadingProgram");
    }

    [Fact]
    public async Task EnrollMemberAsync_DuplicateEnrollment_FailsWithConflict()
    {
        // Arrange
        var member = await SeedMemberAsync("reader2@test.org", "Edmund", "Pevensie");
        var createResult = await _programService.CreateReadingProgramAsync(new CreateReadingProgramRequest
        {
            Title = "Sci-Fi Explorer Challenge",
            GoalType = "BooksCount",
            TargetGoal = 4,
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddDays(30)
        });
        var programId = createResult.Value.Id;
        await _programService.ActivateReadingProgramAsync(programId);

        await _programService.EnrollMemberAsync(programId, new EnrollInReadingProgramRequest { MemberId = member.Id });

        // Act - Attempt duplicate enrollment
        var dupResult = await _programService.EnrollMemberAsync(programId, new EnrollInReadingProgramRequest { MemberId = member.Id });

        // Assert
        dupResult.IsFailure.Should().BeTrue();
        dupResult.Error.Code.Should().Be("ReadingProgram.AlreadyEnrolled");
    }

    [Fact]
    public async Task LogProgressAsync_CalculatesPercentageAndCompletesWhenGoalReached()
    {
        // Arrange
        var member = await SeedMemberAsync("champion@test.org", "Peter", "Pevensie");
        var createResult = await _programService.CreateReadingProgramAsync(new CreateReadingProgramRequest
        {
            Title = "Classics Marathon",
            GoalType = "BooksCount",
            TargetGoal = 10,
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddDays(60)
        });
        var programId = createResult.Value.Id;
        await _programService.ActivateReadingProgramAsync(programId);

        var enrollment = await _programService.EnrollMemberAsync(programId, new EnrollInReadingProgramRequest
        {
            MemberId = member.Id
        });
        var enrollmentId = enrollment.Value.Id;

        // Act 1: Log partial progress (4 books)
        var log1 = await _programService.LogProgressAsync(new LogReadingProgressRequest
        {
            ReadingProgramEnrollmentId = enrollmentId,
            ProgressUnits = 4,
            BookTitle = "Pride and Prejudice",
            AuthorName = "Jane Austen",
            Notes = "Loved the characters."
        });

        // Assert 1
        log1.IsSuccess.Should().BeTrue();
        log1.Value.ProgressUnits.Should().Be(4);

        var updatedEnrollment1 = await _dbContext.ReadingProgramEnrollments.FindAsync(enrollmentId);
        updatedEnrollment1!.CurrentProgress.Should().Be(4);
        updatedEnrollment1.ProgressPercentage.Should().Be(40.0m);
        updatedEnrollment1.Status.Should().Be("Active");

        // Act 2: Log remaining progress (6 books) to meet 10-book goal
        var log2 = await _programService.LogProgressAsync(new LogReadingProgressRequest
        {
            ReadingProgramEnrollmentId = enrollmentId,
            ProgressUnits = 6,
            BookTitle = "War and Peace",
            AuthorName = "Leo Tolstoy",
            Notes = "Challenging read but rewarding."
        });

        // Assert 2
        log2.IsSuccess.Should().BeTrue();
        var updatedEnrollment2 = await _dbContext.ReadingProgramEnrollments.FindAsync(enrollmentId);
        updatedEnrollment2!.CurrentProgress.Should().Be(10);
        updatedEnrollment2.ProgressPercentage.Should().Be(100.0m);
        updatedEnrollment2.Status.Should().Be("Completed");
        updatedEnrollment2.CompletedAtUtc.Should().NotBeNull();

        var program = await _dbContext.ReadingPrograms.FindAsync(programId);
        program!.CompletedMembersCount.Should().Be(1);

        // Verification of log records
        var logs = await _dbContext.ReadingProgressLogs
            .Where(l => l.ReadingProgramEnrollmentId == enrollmentId)
            .ToListAsync();
        logs.Should().HaveCount(2);
    }

    [Fact]
    public async Task CloseReadingProgramAsync_ClosesProgramSuccessfully()
    {
        // Arrange
        var createResult = await _programService.CreateReadingProgramAsync(new CreateReadingProgramRequest
        {
            Title = "Spring Poetry Marathon",
            GoalType = "PagesCount",
            TargetGoal = 500,
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddDays(14)
        });
        var programId = createResult.Value.Id;
        await _programService.ActivateReadingProgramAsync(programId);

        // Act
        var closeResult = await _programService.CloseReadingProgramAsync(programId);

        // Assert
        closeResult.IsSuccess.Should().BeTrue();
        closeResult.Value.Status.Should().Be("Completed");
    }
}
