namespace LMS.BuildingBlocks.Contracts.Digital;

public class DigitalResourceDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? BookId { get; set; }
    public Guid? InstitutionId { get; set; }
    public Guid? LibraryId { get; set; }
    public Guid? BranchId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? AuthorName { get; set; }
    public string? PublisherName { get; set; }
    public int? PublicationYear { get; set; }
    public string? Isbn { get; set; }
    public string? Language { get; set; }
    public string? Description { get; set; }

    public string ResourceType { get; set; } = "EBook"; // EBook, Document, Journal, Manuscript, ResearchPaper, Audio, Video, Image, Other
    public string? Category { get; set; }
    public string? Subject { get; set; }
    public string? Keywords { get; set; }
    public string? CoverImageUrl { get; set; }

    public string FileFormat { get; set; } = "PDF";
    public long FileSizeBytes { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string? OriginalFileName { get; set; }
    public string? ContentType { get; set; }
    public string? FileHashSha256 { get; set; }
    public string? AccessUrl { get; set; }

    public string AccessPolicy { get; set; } = "Public"; // Public, Authenticated, MemberOnly, Restricted
    public string? AllowedMembershipTypeIds { get; set; }
    public bool IsDownloadAllowed { get; set; } = true;
    public int? MaxDownloadCount { get; set; }
    public DateTime? AccessExpiryDateUtc { get; set; }

    public string Status { get; set; } = "Draft"; // Draft, Published, Archived, Suspended
    public bool IsDrmProtected { get; set; }
    public int MaxConcurrentUsers { get; set; } = 1;
    public bool IsActive { get; set; } = true;

    public int ViewCount { get; set; }
    public int DownloadCount { get; set; }

    public Guid? UploadedByUserId { get; set; }
    public DateTime? PublishedAtUtc { get; set; }
    public DateTime? ArchivedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? LastModifiedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class DigitalResourceDetailDto : DigitalResourceDto
{
    public string? BookTitle { get; set; }
    public string? BranchName { get; set; }
    public bool HasUploadedFile => !string.IsNullOrWhiteSpace(StorageKey);
    public bool IsExpired => AccessExpiryDateUtc.HasValue && AccessExpiryDateUtc.Value < DateTime.UtcNow;
}

public class CreateDigitalResourceRequest
{
    public Guid? BookId { get; set; }
    public Guid? BranchId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? AuthorName { get; set; }
    public string? PublisherName { get; set; }
    public int? PublicationYear { get; set; }
    public string? Isbn { get; set; }
    public string? Language { get; set; } = "English";
    public string? Description { get; set; }
    public string ResourceType { get; set; } = "EBook";
    public string? Category { get; set; }
    public string? Subject { get; set; }
    public string? Keywords { get; set; }
    public string? CoverImageUrl { get; set; }
    public string AccessPolicy { get; set; } = "Public"; // Public, Authenticated, MemberOnly, Restricted
    public string? AllowedMembershipTypeIds { get; set; }
    public bool IsDownloadAllowed { get; set; } = true;
    public int? MaxDownloadCount { get; set; }
    public DateTime? AccessExpiryDateUtc { get; set; }
    public bool IsDrmProtected { get; set; } = false;
    public int MaxConcurrentUsers { get; set; } = 1;
}

public class UpdateDigitalResourceRequest
{
    public Guid? BookId { get; set; }
    public Guid? BranchId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? AuthorName { get; set; }
    public string? PublisherName { get; set; }
    public int? PublicationYear { get; set; }
    public string? Isbn { get; set; }
    public string? Language { get; set; }
    public string? Description { get; set; }
    public string ResourceType { get; set; } = "EBook";
    public string? Category { get; set; }
    public string? Subject { get; set; }
    public string? Keywords { get; set; }
    public string? CoverImageUrl { get; set; }
    public string AccessPolicy { get; set; } = "Public";
    public string? AllowedMembershipTypeIds { get; set; }
    public bool IsDownloadAllowed { get; set; } = true;
    public int? MaxDownloadCount { get; set; }
    public DateTime? AccessExpiryDateUtc { get; set; }
    public bool IsDrmProtected { get; set; }
    public int MaxConcurrentUsers { get; set; } = 1;
}

public class DigitalResourceFilterRequest
{
    public string? SearchTerm { get; set; }
    public string? ResourceType { get; set; }
    public string? FileFormat { get; set; }
    public string? Category { get; set; }
    public string? Status { get; set; }
    public string? AccessPolicy { get; set; }
    public Guid? BookId { get; set; }
    public Guid? BranchId { get; set; }
    public bool? DownloadableOnly { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class DigitalAccessLogDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid DigitalResourceId { get; set; }
    public string ResourceTitle { get; set; } = string.Empty;
    public Guid? UserId { get; set; }
    public string? UserEmail { get; set; }
    public Guid? MemberId { get; set; }
    public string? MemberName { get; set; }
    public DateTime AccessTimeUtc { get; set; }
    public string Action { get; set; } = "View";
    public string Outcome { get; set; } = "Success";
    public string? DenialReason { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}

public class DigitalLibraryStatsDto
{
    public int TotalResources { get; set; }
    public int PublishedResources { get; set; }
    public int DraftResources { get; set; }
    public int ArchivedResources { get; set; }
    public int TotalEBooks { get; set; }
    public int TotalDocuments { get; set; }
    public int TotalAudioVideo { get; set; }
    public long TotalStorageBytes { get; set; }
    public int TotalViews { get; set; }
    public int TotalDownloads { get; set; }
}

public class RecordDigitalAccessRequest
{
    public string Action { get; set; } = "View"; // View, Download, Stream, Preview
    public string Outcome { get; set; } = "Success";
    public string? DenialReason { get; set; }
}
