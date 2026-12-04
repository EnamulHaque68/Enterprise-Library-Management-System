using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Inventory;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Inventory;

public class AccessionManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly AccessionService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public AccessionManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Accession_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "librarian" };
        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new AccessionService(_dbContext, _tenantContext, _currentUser, NullLogger<AccessionService>.Instance);
    }

    [Fact]
    public async Task GenerateAccessionNumberAsync_GeneratesSequentialNumbers()
    {
        var num1 = await _service.GenerateAccessionNumberAsync("ACC", 2026);
        var num2 = await _service.GenerateAccessionNumberAsync("ACC", 2026);
        var num3 = await _service.GenerateAccessionNumberAsync("ACC", 2026);

        num1.IsSuccess.Should().BeTrue();
        num2.IsSuccess.Should().BeTrue();
        num3.IsSuccess.Should().BeTrue();

        num1.Value.Should().Be("ACC-2026-00001");
        num2.Value.Should().Be("ACC-2026-00002");
        num3.Value.Should().Be("ACC-2026-00003");
    }

    [Fact]
    public async Task RegisterAccessionAsync_WithValidData_RegistersCopy()
    {
        var book = new Book(_tenantId) { Title = "Accelerate" };
        var branch = new Branch(_tenantId) { Name = "Tech Branch", Code = "TB-01" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.SaveChangesAsync();

        var request = new RegisterAccessionRequest
        {
            BookId = book.Id,
            BranchId = branch.Id,
            Price = 29.99m,
            AcquisitionSource = "Direct Purchase"
        };

        var result = await _service.RegisterAccessionAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AccessionNumber.Should().StartWith("ACC-");
        result.Value.Status.Should().Be("Available");
        result.Value.AcquisitionSource.Should().Be("Direct Purchase");

        var record = await _service.GetAccessionByNumberAsync(result.Value.AccessionNumber);
        record.IsSuccess.Should().BeTrue();
        record.Value.BookTitle.Should().Be("Accelerate");
    }
}
