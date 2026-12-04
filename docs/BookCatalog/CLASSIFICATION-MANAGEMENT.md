# Classification Management Guide
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Classification Systems Supported

The system supports standard and institutional classification systems:
1. **DDC (Dewey Decimal Classification)**: e.g. `000` (Computer science, information & general works), `005` (Computer programming), `005.133` (Specific programming languages).
2. **LCC (Library of Congress Classification)**: e.g. `QA76.73` (Computer programming languages).
3. **UDC (Universal Decimal Classification)**.

```csharp
public class Classification : BaseTenantEntity
{
    public string System { get; set; } = "DDC"; // DDC, LCC, UDC
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentClassificationId { get; set; }
    public bool IsActive { get; set; } = true;

    public Classification? ParentClassification { get; set; }
    public ICollection<Classification> SubClassifications { get; set; } = new List<Classification>();
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
```

---

## 2. Invariants & Storage Integrity

1. **Preservation of Leading Zeros & Punctuation**:
   Dewey Decimal codes such as `005.133` must retain leading zeros and decimal dots exactly as cataloged. They are stored as formatted `nvarchar(50)`.
2. **System + Code Composite Uniqueness**:
   Enforced per tenant: `IX_Classifications_TenantId_System_Code`.
3. **Circular Hierarchy Guard**:
   Parent classification updates verify that no cycle is introduced in the ancestor tree.
4. **Deletion Guard**:
   Cannot delete a classification node if active child classes or books depend on it.
