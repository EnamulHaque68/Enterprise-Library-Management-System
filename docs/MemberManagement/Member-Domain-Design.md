# Member Management: Domain Model & Architecture Design

## 1. Overview & Architectural Principles

The Member & Membership Management module (Modules M06 & M07) establishes the patron foundation for the Enterprise Multi-Tenant Library Management System (LMS). It defines how patrons, students, faculty, researchers, and public library users are represented, categorized, tracked, and validated throughout their membership lifecycle.

### Core Architectural Decisions

1. **Clear Identity Separation**:
   - **User Account (`identity.Users`)**: Authentication credentials, password hashes, 2FA/lockout states, roles, and platform permissions.
   - **Member Profile (`members.Members`)**: Institutional patron record, home branch assignment, loan balances, fine standings, and physical library cards.
   - *Decoupling Rule*: A patron may exist in person without platform login access (`UserId = null`). When OPAC portal access is activated, the profile links to a validated tenant identity without duplicating authentication infrastructure.

2. **IFLA LRM / FRBR Alignment**:
   - Circulation will connect physical items (`inventory.BookCopies`) with patrons (`members.Members`).
   - Bibliographic metadata (`catalog.Books`) remains purely intellectual and separate from patron loan transactions.

3. **Multi-Tenant Isolation**:
   - All entities inherit from `BaseTenantEntity` (`TenantId`).
   - Database global query filters automatically restrict queries to the tenant identified by `ITenantContext`.
   - Cross-tenant user linking and card access are strictly rejected by domain validation.

---

## 2. Entity Relationship Diagram

```mermaid
erDiagram
    TENANT ||--o{ MEMBER : "owns"
    INSTITUTION ||--o{ MEMBER : "contains"
    BRANCH ||--o{ MEMBER : "home branch"
    USER ||--o| MEMBER : "optional portal link"
    MEMBERSHIP_TYPE ||--o{ MEMBER : "categorizes"
    MEMBER ||--o{ LIBRARY_CARD : "issued"
    MEMBER ||--o{ MEMBER_STATUS_HISTORY : "tracks"
    MEMBER ||--o{ MEMBERSHIP_RENEWAL : "records"
    MEMBERSHIP_TYPE ||--o{ BORROWING_POLICY : "defines"

    MEMBER {
        guid Id PK
        guid TenantId
        guid InstitutionId
        guid BranchId
        guid UserId FK
        guid MembershipTypeId FK
        string MembershipNumber UK
        string FirstName
        string LastName
        string Email
        string PhoneNumber
        string MemberCategory
        string Status
        datetime MembershipStartDate
        datetime MembershipExpiryDate
        int TotalActiveLoans
        int OverdueLoansCount
        decimal OutstandingFineBalance
        byte_array RowVersion
    }

    LIBRARY_CARD {
        guid Id PK
        guid TenantId
        guid MemberId FK
        string CardNumber UK
        string Barcode UK
        datetime IssueDate
        datetime ExpiryDate
        string Status
        bool IsPrimary
    }

    MEMBER_STATUS_HISTORY {
        guid Id PK
        guid TenantId
        guid MemberId FK
        string PreviousStatus
        string NewStatus
        string Reason
        datetime ChangedAtUtc
        string ChangedBy
    }

    MEMBERSHIP_RENEWAL {
        guid Id PK
        guid TenantId
        guid MemberId FK
        guid MembershipTypeId FK
        datetime PreviousExpiryDate
        datetime NewExpiryDate
        datetime RenewalDate
        decimal FeePaid
        string PaymentReference
        string ProcessedBy
    }

    MEMBERSHIP_TYPE {
        guid Id PK
        guid TenantId
        string Name
        string Code UK
        int DurationMonths
        decimal MembershipFee
        int MaxSimultaneousLoans
        int LoanPeriodDays
        int GracePeriodDays
        int MaxRenewalCount
        decimal DailyFineAmount
        decimal MaxFineThreshold
        bool RequiresApproval
        bool IsActive
    }
```

---

## 3. Concurrency-Safe Member Number Generation

Member identification requires zero duplicate identifiers across high-frequency concurrent registrations:

1. **`members.MemberSequences`**:
   - Schema: `members`
   - Key: `{ TenantId, Prefix, Year }` (Unique composite index)
   - Concurrency token: `RowVersion` with `IsRowVersion()`.
2. **Generation Algorithm**:
   - `Format`: `{Prefix}-{Year}-{Sequence:D5}` (e.g. `MEM-2026-00001`).
   - Uses optimistic concurrency with automatic exponential backoff retry (up to 3 attempts).
   - Completely concurrency-safe across multi-node or multi-tenant deployments.
