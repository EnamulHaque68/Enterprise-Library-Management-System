using System.Text;
using FluentAssertions;
using LMS.BuildingBlocks.Contracts.ImportExport;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Storage;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.ImportExport;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.ImportExport;

public class InMemoryFileStorageService : IFileStorageService
{
    private readonly Dictionary<string, (byte[] Data, string ContentType, string FileName)> _storage = new();

    public Task<StoredFileResult> SaveFileAsync(
        Guid tenantId,
        string category,
        string originalFileName,
        string contentType,
        Stream contentStream,
        CancellationToken cancellationToken = default)
    {
        using var ms = new MemoryStream();
        contentStream.CopyTo(ms);
        var bytes = ms.ToArray();
        var key = $"{tenantId}/{category}/{Guid.NewGuid():N}_{originalFileName}";
        _storage[key] = (bytes, contentType, originalFileName);
        var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));
        return Task.FromResult(new StoredFileResult(key, originalFileName, contentType, bytes.Length, hash));
    }

    public Task<FileStreamResultDto?> GetFileAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        if (_storage.TryGetValue(storageKey, out var file))
        {
            var stream = new MemoryStream(file.Data);
            return Task.FromResult<FileStreamResultDto?>(new FileStreamResultDto(stream, file.ContentType, file.FileName, file.Data.Length));
        }
        return Task.FromResult<FileStreamResultDto?>(null);
    }

    public Task<bool> DeleteFileAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_storage.Remove(storageKey));
    }

    public bool ValidateFileSignature(string extension, Stream stream) => true;
    public bool IsAllowedExtension(string extension) => true;
    public long GetMaxAllowedSizeBytes() => 50 * 1024 * 1024;
}

public class ImportValidationAndProcessingTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly InMemoryFileStorageService _storageService;
    private readonly ImportExportService _service;
    private readonly Guid _tenantId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public ImportValidationAndProcessingTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Import_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "IMPORT_TEST", "Import Test Tenant");

        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "admin@importtest.org",
            Username = "importadmin",
            Role = "LibraryAdmin",
            Permissions = new List<string>
            {
                Permissions.Imports.Create,
                Permissions.Imports.View,
                Permissions.Imports.Confirm,
                Permissions.Imports.Cancel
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

    [Fact]
    public async Task UploadAndValidateImportAsync_EmptyStream_ReturnsFailure()
    {
        // Arrange
        using var emptyStream = new MemoryStream();

        // Act
        var result = await _service.UploadAndValidateImportAsync(
            "Books",
            "RejectOnDuplicate",
            "empty.csv",
            emptyStream);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Import.EmptyFile");
    }

    [Fact]
    public async Task UploadAndValidateImportAsync_InvalidFileExtension_ReturnsFailure()
    {
        // Arrange
        var content = "Some content"u8.ToArray();
        using var stream = new MemoryStream(content);

        // Act
        var result = await _service.UploadAndValidateImportAsync(
            "Books",
            "RejectOnDuplicate",
            "malicious.exe",
            stream);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Import.InvalidFormat");
    }

    [Fact]
    public async Task UploadAndValidateImportAsync_MissingRequiredHeaders_ReportsError()
    {
        // Arrange: Missing Title column
        var csv = "Author,Publisher,PublicationYear\nUncle Bob,Prentice Hall,2008";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        // Act
        var result = await _service.UploadAndValidateImportAsync(
            "Books",
            "RejectOnDuplicate",
            "missing_headers.csv",
            stream);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Description.Should().Contain("CSV must contain 'Title' and 'ISBN' columns");
    }

    [Fact]
    public async Task UploadAndValidateImportAsync_ValidBookCsv_ReturnsPreviewWithCorrectHeadersAndRows()
    {
        // Arrange
        var csv = "Title,Author,ISBN,Publisher,PublicationYear,Category,Format\n" +
                  "Clean Architecture,Robert C. Martin,9780134494166,Prentice Hall,2017,Software,Paperback\n" +
                  "Designing Data-Intensive Applications,Martin Kleppmann,9781449373320,O'Reilly,2017,Software,Paperback\n";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        // Act
        var result = await _service.UploadAndValidateImportAsync(
            "Books",
            "RejectOnDuplicate",
            "books.csv",
            stream);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalRows.Should().Be(2);
        result.Value.ValidRows.Should().Be(2);
        result.Value.InvalidRows.Should().Be(0);
        result.Value.SampleRows.Should().HaveCount(2);
    }

    [Fact]
    public async Task UploadAndValidateImportAsync_RowLevelValidationError_ReportsErrorInPreview()
    {
        // Arrange: Row 2 has blank Title
        var csv = "Title,Author,ISBN,Publisher,PublicationYear,Category,Format\n" +
                  "Valid Book,Author A,9781111111111,Pub A,2020,Tech,Paperback\n" +
                  ",Author B,9782222222222,Pub B,2021,Tech,Paperback\n";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        // Act
        var result = await _service.UploadAndValidateImportAsync(
            "Books",
            "RejectOnDuplicate",
            "books_with_errors.csv",
            stream);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalRows.Should().Be(2);
        result.Value.ValidRows.Should().Be(1);
        result.Value.InvalidRows.Should().Be(1);
        result.Value.Errors.Should().Contain(e => e.RowNumber == 3 && e.FieldName == "Title");
    }

    [Fact]
    public async Task ConfirmImportAsync_RejectOnDuplicatePolicy_FailsWhenDuplicateExists()
    {
        // Arrange: Existing book in DB
        var existingBook = new Book(_tenantId)
        {
            Title = "Existing Book",
            ISBN13 = "9789999999999"
        };
        _dbContext.Books.Add(existingBook);
        await _dbContext.SaveChangesAsync();

        var csv = "Title,Author,ISBN,Publisher,PublicationYear,Category,Format\n" +
                  "Valid Non Duplicate Book,Author A,9788888888888,Pub A,2022,Tech,Paperback\n" +
                  "Existing Book Duplicate,Existing Author,9789999999999,Pub,2020,Tech,Paperback\n";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var uploadResult = await _service.UploadAndValidateImportAsync("Books", "RejectOnDuplicate", "dup.csv", stream);
        uploadResult.IsSuccess.Should().BeTrue();

        // Act
        var confirmResult = await _service.ConfirmImportAsync(uploadResult.Value.ImportJobId);

        // Assert
        confirmResult.IsSuccess.Should().BeFalse();
        confirmResult.Error.Code.Should().Be("Import.ErrorsPresent");
    }

    [Fact]
    public async Task ConfirmImportAsync_SkipDuplicatesPolicy_ImportsOnlyNonDuplicates()
    {
        // Arrange: Existing book in DB
        var existingBook = new Book(_tenantId)
        {
            Title = "Old Book",
            ISBN13 = "9781010101010"
        };
        _dbContext.Books.Add(existingBook);
        await _dbContext.SaveChangesAsync();

        var csv = "Title,Author,ISBN,Publisher,PublicationYear,Category,Format\n" +
                  "Old Book,Author,9781010101010,Pub,2019,Tech,Paperback\n" +
                  "Brand New Book,New Author,9782020202020,New Pub,2024,Tech,Hardcover\n";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var uploadResult = await _service.UploadAndValidateImportAsync("Books", "SkipDuplicates", "skip.csv", stream);
        uploadResult.IsSuccess.Should().BeTrue();

        // Act
        var confirmResult = await _service.ConfirmImportAsync(uploadResult.Value.ImportJobId);

        // Assert
        confirmResult.IsSuccess.Should().BeTrue();
        confirmResult.Value.ProcessedRows.Should().Be(2);
        confirmResult.Value.Status.Should().Be("Completed");

        var newBook = await _dbContext.Books.FirstOrDefaultAsync(b => b.ISBN13 == "9782020202020");
        newBook.Should().NotBeNull();
        newBook!.Title.Should().Be("Brand New Book");
    }

    [Fact]
    public async Task ConfirmImportAsync_UpdateExistingPolicy_UpdatesExistingRecords()
    {
        // Arrange: Existing book in DB
        var existingBook = new Book(_tenantId)
        {
            Title = "Initial Title",
            ISBN13 = "9783030303030"
        };
        _dbContext.Books.Add(existingBook);
        await _dbContext.SaveChangesAsync();

        var csv = "Title,Author,ISBN,Publisher,PublicationYear,Category,Format\n" +
                  "Updated Title 2nd Ed,Updated Author,9783030303030,Updated Pub,2024,Tech,Paperback\n";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var uploadResult = await _service.UploadAndValidateImportAsync("Books", "UpdateExisting", "update.csv", stream);
        uploadResult.IsSuccess.Should().BeTrue();

        // Act
        var confirmResult = await _service.ConfirmImportAsync(uploadResult.Value.ImportJobId);

        // Assert
        confirmResult.IsSuccess.Should().BeTrue();
        confirmResult.Value.ProcessedRows.Should().Be(1);

        var updatedBook = await _dbContext.Books.FirstOrDefaultAsync(b => b.ISBN13 == "9783030303030");
        updatedBook.Should().NotBeNull();
        updatedBook!.Title.Should().Be("Updated Title 2nd Ed");
    }

    [Fact]
    public async Task CancelImportAsync_PendingJob_CancelsSuccessfully()
    {
        // Arrange
        var csv = "Title,Author,ISBN,Publisher,PublicationYear,Category,Format\n" +
                  "Test Book,Test Author,9784040404040,Test Pub,2022,Tech,Paperback\n";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var uploadResult = await _service.UploadAndValidateImportAsync("Books", "RejectOnDuplicate", "cancel.csv", stream);
        uploadResult.IsSuccess.Should().BeTrue();

        // Act
        var cancelResult = await _service.CancelImportAsync(uploadResult.Value.ImportJobId);

        // Assert
        cancelResult.IsSuccess.Should().BeTrue();

        var job = await _dbContext.ImportJobs.FindAsync(uploadResult.Value.ImportJobId);
        job.Should().NotBeNull();
        job!.Status.Should().Be("Cancelled");
    }
}
