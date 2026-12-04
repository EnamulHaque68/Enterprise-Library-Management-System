# Entity-Relationship Design & Aggregate Boundaries

## 1. Aggregate Boundaries & Relationships

The relational model implements Domain-Driven Design aggregate principles while enforcing relational integrity in SQL Server:

```mermaid
erDiagram
    TENANT ||--o{ INSTITUTION : owns
    INSTITUTION ||--o{ LIBRARY : contains
    LIBRARY ||--o{ BRANCH : operates
    BRANCH ||--o{ BOOK_COPY : stocks
    
    BOOK ||--o{ BOOK_COPY : instantiates
    BOOK ||--o{ BOOK_AUTHOR : attributes
    AUTHOR ||--o{ BOOK_AUTHOR : credits
    PUBLISHER ||--o{ BOOK : publishes
    CATEGORY ||--o{ BOOK : classifies

    MEMBER ||--o{ LIBRARY_CARD : issues
    MEMBERSHIP_TYPE ||--o{ MEMBER : defines
    MEMBERSHIP_TYPE ||--o{ BORROWING_POLICY : governs

    BOOK_COPY ||--o{ LOAN : lends
    MEMBER ||--o{ LOAN : borrows
    LOAN ||--o{ LOAN_RENEWAL : extends
    LOAN ||--o{ RETURN_INSPECTION : inspects

    BOOK ||--o{ RESERVATION : queues
    MEMBER ||--o{ RESERVATION : requests
    RESERVATION ||--o{ RESERVATION_HOLD : holds
    BOOK_COPY ||--o{ RESERVATION_HOLD : reserves

    MEMBER ||--o{ FINE_CHARGE : incurs
    LOAN ||--o{ FINE_CHARGE : triggers
    MEMBER ||--o{ PAYMENT : tenders
    PAYMENT ||--o{ PAYMENT_ALLOCATION : settles
    FINE_CHARGE ||--o{ PAYMENT_ALLOCATION : receives
```

---

## 2. Foreign Key Delete Behaviors

To preserve historical auditability and prevent accidental loss of circulation and financial history, delete behaviors follow strict rules:

### 2.1 Restrict / No Action (Default Standard)
Hard deletion of parent records referenced in transactional or historical tables is strictly prevented:
- `Book -> BookCopy`: DeleteBehavior.Restrict
- `BookCopy -> Loan`: DeleteBehavior.Restrict
- `Member -> Loan`: DeleteBehavior.Restrict
- `Loan -> FineCharge`: DeleteBehavior.Restrict
- `FineCharge -> PaymentAllocation`: DeleteBehavior.Restrict
- `Payment -> PaymentAllocation`: DeleteBehavior.Restrict

### 2.2 Cascade (Aggregate Internal Only)
Cascade deletion is permitted only for child records that have no independent lifecycle outside their parent aggregate:
- `PurchaseOrder -> PurchaseOrderItem`
- `Book -> BookAuthor`
- `Role -> RolePermission`
- `User -> UserRole`

---

## 3. Concurrency Protection on Aggregate Roots

Aggregate roots undergoing concurrent updates enforce optimistic concurrency control via `byte[] RowVersion` mapped to SQL Server `ROWVERSION`:
- `inventory.BookCopies`: Prevents double-checkout when two circulation desks attempt to issue the same barcode simultaneously.
- `circulation.Loans`: Prevents racing return vs renewal operations on the same loan.
- `reservations.Reservations`: Prevents simultaneous fulfillment of waitlist hold allocations.
