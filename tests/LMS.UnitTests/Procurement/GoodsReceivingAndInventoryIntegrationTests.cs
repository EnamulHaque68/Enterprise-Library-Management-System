using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Procurement;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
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

public class GoodsReceivingAndInventoryIntegrationTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly ProcurementService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _vendorId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public GoodsReceivingAndInventoryIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Receiving_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "receiving_clerk" };
        _dbContext = new LmsDbContext(options, _tenantContext);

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
            Name = "McGraw-Hill",
            Code = "MHILL",
            IsActive = true
        });

        _dbContext.SaveChanges();

        var accessionService = new AccessionService(_dbContext, _tenantContext, _currentUser, NullLogger<AccessionService>.Instance);
        var barcodeService = new BarcodeService(_dbContext, _tenantContext, _currentUser);
        _service = new ProcurementService(_dbContext, _tenantContext, _currentUser, accessionService, barcodeService, NullLogger<ProcurementService>.Instance);
    }

    [Fact]
    public async Task ReceivePurchaseOrderAsync_ValidShipment_CreatesReceiptAndPhysicalBookCopies()
    {
        var createPo = await _service.CreatePurchaseOrderAsync(new CreatePurchaseOrderRequest
        {
            VendorId = _vendorId,
            BranchId = _branchId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { Title = "Algorithms Unlocked", Author = "Thomas Cormen", Isbn = "9780262518802", Quantity = 2, UnitPrice = 30.00m }
            }
        });
        await _service.ApprovePurchaseOrderAsync(createPo.Value.Id);
        await _service.IssuePurchaseOrderAsync(createPo.Value.Id);

        var poiId = createPo.Value.Items[0].Id;

        var receiveReq = new ReceivePurchaseOrderRequest
        {
            InvoiceNumber = "INV-MH-001",
            InvoiceAmount = 60.00m,
            Notes = "All copies in pristine condition",
            Items = new List<ReceivePurchaseOrderItemRequest>
            {
                new() { PurchaseOrderItemId = poiId, QuantityReceived = 2, UnitCost = 30.00m }
            }
        };

        var receiveResult = await _service.ReceivePurchaseOrderAsync(createPo.Value.Id, receiveReq);

        receiveResult.IsSuccess.Should().BeTrue();
        receiveResult.Value.ReceiptNumber.Should().StartWith("GR-");
        receiveResult.Value.InvoiceNumber.Should().Be("INV-MH-001");

        // Verify physical copies created in BookCopies table
        var copies = await _dbContext.BookCopies
            .Where(bc => bc.Notes != null && bc.Notes.Contains(createPo.Value.OrderNumber))
            .ToListAsync();

        copies.Should().HaveCount(2);
        copies.All(c => c.Status == "Available").Should().BeTrue();
        copies.All(c => !string.IsNullOrEmpty(c.AccessionNumber)).Should().BeTrue();
        copies.All(c => !string.IsNullOrEmpty(c.Barcode)).Should().BeTrue();
        copies.All(c => c.AcquisitionSource == "McGraw-Hill").Should().BeTrue();

        // Verify PO transitioned to Completed
        var po = await _dbContext.PurchaseOrders.FindAsync(createPo.Value.Id);
        po!.Status.Should().Be("Completed");
    }

    [Fact]
    public async Task ReceivePurchaseOrderAsync_OverReceiving_ReturnsOverReceivingDisallowedError()
    {
        var createPo = await _service.CreatePurchaseOrderAsync(new CreatePurchaseOrderRequest
        {
            VendorId = _vendorId,
            BranchId = _branchId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { Title = "Quantum Physics", Quantity = 3, UnitPrice = 80.00m }
            }
        });
        await _service.ApprovePurchaseOrderAsync(createPo.Value.Id);
        await _service.IssuePurchaseOrderAsync(createPo.Value.Id);

        var poiId = createPo.Value.Items[0].Id;

        // Attempt to receive 4 copies when only 3 were ordered
        var receiveReq = new ReceivePurchaseOrderRequest
        {
            Items = new List<ReceivePurchaseOrderItemRequest>
            {
                new() { PurchaseOrderItemId = poiId, QuantityReceived = 4 }
            }
        };

        var result = await _service.ReceivePurchaseOrderAsync(createPo.Value.Id, receiveReq);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Procurement.OverReceivingDisallowed");
    }

    [Fact]
    public async Task ReceivePurchaseOrderAsync_PartialDelivery_UpdatesStatusToPartiallyReceived()
    {
        var createPo = await _service.CreatePurchaseOrderAsync(new CreatePurchaseOrderRequest
        {
            VendorId = _vendorId,
            BranchId = _branchId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { Title = "Database Systems", Quantity = 10, UnitPrice = 45.00m }
            }
        });
        await _service.ApprovePurchaseOrderAsync(createPo.Value.Id);
        await _service.IssuePurchaseOrderAsync(createPo.Value.Id);

        var poiId = createPo.Value.Items[0].Id;

        // Receive partial quantity 4 out of 10
        var receiveReq = new ReceivePurchaseOrderRequest
        {
            Items = new List<ReceivePurchaseOrderItemRequest>
            {
                new() { PurchaseOrderItemId = poiId, QuantityReceived = 4 }
            }
        };

        var receiveResult = await _service.ReceivePurchaseOrderAsync(createPo.Value.Id, receiveReq);

        receiveResult.IsSuccess.Should().BeTrue();

        var po = await _dbContext.PurchaseOrders.Include(p => p.Items).FirstAsync(p => p.Id == createPo.Value.Id);
        po.Status.Should().Be("PartiallyReceived");
        po.Items.First().ReceivedQuantity.Should().Be(4);

        // Receive remaining 6 copies
        var receiveRemainingReq = new ReceivePurchaseOrderRequest
        {
            Items = new List<ReceivePurchaseOrderItemRequest>
            {
                new() { PurchaseOrderItemId = poiId, QuantityReceived = 6 }
            }
        };

        var finalResult = await _service.ReceivePurchaseOrderAsync(createPo.Value.Id, receiveRemainingReq);

        finalResult.IsSuccess.Should().BeTrue();

        var poFinal = await _dbContext.PurchaseOrders.Include(p => p.Items).FirstAsync(p => p.Id == createPo.Value.Id);
        poFinal.Status.Should().Be("Completed");
        poFinal.Items.First().ReceivedQuantity.Should().Be(10);
    }

    [Fact]
    public async Task ReceivePurchaseOrderAsync_AutoCreatesCatalogBook_WhenNotExisting()
    {
        var uniqueIsbn = "9781234567897";
        var createPo = await _service.CreatePurchaseOrderAsync(new CreatePurchaseOrderRequest
        {
            VendorId = _vendorId,
            BranchId = _branchId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { Title = "Brand New Bibliographic Work", Isbn = uniqueIsbn, Quantity = 1, UnitPrice = 25.00m }
            }
        });
        await _service.ApprovePurchaseOrderAsync(createPo.Value.Id);
        await _service.IssuePurchaseOrderAsync(createPo.Value.Id);

        var poiId = createPo.Value.Items[0].Id;

        var receiveResult = await _service.ReceivePurchaseOrderAsync(createPo.Value.Id, new ReceivePurchaseOrderRequest
        {
            Items = new List<ReceivePurchaseOrderItemRequest>
            {
                new() { PurchaseOrderItemId = poiId, QuantityReceived = 1 }
            }
        });

        receiveResult.IsSuccess.Should().BeTrue();

        // Catalog Book should now exist in Books table
        var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.ISBN13 == uniqueIsbn);
        book.Should().NotBeNull();
        book!.Title.Should().Be("Brand New Bibliographic Work");
    }
}
