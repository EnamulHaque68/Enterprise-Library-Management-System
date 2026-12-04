using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Members;
using LMS.BuildingBlocks.MultiTenancy.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Members;

public class LibraryCardManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MemberIdGenerator _idGenerator;
    private readonly LibraryCardService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _memberId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public LibraryCardManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Cards_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");
        _dbContext = new LmsDbContext(options, _tenantContext);

        _idGenerator = new MemberIdGenerator(_dbContext, _tenantContext, NullLogger<MemberIdGenerator>.Instance);
        _service = new LibraryCardService(_dbContext, _tenantContext, _idGenerator, NullLogger<LibraryCardService>.Instance);

        // Seed member
        _dbContext.Members.Add(new Member(_memberId, _tenantId)
        {
            FirstName = "John",
            LastName = "McCarthy",
            Email = "mccarthy@stanford.edu",
            MembershipNumber = "MEM-JM-01",
            MembershipExpiryDate = DateTime.UtcNow.AddYears(1)
        });
        _dbContext.SaveChanges();
    }

    [Fact]
    public async Task IssueCardAsync_WhenValidData_IssuesNewCard()
    {
        var request = new IssueLibraryCardRequest
        {
            MemberId = _memberId,
            Barcode = "CARD-JM-01",
            IsPrimary = true
        };

        var result = await _service.IssueCardAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Barcode.Should().Be("CARD-JM-01");
        result.Value.IsPrimary.Should().BeTrue();
        result.Value.Status.Should().Be("Active");
    }

    [Fact]
    public async Task IssueCardAsync_WhenIsPrimaryTrue_DemotesExistingCards()
    {
        await _service.IssueCardAsync(new IssueLibraryCardRequest
        {
            MemberId = _memberId,
            Barcode = "CARD-JM-01",
            IsPrimary = true
        });

        // Issue second card marked as primary
        var card2 = await _service.IssueCardAsync(new IssueLibraryCardRequest
        {
            MemberId = _memberId,
            Barcode = "CARD-JM-02",
            IsPrimary = true
        });

        card2.IsSuccess.Should().BeTrue();
        card2.Value.IsPrimary.Should().BeTrue();

        var firstCard = await _dbContext.LibraryCards.FirstOrDefaultAsync(c => c.Barcode == "CARD-JM-01");
        firstCard!.IsPrimary.Should().BeFalse();
    }

    [Fact]
    public async Task IssueCardAsync_WhenDuplicateBarcode_ReturnsConflict()
    {
        await _service.IssueCardAsync(new IssueLibraryCardRequest
        {
            MemberId = _memberId,
            Barcode = "CARD-DUP"
        });

        var result = await _service.IssueCardAsync(new IssueLibraryCardRequest
        {
            MemberId = _memberId,
            Barcode = "CARD-DUP"
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Card.DuplicateBarcode");
    }

    [Fact]
    public async Task UpdateCardStatusAsync_WhenStatusUpdated_SetsStatusAndUnsetsPrimaryIfNonActive()
    {
        var card = await _service.IssueCardAsync(new IssueLibraryCardRequest
        {
            MemberId = _memberId,
            Barcode = "CARD-LOST",
            IsPrimary = true
        });

        var updateResult = await _service.UpdateCardStatusAsync(card.Value.Id, new UpdateLibraryCardStatusRequest
        {
            Status = "Lost",
            Notes = "Reported lost at campus cafeteria"
        });

        updateResult.IsSuccess.Should().BeTrue();

        var updated = await _dbContext.LibraryCards.FirstOrDefaultAsync(c => c.Id == card.Value.Id);
        updated!.Status.Should().Be("Lost");
        updated.IsPrimary.Should().BeFalse();
        updated.Notes.Should().Contain("campus cafeteria");
    }
}
