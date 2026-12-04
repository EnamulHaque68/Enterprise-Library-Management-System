# Data Integrity & Constraint Standards

## 1. Database-Level Data Integrity Standards

To ensure that bugs in application code cannot corrupt transactional library records, strict database constraints are enforced:

### 1.1 Filtered Unique Constraints
- **Single Active Loan Constraint (BR-002)**:
  ```sql
  CREATE UNIQUE INDEX UX_ActiveLoans_Copy 
  ON circulation.Loans (TenantId, BookCopyId) 
  WHERE Status IN ('Active', 'Overdue');
  ```
- **Single Active Reservation per Member/Title (BR-013)**:
  ```sql
  CREATE UNIQUE INDEX UX_ActiveReservations 
  ON reservations.Reservations (TenantId, BookId, MemberId) 
  WHERE Status IN ('Pending', 'HoldAllocated');
  ```
- **Accession Number Uniqueness (BR-021)**:
  ```sql
  CREATE UNIQUE INDEX UX_BookCopies_Accession 
  ON inventory.BookCopies (TenantId, AccessionNumber) 
  WHERE IsDeleted = 0;
  ```
- **Barcode Uniqueness**:
  ```sql
  CREATE UNIQUE INDEX UX_BookCopies_Barcode 
  ON inventory.BookCopies (TenantId, Barcode) 
  WHERE Barcode IS NOT NULL AND IsDeleted = 0;
  ```

---

## 2. Check Constraints
- `finance.FineCharges`: `CHECK (Amount >= 0)`
- `finance.Payments`: `CHECK (Amount > 0)`
- `circulation.Loans`: `CHECK (ReturnedAt IS NULL OR ReturnedAt >= IssuedAt)`
- `catalog.Books`: `CHECK (PublicationYear BETWEEN 1000 AND 2100)`
