# Public Catalog Visibility Rules Guide
## Data Protection, Redaction & Publication Matrix

---

## 1. Catalog Publication Lifecycle & Visibility States

In compliance with library acquisition and collection development policies, physical and bibliographic entries transition through distinct lifecycle states. Only approved and published items are surfaced in the Public OPAC:

| Entity | Status Field | Required Public Value | IsActive Flag | Soft-Delete Filter | Surfaced in Public OPAC? |
| :--- | :--- | :--- | :--- | :--- | :---: |
| **Book** | `Status` | `"Active"` | `true` | `IsDeleted == false` | **YES** |
| **Book** | `Status` | `"Draft"` | Any | Any | **NO** (Cataloging in progress) |
| **Book** | `Status` | `"Archived"` | Any | Any | **NO** (Deaccessioned/Withdrawn) |
| **Book** | Any | Any | `false` | Any | **NO** (Librarian deactivated) |
| **Book** | Any | Any | Any | `IsDeleted == true` | **NO** (Soft-deleted record) |
| **Author** | `Status` | `"Active"` | - | `IsDeleted == false` | **YES** |
| **Publisher**| `Status` | `"Active"` | - | `IsDeleted == false` | **YES** |
| **Category** | - | - | `true` | `IsDeleted == false` | **YES** |
| **Branch** | `Status` | `"Active"` | `true` | `IsDeleted == false` | **YES** |
| **BookCopy** | `Status` | `"Available"`, `"Issued"`, `"OnLoan"`, `"Reserved"`, `"ReferenceOnly"` | `true` | `IsDeleted == false` | **YES** (Counts aggregated) |
| **BookCopy** | `Status` | `"Lost"`, `"Damaged"`, `"UnderRepair"`, `"Withdrawn"` | Any | Any | **NO** (Excluded from public) |

---

## 2. Data Redaction and Privacy Guarantees

The Public OPAC strictly prevents any leakage of personally identifiable information (PII), patron borrowing habits, and financial procurement records:

```mermaid
graph LR
    subgraph InternalEntity ["Internal BookCopy Entity"]
        BC_Id["CopyId"]
        BC_Barcode["Barcode"]
        BC_Price["Price ($45.99)"]
        BC_Notes["Internal Notes ('Procured from PO-102')"]
        BC_Borrower["Borrower / Member ID"]
        BC_Due["Due Date / Loan Record"]
        BC_Loc["Physical Location Shelf"]
    end

    subgraph PublicDto ["Public Copy Item DTO"]
        Pub_Id["CopyId"]
        Pub_Barcode["Barcode"]
        Pub_Status["Status (Available / On Loan)"]
        Pub_Cond["Condition (Good / Fair)"]
        Pub_Shelf["Shelf Location ('Shelf 4B')"]
    end

    BC_Id --> Pub_Id
    BC_Barcode --> Pub_Barcode
    BC_Loc --> Pub_Shelf
    BC_Price -.->|REDACTED| Redact1["Redacted"]
    BC_Notes -.->|REDACTED| Redact2["Redacted"]
    BC_Borrower -.->|REDACTED| Redact3["Redacted"]
    BC_Due -.->|REDACTED| Redact4["Redacted"]
```

### 2.1 Prohibited Data Fields in Public Responses
1. **Borrower Information**: No member names, membership numbers, card numbers, or patron IDs are ever returned in OPAC queries.
2. **Circulation Transaction Details**: Due dates, loan timestamps, and borrower check-out histories are withheld.
3. **Financial Records**: Purchase prices, vendor invoices, discounts, and replacement costs are never serialized.
4. **Internal Staff Notes**: Damage notes, condition inspection flags, and librarian notes are restricted to administrative modules.

---

## 3. Implementation Verification

Verification is enforced at both query formulation and DTO mapping layers:
```csharp
// Enforcement in PublicOpacService.cs
var query = _dbContext.Books
    .AsNoTracking()
    .Where(b => b.Status == "Active" && b.IsActive && !b.IsDeleted);
```
Tested and verified in [PublicOpacServiceTests.cs](file:///e:/IsBD/Job_work/LibraryManagementSystems/tests/LMS.UnitTests/Catalog/PublicOpacServiceTests.cs#L200-L245).
