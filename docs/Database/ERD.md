# Entity Relationship Diagram (ERD) & Conceptual Data Model

## 1. Relational Schema Architecture

The database is organized into logical schemas representing cohesive functional domains. Every tenant-scoped table strictly includes `TenantId (uniqueidentifier / varchar(64))` and standard audit columns (`CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`).

### Logical Schemas
1. **`platform`**: Tenants, Subscriptions, Platform Super Admin accounts.
2. **`identity`**: Application users, roles, permissions, user-role assignments, refresh tokens.
3. **`library`**: Library institutions, branches, physical locations (floors, rooms, sections, shelves), holidays, operating schedules.
4. **`catalog`**: Books (bibliographic), authors, publishers, categories, subjects, languages.
5. **`inventory`**: Physical copies (BookCopy), accession records, barcodes, copy status history, stocktaking sessions.
6. **`members`**: Member profiles, student/faculty metadata, library cards, account status history.
7. **`membership`**: Membership types, subscription terms, borrowing rules.
8. **`circulation`**: Loans, renewals, returns, return inspection notes.
9. **`reservations`**: Reservations, reservation queues, allocated holds.
10. **`finance`**: Fines, charges, payments, payment allocations, financial adjustments.
11. **`procurement`**: Vendors, purchase requests, purchase orders, purchase lines, receiving goods.
12. **`communication`**: Notification templates, in-app messages, delivery logs.
13. **`digital`**: Digital resources, file metadata, access logs.
14. **`events`**: Library events, reading programs, registrations, attendances.
15. **`audit`**: Business audit trails, security event records.
16. **`settings`**: Institution preferences, localization, timezone configuration.

---

## 2. Mermaid Entity-Relationship Diagram

```mermaid
erDiagram
    TENANT ||--o{ BRANCH : "owns"
    TENANT ||--o{ USER : "has"
    TENANT ||--o{ BOOK : "catalogs"
    TENANT ||--o{ MEMBER : "registers"

    BRANCH ||--o{ LOCATION : "contains"
    LOCATION ||--o{ BOOK_COPY : "locates"

    BOOK ||--o{ BOOK_COPY : "has physical copies"
    BOOK }o--o{ AUTHOR : "written by"
    BOOK }o--o{ CATEGORY : "classified under"
    BOOK }o--|| PUBLISHER : "published by"

    MEMBER ||--o{ LOAN : "borrows"
    MEMBER ||--o{ RESERVATION : "requests"
    MEMBER ||--o{ FINE_CHARGE : "incurs"
    MEMBER ||--o{ PAYMENT : "makes"
    MEMBER ||--o{ LIBRARY_CARD : "issued"

    BOOK_COPY ||--o{ LOAN : "loaned through"
    BOOK_COPY ||--o{ HOLD : "held for"

    LOAN ||--o{ LOAN_RENEWAL : "extended by"
    LOAN ||--o{ FINE_CHARGE : "generates overdue"

    FINE_CHARGE ||--o{ PAYMENT_ALLOCATION : "settled by"
    PAYMENT ||--o{ PAYMENT_ALLOCATION : "allocates to"

    PURCHASE_ORDER ||--o{ PO_LINE : "contains"
    PO_LINE ||--o{ BOOK_COPY : "receives"
```

---

## 3. Core Entity Invariants & Relational Constraints

1. **Physical Copy Uniqueness**:
   - `(TenantId, AccessionNumber)` is strictly **UNIQUE**.
   - `(TenantId, Barcode)` is strictly **UNIQUE** where barcode is assigned.
2. **Single Active Loan Constraint**:
   - A physical `BookCopy` may have at most **one** active loan at any point in time (`Status IN ('Active', 'Overdue')`).
   - Enforced by filtered unique index:
     `CREATE UNIQUE INDEX UX_ActiveLoans_Copy ON circulation.Loans (TenantId, BookCopyId) WHERE Status IN ('Active', 'Overdue');`
3. **Deterministic Reservation Queue**:
   - Queue position is ordered by `(TenantId, BookId, PriorityLevel, CreatedAt ASC)`.
   - Prevent duplicate active reservations per member for the same title:
     `CREATE UNIQUE INDEX UX_ActiveReservations ON reservations.Reservations (TenantId, BookId, MemberId) WHERE Status IN ('Pending', 'HoldAllocated');`
4. **Financial Consistency**:
   - Fines and payments use `decimal(18,2)`.
   - Outstanding balance on a member is a computed or verifiable derivation from `SUM(FineCharges) - SUM(PaymentAllocations) - SUM(Adjustments)`.
   - Payment cannot exceed the allocated balance unless policy permits credit balance.

