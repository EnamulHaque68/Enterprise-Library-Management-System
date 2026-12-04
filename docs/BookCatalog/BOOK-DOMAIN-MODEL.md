# Book Domain Model Specification
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Entity Definition: `catalog.Books`

The `Book` domain entity represents a bibliographic title master within an institutional tenant.

```csharp
namespace LMS.BuildingBlocks.Domain.Entities.Catalog;

public class Book : BaseTenantEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? ISBN13 { get; set; }
    public string? ISBN10 { get; set; }
    public string? Edition { get; set; }
    public int? PublicationYear { get; set; }
    public string Language { get; set; } = "English";
    public string? Description { get; set; }
    public int? PageCount { get; set; }
    public string? CoverImageUrl { get; set; }
    public Guid? PublisherId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? ClassificationId { get; set; }
    public string? ClassificationNumber { get; set; }
    public string Status { get; set; } = "Active"; // Active, Archived, Draft
    public bool IsActive { get; set; } = true;

    // Navigation Properties
    public Publisher? Publisher { get; set; }
    public Category? Category { get; set; }
    public Classification? Classification { get; set; }
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
}
```

---

## 2. Field Specifications & Constraints

| Field | Type | Nullable | Max Length | Description |
|---|---|:---:|:---:|---|
| `Id` | `Guid` | No | — | Primary Key (UUIDv4) |
| `TenantId` | `Guid` | No | — | SaaS Tenant Foreign Key |
| `Title` | `string` | No | 500 | Bibliographic main title |
| `Subtitle` | `string` | Yes | 500 | Subtitle or volume name |
| `ISBN13` | `string` | Yes | 20 | Normalized 13-digit ISBN |
| `ISBN10` | `string` | Yes | 20 | Normalized 10-digit ISBN |
| `Edition` | `string` | Yes | 50 | Edition label (e.g. "3rd Edition") |
| `PublicationYear` | `int` | Yes | — | Gregorian publication year |
| `Language` | `string` | No | 50 | ISO language name/code |
| `Description` | `string` | Yes | MAX | Summary, synopsis, or abstract |
| `PageCount` | `int` | Yes | — | Number of numbered pages |
| `CoverImageUrl` | `string` | Yes | 1000 | Safe URL / path to cover asset |
| `PublisherId` | `Guid` | Yes | — | FK to `catalog.Publishers` |
| `CategoryId` | `Guid` | Yes | — | FK to `catalog.Categories` |
| `ClassificationId` | `Guid` | Yes | — | FK to `catalog.Classifications` |
| `ClassificationNumber`| `string`| Yes | 100 | Call number notation |
| `Status` | `string` | No | 50 | `Active`, `Archived`, `Draft` |
| `IsActive` | `bool` | No | — | Active status flag |
| `IsDeleted` | `bool` | No | — | Soft-delete flag |
