using LMS.BuildingBlocks.Domain.Entities;

namespace LMS.BuildingBlocks.Domain.Entities.Digital;

public class DigitalResource : BaseTenantEntity
{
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
    public string? Language { get; set; } = "English";
    public string? Description { get; set; }

    public string ResourceType { get; set; } = "EBook"; // EBook, Document, Journal, Manuscript, ResearchPaper, Audio, Video, Image, Other
    public string? Category { get; set; }
    public string? Subject { get; set; }
    public string? Keywords { get; set; }
    public string? CoverImageUrl { get; set; }

    public string FileFormat { get; set; } = "PDF"; // PDF, EPUB, DOCX, TXT, MP3, MP4, JPG, PNG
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

    public byte[]? RowVersion { get; set; }

    public DigitalResource() : base() { }
    public DigitalResource(Guid id, Guid tenantId) : base(id, tenantId) { }
    public DigitalResource(Guid tenantId) : base(tenantId) { }
}
