# Publisher Management Guide
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Domain Model: `catalog.Publishers`

```csharp
public class Publisher : BaseTenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Website { get; set; }
    public string Status { get; set; } = "Active";

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
```

---

## 2. Business Rules & Integrity

1. **Publisher Name Uniqueness**: Enforced per tenant. Creating a publisher with an existing name (case-insensitive) returns `409 Conflict`.
2. **Optional Code**: Publishers may have an alphanumeric code (e.g. `OREILLY`, `PEARSON`).
3. **Deletion Protection**: A publisher **cannot be deleted** while active books are cataloged under it (`publisher.Books.Any(b => !b.IsDeleted)`). The API returns `Error.Conflict("Publisher.HasBooks", "Cannot delete publisher with associated books.")`.
4. **Auditability**: Creation and updates record full timestamp and user audit trail.
