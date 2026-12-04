using System.Text;
using FluentAssertions;
using LMS.BuildingBlocks.Contracts.ImportExport;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Integrations;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.ImportExport;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.ImportExport;

public class ExportSecurityAndSanitizationTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly InMemoryFileStorageService _storageService;
    private readonly ImportExportService _service;
    private readonly Guid _tenantA = Guid.Parse("44444444-4444-4444-4444-444444444444");
    private readonly Guid _tenantB = Guid.Parse("55555555-5555-5555-5555-555555555555");

    public ExportSecurityAndSanitizationTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Export_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "librarian@alpha.org",
            Username = "librarian",
            Role = "Librarian",
            Permissions = new List<string>
            {
                Permissions.Exports.Create,
                Permissions.Exports.View,
                Permissions.Exports.Download,
                Permissions.Members.View
            }
        };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _storageService = new InMemoryFileStorageService();
        _service = new ImportExportService(
            _dbContext,
            _tenantContext,
            _currentUser,
            _storageService,
            NullLogger<ImportExportService>.Instance);
    }

    [Theory]
    [InlineData("=cmd|' /C calc'!A0")]
    [InlineData("+cmd|' /C calc'!A0")]
    [InlineData("-2+3*[1]!A0")]
    [InlineData("@SUM(A1:A10)")]
    public async Task ExportBooksAsync_NeutralizesCsvFormulaInjection_PrependsApostrophe(string maliciousPayload)
    {
        // Arrange: Book with malicious payload in Title
        var book = new Book(_tenantA)
        {
            Title = maliciousPayload,
            ISBN13 = "9781234567890",
            PublicationYear = 2024
        };
        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        var request = new CreateExportRequest
        {
            EntityType = "Books"
        };

        // Act
        var exportResult = await _service.CreateExportJobAsync(request);

        // Assert export created
        exportResult.IsSuccess.Should().BeTrue();
        exportResult.Value.Status.Should().Be("Completed");

        // Download and inspect raw CSV content
        var downloadResult = await _service.DownloadExportFileAsync(exportResult.Value.Id);
        downloadResult.IsSuccess.Should().BeTrue();
        downloadResult.Value.Should().NotBeNull();

        using var reader = new StreamReader(downloadResult.Value!.Stream, Encoding.UTF8);
        var csvContent = await reader.ReadToEndAsync();

        // The formula injection trigger characters must be neutralized by prepending an apostrophe
        csvContent.Should().Contain($"'{maliciousPayload}");
        csvContent.Should().NotContain($"\n{maliciousPayload}");
    }

    [Fact]
    public async Task ExportMembersAsync_WithoutMembersViewPermission_ThrowsUnauthorizedAccessException()
    {
        // Arrange: User has Export permissions but lacks Members.View
        _currentUser.Role = "StandardStaff";
        _currentUser.Permissions = new List<string>
        {
            Permissions.Exports.Create,
            Permissions.Exports.View
        };

        var request = new CreateExportRequest
        {
            EntityType = "Members"
        };

        // Act & Assert: Must fail to protect patron privacy
        var result = await _service.CreateExportJobAsync(request);
        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Export.Unauthorized");
    }

    [Fact]
    public async Task ExportMembersAsync_WithMembersViewPermission_ExportsSuccessfully()
    {
        // Arrange: Seed member
        var member = new Member(Guid.NewGuid(), _tenantA)
        {
            FirstName = "Eleanor",
            LastName = "Vance",
            Email = "eleanor.vance@hillhouse.org",
            MembershipNumber = "MEM-0099",
            Status = "Active"
        };
        _dbContext.Members.Add(member);
        await _dbContext.SaveChangesAsync();

        var request = new CreateExportRequest
        {
            EntityType = "Members"
        };

        // Act
        var result = await _service.CreateExportJobAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalRecords.Should().BeGreaterThanOrEqualTo(1);

        var downloadResult = await _service.DownloadExportFileAsync(result.Value.Id);
        downloadResult.IsSuccess.Should().BeTrue();

        using var reader = new StreamReader(downloadResult.Value!.Stream, Encoding.UTF8);
        var csv = await reader.ReadToEndAsync();
        csv.Should().Contain("Eleanor");
        csv.Should().Contain("eleanor.vance@hillhouse.org");
    }

    [Fact]
    public async Task ExportDataAsync_EnforcesTenantIsolation_OnlyExportsCurrentTenantData()
    {
        // Arrange: Book belonging to Tenant A
        var bookA = new Book(_tenantA)
        {
            Title = "Tenant A Architecture Handbook",
            ISBN13 = "9781111111111",
            PublicationYear = 2023
        };
        _dbContext.Books.Add(bookA);
        await _dbContext.SaveChangesAsync();

        // Seed Book belonging to Tenant B under Tenant B context
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var bookB = new Book(_tenantB)
        {
            Title = "Tenant B Secret Project Plan",
            ISBN13 = "9782222222222",
            PublicationYear = 2024
        };
        _dbContext.Books.Add(bookB);
        await _dbContext.SaveChangesAsync();

        // Switch context back to Tenant A
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        var request = new CreateExportRequest { EntityType = "Books" };

        // Act (executing as Tenant A)
        var result = await _service.CreateExportJobAsync(request);
        result.IsSuccess.Should().BeTrue();

        var downloadResult = await _service.DownloadExportFileAsync(result.Value.Id);
        using var reader = new StreamReader(downloadResult.Value!.Stream, Encoding.UTF8);
        var csv = await reader.ReadToEndAsync();

        // Assert: Tenant A present, Tenant B completely absent
        csv.Should().Contain("Tenant A Architecture Handbook");
        csv.Should().NotContain("Tenant B Secret Project Plan");
    }

    [Fact]
    public async Task DownloadExportAsync_ExpiredLink_ReturnsFailure()
    {
        // Arrange: Manually insert an expired export job
        var expiredJob = new ExportJob(_tenantA)
        {
            EntityType = "Books",
            FileFormat = "CSV",
            FileName = "expired_books.csv",
            StorageKey = "storage/expired.csv",
            FileSizeBytes = 1024,
            TotalRecords = 1,
            CreatedByUserId = _currentUser.UserId ?? Guid.NewGuid(),
            Status = "Completed",
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(-5) // Expired 5 minutes ago
        };
        _dbContext.ExportJobs.Add(expiredJob);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.DownloadExportFileAsync(expiredJob.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Export.Expired");
    }
}
