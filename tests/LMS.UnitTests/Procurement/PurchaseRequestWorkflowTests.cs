using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Procurement;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Inventory;
using LMS.BuildingBlocks.Infrastructure.Procurement;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Procurement;

public class PurchaseRequestWorkflowTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly ProcurementService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public PurchaseRequestWorkflowTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_PurchReq_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "officer_alice" };
        _dbContext = new LmsDbContext(options, _tenantContext);

        // Seed branch
        _dbContext.Branches.Add(new Branch(_branchId, _tenantId)
        {
            Name = "Main Branch",
            Code = "MAIN",
            InstitutionId = Guid.NewGuid(),
            LibraryId = Guid.NewGuid(),
            IsActive = true
        });
        _dbContext.SaveChanges();

        var accessionService = new AccessionService(_dbContext, _tenantContext, _currentUser, NullLogger<AccessionService>.Instance);
        var barcodeService = new BarcodeService(_dbContext, _tenantContext, _currentUser);
        _service = new ProcurementService(_dbContext, _tenantContext, _currentUser, accessionService, barcodeService, NullLogger<ProcurementService>.Instance);
    }

    [Fact]
    public async Task CreatePurchaseRequestAsync_ValidRequest_CreatesPendingRequest()
    {
        var request = new CreatePurchaseRequestRequest
        {
            BranchId = _branchId,
            Title = "Domain-Driven Design",
            Author = "Eric Evans",
            Isbn = "9780321125217",
            Quantity = 3,
            EstimatedCost = 150.00m,
            Justification = "Core software engineering reference"
        };

        var result = await _service.CreatePurchaseRequestAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("Pending");
        result.Value.Title.Should().Be("Domain-Driven Design");
        result.Value.Quantity.Should().Be(3);
        result.Value.RequestedBy.Should().Be(_currentUser.UserId!.Value.ToString());
    }

    [Fact]
    public async Task CreatePurchaseRequestAsync_InvalidQuantity_ReturnsValidationError()
    {
        var request = new CreatePurchaseRequestRequest
        {
            BranchId = _branchId,
            Title = "Test Book",
            Quantity = 0
        };

        var result = await _service.CreatePurchaseRequestAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("PurchaseRequest.InvalidQuantity");
    }

    [Fact]
    public async Task ReviewPurchaseRequestAsync_ByOtherUser_ApprovesSuccessfully()
    {
        // Created by Alice
        var createRes = await _service.CreatePurchaseRequestAsync(new CreatePurchaseRequestRequest
        {
            BranchId = _branchId,
            Title = "Refactoring",
            Quantity = 2
        });
        createRes.IsSuccess.Should().BeTrue();

        // Bob reviews (Separation of duties respected)
        _currentUser.UserId = Guid.NewGuid();
        _currentUser.Username = "director_bob";

        var reviewRes = await _service.ReviewPurchaseRequestAsync(createRes.Value.Id, new ReviewPurchaseRequestRequest
        {
            Approved = true,
            Notes = "Budget approved for engineering collection"
        });

        reviewRes.IsSuccess.Should().BeTrue();
        reviewRes.Value.Status.Should().Be("Approved");
        reviewRes.Value.ReviewedBy.Should().Be(_currentUser.UserId.Value.ToString());
        reviewRes.Value.ReviewNotes.Should().Be("Budget approved for engineering collection");
    }

    [Fact]
    public async Task ReviewPurchaseRequestAsync_BySameUser_ReturnsCannotApproveOwnRequestError()
    {
        // Created by Alice
        var createRes = await _service.CreatePurchaseRequestAsync(new CreatePurchaseRequestRequest
        {
            BranchId = _branchId,
            Title = "Patterns of Enterprise Application Architecture",
            Quantity = 1
        });
        createRes.IsSuccess.Should().BeTrue();

        // Alice attempts to review/approve her own request
        var reviewRes = await _service.ReviewPurchaseRequestAsync(createRes.Value.Id, new ReviewPurchaseRequestRequest
        {
            Approved = true,
            Notes = "Self-approval attempt"
        });

        reviewRes.IsFailure.Should().BeTrue();
        reviewRes.Error.Code.Should().Be("Procurement.CannotApproveOwnRequest");
    }

    [Fact]
    public async Task ReviewPurchaseRequestAsync_Reject_SetsStatusToRejectedWithReason()
    {
        var createRes = await _service.CreatePurchaseRequestAsync(new CreatePurchaseRequestRequest
        {
            BranchId = _branchId,
            Title = "Out of Scope Book",
            Quantity = 1
        });
        createRes.IsSuccess.Should().BeTrue();

        _currentUser.UserId = Guid.NewGuid();
        _currentUser.Username = "approver_charlie";

        var reviewRes = await _service.ReviewPurchaseRequestAsync(createRes.Value.Id, new ReviewPurchaseRequestRequest
        {
            Approved = false,
            Notes = "Duplicate existing holdings in circulation"
        });

        reviewRes.IsSuccess.Should().BeTrue();
        reviewRes.Value.Status.Should().Be("Rejected");
        reviewRes.Value.ReviewNotes.Should().Be("Duplicate existing holdings in circulation");
    }

    [Fact]
    public async Task UpdatePurchaseRequestAsync_NonPendingRequest_ReturnsValidationError()
    {
        var createRes = await _service.CreatePurchaseRequestAsync(new CreatePurchaseRequestRequest
        {
            BranchId = _branchId,
            Title = "Initial Title",
            Quantity = 1
        });

        // Approve it first
        _currentUser.UserId = Guid.NewGuid();
        await _service.ReviewPurchaseRequestAsync(createRes.Value.Id, new ReviewPurchaseRequestRequest { Approved = true });

        // Try updating approved request
        var updateRes = await _service.UpdatePurchaseRequestAsync(createRes.Value.Id, new UpdatePurchaseRequestRequest
        {
            Title = "Changed Title",
            Quantity = 5
        });

        updateRes.IsFailure.Should().BeTrue();
        updateRes.Error.Code.Should().Be("PurchaseRequest.CannotModify");
    }
}
