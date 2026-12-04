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

public class ProcurementMultiTenancySecurityTests
{
    private readonly LmsDbContext _dbContextTenantA;
    private readonly LmsDbContext _dbContextTenantB;
    private readonly TenantContext _tenantContextA;
    private readonly TenantContext _tenantContextB;
    private readonly MockCurrentUser _currentUser;
    private readonly ProcurementService _serviceA;
    private readonly ProcurementService _serviceB;
    private readonly Guid _tenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Guid _tenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public ProcurementMultiTenancySecurityTests()
    {
        var dbName = $"LmsTestDb_Procurement_TenantSec_{Guid.NewGuid()}";
        var optionsA = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        var optionsB = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        _tenantContextA = new TenantContext();
        _tenantContextA.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        _tenantContextB = new TenantContext();
        _tenantContextB.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "security_auditor" };

        _dbContextTenantA = new LmsDbContext(optionsA, _tenantContextA);
        _dbContextTenantB = new LmsDbContext(optionsB, _tenantContextB);

        var accessionServiceA = new AccessionService(_dbContextTenantA, _tenantContextA, _currentUser, NullLogger<AccessionService>.Instance);
        var barcodeServiceA = new BarcodeService(_dbContextTenantA, _tenantContextA, _currentUser);
        _serviceA = new ProcurementService(_dbContextTenantA, _tenantContextA, _currentUser, accessionServiceA, barcodeServiceA, NullLogger<ProcurementService>.Instance);

        var accessionServiceB = new AccessionService(_dbContextTenantB, _tenantContextB, _currentUser, NullLogger<AccessionService>.Instance);
        var barcodeServiceB = new BarcodeService(_dbContextTenantB, _tenantContextB, _currentUser);
        _serviceB = new ProcurementService(_dbContextTenantB, _tenantContextB, _currentUser, accessionServiceB, barcodeServiceB, NullLogger<ProcurementService>.Instance);
    }

    [Fact]
    public async Task TenantB_CannotAccess_TenantA_Vendors()
    {
        // Create vendor under Tenant A
        var createRes = await _serviceA.CreateVendorAsync(new CreateVendorRequest
        {
            Name = "Alpha Private Supplier",
            Code = "ALPHA-01"
        });
        createRes.IsSuccess.Should().BeTrue();

        // Tenant B attempts to get Tenant A vendor
        var queryB = await _serviceB.GetVendorByIdAsync(createRes.Value.Id);
        queryB.IsFailure.Should().BeTrue();
        queryB.Error.Code.Should().Be("Vendor.NotFound");

        // Tenant B paged list should not contain Tenant A vendor
        var pagedB = await _serviceB.GetVendorsPagedAsync(new VendorFilterRequest());
        pagedB.Value.Items.Should().NotContain(v => v.Id == createRes.Value.Id);
    }

    [Fact]
    public async Task TenantB_CannotAccess_Or_Receive_TenantA_PurchaseOrders()
    {
        // Seed Branch in Tenant A
        var branchAId = Guid.NewGuid();
        _dbContextTenantA.Branches.Add(new Branch(branchAId, _tenantA) { Name = "Branch Alpha", Code = "BA", IsActive = true });
        var vendorRes = await _serviceA.CreateVendorAsync(new CreateVendorRequest { Name = "Vendor Alpha", Code = "VA" });
        await _dbContextTenantA.SaveChangesAsync();

        var poRes = await _serviceA.CreatePurchaseOrderAsync(new CreatePurchaseOrderRequest
        {
            VendorId = vendorRes.Value.Id,
            BranchId = branchAId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { Title = "Restricted Manual", Quantity = 2, UnitPrice = 100 }
            }
        });
        poRes.IsSuccess.Should().BeTrue();
        await _serviceA.ApprovePurchaseOrderAsync(poRes.Value.Id);
        await _serviceA.IssuePurchaseOrderAsync(poRes.Value.Id);

        // Tenant B queries PO
        var getB = await _serviceB.GetPurchaseOrderByIdAsync(poRes.Value.Id);
        getB.IsFailure.Should().BeTrue();
        getB.Error.Code.Should().Be("PurchaseOrder.NotFound");

        // Tenant B attempts to receive PO
        var receiveB = await _serviceB.ReceivePurchaseOrderAsync(poRes.Value.Id, new ReceivePurchaseOrderRequest
        {
            Items = new List<ReceivePurchaseOrderItemRequest>
            {
                new() { PurchaseOrderItemId = poRes.Value.Items[0].Id, QuantityReceived = 1 }
            }
        });

        receiveB.IsFailure.Should().BeTrue();
        receiveB.Error.Code.Should().Be("PurchaseOrder.NotFound");
    }
}
