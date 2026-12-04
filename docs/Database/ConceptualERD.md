# Conceptual Entity-Relationship Diagram (ERD)

## 1. Domain ERD Relationships

```mermaid
erDiagram
    TENANTS ||--o{ BRANCHES : "operates"
    TENANTS ||--o{ USERS : "employs"
    TENANTS ||--o{ BOOKS : "catalogs"
    TENANTS ||--o{ MEMBERS : "registers"
    TENANTS ||--o{ OUTBOX_MESSAGES : "emits"

    BRANCHES ||--o{ LOCATIONS : "organizes"
    LOCATIONS ||--o{ BOOK_COPIES : "shelves"

    BOOKS ||--o{ BOOK_COPIES : "instantiates physical items"
    BOOKS }o--o{ AUTHORS : "written by"
    BOOKS }o--o{ CATEGORIES : "classified under"
    BOOKS }o--|| PUBLISHERS : "published by"

    MEMBERS ||--o{ LOANS : "borrows"
    MEMBERS ||--o{ RESERVATIONS : "queues"
    MEMBERS ||--o{ FINE_CHARGES : "incurs"
    MEMBERS ||--o{ PAYMENTS : "submits"
    MEMBERS ||--o{ LIBRARY_CARDS : "holds"

    BOOK_COPIES ||--o{ LOANS : "circulated in"
    BOOK_COPIES ||--o{ RESERVATION_HOLDS : "allocated for"

    LOANS ||--o{ LOAN_RENEWALS : "extended by"
    LOANS ||--o{ FINE_CHARGES : "generates overdue"

    FINE_CHARGES ||--o{ PAYMENT_ALLOCATIONS : "settled by"
    PAYMENTS ||--o{ PAYMENT_ALLOCATIONS : "funds"

    PURCHASE_ORDERS ||--o{ PO_LINES : "contains"
    PO_LINES ||--o{ BOOK_COPIES : "received into"
```

---

## 2. Relational Schema Boundaries
- `platform`: `Tenants`, `Subscriptions`, `OutboxMessages`
- `identity`: `Users`, `Roles`, `Permissions`, `UserRoles`, `RolePermissions`, `RefreshTokens`
- `library`: `Libraries`, `Branches`, `Locations`, `LibraryHolidays`
- `catalog`: `Books`, `Authors`, `Publishers`, `Categories`, `BookAuthors`, `BookCategories`
- `inventory`: `BookCopies`, `CopyStatusHistory`, `StocktakeSessions`
- `members`: `Members`, `LibraryCards`, `MemberStatusHistory`
- `circulation`: `Loans`, `LoanRenewals`, `ReturnInspections`
- `reservations`: `Reservations`, `ReservationHolds`
- `finance`: `FineCharges`, `Payments`, `PaymentAllocations`, `FineAdjustments`
- `procurement`: `Vendors`, `PurchaseOrders`, `POLines`, `GoodsReceipts`
