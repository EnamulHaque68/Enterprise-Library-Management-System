using System.Text;
using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Digital;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Storage;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Digital;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Digital;
using LMS.BuildingBlocks.Infrastructure.Storage;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Digital;

public class TestWebHostEnvironment : IWebHostEnvironment
{
    public string EnvironmentName { get; set; } = "Development";
    public string ApplicationName { get; set; } = "LMS.Test";
    public string WebRootPath { get; set; } = string.Empty;
    public IFileProvider WebRootFileProvider { get; set; } = null!;
    public string ContentRootPath { get; set; } = string.Empty;
    public IFileProvider ContentRootFileProvider { get; set; } = null!;
}

public class DigitalResourceManagementTests : IDisposable
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly LocalFileStorageService _storageService;
    private readonly DigitalLibraryService _service;
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly string _tempStorageDir;

    public DigitalResourceManagementTests()
    {
        _tempStorageDir = Path.Combine(Path.GetTempPath(), $"lms_digital_tests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempStorageDir);

        var dbOptions = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsDb_DigitalMgmt_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST_TENANT", "Test Tenant");

        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "librarian@library.org",
            Role = "LibraryAdmin",
            Permissions = new List<string>
            {
                Permissions.Digital.View,
                Permissions.Digital.Create,
                Permissions.Digital.Edit,
                Permissions.Digital.Delete,
                Permissions.Digital.Upload,
                Permissions.Digital.Publish,
                Permissions.Digital.Manage
            }
        };

        _dbContext = new LmsDbContext(dbOptions, _tenantContext);

        var testEnv = new TestWebHostEnvironment { ContentRootPath = _tempStorageDir };

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "FileStorage:BasePath", _tempStorageDir }
            })
            .Build();

        _storageService = new LocalFileStorageService(testEnv, config, NullLogger<LocalFileStorageService>.Instance);

        var httpContextAccessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext()
        };

        _service = new DigitalLibraryService(
            _dbContext,
            _tenantContext,
            _currentUser,
            _storageService,
            httpContextAccessor,
            NullLogger<DigitalLibraryService>.Instance);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempStorageDir))
            {
                Directory.Delete(_tempStorageDir, recursive: true);
            }
        }
        catch { }
    }

    [Fact]
    public async Task CreateResource_ValidRequest_CreatesDraftResource()
    {
        var request = new CreateDigitalResourceRequest
        {
            Title = "Quantum Computing Fundamentals",
            AuthorName = "Dr. Alice Turing",
            PublisherName = "Academic Press",
            PublicationYear = 2024,
            ResourceType = "EBook",
            Category = "Computer Science",
            AccessPolicy = "Public",
            IsDownloadAllowed = true
        };

        var result = await _service.CreateResourceAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Quantum Computing Fundamentals");
        result.Value.Status.Should().Be("Draft");
        result.Value.HasUploadedFile.Should().BeFalse();
        result.Value.TenantId.Should().Be(_tenantId);

        var inDb = await _dbContext.DigitalResources.FindAsync(result.Value.Id);
        inDb.Should().NotBeNull();
        inDb!.Title.Should().Be("Quantum Computing Fundamentals");
    }

    [Fact]
    public async Task CreateResource_EmptyTitle_FailsValidation()
    {
        var request = new CreateDigitalResourceRequest
        {
            Title = "",
            AuthorName = "Author"
        };

        var result = await _service.CreateResourceAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("DigitalResource.InvalidTitle");
    }

    [Fact]
    public async Task UploadFile_ValidPdf_AttachesFileAndSetsMetadata()
    {
        // 1. Create draft resource
        var createRes = await _service.CreateResourceAsync(new CreateDigitalResourceRequest
        {
            Title = "Artificial Intelligence Guide",
            ResourceType = "Document"
        });
        createRes.IsSuccess.Should().BeTrue();

        // 2. Prepare mock valid PDF stream (%PDF-1.5 ...)
        var pdfBytes = Encoding.UTF8.GetBytes("%PDF-1.5 Header\nSample PDF stream content");
        using var stream = new MemoryStream(pdfBytes);

        // 3. Upload file
        var uploadRes = await _service.UploadFileAsync(createRes.Value.Id, "ai_guide.pdf", "application/pdf", stream);

        uploadRes.IsSuccess.Should().BeTrue();
        uploadRes.Value.HasUploadedFile.Should().BeTrue();
        uploadRes.Value.FileFormat.Should().Be("PDF");
        uploadRes.Value.FileSizeBytes.Should().Be(pdfBytes.Length);
        uploadRes.Value.OriginalFileName.Should().Be("ai_guide.pdf");
        uploadRes.Value.FileHashSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Publish_WithoutUploadedFile_FailsValidation()
    {
        var createRes = await _service.CreateResourceAsync(new CreateDigitalResourceRequest
        {
            Title = "Unpublished Manuscript"
        });

        var publishRes = await _service.PublishResourceAsync(createRes.Value.Id);

        publishRes.IsFailure.Should().BeTrue();
        publishRes.Error.Code.Should().Be("DigitalResource.NoFileAttached");
    }

    [Fact]
    public async Task Publish_WithUploadedFile_TransitionsStatusToPublished()
    {
        var createRes = await _service.CreateResourceAsync(new CreateDigitalResourceRequest
        {
            Title = "Published Textbook"
        });

        var pdfBytes = Encoding.UTF8.GetBytes("%PDF-1.4 Content");
        using var stream = new MemoryStream(pdfBytes);
        await _service.UploadFileAsync(createRes.Value.Id, "textbook.pdf", "application/pdf", stream);

        var publishRes = await _service.PublishResourceAsync(createRes.Value.Id);

        publishRes.IsSuccess.Should().BeTrue();
        publishRes.Value.Status.Should().Be("Published");
        publishRes.Value.PublishedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task Unpublish_And_Archive_LifecycleTransitions_Succeed()
    {
        var createRes = await _service.CreateResourceAsync(new CreateDigitalResourceRequest
        {
            Title = "Lifecycle Test Resource"
        });

        var pdfBytes = Encoding.UTF8.GetBytes("%PDF-1.4 Content");
        using var stream = new MemoryStream(pdfBytes);
        await _service.UploadFileAsync(createRes.Value.Id, "doc.pdf", "application/pdf", stream);
        await _service.PublishResourceAsync(createRes.Value.Id);

        // Unpublish back to draft
        var unpublishRes = await _service.UnpublishResourceAsync(createRes.Value.Id);
        unpublishRes.IsSuccess.Should().BeTrue();
        unpublishRes.Value.Status.Should().Be("Draft");

        // Archive
        var archiveRes = await _service.ArchiveResourceAsync(createRes.Value.Id);
        archiveRes.IsSuccess.Should().BeTrue();
        archiveRes.Value.Status.Should().Be("Archived");
        archiveRes.Value.ArchivedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task ViewAndDownload_IncrementsCountersAndLogsAccess()
    {
        var createRes = await _service.CreateResourceAsync(new CreateDigitalResourceRequest
        {
            Title = "Tracked Resource",
            AccessPolicy = "Public",
            IsDownloadAllowed = true
        });

        var pdfBytes = Encoding.UTF8.GetBytes("%PDF-1.4 Content for tracking");
        using var stream = new MemoryStream(pdfBytes);
        await _service.UploadFileAsync(createRes.Value.Id, "tracked.pdf", "application/pdf", stream);
        await _service.PublishResourceAsync(createRes.Value.Id);

        // View content
        var viewRes = await _service.GetResourceContentForViewAsync(createRes.Value.Id);
        viewRes.IsSuccess.Should().BeTrue();
        await viewRes.Value.DisposeAsync();

        // Download content
        var downloadRes = await _service.DownloadResourceAsync(createRes.Value.Id);
        downloadRes.IsSuccess.Should().BeTrue();
        await downloadRes.Value.DisposeAsync();

        // Check updated counters
        var updated = await _service.GetByIdAsync(createRes.Value.Id);
        updated.Value.ViewCount.Should().Be(1);
        updated.Value.DownloadCount.Should().Be(1);

        // Check audit logs
        var logs = await _service.GetAccessLogsAsync(createRes.Value.Id);
        logs.IsSuccess.Should().BeTrue();
        logs.Value.TotalCount.Should().Be(2);
        logs.Value.Items.Should().Contain(l => l.Action == "View" && l.Outcome == "Success");
        logs.Value.Items.Should().Contain(l => l.Action == "Download" && l.Outcome == "Success");
    }

    [Fact]
    public async Task GetStats_CalculatesCollectionMetricsCorrectly()
    {
        // Create 1 draft, 1 published ebook, 1 published document
        var res1 = await _service.CreateResourceAsync(new CreateDigitalResourceRequest { Title = "R1", ResourceType = "EBook" });
        var res2 = await _service.CreateResourceAsync(new CreateDigitalResourceRequest { Title = "R2", ResourceType = "EBook" });
        var res3 = await _service.CreateResourceAsync(new CreateDigitalResourceRequest { Title = "R3", ResourceType = "Document" });

        var bytes = Encoding.UTF8.GetBytes("%PDF-1.4 Bytes");
        using var s2 = new MemoryStream(bytes);
        await _service.UploadFileAsync(res2.Value.Id, "r2.pdf", "application/pdf", s2);
        await _service.PublishResourceAsync(res2.Value.Id);

        using var s3 = new MemoryStream(bytes);
        await _service.UploadFileAsync(res3.Value.Id, "r3.pdf", "application/pdf", s3);
        await _service.PublishResourceAsync(res3.Value.Id);

        var statsRes = await _service.GetStatsAsync();

        statsRes.IsSuccess.Should().BeTrue();
        statsRes.Value.TotalResources.Should().Be(3);
        statsRes.Value.PublishedResources.Should().Be(2);
        statsRes.Value.DraftResources.Should().Be(1);
        statsRes.Value.TotalEBooks.Should().Be(2);
        statsRes.Value.TotalDocuments.Should().Be(1);
    }
}
