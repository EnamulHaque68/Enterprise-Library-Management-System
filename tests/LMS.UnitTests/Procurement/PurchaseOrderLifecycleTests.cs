using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Procurement;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Procurement;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Inventory;
using LMS.BuildingBlocks.Infrastructure.Procurement;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Procurement;

public class PurchaseOrderLifecycleTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly ProcurementService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _vendorId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public PurchaseOrderLifecycleTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_PurchOrder_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "purchasing_agent" };
        _dbContext = new LmsDbContext(options, _tenantContext);

        // Seed branch & vendor
        _dbContext.Branches.Add(new Branch(_branchId, _tenantId)
        {
            Name = "Main Branch",
            Code = "MAIN",
            InstitutionId = Guid.NewGuid(),
            LibraryId = Guid.NewGuid(),
            IsActive = true
        });

        _dbContext.Vendors.Add(new Vendor(_vendorId, _tenantId)
        {
            Name = "Wiley & Sons",
            Code = "WILEY",
            IsActive = true
        });

        _dbContext.SaveChanges();

        var accessionService = new AccessionService(_dbContext, _tenantContext, _currentUser, NullLogger<AccessionService>.Instance);
        var barcodeService = new BarcodeService(_dbContext, _tenantContext, _currentUser);
        _service = new ProcurementService(_dbContext, _tenantContext, _currentUser, accessionService, barcodeService, NullLogger<ProcurementService>.Instance);
    }

    [Fact]
    public async Task CreatePurchaseOrderAsync_ValidRequest_GeneratesOrderNumberAndComputesTotal()
    {
        var request = new CreatePurchaseOrderRequest
        {
            VendorId = _vendorId,
            BranchId = _branchId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { Title = "Operating Systems Concepts", Quantity = 4, UnitPrice = 50.00m },
                new() { Title = "Computer Networking", Quantity = 2, UnitPrice = 75.00m }
            }
        };

        var result = await _service.CreatePurchaseOrderAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.OrderNumber.Should().StartWith("PO-");
        result.Value.Status.Should().Be("Draft");
        result.Value.TotalAmount.Should().Be(350.00m); // 4*50 + 2*75
        result.Value.TotalOrderedCount.Should().Be(6);
        result.Value.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreatePurchaseOrderAsync_InactiveVendor_ReturnsValidationError()
    {
        var inactiveVendorId = Guid.NewGuid();
        _dbContext.Vendors.Add(new Vendor(inactiveVendorId, _tenantId)
        {
            Name = "Defunct Books",
            Code = "DEFUNCT",
            IsActive = false
        });
        await _dbContext.SaveChangesAsync();

        var request = new CreatePurchaseOrderRequest
        {
            VendorId = inactiveVendorId,
            BranchId = _branchId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { Title = "Book", Quantity = 1, UnitPrice = 10 }
            }
        };

        var result = await _service.CreatePurchaseOrderAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Vendor.Inactive");
    }

    [Fact]
    public async Task SubmitPurchaseOrderAsync_DraftOrder_TransitionsToSubmitted()
    {
        var createRes = await _service.CreatePurchaseOrderAsync(new CreatePurchaseOrderRequest
        {
            VendorId = _vendorId,
            BranchId = _branchId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { Title = "Test Title", Quantity = 1, UnitPrice = 20 }
            }
        });

        var submitRes = await _service.SubmitPurchaseOrderAsync(createRes.Value.Id);

        submitRes.IsSuccess.Should().BeTrue();
        submitRes.Value.Status.Should().Be("Submitted");
    }

    [Fact]
    public async Task ApprovePurchaseOrderAsync_SubmittedOrder_TransitionsToApproved()
    {
        var createRes = await _service.CreatePurchaseOrderAsync(new CreatePurchaseOrderRequest
        {
            VendorId = _vendorId,
            BranchId = _branchId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { Title = "Test Title", Quantity = 1, UnitPrice = 20 }
            }
        });

        await _service.SubmitPurchaseOrderAsync(createRes.Value.Id);

        var approveRes = await _service.ApprovePurchaseOrderAsync(createRes.Value.Id);

        approveRes.IsSuccess.Should().BeTrue();
        approveRes.Value.Status.Should().Be("Approved");
        approveRes.Value.ApprovedBy.Should().NotBeNull();
    }

    [Fact]
    public async Task IssuePurchaseOrderAsync_ApprovedOrder_TransitionsToIssued()
    {
        var createRes = await _service.CreatePurchaseOrderAsync(new CreatePurchaseOrderRequest
        {
            VendorId = _vendorId,
            BranchId = _branchId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { Title = "Test Title", Quantity = 1, UnitPrice = 20 }
            }
        });

        await _service.ApprovePurchaseOrderAsync(createRes.Value.Id);

        var issueRes = await _service.IssuePurchaseOrderAsync(createRes.Value.Id);

        issueRes.IsSuccess.Should().BeTrue();
        issueRes.Value.Status.Should().Be("Issued");
    }

    [Fact]
    public async Task CancelPurchaseOrderAsync_DraftOrApprovedOrder_TransitionsToCancelled()
    {
        var createRes = await _service.CreatePurchaseOrderAsync(new CreatePurchaseOrderRequest
        {
            VendorId = _vendorId,
            BranchId = _branchId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { Title = "Test Title", Quantity = 1, UnitPrice = 20 }
            }
        });

        var cancelRes = await _service.CancelPurchaseOrderAsync(createRes.Value.Id, "Budget cut");

        cancelRes.IsSuccess.Should().BeTrue();
        cancelRes.Value.Status.Should().Be("Cancelled");
        cancelRes.Value.Notes.Should().Contain("Budget cut");
    }
}
