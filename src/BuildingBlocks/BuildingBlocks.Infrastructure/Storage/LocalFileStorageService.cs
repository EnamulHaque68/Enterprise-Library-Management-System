using System.Security.Cryptography;
using LMS.BuildingBlocks.Contracts.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Storage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _baseStoragePath;
    private readonly ILogger<LocalFileStorageService> _logger;
    private const long MaxFileSizeBytes = 50 * 1024 * 1024; // 50 MB

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf",
        ".epub",
        ".docx",
        ".txt",
        ".mp3",
        ".mp4",
        ".jpg",
        ".jpeg",
        ".png"
    };

    public LocalFileStorageService(
        IWebHostEnvironment env,
        IConfiguration configuration,
        ILogger<LocalFileStorageService> logger)
    {
        _logger = logger;

        var configuredPath = configuration.GetValue<string>("FileStorage:BasePath");
        if (!string.IsNullOrWhiteSpace(configuredPath))
        {
            _baseStoragePath = Path.GetFullPath(configuredPath);
        }
        else
        {
            var contentRoot = env.ContentRootPath;
            if (string.IsNullOrWhiteSpace(contentRoot))
            {
                contentRoot = AppContext.BaseDirectory;
            }
            _baseStoragePath = Path.GetFullPath(Path.Combine(contentRoot, "App_Data", "Storage"));
        }

        if (!Directory.Exists(_baseStoragePath))
        {
            Directory.CreateDirectory(_baseStoragePath);
        }
    }

    public async Task<StoredFileResult> SaveFileAsync(
        Guid tenantId,
        string category,
        string originalFileName,
        string contentType,
        Stream contentStream,
        CancellationToken cancellationToken = default)
    {
        if (contentStream == null || !contentStream.CanRead)
        {
            throw new ArgumentException("Invalid content stream.", nameof(contentStream));
        }

        var ext = Path.GetExtension(originalFileName).ToLowerInvariant();
        if (!IsAllowedExtension(ext))
        {
            throw new InvalidOperationException($"File extension '{ext}' is not permitted.");
        }

        // Validate magic signature before persisting
        if (!ValidateFileSignature(ext, contentStream))
        {
            throw new InvalidOperationException($"File content does not match the expected format for '{ext}'.");
        }

        // Sanitize category & original file name to prevent directory traversal
        var safeCategory = SanitizePathSegment(category);
        var sanitizedOriginal = Path.GetFileName(originalFileName);
        var safeFileName = $"{Guid.NewGuid():N}_{sanitizedOriginal}";

        var tenantFolder = Path.Combine(_baseStoragePath, tenantId.ToString("D"), safeCategory);
        var fullPath = Path.GetFullPath(Path.Combine(tenantFolder, safeFileName));

        // Enforce boundary check
        if (!fullPath.StartsWith(_baseStoragePath, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Illegal file storage path detected.");
        }

        if (!Directory.Exists(tenantFolder))
        {
            Directory.CreateDirectory(tenantFolder);
        }

        string hashHex;
        long totalBytesWritten = 0;

        using (var sha256 = SHA256.Create())
        using (var fileStream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
        {
            var buffer = new byte[81920];
            int read;

            while ((read = await contentStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
            {
                totalBytesWritten += read;
                if (totalBytesWritten > MaxFileSizeBytes)
                {
                    fileStream.Close();
                    if (File.Exists(fullPath)) File.Delete(fullPath);
                    throw new InvalidOperationException($"File size exceeds the maximum limit of {MaxFileSizeBytes / (1024 * 1024)} MB.");
                }

                sha256.TransformBlock(buffer, 0, read, null, 0);
                await fileStream.WriteAsync(buffer, 0, read, cancellationToken);
            }

            sha256.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
            hashHex = Convert.ToHexString(sha256.Hash ?? Array.Empty<byte>()).ToLowerInvariant();
        }

        // Compute relative storage key: tenantId/category/safeFileName
        var storageKey = $"{tenantId:D}/{safeCategory}/{safeFileName}";

        _logger.LogInformation("File '{OriginalFileName}' saved successfully under storage key '{StorageKey}', size {Size} bytes.",
            sanitizedOriginal, storageKey, totalBytesWritten);

        return new StoredFileResult(
            storageKey,
            sanitizedOriginal,
            contentType,
            totalBytesWritten,
            hashHex);
    }

    public Task<FileStreamResultDto?> GetFileAsync(
        string storageKey,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(storageKey))
        {
            return Task.FromResult<FileStreamResultDto?>(null);
        }

        // Defend against path traversal
        if (storageKey.Contains("..") || storageKey.Contains(':') || storageKey.Contains('\\'))
        {
            _logger.LogWarning("Potential path traversal detected in storage key: '{StorageKey}'.", storageKey);
            return Task.FromResult<FileStreamResultDto?>(null);
        }

        var fullPath = Path.GetFullPath(Path.Combine(_baseStoragePath, storageKey.Replace('/', Path.DirectorySeparatorChar)));
        if (!fullPath.StartsWith(_baseStoragePath, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Path boundary violation for storage key '{StorageKey}'.", storageKey);
            return Task.FromResult<FileStreamResultDto?>(null);
        }

        if (!File.Exists(fullPath))
        {
            return Task.FromResult<FileStreamResultDto?>(null);
        }

        var fileInfo = new FileInfo(fullPath);
        var originalName = Path.GetFileName(fullPath);
        // If file name has Guid prefix (32 chars + _), strip it for display
        if (originalName.Length > 33 && originalName[32] == '_')
        {
            originalName = originalName.Substring(33);
        }

        var contentType = GetContentTypeFromExtension(Path.GetExtension(fullPath));
        var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);

        return Task.FromResult<FileStreamResultDto?>(new FileStreamResultDto(
            stream,
            contentType,
            originalName,
            fileInfo.Length));
    }

    public Task<bool> DeleteFileAsync(
        string storageKey,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(storageKey))
        {
            return Task.FromResult(false);
        }

        if (storageKey.Contains("..") || storageKey.Contains(':') || storageKey.Contains('\\'))
        {
            return Task.FromResult(false);
        }

        var fullPath = Path.GetFullPath(Path.Combine(_baseStoragePath, storageKey.Replace('/', Path.DirectorySeparatorChar)));
        if (!fullPath.StartsWith(_baseStoragePath, StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(false);
        }

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("Deleted storage file '{StorageKey}'.", storageKey);
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    public bool IsAllowedExtension(string extension)
    {
        if (string.IsNullOrWhiteSpace(extension)) return false;
        var normalized = extension.StartsWith('.') ? extension : "." + extension;
        return AllowedExtensions.Contains(normalized);
    }

    public long GetMaxAllowedSizeBytes() => MaxFileSizeBytes;

    public bool ValidateFileSignature(string extension, Stream stream)
    {
        if (stream == null || !stream.CanRead) return false;

        var ext = (extension.StartsWith('.') ? extension : "." + extension).ToLowerInvariant();
        var originalPosition = stream.CanSeek ? stream.Position : 0;

        try
        {
            byte[] header = new byte[16];
            int read = stream.Read(header, 0, header.Length);
            if (read < 3) return false;

            return ext switch
            {
                ".pdf" => read >= 4 && header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46, // %PDF
                ".epub" or ".docx" => read >= 4 && header[0] == 0x50 && header[1] == 0x4B && header[2] == 0x03 && header[3] == 0x04, // PK.. (ZIP)
                ".png" => read >= 4 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47, // .PNG
                ".jpg" or ".jpeg" => read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
                ".mp3" => (read >= 3 && header[0] == 0x49 && header[1] == 0x44 && header[2] == 0x33) // ID3
                          || (read >= 2 && header[0] == 0xFF && (header[1] & 0xE0) == 0xE0), // MPEG syncword
                ".mp4" => read >= 8 && header[4] == 0x66 && header[5] == 0x74 && header[6] == 0x79 && header[7] == 0x70, // ftyp
                ".txt" => IsValidPlainText(header, read),
                _ => false
            };
        }
        finally
        {
            if (stream.CanSeek)
            {
                stream.Position = originalPosition;
            }
        }
    }

    private static bool IsValidPlainText(byte[] buffer, int length)
    {
        for (int i = 0; i < length; i++)
        {
            // Null bytes indicate binary data
            if (buffer[i] == 0x00) return false;
        }
        return true;
    }

    private static string SanitizePathSegment(string segment)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string(segment.Where(c => !invalid.Contains(c) && c != '/' && c != '\\').ToArray());
        return string.IsNullOrWhiteSpace(cleaned) ? "misc" : cleaned;
    }

    private static string GetContentTypeFromExtension(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".epub" => "application/epub+zip",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".txt" => "text/plain",
            ".mp3" => "audio/mpeg",
            ".mp4" => "video/mp4",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => "application/octet-stream"
        };
    }
}
