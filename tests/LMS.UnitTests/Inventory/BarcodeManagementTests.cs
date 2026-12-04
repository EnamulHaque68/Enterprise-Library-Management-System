using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Inventory;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LMS.UnitTests.Inventory;

public class BarcodeManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly BarcodeService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public BarcodeManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Barcode_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "librarian" };
        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new BarcodeService(_dbContext, _tenantContext, _currentUser);
    }

    [Theory]
    [InlineData("BC123456", true)]
    [InlineData("ACC-2026-0001", true)]
    [InlineData("LMS_COPY_999", true)]
    [InlineData("ABC", false)] // too short (< 4 chars)
    [InlineData("INVALID BARCODE WITH SPACES", false)]
    [InlineData("SPECIAL$CHAR#", false)]
    public void IsValidBarcode_EvaluatesCorrectly(string barcode, bool expected)
    {
        var result = _service.IsValidBarcode(barcode);
        result.Should().Be(expected);
    }

    [Fact]
    public async Task GetBarcodeDetailsAsync_ExistingBarcode_ReturnsDetails()
    {
        var book = new Book(_tenantId) { Title = "Software Engineering at Google", ClassificationNumber = "005.1" };
        var branch = new Branch(_tenantId) { Name = "Main Campus", Code = "MC-01" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddAsync(branch);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-00100",
            Barcode = "BC-SEARCH-01",
            Status = "Available",
            Condition = "New"
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        var result = await _service.GetBarcodeDetailsAsync("bc-search-01");

        result.IsSuccess.Should().BeTrue();
        result.Value.Barcode.Should().Be("BC-SEARCH-01");
        result.Value.BookTitle.Should().Be("Software Engineering at Google");
        result.Value.ClassificationNumber.Should().Be("005.1");
    }

    [Fact]
    public async Task AssignBarcodeAsync_ValidBarcode_ReassignsAndAudits()
    {
        var book = new Book(_tenantId) { Title = "Site Reliability Engineering" };
        var branch = new Branch(_tenantId) { Name = "Engineering Library", Code = "EL-01" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddAsync(branch);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-00200",
            Barcode = "BC-OLD-01",
            Status = "Available",
            Condition = "Good"
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        var result = await _service.AssignBarcodeAsync(new AssignBarcodeRequest
        {
            BookCopyId = copy.Id,
            Barcode = "BC-NEW-01",
            Reason = "Re-labelled with high-durability sticker"
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Barcode.Should().Be("BC-NEW-01");

        var transaction = await _dbContext.InventoryTransactions
            .FirstOrDefaultAsync(t => t.BookCopyId == copy.Id && t.TransactionType == "BarcodeReassigned");
        transaction.Should().NotBeNull();
        transaction!.Reason.Should().Contain("Re-labelled");
    }

    [Fact]
    public async Task GenerateBarcodeLabelAsync_ReturnsThermalPrintPayload()
    {
        var book = new Book(_tenantId) { Title = "Building Microservices", ClassificationNumber = "004.2" };
        var branch = new Branch(_tenantId) { Name = "Central Library", Code = "CL-01" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddAsync(branch);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-00300",
            Barcode = "BC-LABEL-01",
            Status = "Available",
            Condition = "Good"
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        var result = await _service.GenerateBarcodeLabelAsync("BC-LABEL-01");

        result.IsSuccess.Should().BeTrue();
        result.Value.Barcode.Should().Be("BC-LABEL-01");
        result.Value.Symbology.Should().Be("Code128");
        result.Value.BookTitle.Should().Be("Building Microservices");
        result.Value.BranchName.Should().Be("Central Library");
    }
}
