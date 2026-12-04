# Database Indexing Strategy

## 1. Objectives

The indexing strategy balances high-throughput circulation desk operations (low write latency) with lightning-fast catalog search, waitlist resolution, and tenant isolation filtering.

---

## 2. Primary Key Indexing & Sequential GUIDs

- **Clustered Index**: Every table uses a clustered index on the primary key `Id` (`uniqueidentifier`).
- **Fragmentation Prevention**: Random GUIDs (`Guid.NewGuid()`) cause catastrophic B-Tree page splits and index fragmentation in high-volume tables. The LMS uses **sequential GUIDs** (`NEWSEQUENTIALID()` in SQL Server and UUID v7 in backend code) to guarantee sequential insertion order at the rightmost leaf node of the B-Tree index.

---

## 3. Multi-Tenant Composite Indexing

In a shared-database multi-tenant environment, almost all queries filter by `TenantId`. Composite indexes therefore place `TenantId` as the leading column:

```sql
-- High-frequency circulation lookup
CREATE NONCLUSTERED INDEX IX_Loans_TenantId_Status_DueDateUtc 
ON circulation.Loans (TenantId, Status, DueDateUtc) 
INCLUDE (BookCopyId, MemberId);

-- Barcode scanner lookup at circulation desk
CREATE UNIQUE NONCLUSTERED INDEX IX_BookCopies_TenantId_Barcode 
ON inventory.BookCopies (TenantId, Barcode) 
INCLUDE (BookId, BranchId, Status);

-- Patron card scan lookup
CREATE UNIQUE NONCLUSTERED INDEX IX_LibraryCards_TenantId_Barcode 
ON members.LibraryCards (TenantId, Barcode) 
INCLUDE (MemberId, Status);
```

---

## 4. Filtered Indexes for Soft Delete & Active State

To maintain compact index size and avoid scanning soft-deleted records, performance-critical indexes incorporate filtered predicates:
```sql
CREATE NONCLUSTERED INDEX IX_Books_TenantId_Title 
ON catalog.Books (TenantId, Title) 
WHERE IsDeleted = 0;

CREATE NONCLUSTERED INDEX IX_Loans_ActiveOverdue 
ON circulation.Loans (TenantId, DueDateUtc) 
WHERE Status = 'Active';
```
