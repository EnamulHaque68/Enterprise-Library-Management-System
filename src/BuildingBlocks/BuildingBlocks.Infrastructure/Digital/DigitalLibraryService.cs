using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Digital;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Storage;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Digital;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Digital;

public class DigitalLibraryService : IDigitalLibraryService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IFileStorageService _fileStorageService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<DigitalLibraryService> _logger;

    private Guid CurrentTenantId => _tenantContext.TenantId ?? Guid.Empty;

    public DigitalLibraryService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IFileStorageService fileStorageService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<DigitalLibraryService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _fileStorageService = fileStorageService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<Result<DigitalResourceDetailDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var resource = await _dbContext.DigitalResources
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == _tenantContext.TenantId, ct);

        if (resource == null)
        {
            return Result.Failure<DigitalResourceDetailDto>(
                Error.NotFound("DigitalResource.NotFound", $"Digital resource with ID '{id}' was not found."));
        }

        string? bookTitle = null;
        if (resource.BookId.HasValue)
        {
            bookTitle = await _dbContext.Books
                .Where(b => b.Id == resource.BookId.Value && b.TenantId == _tenantContext.TenantId)
                .Select(b => b.Title)
                .FirstOrDefaultAsync(ct);
        }

        string? branchName = null;
        if (resource.BranchId.HasValue)
        {
            branchName = await _dbContext.Branches
                .Where(b => b.Id == resource.BranchId.Value && b.TenantId == _tenantContext.TenantId)
                .Select(b => b.Name)
                .FirstOrDefaultAsync(ct);
        }

        var dto = MapToDetailDto(resource, bookTitle, branchName);
        return Result.Success(dto);
    }

    public async Task<Result<PagedList<DigitalResourceDto>>> GetPagedResourcesAsync(
        DigitalResourceFilterRequest request,
        CancellationToken ct = default)
    {
        var query = _dbContext.DigitalResources
            .AsNoTracking()
            .Where(r => r.TenantId == _tenantContext.TenantId);

        query = ApplyFilters(query, request);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(r => r.CreatedAtUtc)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(r => MapToDto(r))
            .ToListAsync(ct);

        return Result.Success(new PagedList<DigitalResourceDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<DigitalResourceDetailDto>> CreateResourceAsync(
        CreateDigitalResourceRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result.Failure<DigitalResourceDetailDto>(
                Error.Validation("DigitalResource.InvalidTitle", "Title is required."));
        }

        var resource = new DigitalResource(Guid.NewGuid(), CurrentTenantId)
        {
            BookId = request.BookId,
            BranchId = request.BranchId,
            Title = request.Title.Trim(),
            Subtitle = request.Subtitle?.Trim(),
            AuthorName = request.AuthorName?.Trim(),
            PublisherName = request.PublisherName?.Trim(),
            PublicationYear = request.PublicationYear,
            Isbn = request.Isbn?.Trim(),
            Language = string.IsNullOrWhiteSpace(request.Language) ? "English" : request.Language.Trim(),
            Description = request.Description?.Trim(),
            ResourceType = string.IsNullOrWhiteSpace(request.ResourceType) ? "EBook" : request.ResourceType.Trim(),
            Category = request.Category?.Trim(),
            Subject = request.Subject?.Trim(),
            Keywords = request.Keywords?.Trim(),
            CoverImageUrl = request.CoverImageUrl?.Trim(),
            AccessPolicy = string.IsNullOrWhiteSpace(request.AccessPolicy) ? "Public" : request.AccessPolicy.Trim(),
            AllowedMembershipTypeIds = request.AllowedMembershipTypeIds?.Trim(),
            IsDownloadAllowed = request.IsDownloadAllowed,
            MaxDownloadCount = request.MaxDownloadCount,
            AccessExpiryDateUtc = request.AccessExpiryDateUtc,
            IsDrmProtected = request.IsDrmProtected,
            MaxConcurrentUsers = request.MaxConcurrentUsers < 1 ? 1 : request.MaxConcurrentUsers,
            Status = "Draft",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.DigitalResources.Add(resource);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Digital resource '{Title}' ({Id}) created for tenant '{TenantId}'.",
            resource.Title, resource.Id, _tenantContext.TenantId);

        return await GetByIdAsync(resource.Id, ct);
    }

    public async Task<Result<DigitalResourceDetailDto>> UpdateResourceAsync(
        Guid id,
        UpdateDigitalResourceRequest request,
        CancellationToken ct = default)
    {
        var resource = await _dbContext.DigitalResources
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == _tenantContext.TenantId, ct);

        if (resource == null)
        {
            return Result.Failure<DigitalResourceDetailDto>(
                Error.NotFound("DigitalResource.NotFound", $"Digital resource with ID '{id}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result.Failure<DigitalResourceDetailDto>(
                Error.Validation("DigitalResource.InvalidTitle", "Title is required."));
        }

        resource.BookId = request.BookId;
        resource.BranchId = request.BranchId;
        resource.Title = request.Title.Trim();
        resource.Subtitle = request.Subtitle?.Trim();
        resource.AuthorName = request.AuthorName?.Trim();
        resource.PublisherName = request.PublisherName?.Trim();
        resource.PublicationYear = request.PublicationYear;
        resource.Isbn = request.Isbn?.Trim();
        resource.Language = string.IsNullOrWhiteSpace(request.Language) ? "English" : request.Language.Trim();
        resource.Description = request.Description?.Trim();
        resource.ResourceType = string.IsNullOrWhiteSpace(request.ResourceType) ? "EBook" : request.ResourceType.Trim();
        resource.Category = request.Category?.Trim();
        resource.Subject = request.Subject?.Trim();
        resource.Keywords = request.Keywords?.Trim();
        resource.CoverImageUrl = request.CoverImageUrl?.Trim();
        resource.AccessPolicy = string.IsNullOrWhiteSpace(request.AccessPolicy) ? "Public" : request.AccessPolicy.Trim();
        resource.AllowedMembershipTypeIds = request.AllowedMembershipTypeIds?.Trim();
        resource.IsDownloadAllowed = request.IsDownloadAllowed;
        resource.MaxDownloadCount = request.MaxDownloadCount;
        resource.AccessExpiryDateUtc = request.AccessExpiryDateUtc;
        resource.IsDrmProtected = request.IsDrmProtected;
        resource.MaxConcurrentUsers = request.MaxConcurrentUsers < 1 ? 1 : request.MaxConcurrentUsers;
        resource.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Digital resource '{Title}' ({Id}) updated.", resource.Title, resource.Id);

        return await GetByIdAsync(resource.Id, ct);
    }

    public async Task<Result<bool>> DeleteResourceAsync(Guid id, CancellationToken ct = default)
    {
        var resource = await _dbContext.DigitalResources
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == _tenantContext.TenantId, ct);

        if (resource == null)
        {
            return Result.Failure<bool>(
                Error.NotFound("DigitalResource.NotFound", $"Digital resource with ID '{id}' was not found."));
        }

        if (!string.IsNullOrWhiteSpace(resource.StorageKey))
        {
            await _fileStorageService.DeleteFileAsync(resource.StorageKey, ct);
        }

        _dbContext.DigitalResources.Remove(resource);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Digital resource ({Id}) deleted.", id);
        return Result.Success(true);
    }

    public async Task<Result<DigitalResourceDetailDto>> UploadFileAsync(
        Guid id,
        string originalFileName,
        string contentType,
        Stream fileStream,
        CancellationToken ct = default)
    {
        var resource = await _dbContext.DigitalResources
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == _tenantContext.TenantId, ct);

        if (resource == null)
        {
            return Result.Failure<DigitalResourceDetailDto>(
                Error.NotFound("DigitalResource.NotFound", $"Digital resource with ID '{id}' was not found."));
        }

        var ext = Path.GetExtension(originalFileName).ToLowerInvariant();
        if (!_fileStorageService.IsAllowedExtension(ext))
        {
            return Result.Failure<DigitalResourceDetailDto>(
                Error.Validation("DigitalResource.InvalidExtension",
                    $"File extension '{ext}' is not supported. Allowed formats: PDF, EPUB, DOCX, TXT, MP3, MP4, JPG, PNG."));
        }

        if (!_fileStorageService.ValidateFileSignature(ext, fileStream))
        {
            return Result.Failure<DigitalResourceDetailDto>(
                Error.Validation("DigitalResource.InvalidSignature",
                    $"File signature does not match format '{ext}'. Upload rejected."));
        }

        // Clean up previous storage file if updating file
        if (!string.IsNullOrWhiteSpace(resource.StorageKey))
        {
            await _fileStorageService.DeleteFileAsync(resource.StorageKey, ct);
        }

        var storedResult = await _fileStorageService.SaveFileAsync(
            CurrentTenantId,
            "digital",
            originalFileName,
            contentType,
            fileStream,
            ct);

        resource.StorageKey = storedResult.StorageKey;
        resource.OriginalFileName = storedResult.OriginalFileName;
        resource.ContentType = storedResult.ContentType;
        resource.FileSizeBytes = storedResult.FileSizeBytes;
        resource.FileHashSha256 = storedResult.Sha256Hash;
        resource.FileFormat = ext.TrimStart('.').ToUpperInvariant();
        resource.UploadedByUserId = _currentUser.UserId;
        resource.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("File uploaded for resource '{Title}' ({Id}), size {Size} bytes.",
            resource.Title, resource.Id, resource.FileSizeBytes);

        return await GetByIdAsync(resource.Id, ct);
    }

    public async Task<Result<DigitalResourceDetailDto>> PublishResourceAsync(Guid id, CancellationToken ct = default)
    {
        var resource = await _dbContext.DigitalResources
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == _tenantContext.TenantId, ct);

        if (resource == null)
        {
            return Result.Failure<DigitalResourceDetailDto>(
                Error.NotFound("DigitalResource.NotFound", $"Digital resource with ID '{id}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(resource.StorageKey))
        {
            return Result.Failure<DigitalResourceDetailDto>(
                Error.Validation("DigitalResource.NoFileAttached", "Cannot publish a digital resource without an uploaded file."));
        }

        resource.Status = "Published";
        resource.PublishedAtUtc = DateTime.UtcNow;
        resource.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Digital resource '{Title}' ({Id}) published.", resource.Title, resource.Id);

        return await GetByIdAsync(resource.Id, ct);
    }

    public async Task<Result<DigitalResourceDetailDto>> UnpublishResourceAsync(Guid id, CancellationToken ct = default)
    {
        var resource = await _dbContext.DigitalResources
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == _tenantContext.TenantId, ct);

        if (resource == null)
        {
            return Result.Failure<DigitalResourceDetailDto>(
                Error.NotFound("DigitalResource.NotFound", $"Digital resource with ID '{id}' was not found."));
        }

        resource.Status = "Draft";
        resource.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Digital resource '{Title}' ({Id}) unpublished to Draft.", resource.Title, resource.Id);

        return await GetByIdAsync(resource.Id, ct);
    }

    public async Task<Result<DigitalResourceDetailDto>> ArchiveResourceAsync(Guid id, CancellationToken ct = default)
    {
        var resource = await _dbContext.DigitalResources
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == _tenantContext.TenantId, ct);

        if (resource == null)
        {
            return Result.Failure<DigitalResourceDetailDto>(
                Error.NotFound("DigitalResource.NotFound", $"Digital resource with ID '{id}' was not found."));
        }

        resource.Status = "Archived";
        resource.ArchivedAtUtc = DateTime.UtcNow;
        resource.LastModifiedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Digital resource '{Title}' ({Id}) archived.", resource.Title, resource.Id);

        return await GetByIdAsync(resource.Id, ct);
    }

    public async Task<Result<FileStreamResultDto>> GetResourceContentForViewAsync(Guid id, CancellationToken ct = default)
    {
        return await AccessResourceInternalAsync(id, action: "View", ct);
    }

    public async Task<Result<FileStreamResultDto>> DownloadResourceAsync(Guid id, CancellationToken ct = default)
    {
        return await AccessResourceInternalAsync(id, action: "Download", ct);
    }

    private async Task<Result<FileStreamResultDto>> AccessResourceInternalAsync(
        Guid id,
        string action,
        CancellationToken ct)
    {
        var resource = await _dbContext.DigitalResources
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == _tenantContext.TenantId, ct);

        if (resource == null)
        {
            return Result.Failure<FileStreamResultDto>(
                Error.NotFound("DigitalResource.NotFound", $"Digital resource with ID '{id}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(resource.StorageKey))
        {
            return Result.Failure<FileStreamResultDto>(
                Error.Validation("DigitalResource.NoFile", "Resource does not have an attached file."));
        }

        // Capture client connection info
        var httpContext = _httpContextAccessor.HttpContext;
        var ipAddress = httpContext?.Connection?.RemoteIpAddress?.ToString();
        var userAgent = httpContext?.Request?.Headers["User-Agent"].ToString();
        var currentUserId = _currentUser.UserId;

        // Try to identify member record
        Member? member = null;
        if (currentUserId.HasValue)
        {
            member = await _dbContext.Members
                .FirstOrDefaultAsync(m => m.TenantId == _tenantContext.TenantId &&
                    (m.UserId == currentUserId.Value || (!string.IsNullOrEmpty(_currentUser.Email) && m.Email == _currentUser.Email)), ct);
        }

        // Check Publication status
        var isStaff = _currentUser.Role == "SuperAdmin" ||
                      _currentUser.Role == "LibraryAdmin" ||
                      _currentUser.Permissions.Contains(Permissions.Digital.View) ||
                      _currentUser.Permissions.Contains(Permissions.Digital.Manage);

        if (resource.Status != "Published" && !isStaff)
        {
            RecordAccessLog(resource.Id, currentUserId, member?.Id, action, "Denied", "Resource is not published", ipAddress, userAgent);
            await _dbContext.SaveChangesAsync(ct);
            return Result.Failure<FileStreamResultDto>(
                Error.Forbidden("DigitalResource.NotPublished", "This resource is not currently published."));
        }

        // Check Expiry
        if (resource.AccessExpiryDateUtc.HasValue && resource.AccessExpiryDateUtc.Value < DateTime.UtcNow)
        {
            RecordAccessLog(resource.Id, currentUserId, member?.Id, action, "Expired", "Access expiry date elapsed", ipAddress, userAgent);
            await _dbContext.SaveChangesAsync(ct);
            return Result.Failure<FileStreamResultDto>(
                Error.Validation("DigitalResource.Expired", "Access to this digital resource has expired."));
        }

        // Check Download permission if action is download
        if (action == "Download")
        {
            if (!resource.IsDownloadAllowed && !isStaff)
            {
                RecordAccessLog(resource.Id, currentUserId, member?.Id, action, "Denied", "Download is disabled for this resource", ipAddress, userAgent);
                await _dbContext.SaveChangesAsync(ct);
                return Result.Failure<FileStreamResultDto>(
                    Error.Forbidden("DigitalResource.DownloadNotAllowed", "Direct download is not permitted for this resource."));
            }

            if (resource.MaxDownloadCount.HasValue && resource.DownloadCount >= resource.MaxDownloadCount.Value && !isStaff)
            {
                RecordAccessLog(resource.Id, currentUserId, member?.Id, action, "Denied", "Maximum download limit reached", ipAddress, userAgent);
                await _dbContext.SaveChangesAsync(ct);
                return Result.Failure<FileStreamResultDto>(
                    Error.Validation("DigitalResource.DownloadLimitReached", "The download limit for this resource has been exceeded."));
            }
        }

        // Evaluate Access Policy: Public, Authenticated, MemberOnly, Restricted
        var policyEvaluation = EvaluateAccessPolicy(resource, member, isStaff);
        if (!policyEvaluation.IsAllowed)
        {
            RecordAccessLog(resource.Id, currentUserId, member?.Id, action, "Denied", policyEvaluation.Reason, ipAddress, userAgent);
            await _dbContext.SaveChangesAsync(ct);
            return Result.Failure<FileStreamResultDto>(
                Error.Forbidden("DigitalResource.AccessDenied", policyEvaluation.Reason ?? "Access denied."));
        }

        // Retrieve file stream
        var fileStreamResult = await _fileStorageService.GetFileAsync(resource.StorageKey, ct);
        if (fileStreamResult == null)
        {
            _logger.LogError("Resource {Id} file missing at storage key '{StorageKey}'.", resource.Id, resource.StorageKey);
            return Result.Failure<FileStreamResultDto>(
                Error.NotFound("DigitalResource.FileNotFound", "The resource file was not found on the storage server."));
        }

        // Increment access counters
        if (action == "Download")
        {
            resource.DownloadCount++;
        }
        else
        {
            resource.ViewCount++;
        }

        RecordAccessLog(resource.Id, currentUserId, member?.Id, action, "Success", null, ipAddress, userAgent);
        await _dbContext.SaveChangesAsync(ct);

        return Result.Success(fileStreamResult);
    }

    private (bool IsAllowed, string? Reason) EvaluateAccessPolicy(DigitalResource resource, Member? member, bool isStaff)
    {
        if (isStaff)
        {
            return (true, null);
        }

        switch (resource.AccessPolicy.ToUpperInvariant())
        {
            case "PUBLIC":
                return (true, null);

            case "AUTHENTICATED":
                if (!_currentUser.IsAuthenticated && !_currentUser.UserId.HasValue)
                {
                    return (false, "Authentication required to access this resource.");
                }
                return (true, null);

            case "MEMBERONLY":
                if (!_currentUser.IsAuthenticated && !_currentUser.UserId.HasValue)
                {
                    return (false, "Authentication required to access this resource.");
                }
                if (member == null || !string.Equals(member.Status, "Active", StringComparison.OrdinalIgnoreCase))
                {
                    return (false, "Active library membership is required to access this resource.");
                }
                return (true, null);

            case "RESTRICTED":
                if (!_currentUser.IsAuthenticated && !_currentUser.UserId.HasValue)
                {
                    return (false, "Authentication required to access this restricted resource.");
                }
                if (member == null || !string.Equals(member.Status, "Active", StringComparison.OrdinalIgnoreCase))
                {
                    return (false, "Active library membership is required to access this restricted resource.");
                }

                if (!string.IsNullOrWhiteSpace(resource.AllowedMembershipTypeIds))
                {
                    var allowedIds = resource.AllowedMembershipTypeIds
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(s => Guid.TryParse(s, out var g) ? g : Guid.Empty)
                        .Where(g => g != Guid.Empty)
                        .ToHashSet();

                    if (!allowedIds.Contains(member.MembershipTypeId))
                    {
                        return (false, "Your membership tier does not grant access to this restricted resource.");
                    }
                }
                return (true, null);

            default:
                return (false, $"Unrecognized access policy '{resource.AccessPolicy}'.");
        }
    }

    private void RecordAccessLog(
        Guid resourceId,
        Guid? userId,
        Guid? memberId,
        string action,
        string outcome,
        string? denialReason,
        string? ipAddress,
        string? userAgent)
    {
        try
        {
            var log = new DigitalAccessLog(Guid.NewGuid(), CurrentTenantId)
            {
                DigitalResourceId = resourceId,
                UserId = userId,
                MemberId = memberId,
                Action = action,
                Outcome = outcome,
                DenialReason = denialReason,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                AccessTimeUtc = DateTime.UtcNow
            };

            _dbContext.DigitalAccessLogs.Add(log);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to record digital access log for resource {ResourceId}.", resourceId);
        }
    }

    public async Task<Result<PagedList<DigitalAccessLogDto>>> GetAccessLogsAsync(
        Guid? resourceId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _dbContext.DigitalAccessLogs
            .AsNoTracking()
            .Where(l => l.TenantId == _tenantContext.TenantId);

        if (resourceId.HasValue && resourceId.Value != Guid.Empty)
        {
            query = query.Where(l => l.DigitalResourceId == resourceId.Value);
        }

        var totalCount = await query.CountAsync(ct);

        var pagedLogs = await query
            .OrderByDescending(l => l.AccessTimeUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var resourceIds = pagedLogs.Select(l => l.DigitalResourceId).Distinct().ToList();
        var titles = await _dbContext.DigitalResources
            .AsNoTracking()
            .Where(r => resourceIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, r => r.Title, ct);

        var userIds = pagedLogs.Where(l => l.UserId.HasValue).Select(l => l.UserId!.Value).Distinct().ToList();
        var userEmails = await _dbContext.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Email, ct);

        var memberIds = pagedLogs.Where(l => l.MemberId.HasValue).Select(l => l.MemberId!.Value).Distinct().ToList();
        var memberNames = await _dbContext.Members
            .AsNoTracking()
            .Where(m => memberIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => $"{m.FirstName} {m.LastName}", ct);

        var dtos = pagedLogs.Select(l => new DigitalAccessLogDto
        {
            Id = l.Id,
            TenantId = l.TenantId,
            DigitalResourceId = l.DigitalResourceId,
            ResourceTitle = titles.GetValueOrDefault(l.DigitalResourceId, "Unknown Resource"),
            UserId = l.UserId,
            UserEmail = l.UserId.HasValue ? userEmails.GetValueOrDefault(l.UserId.Value) : null,
            MemberId = l.MemberId,
            MemberName = l.MemberId.HasValue ? memberNames.GetValueOrDefault(l.MemberId.Value) : null,
            AccessTimeUtc = l.AccessTimeUtc,
            Action = l.Action,
            Outcome = l.Outcome,
            DenialReason = l.DenialReason,
            IpAddress = l.IpAddress,
            UserAgent = l.UserAgent
        }).ToList();

        return Result.Success(new PagedList<DigitalAccessLogDto>(dtos, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<DigitalLibraryStatsDto>> GetStatsAsync(CancellationToken ct = default)
    {
        var resources = await _dbContext.DigitalResources
            .AsNoTracking()
            .Where(r => r.TenantId == _tenantContext.TenantId)
            .ToListAsync(ct);

        var stats = new DigitalLibraryStatsDto
        {
            TotalResources = resources.Count,
            PublishedResources = resources.Count(r => r.Status == "Published"),
            DraftResources = resources.Count(r => r.Status == "Draft"),
            ArchivedResources = resources.Count(r => r.Status == "Archived"),
            TotalEBooks = resources.Count(r => r.ResourceType.Equals("EBook", StringComparison.OrdinalIgnoreCase)),
            TotalDocuments = resources.Count(r => r.ResourceType.Equals("Document", StringComparison.OrdinalIgnoreCase) ||
                                                 r.ResourceType.Equals("ResearchPaper", StringComparison.OrdinalIgnoreCase) ||
                                                 r.ResourceType.Equals("Journal", StringComparison.OrdinalIgnoreCase)),
            TotalAudioVideo = resources.Count(r => r.ResourceType.Equals("Audio", StringComparison.OrdinalIgnoreCase) ||
                                                   r.ResourceType.Equals("Video", StringComparison.OrdinalIgnoreCase)),
            TotalStorageBytes = resources.Sum(r => r.FileSizeBytes),
            TotalViews = resources.Sum(r => r.ViewCount),
            TotalDownloads = resources.Sum(r => r.DownloadCount)
        };

        return Result.Success(stats);
    }

    public async Task<Result<PagedList<DigitalResourceDto>>> GetPublicResourcesAsync(
        DigitalResourceFilterRequest request,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var query = _dbContext.DigitalResources
            .AsNoTracking()
            .Where(r => r.TenantId == _tenantContext.TenantId &&
                        r.Status == "Published" &&
                        r.AccessPolicy == "Public" &&
                        (r.AccessExpiryDateUtc == null || r.AccessExpiryDateUtc.Value > now));

        query = ApplyFilters(query, request);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(r => r.CreatedAtUtc)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(r => MapToDto(r))
            .ToListAsync(ct);

        return Result.Success(new PagedList<DigitalResourceDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<PagedList<DigitalResourceDto>>> GetMemberAccessibleResourcesAsync(
        DigitalResourceFilterRequest request,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var query = _dbContext.DigitalResources
            .AsNoTracking()
            .Where(r => r.TenantId == _tenantContext.TenantId &&
                        r.Status == "Published" &&
                        (r.AccessExpiryDateUtc == null || r.AccessExpiryDateUtc.Value > now));

        // Member portal allows Public, Authenticated, and MemberOnly
        query = query.Where(r => r.AccessPolicy == "Public" ||
                                 r.AccessPolicy == "Authenticated" ||
                                 r.AccessPolicy == "MemberOnly");

        query = ApplyFilters(query, request);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(r => r.CreatedAtUtc)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(r => MapToDto(r))
            .ToListAsync(ct);

        return Result.Success(new PagedList<DigitalResourceDto>(items, totalCount, request.PageNumber, request.PageSize));
    }

    private static IQueryable<DigitalResource> ApplyFilters(IQueryable<DigitalResource> query, DigitalResourceFilterRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(r =>
                r.Title.ToLower().Contains(term) ||
                (r.Subtitle != null && r.Subtitle.ToLower().Contains(term)) ||
                (r.AuthorName != null && r.AuthorName.ToLower().Contains(term)) ||
                (r.PublisherName != null && r.PublisherName.ToLower().Contains(term)) ||
                (r.Keywords != null && r.Keywords.ToLower().Contains(term)) ||
                (r.Category != null && r.Category.ToLower().Contains(term)) ||
                (r.Subject != null && r.Subject.ToLower().Contains(term)) ||
                (r.Isbn != null && r.Isbn.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(request.ResourceType))
        {
            query = query.Where(r => r.ResourceType == request.ResourceType);
        }

        if (!string.IsNullOrWhiteSpace(request.FileFormat))
        {
            query = query.Where(r => r.FileFormat == request.FileFormat);
        }

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            query = query.Where(r => r.Category == request.Category);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(r => r.Status == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.AccessPolicy))
        {
            query = query.Where(r => r.AccessPolicy == request.AccessPolicy);
        }

        if (request.BookId.HasValue)
        {
            query = query.Where(r => r.BookId == request.BookId.Value);
        }

        if (request.BranchId.HasValue)
        {
            query = query.Where(r => r.BranchId == request.BranchId.Value);
        }

        if (request.DownloadableOnly == true)
        {
            query = query.Where(r => r.IsDownloadAllowed);
        }

        return query;
    }

    private static DigitalResourceDto MapToDto(DigitalResource r)
    {
        return new DigitalResourceDto
        {
            Id = r.Id,
            TenantId = r.TenantId,
            BookId = r.BookId,
            InstitutionId = r.InstitutionId,
            LibraryId = r.LibraryId,
            BranchId = r.BranchId,
            Title = r.Title,
            Subtitle = r.Subtitle,
            AuthorName = r.AuthorName,
            PublisherName = r.PublisherName,
            PublicationYear = r.PublicationYear,
            Isbn = r.Isbn,
            Language = r.Language,
            Description = r.Description,
            ResourceType = r.ResourceType,
            Category = r.Category,
            Subject = r.Subject,
            Keywords = r.Keywords,
            CoverImageUrl = r.CoverImageUrl,
            FileFormat = r.FileFormat,
            FileSizeBytes = r.FileSizeBytes,
            StorageKey = r.StorageKey,
            OriginalFileName = r.OriginalFileName,
            ContentType = r.ContentType,
            FileHashSha256 = r.FileHashSha256,
            AccessUrl = r.AccessUrl,
            AccessPolicy = r.AccessPolicy,
            AllowedMembershipTypeIds = r.AllowedMembershipTypeIds,
            IsDownloadAllowed = r.IsDownloadAllowed,
            MaxDownloadCount = r.MaxDownloadCount,
            AccessExpiryDateUtc = r.AccessExpiryDateUtc,
            Status = r.Status,
            IsDrmProtected = r.IsDrmProtected,
            MaxConcurrentUsers = r.MaxConcurrentUsers,
            IsActive = r.IsActive,
            ViewCount = r.ViewCount,
            DownloadCount = r.DownloadCount,
            UploadedByUserId = r.UploadedByUserId,
            PublishedAtUtc = r.PublishedAtUtc,
            ArchivedAtUtc = r.ArchivedAtUtc,
            CreatedAtUtc = r.CreatedAtUtc,
            LastModifiedAtUtc = r.LastModifiedAtUtc,
            RowVersion = r.RowVersion
        };
    }

    private static DigitalResourceDetailDto MapToDetailDto(DigitalResource r, string? bookTitle, string? branchName)
    {
        var dto = new DigitalResourceDetailDto
        {
            Id = r.Id,
            TenantId = r.TenantId,
            BookId = r.BookId,
            BookTitle = bookTitle,
            InstitutionId = r.InstitutionId,
            LibraryId = r.LibraryId,
            BranchId = r.BranchId,
            BranchName = branchName,
            Title = r.Title,
            Subtitle = r.Subtitle,
            AuthorName = r.AuthorName,
            PublisherName = r.PublisherName,
            PublicationYear = r.PublicationYear,
            Isbn = r.Isbn,
            Language = r.Language,
            Description = r.Description,
            ResourceType = r.ResourceType,
            Category = r.Category,
            Subject = r.Subject,
            Keywords = r.Keywords,
            CoverImageUrl = r.CoverImageUrl,
            FileFormat = r.FileFormat,
            FileSizeBytes = r.FileSizeBytes,
            StorageKey = r.StorageKey,
            OriginalFileName = r.OriginalFileName,
            ContentType = r.ContentType,
            FileHashSha256 = r.FileHashSha256,
            AccessUrl = r.AccessUrl,
            AccessPolicy = r.AccessPolicy,
            AllowedMembershipTypeIds = r.AllowedMembershipTypeIds,
            IsDownloadAllowed = r.IsDownloadAllowed,
            MaxDownloadCount = r.MaxDownloadCount,
            AccessExpiryDateUtc = r.AccessExpiryDateUtc,
            Status = r.Status,
            IsDrmProtected = r.IsDrmProtected,
            MaxConcurrentUsers = r.MaxConcurrentUsers,
            IsActive = r.IsActive,
            ViewCount = r.ViewCount,
            DownloadCount = r.DownloadCount,
            UploadedByUserId = r.UploadedByUserId,
            PublishedAtUtc = r.PublishedAtUtc,
            ArchivedAtUtc = r.ArchivedAtUtc,
            CreatedAtUtc = r.CreatedAtUtc,
            LastModifiedAtUtc = r.LastModifiedAtUtc,
            RowVersion = r.RowVersion
        };
        return dto;
    }
}
