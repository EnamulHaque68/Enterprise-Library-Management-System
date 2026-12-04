# Author Management Guide
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Domain Model: `catalog.Authors`

```csharp
public class Author : BaseTenantEntity
{
    public string FullName { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public string? Nationality { get; set; }
    public int? BirthYear { get; set; }
    public int? DeathYear { get; set; }
    public string? Website { get; set; }
    public string Status { get; set; } = "Active";

    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
}
```

---

## 2. Many-to-Many Attribution: `catalog.BookAuthors`

Attribution between books and authors is managed through the join entity `BookAuthor`:
- `BookId` (FK)
- `AuthorId` (FK)
- `Role`: Author contribution type (`Primary`, `Co-Author`, `Editor`, `Translator`, `Illustrator`).
- `OrderIndex`: Display sorting order (e.g., primary author = 1, secondary = 2).

---

## 3. Business Rules & Integrity

1. **Name Uniqueness per Tenant**: Author names are checked within the tenant (case-insensitive) to prevent duplicate profiles.
2. **Cross-Tenant Isolation**: Two separate tenants can independently manage authors with identical names without conflict.
3. **Deletion Guard**: An author **cannot be deleted** if referenced by existing books (`BookAuthors.Any()`). Attempting to delete returns `Error.Conflict("Author.HasBooks", "Cannot delete author associated with existing books.")`.
4. **Soft-Deletion**: Sets `IsDeleted = true`, `DeletedAtUtc = DateTime.UtcNow`, and `DeletedBy = currentUserId`.
