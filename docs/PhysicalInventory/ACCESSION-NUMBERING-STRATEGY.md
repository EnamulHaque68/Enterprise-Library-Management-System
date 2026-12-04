# Accession Numbering Strategy
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. Numbering Policy & Structure

By default, the LMS generates accession numbers using the following standardized composite format:

$$\text{Accession Number} = \text{Prefix} + \text{"-"} + \text{Year} + \text{"-"} + \text{PaddedSequence}$$

Example:
- `ACC-2026-00001`
- `ACC-2026-00002`

Where:
- **Prefix**: Department or institutional code (default `ACC`).
- **Year**: 4-digit calendar year of acquisition.
- **PaddedSequence**: 5-digit zero-padded sequential number (`D5`), supporting up to 99,999 items per prefix/year per tenant.

---

## 2. Concurrency-Safe Implementation

The system maintains an atomic sequence table `inventory.AccessionSequences`:

```csharp
public class AccessionSequence : BaseTenantEntity
{
    public string Prefix { get; set; } = "ACC";
    public int Year { get; set; } = DateTime.UtcNow.Year;
    public long LastNumber { get; set; } = 0;
    public byte[]? RowVersion { get; set; }
}
```

### Concurrency Algorithm:
1. Locate sequence for `(TenantId, Prefix, Year)`.
2. Increment `LastNumber += 1`.
3. Call `SaveChangesAsync()`.
4. Catch `DbUpdateConcurrencyException` on collision; retry up to 3 times with exponential backoff delay.
5. In the rare event of exhaustive contention, fall back to high-resolution timestamp suffix.
