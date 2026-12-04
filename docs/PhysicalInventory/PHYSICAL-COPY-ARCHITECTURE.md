# Physical Copy Architecture & Design
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. Architectural Overview

Module M05 establishes the physical inventory management subsystem within the Enterprise Multi-Tenant Library Management System (LMS). 

Following the international bibliographic standards (**IFLA LRM** and **FRBR**), the system enforces a strict boundary between intellectual/bibliographic works and physical inventory items:
- `catalog.Books`: Intellectual work and publication manifestation (Title, ISBN, Edition, Publisher, Classification).
- `inventory.BookCopies`: Individual physical artifacts held in library branches, accessioned with unique identifiers, barcodes, condition grades, and circulation state machines.

```mermaid
classDiagram
    class Book {
        +Guid Id
        +string Title
        +string ISBN13
        +string Edition
    }
    class BookCopy {
        +Guid Id
        +string AccessionNumber
        +string Barcode
        +string Status
        +string Condition
        +decimal Price
    }
    class Branch {
        +Guid Id
        +string Name
        +string Code
    }
    class Location {
        +Guid Id
        +string Code
        +string Name
        +string Floor
    }
    Book "1" --> "*" BookCopy : Manifestation / Holding
    Branch "1" --> "*" BookCopy : Branch Holding
    Location "0..1" --> "*" BookCopy : Shelf Assignment
```

---

## 2. Core Architectural Principles

1. **Strict Bibliographic vs. Physical Separation**:
   A bibliographic `Book` never represents physical copies. An institution may acquire 50 copies of "Design Patterns"; this creates exactly one `catalog.Books` row and 50 discrete `inventory.BookCopies` rows.

2. **Tenant-Safe Identity Boundaries**:
   Every physical copy is partitioned by `TenantId`. An accession number (`ACC-2026-00001`) and barcode (`BC100234`) are globally unique within the scope of the tenant, with database-level composite unique constraints:
   - `IX_BookCopies_TenantId_AccessionNumber`
   - `IX_BookCopies_TenantId_Barcode`

3. **Organizational Scope Validation**:
   Copies belong to a specific `BranchId` within an `InstitutionId`. Branch staff can only access and manipulate copies situated in their authorized branches.

4. **Immutable Audit Trail**:
   All status transitions, location transfers, and condition adjustments generate non-destructive historical entries in `CopyStatusHistories` and `InventoryTransactions`.
