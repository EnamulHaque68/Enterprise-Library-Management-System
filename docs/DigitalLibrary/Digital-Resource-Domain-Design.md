# Digital Resource Domain Design
## Enterprise Multi-Tenant Library Management System

---

## 1. Domain Entities & Aggregate Design

The Digital Library domain is encapsulated in the `digital` database schema and bounded context, centering around two primary entities: `DigitalResource` and `DigitalAccessLog`.

```mermaid
classDiagram
    class DigitalResource {
        +Guid Id
        +Guid TenantId
        +Guid? BookId
        +Guid? BranchId
        +string Title
        +string? Subtitle
        +string? AuthorName
        +string? PublisherName
        +int? PublicationYear
        +string? Isbn
        +string? Language
        +string? Description
        +string ResourceType
        +string? Category
        +string? Subject
        +string? Keywords
        +string? CoverImageUrl
        +string FileFormat
        +long FileSizeBytes
        +string StorageKey
        +string? OriginalFileName
        +string? ContentType
        +string? FileHashSha256
        +string AccessPolicy
        +string? AllowedMembershipTypeIds
        +bool IsDownloadAllowed
        +int? MaxDownloadCount
        +DateTime? AccessExpiryDateUtc
        +string Status
        +bool IsDrmProtected
        +int MaxConcurrentUsers
        +bool IsActive
        +int ViewCount
        +int DownloadCount
        +Guid? UploadedByUserId
        +DateTime? PublishedAtUtc
        +DateTime? ArchivedAtUtc
    }

    class DigitalAccessLog {
        +Guid Id
        +Guid TenantId
        +Guid DigitalResourceId
        +Guid? UserId
        +Guid? MemberId
        +DateTime AccessTimeUtc
        +string Action
        +string Outcome
        +string? DenialReason
        +string? IpAddress
        +string? UserAgent
    }

    DigitalResource "1" -- "0..*" DigitalAccessLog : audit trail
```

---

## 2. Resource Lifecycle State Machine

```mermaid
stateDiagram-v2
    [*] --> Draft : CreateResourceAsync()
    Draft --> Draft : UpdateMetadata()
    Draft --> Draft : UploadFileAsync()
    Draft --> Published : PublishResourceAsync() [Requires File]
    Published --> Draft : UnpublishResourceAsync()
    Published --> Archived : ArchiveResourceAsync()
    Draft --> Archived : ArchiveResourceAsync()
    Archived --> Draft : Unarchive()
    Draft --> [*] : DeleteResourceAsync() [Purges File]
    Archived --> [*] : DeleteResourceAsync() [Purges File]
```

### State Rules:
- **Draft**: Metadata can be modified freely. File can be uploaded or replaced. Visible only to authorized staff (`Permissions.Digital.View`). Cannot be accessed by public OPAC or regular members.
- **Published**: Requires a verified storage file. Visible to patrons based on `AccessPolicy`. View and download counters track usage.
- **Archived**: Read-only historical state. Retained for institutional compliance. Blocked from public and member discovery.
- **Suspended**: Temporarily disabled (e.g. copyright claim or license review).

---

## 3. Metadata Schema & Formats

| Field | Type | Description |
| :--- | :--- | :--- |
| `Title` | `nvarchar(250)` | Primary work title (Mandatory). |
| `ResourceType` | `nvarchar(50)` | `EBook`, `Document`, `Journal`, `Manuscript`, `ResearchPaper`, `Audio`, `Video`, `Image`, `Other`. |
| `FileFormat` | `nvarchar(20)` | `PDF`, `EPUB`, `DOCX`, `TXT`, `MP3`, `MP4`, `JPG`, `PNG`. |
| `StorageKey` | `nvarchar(500)` | Relative canonical file locator (`{tenantId}/digital/{guid}_{filename}`). |
| `FileHashSha256` | `nvarchar(64)` | Cryptographic SHA256 hex digest for integrity validation. |
| `AccessPolicy` | `nvarchar(50)` | `Public`, `Authenticated`, `MemberOnly`, `Restricted`. |
| `IsDownloadAllowed` | `bit` | Controls whether patron is allowed attachment download or online reading only. |
| `MaxDownloadCount` | `int?` | Optional download quota per resource before downloads lock out. |
| `AccessExpiryDateUtc` | `datetime2` | Optional time-limited digital lending or copyright window. |
