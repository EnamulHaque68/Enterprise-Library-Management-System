using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Procurement;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Inventory;
using LMS.BuildingBlocks.Infrastructure.Procurement;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Procurement;

public class VendorManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly ProcurementService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public VendorManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Vendor_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "procurement_officer" };
        _dbContext = new LmsDbContext(options, _tenantContext);

        var accessionService = new AccessionService(_dbContext, _tenantContext, _currentUser, NullLogger<AccessionService>.Instance);
        var barcodeService = new BarcodeService(_dbContext, _tenantContext, _currentUser);
        _service = new ProcurementService(_dbContext, _tenantContext, _currentUser, accessionService, barcodeService, NullLogger<ProcurementService>.Instance);
    }

    [Fact]
    public async Task CreateVendorAsync_WithValidData_ReturnsSuccessAndPersistsVendor()
    {
        var request = new CreateVendorRequest
        {
            Name = "Oxford University Press",
            Code = "OUP-01",
            ContactPerson = "John Doe",
            Email = "john@oup.com",
            Phone = "+1-555-0101"
        };

        var result = await _service.CreateVendorAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Oxford University Press");
        result.Value.Code.Should().Be("OUP-01");
        result.Value.IsActive.Should().BeTrue();

        var saved = await _dbContext.Vendors.FirstOrDefaultAsync(v => v.Id == result.Value.Id);
        saved.Should().NotBeNull();
        saved!.Code.Should().Be("OUP-01");
    }

    [Fact]
    public async Task CreateVendorAsync_WithDuplicateCode_ReturnsConflictError()
    {
        var request1 = new CreateVendorRequest { Name = "Vendor Alpha", Code = "VEND-DUP" };
        var request2 = new CreateVendorRequest { Name = "Vendor Beta", Code = "VEND-DUP" };

        var result1 = await _service.CreateVendorAsync(request1);
        var result2 = await _service.CreateVendorAsync(request2);

        result1.IsSuccess.Should().BeTrue();
        result2.IsFailure.Should().BeTrue();
        result2.Error.Code.Should().Be("Vendor.DuplicateCode");
    }

    [Fact]
    public async Task CreateVendorAsync_WithoutNameOrCode_ReturnsValidationError()
    {
        var noName = new CreateVendorRequest { Name = "", Code = "CODE-1" };
        var noCode = new CreateVendorRequest { Name = "Valid Name", Code = "" };

        var res1 = await _service.CreateVendorAsync(noName);
        var res2 = await _service.CreateVendorAsync(noCode);

        res1.IsFailure.Should().BeTrue();
        res1.Error.Code.Should().Be("Vendor.NameRequired");

        res2.IsFailure.Should().BeTrue();
        res2.Error.Code.Should().Be("Vendor.CodeRequired");
    }

    [Fact]
    public async Task UpdateVendorAsync_UpdatesDetailsCorrectly()
    {
        var createRes = await _service.CreateVendorAsync(new CreateVendorRequest { Name = "Original", Code = "UPD-01" });
        createRes.IsSuccess.Should().BeTrue();

        var updateReq = new UpdateVendorRequest
        {
            Name = "Updated Name",
            ContactPerson = "New Contact",
            Email = "updated@vendor.com",
            IsActive = true
        };

        var updateRes = await _service.UpdateVendorAsync(createRes.Value.Id, updateReq);

        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.Name.Should().Be("Updated Name");
        updateRes.Value.ContactPerson.Should().Be("New Contact");
    }

    [Fact]
    public async Task DeactivateVendorAsync_SetsIsActiveToFalse()
    {
        var createRes = await _service.CreateVendorAsync(new CreateVendorRequest { Name = "To Deactivate", Code = "DEACT-01" });
        createRes.IsSuccess.Should().BeTrue();

        var deactRes = await _service.DeactivateVendorAsync(createRes.Value.Id);
        deactRes.IsSuccess.Should().BeTrue();

        var vendor = await _dbContext.Vendors.FindAsync(createRes.Value.Id);
        vendor!.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task GetVendorsPagedAsync_FiltersBySearch()
    {
        await _service.CreateVendorAsync(new CreateVendorRequest { Name = "Routledge Books", Code = "ROUT" });
        await _service.CreateVendorAsync(new CreateVendorRequest { Name = "Pearson Education", Code = "PEAR" });

        var paged = await _service.GetVendorsPagedAsync(new VendorFilterRequest { Search = "Pearson" });

        paged.IsSuccess.Should().BeTrue();
        paged.Value.Items.Should().ContainSingle();
        paged.Value.Items.First().Name.Should().Be("Pearson Education");
    }
}
