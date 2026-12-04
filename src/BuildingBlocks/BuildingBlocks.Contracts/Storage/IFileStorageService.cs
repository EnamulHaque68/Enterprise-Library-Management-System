namespace LMS.BuildingBlocks.Contracts.Storage;

public interface IFileStorageService
{
    Task<StoredFileResult> SaveFileAsync(
        Guid tenantId,
        string category,
        string originalFileName,
        string contentType,
        Stream contentStream,
        CancellationToken cancellationToken = default);

    Task<FileStreamResultDto?> GetFileAsync(
        string storageKey,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteFileAsync(
        string storageKey,
        CancellationToken cancellationToken = default);

    bool ValidateFileSignature(string extension, Stream stream);
    bool IsAllowedExtension(string extension);
    long GetMaxAllowedSizeBytes();
}

public record StoredFileResult(
    string StorageKey,
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    string Sha256Hash);

public record FileStreamResultDto(
    Stream Stream,
    string ContentType,
    string OriginalFileName,
    long FileSizeBytes) : IAsyncDisposable
{
    public ValueTask DisposeAsync() => Stream.DisposeAsync();
}
