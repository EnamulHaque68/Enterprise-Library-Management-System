# Accession Management & Lifecycle
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. What is Library Accessioning?

Accessioning is the official formal registration of a physical item into a library's permanent collection holdings. Each item is assigned an accession number that remains its unique identifier throughout its physical lifetime in the institution.

---

## 2. Core Accession Rules

1. **Immutability of Accession Number**:
   Once assigned, a physical copy's accession number is permanent. Even if a copy is withdrawn, damaged, or lost, its accession number is never reassigned to another item.

2. **Concurrency Safety**:
   In high-volume receiving scenarios where multiple librarians or automated PO receiving workflows run concurrently, number generation utilizes the `inventory.AccessionSequences` table with optimistic concurrency control (`RowVersion`) and automated retry backoff.

3. **Tenant Scoping**:
   Accession numbers are unique within each SaaS tenant, preventing collisions while allowing distinct tenants to maintain independent numbering schemes.

---

## 3. Accession Workflows

```mermaid
sequenceDiagram
    autonumber
    actor Librarian
    participant API as Inventory API
    participant AccService as AccessionService
    participant DB as SQL Server
    
    Librarian->>API: POST /api/v1/accessions (BookId, BranchId, Price)
    API->>AccService: RegisterAccessionAsync(request)
    AccService->>DB: Atomic increment on AccessionSequences
    AccService->>DB: Insert into inventory.BookCopies (Status = Available)
    AccService->>DB: Insert InitialRegistration InventoryTransaction
    AccService->>DB: Insert CopyStatusHistory
    DB-->>AccService: Commit Success
    AccService-->>API: Return BookCopyDto (ACC-2026-00001)
    API-->>Librarian: 201 Created & Printable Accession Label
```
