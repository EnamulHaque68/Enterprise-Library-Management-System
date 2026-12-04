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
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Digital;

public class DigitalResourceSecurityTests : IDisposable
{
    private readonly string _tempStorageDir;
    private readonly Guid _tenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Guid _tenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public DigitalResourceSecurityTests()
    {
        _tempStorageDir = Path.Combine(Path.GetTempPath(), $"lms_digital_sec_tests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempStorageDir);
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

    private (DigitalLibraryService service, LmsDbContext dbContext, LocalFileStorageService storage) CreateTenantEnv(
        Guid tenantId,
        MockCurrentUser currentUser,
        string sharedDbName)
    {
        var dbOptions = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: sharedDbName)
            .Options;

        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, $"CODE_{tenantId:N}", $"Tenant {tenantId}");

        var dbContext = new LmsDbContext(dbOptions, tenantContext);

        var testEnv = new TestWebHostEnvironment { ContentRootPath = _tempStorageDir };

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "FileStorage:BasePath", _tempStorageDir }
            })
            .Build();

        var storage = new LocalFileStorageService(testEnv, config, NullLogger<LocalFileStorageService>.Instance);

        var httpContextAccessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext()
        };

        var service = new DigitalLibraryService(
            dbContext,
            tenantContext,
            currentUser,
            storage,
            httpContextAccessor,
            NullLogger<DigitalLibraryService>.Instance);

        return (service, dbContext, storage);
    }

    [Fact]
    public async Task CrossTenant_Isolation_TenantBCannotAccessOrDownloadTenantAResource()
    {
        var dbName = $"LmsDb_Digital_CrossTenant_{Guid.NewGuid():N}";
        var userA = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Role = "LibraryAdmin",
            Permissions = new List<string> { Permissions.Digital.View, Permissions.Digital.Create, Permissions.Digital.Upload, Permissions.Digital.Publish }
        };
        var userB = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Role = "LibraryAdmin",
            Permissions = new List<string> { Permissions.Digital.View, Permissions.Digital.Create, Permissions.Digital.Upload, Permissions.Digital.Publish }
        };

        var (serviceA, _, _) = CreateTenantEnv(_tenantA, userA, dbName);
        var (serviceB, _, _) = CreateTenantEnv(_tenantB, userB, dbName);

        // 1. Tenant A creates and publishes resource
        var createRes = await serviceA.CreateResourceAsync(new CreateDigitalResourceRequest
        {
            Title = "Tenant A Confidential Research",
            AccessPolicy = "Public"
        });
        createRes.IsSuccess.Should().BeTrue();

        var pdfBytes = Encoding.UTF8.GetBytes("%PDF-1.4 Tenant A Content");
        using var stream = new MemoryStream(pdfBytes);
        await serviceA.UploadFileAsync(createRes.Value.Id, "confidential.pdf", "application/pdf", stream);
        await serviceA.PublishResourceAsync(createRes.Value.Id);

        // 2. Tenant B attempts to read by ID
        var getResB = await serviceB.GetByIdAsync(createRes.Value.Id);
        getResB.IsFailure.Should().BeTrue();
        getResB.Error.Code.Should().Be("DigitalResource.NotFound");

        // 3. Tenant B attempts to view or download
        var viewResB = await serviceB.GetResourceContentForViewAsync(createRes.Value.Id);
        viewResB.IsFailure.Should().BeTrue();
        viewResB.Error.Code.Should().Be("DigitalResource.NotFound");

        var downloadResB = await serviceB.DownloadResourceAsync(createRes.Value.Id);
        downloadResB.IsFailure.Should().BeTrue();
        downloadResB.Error.Code.Should().Be("DigitalResource.NotFound");

        // 4. Tenant B paged query does not contain Tenant A resource
        var pagedB = await serviceB.GetPagedResourcesAsync(new DigitalResourceFilterRequest());
        pagedB.Value.Items.Should().NotContain(r => r.Id == createRes.Value.Id);
    }

    [Fact]
    public async Task AccessPolicy_MemberOnly_DeniesUnauthenticatedOrNonMemberUsers()
    {
        var dbName = $"LmsDb_Digital_MemberOnly_{Guid.NewGuid():N}";
        var adminUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Role = "LibraryAdmin",
            Permissions = new List<string> { Permissions.Digital.Create, Permissions.Digital.Upload, Permissions.Digital.Publish }
        };

        var (adminService, dbContext, _) = CreateTenantEnv(_tenantA, adminUser, dbName);

        var createRes = await adminService.CreateResourceAsync(new CreateDigitalResourceRequest
        {
            Title = "Members Only Exclusive Journal",
            AccessPolicy = "MemberOnly",
            IsDownloadAllowed = true
        });

        var pdfBytes = Encoding.UTF8.GetBytes("%PDF-1.4 Journal content");
        using var stream = new MemoryStream(pdfBytes);
        await adminService.UploadFileAsync(createRes.Value.Id, "journal.pdf", "application/pdf", stream);
        await adminService.PublishResourceAsync(createRes.Value.Id);

        // Anonymous Patron access attempt
        var anonUser = new MockCurrentUser { UserId = null, IsAuthenticated = false, Role = null, Permissions = new List<string>() };
        var (anonService, _, _) = CreateTenantEnv(_tenantA, anonUser, dbName);

        var anonView = await anonService.GetResourceContentForViewAsync(createRes.Value.Id);
        anonView.IsFailure.Should().BeTrue();
        anonView.Error.Code.Should().Be("DigitalResource.AccessDenied");

        // Authenticated user with NO member record
        var nonMemberUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            IsAuthenticated = true,
            Email = "stranger@somewhere.com",
            Role = "Patron",
            Permissions = new List<string>()
        };
        var (nonMemberService, _, _) = CreateTenantEnv(_tenantA, nonMemberUser, dbName);

        var nonMemberView = await nonMemberService.GetResourceContentForViewAsync(createRes.Value.Id);
        nonMemberView.IsFailure.Should().BeTrue();
        nonMemberView.Error.Code.Should().Be("DigitalResource.AccessDenied");

        // Active Member Patron access attempt
        var activeMemberUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            IsAuthenticated = true,
            Email = "validmember@library.org",
            Role = "Member",
            Permissions = new List<string>()
        };

        var member = new Member(Guid.NewGuid(), _tenantA)
        {
            UserId = activeMemberUser.UserId,
            Email = activeMemberUser.Email,
            FirstName = "John",
            LastName = "Doe",
            Status = "Active",
            MembershipTypeId = Guid.NewGuid()
        };
        dbContext.Members.Add(member);
        await dbContext.SaveChangesAsync();

        var (memberService, _, _) = CreateTenantEnv(_tenantA, activeMemberUser, dbName);
        var memberView = await memberService.GetResourceContentForViewAsync(createRes.Value.Id);

        memberView.IsSuccess.Should().BeTrue();
        await memberView.Value.DisposeAsync();
    }

    [Fact]
    public async Task DownloadPolicy_DisallowedDownload_BlocksDirectDownload()
    {
        var dbName = $"LmsDb_Digital_DownloadBlocked_{Guid.NewGuid():N}";
        var adminUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Role = "LibraryAdmin",
            Permissions = new List<string> { Permissions.Digital.Create, Permissions.Digital.Upload, Permissions.Digital.Publish }
        };

        var (adminService, _, _) = CreateTenantEnv(_tenantA, adminUser, dbName);

        var createRes = await adminService.CreateResourceAsync(new CreateDigitalResourceRequest
        {
            Title = "Read-Only Rare Manuscript",
            AccessPolicy = "Public",
            IsDownloadAllowed = false // Strictly disable downloads
        });

        var pdfBytes = Encoding.UTF8.GetBytes("%PDF-1.4 Rare Manuscript Text");
        using var stream = new MemoryStream(pdfBytes);
        await adminService.UploadFileAsync(createRes.Value.Id, "rare.pdf", "application/pdf", stream);
        await adminService.PublishResourceAsync(createRes.Value.Id);

        // Patron attempts to download
        var patronUser = new MockCurrentUser { UserId = Guid.NewGuid(), Role = "Patron", Permissions = new List<string>() };
        var (patronService, _, _) = CreateTenantEnv(_tenantA, patronUser, dbName);

        var downloadRes = await patronService.DownloadResourceAsync(createRes.Value.Id);

        downloadRes.IsFailure.Should().BeTrue();
        downloadRes.Error.Code.Should().Be("DigitalResource.DownloadNotAllowed");

        // However, viewing online is still permitted for public resource
        var viewRes = await patronService.GetResourceContentForViewAsync(createRes.Value.Id);
        viewRes.IsSuccess.Should().BeTrue();
        await viewRes.Value.DisposeAsync();
    }

    [Fact]
    public async Task Upload_DisallowedExtension_IsRejected()
    {
        var dbName = $"LmsDb_Digital_Ext_{Guid.NewGuid():N}";
        var admin = new MockCurrentUser { UserId = Guid.NewGuid(), Role = "LibraryAdmin" };
        var (service, _, _) = CreateTenantEnv(_tenantA, admin, dbName);

        var createRes = await service.CreateResourceAsync(new CreateDigitalResourceRequest { Title = "Malware Attack Test" });

        var bytes = Encoding.UTF8.GetBytes("MZ executable code...");
        using var stream = new MemoryStream(bytes);

        var uploadRes = await service.UploadFileAsync(createRes.Value.Id, "script.exe", "application/x-msdownload", stream);

        uploadRes.IsFailure.Should().BeTrue();
        uploadRes.Error.Code.Should().Be("DigitalResource.InvalidExtension");
    }

    [Fact]
    public async Task Upload_SignatureMismatch_IsRejected()
    {
        var dbName = $"LmsDb_Digital_Sig_{Guid.NewGuid():N}";
        var admin = new MockCurrentUser { UserId = Guid.NewGuid(), Role = "LibraryAdmin" };
        var (service, _, _) = CreateTenantEnv(_tenantA, admin, dbName);

        var createRes = await service.CreateResourceAsync(new CreateDigitalResourceRequest { Title = "Spoofed PDF Test" });

        // Plain text content without %PDF magic bytes
        var fakePdfBytes = Encoding.UTF8.GetBytes("Hello World this is definitely not a PDF file");
        using var stream = new MemoryStream(fakePdfBytes);

        var uploadRes = await service.UploadFileAsync(createRes.Value.Id, "fake.pdf", "application/pdf", stream);

        uploadRes.IsFailure.Should().BeTrue();
        uploadRes.Error.Code.Should().Be("DigitalResource.InvalidSignature");
    }

    [Fact]
    public async Task StorageKey_PathTraversal_IsDefendedAndRejected()
    {
        var testEnv = new TestWebHostEnvironment { ContentRootPath = _tempStorageDir };
        var config = new ConfigurationBuilder().Build();
        var storage = new LocalFileStorageService(testEnv, config, NullLogger<LocalFileStorageService>.Instance);

        // Path traversal in get
        var file = await storage.GetFileAsync("../../../windows/system32/cmd.exe");
        file.Should().BeNull();

        // Path traversal in delete
        var deleted = await storage.DeleteFileAsync("../../passwords.txt");
        deleted.Should().BeFalse();
    }
}
