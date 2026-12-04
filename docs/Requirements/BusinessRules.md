# Core Business Rules (BR) Specification

This document codifies all foundational business rules, domain invariants, and operational policies that the Enterprise Multi-Tenant Library Management System must enforce server-side.

---

## 1. Core Invariants & Rules

| Rule ID | Rule Statement | Enforcement Layer | Failure Behavior / Exception |
| :--- | :--- | :--- | :--- |
| **BR-001** | **Entity Separation**: A `Book` represents a bibliographic title/edition; a `BookCopy` represents one physical inventory item. They must never be merged into one entity. | Domain Model / Database Schema | Compilation / Schema constraint |
| **BR-002** | **Single Active Loan**: A single physical `BookCopy` cannot have more than one active loan (`Active` or `Overdue`) at any point in time. | Domain / Filtered Unique Index | HTTP 400 `COPY_ALREADY_ON_LOAN` |
| **BR-003** | **Member Loan Eligibility**: A member must have an `Active` membership, unexpired validity date, and no active administrative suspension to borrow books. | Application Command Handler | HTTP 400 `MEMBER_NOT_ELIGIBLE` |
| **BR-004** | **Available Copy Prerequisite**: A physical copy must have `Status = Available` before it can be issued under a normal loan transaction. | Domain Entity State Guard | HTTP 400 `COPY_NOT_AVAILABLE` |
| **BR-005** | **Restricted Copy Issuing**: Copies marked `Lost`, `Damaged`, `Maintenance`, or `Withdrawn` cannot be issued unless explicitly updated through an authorized status correction workflow. | Domain Entity State Guard | HTTP 400 `INVALID_COPY_STATUS` |
| **BR-006** | **Active Loan Limit**: A member cannot exceed the maximum active loan count configured for their membership tier (e.g., Undergraduate = 3 books, Faculty = 10 books). | Application / Policy Engine | HTTP 400 `LOAN_LIMIT_EXCEEDED` |
| **BR-007** | **Membership Expiration Block**: An expired membership automatically blocks new loan issues and renewals until an authorized renewal or override is granted. | Policy Engine | HTTP 400 `MEMBERSHIP_EXPIRED` |
| **BR-008** | **Reservation Conflict Block**: A loan cannot be renewed if another eligible member has an active pending reservation for that bibliographic title. | Application Command Handler | HTTP 400 `RENEWAL_BLOCKED_BY_RESERVATION` |
| **BR-009** | **Deterministic Fine Calculation**: Overdue fines are calculated deterministically: `MAX(0, DaysOverdue - GracePeriod) * DailyRate`, capped at `MaxFineAmount`. | Domain Service / Fine Policy | Deterministic Calculation |
| **BR-010** | **Authorized Financial Adjustments**: Financial adjustments, discounts, or waivers require privileged administrative authorization (`Fines.Adjust`) and a mandatory justification reason. | Application / AuthZ Handler | HTTP 403 `UNAUTHORIZED_ADJUSTMENT` |
| **BR-011** | **Atomic Return Processing**: Processing a book return must close the active loan, capture book condition, assess overdue fines (if applicable), and update copy status in a single database transaction. | Application / Db Transaction | Transaction Rollback |
| **BR-012** | **Atomic Issue Processing**: Processing a book issue must create the loan record, calculate the due date, and update copy status to `Issued` atomically. | Application / Db Transaction | Transaction Rollback |
| **BR-013** | **Duplicate Reservation Prevention**: A member cannot hold multiple active reservations for the same bibliographic title simultaneously unless explicit institutional policy allows it. | Filtered Unique Index / Handler | HTTP 400 `DUPLICATE_RESERVATION` |
| **BR-014** | **Normalized Timezone Calculations**: All timestamps are stored in UTC (`DateTimeOffset`). Due dates, library opening hours, and overdue grace periods are computed using the institution's local timezone. | Application Timezone Service | Timezone Translation |
| **BR-015** | **Immutable Historical Transactions**: Historical transaction records (`Loans`, `Payments`, `FineCharges`, `AuditLogs`) must never be hard-deleted. They use archival, reversal, or soft-delete patterns. | EF Core Interceptor / DB Rule | HTTP 400 `DELETION_PROHIBITED` |
| **BR-016** | **Master Data Soft Deletion**: Bibliographic books, physical copies, and members referenced by historical transactions must be soft-deleted (`IsDeleted = 1`), never hard-deleted. | EF Core Interceptors | Soft Delete Flag |
| **BR-017** | **Authoritative Server Validation**: All business rules and authorization checks are enforced server-side. Frontend validation is for user experience only. | Application Pipeline Behaviors | Server-Side Validation |
| **BR-018** | **Branch-Scoped Data Isolation**: Users assigned to a specific branch cannot issue, return, adjust stock, or view non-public operational data belonging to another branch. | Authorization Handler | HTTP 403 `BRANCH_ACCESS_DENIED` |
| **BR-019** | **No Self-Privilege Escalation**: A staff user cannot modify their own role assignments or grant themselves additional permissions. | Application Command Handler | HTTP 403 `SELF_ESCALATION_DENIED` |
| **BR-020** | **Public OPAC Member Privacy**: The Public OPAC must never expose member names, phone numbers, emails, borrowing history, or active loan data under any circumstance. | Public OPAC Query Projection | Zero Member Field Projection |
| **BR-021** | **Unique Identifiers per Tenant**: Accession numbers, copy barcodes, member codes, and library card numbers must be strictly unique within the scope of the tenant. | Multi-Tenant Unique Index | HTTP 409 `IDENTIFIER_CONFLICT` |
| **BR-022** | **Positive Payment Amounts**: Payment amounts must be strictly positive (> 0) and cannot exceed the member's outstanding balance unless an approved overpayment credit policy applies. | FluentValidation / Domain | HTTP 400 `INVALID_PAYMENT_AMOUNT` |
| **BR-023** | **State Consistency Invariant**: A copy's status must remain strictly synchronized with active loans and holds: if an active loan exists, status must be `Issued`; if held for reservation, status must be `Reserved`. | Aggregate Root Domain Logic | Invariant Assertion |
| **BR-024** | **Concurrency Protection**: Concurrent issue or return attempts targeting the same physical copy must detect collision via `ROWVERSION` concurrency tokens and reject racing attempts safely. | EF Core Optimistic Concurrency | HTTP 409 `CONCURRENCY_CONFLICT` |
| **BR-025** | **Effective-Dated Policies**: Changes to fine rates, loan durations, or borrowing limits apply to new transactions created on or after the policy effective date without altering past loans retroactively. | Policy Domain Service | Historical Preservation |
| **BR-026** | **Tenant Context Binding**: Every operational command and query must bind to a validated active tenant. Cross-tenant reads and mutations are strictly prohibited. | MultiTenancy Middleware | HTTP 401 / 403 `TENANT_INVALID` |
