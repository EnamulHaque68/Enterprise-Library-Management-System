# Comprehensive Architecture Diagrams

This document collects the 16 core Mermaid architectural diagrams visualizing all structural and operational flows of the LMS platform.

---

## 1. High-Level System Architecture
```mermaid
graph TD
    Client[Angular 21+ Standalone SPA] -->|HTTPS REST & SignalR| API[ASP.NET Core 9 Web API Host]
    API --> BB[Cross-Cutting BuildingBlocks]
    API --> Modules[25 Modular Monolith Domains]
    Modules --> DB[(Microsoft SQL Server - Shared DB + Shared Schema)]
    Modules --> Cache[(Redis Cache & Idempotency Store)]
    Worker[LMS.Worker Background Host] -->|Polls Outbox & Runs Scheduled Tasks| DB
    Worker --> EmailSMS[Email / SMS Gateways]
```

---

## 2. Clean Architecture Layers
```mermaid
graph TD
    Presentation[Presentation: Controllers & Endpoints] --> Application[Application: Commands, Queries, Handlers]
    Application --> Domain[Domain: Entities, Rules, Value Objects]
    Infrastructure[Infrastructure: EF Core, Repositories, Adapters] --> Domain
    Infrastructure --> Application
```

---

## 3. Modular Monolith Modules
```mermaid
graph LR
    subgraph Core
        M01[M01: Identity/Auth]
        M02[M02: Users & Roles]
        M03[M03: Library & Branches]
        M20[M20: Settings]
    end
    subgraph Catalog & Stock
        M04[M04: Catalog]
        M05[M05: Copies & Accession]
        M11[M11: Inventory Stocktake]
        M12[M12: Procurement]
    end
    subgraph Patrons & Circulation
        M06[M06: Members]
        M07[M07: Policies]
        M08[M08: Circulation]
        M09[M09: Reservations]
        M10[M10: Fines & Payments]
    end
    subgraph Portals & Comms
        M13[M13: Notifications]
        M14[M14: Public OPAC]
        M15[M15: Member Portal]
        M16[M16: Digital Library]
    end
    subgraph Analytics & Governance
        M17[M17: Reports]
        M18[M18: Dashboards]
        M19[M19: Audit Trail]
        M25[M25: Maintenance]
    end
```

---

## 4. Module Dependency Map
```mermaid
graph TD
    M08[Circulation M08] --> M05[Copies M05]
    M08 --> M06[Members M06]
    M08 --> M07[Policies M07]
    M08 -.->|Emits BookReturnedEvent via Outbox| M09[Reservations M09]
    M08 -.->|Emits OverdueEvent via Outbox| M10[Fines M10]
    M09 --> M04[Catalog M04]
    M12[Procurement M12] --> M04
    M12 --> M05
```

---

## 5. Multi-Tenant Request Flow
```mermaid
sequenceDiagram
    actor User
    participant Proxy as Reverse Proxy
    participant Mid as TenantResolutionMiddleware
    participant Auth as Auth & AuthZ
    participant EF as EF Core DbContext
    participant DB as SQL Server

    User->>Proxy: GET https://oxford.lms.domain.com/api/v1/books
    Proxy->>Mid: Forward Host Header: oxford.lms.domain.com
    Mid->>Mid: Extract Subdomain "oxford" -> Query Redis -> TenantId: 01934f8e
    Mid->>Auth: Inject ITenantContext
    Auth->>Auth: Validate JWT tenant_id == 01934f8e
    Auth->>EF: Dispatch Query to Catalog Module
    EF->>DB: SELECT * FROM catalog.Books WHERE TenantId = '01934f8e' AND IsDeleted = 0
    DB-->>User: Return Scoped Books
```

---

## 6. Tenant Data Ownership Hierarchy
```mermaid
graph TD
    Platform[Platform SaaS Root] --> Tenant[Tenant / Institution]
    Tenant --> Library[Library System]
    Library --> Branch[Physical Branch]
    Branch --> Location[Floor / Room / Shelf]
    Location --> Copies[Physical BookCopies]
    Tenant --> Members[Patron Accounts]
    Tenant --> Books[Bibliographic Titles]
```

---

## 7. Authentication & Authorization Flow
```mermaid
sequenceDiagram
    actor Client
    participant API as Auth API
    participant Identity as Identity Provider
    participant DB as SQL Server

    Client->>API: POST /api/v1/auth/login (email, password)
    API->>DB: Query User WHERE NormalizedEmail = @email AND TenantId = @tenantId
    API->>Identity: Verify Password Hash (Argon2)
    Identity-->>API: Password Valid
    API->>API: Generate Access Token (JWT with permissions) & Refresh Token
    API->>DB: Save RefreshToken Family
    API-->>Client: Return Tokens & User Profile
```

---

## 8. CQRS Command Flow
```mermaid
sequenceDiagram
    actor User
    participant Endpoint as API Endpoint
    participant MediatR as MediatR Pipeline
    participant Validator as FluentValidation
    participant Tx as TransactionBehavior
    participant Handler as CommandHandler
    participant DB as SQL Server

    User->>Endpoint: POST /api/v1/circulation/issue (Command)
    Endpoint->>MediatR: Send(IssueBookCommand)
    MediatR->>Validator: Validate Command Fields
    Validator-->>MediatR: Valid
    MediatR->>Tx: Begin DbTransaction
    Tx->>Handler: Handle(Command)
    Handler->>DB: Execute Business Mutations & Outbox Insert
    DB-->>Tx: Commit
    Tx-->>User: Return Result.Success (HTTP 200/201)
```

---

## 9. CQRS Query Flow
```mermaid
sequenceDiagram
    actor User
    participant Endpoint as API Endpoint
    participant Handler as QueryHandler
    participant DB as SQL Server

    User->>Endpoint: GET /api/v1/circulation/active-loans?page=1
    Endpoint->>Handler: Send(GetActiveLoansQuery)
    Handler->>DB: Query AsNoTracking() with Global Tenant Filter
    DB-->>Handler: Return Paged Records
    Handler-->>User: Return PagedResult<LoanDto>
```

---

## 10. Book Issue Transaction Flow
```mermaid
sequenceDiagram
    actor Librarian
    participant API as IssueBookCommandHandler
    participant Copy as BookCopy Aggregate
    participant DB as SQL Server

    Librarian->>API: IssueBook(MemberId, CopyBarcode)
    API->>API: Validate Member Status & Loan Limits
    API->>Copy: Check Status == Available
    API->>Copy: MarkAsIssued(memberId, dueDate)
    API->>DB: Insert Loan & Update Copy (RowVersion checked)
    DB-->>Librarian: Issue Succeeded & Digital Receipt Returned
```

---

## 11. Transactional Outbox Flow
```mermaid
sequenceDiagram
    participant Handler as Domain Handler
    participant DB as SQL Server
    participant Outbox as platform.OutboxMessages
    participant Worker as LMS.Worker
    participant Consumer as Downstream Handler

    Handler->>DB: Save Changes & Insert DomainEvent into Outbox (Same Tx)
    DB-->>Handler: Tx Committed
    loop Every 5 Seconds
        Worker->>Outbox: SELECT TOP 50 WHERE ProcessedOnUtc IS NULL
        Outbox-->>Worker: Messages
        Worker->>Consumer: Dispatch Event
        Consumer-->>Worker: Processed
        Worker->>Outbox: UPDATE SET ProcessedOnUtc = UtcNow
    end
```

---

## 12. Background Worker Flow
```mermaid
graph TD
    Clock[System Clock / Cron Schedule] -->|Midnight| Overdue[Overdue Fine Calculator]
    Clock -->|Hourly| HoldExpiry[Hold Expiration & Queue Advance]
    Clock -->|08:00 AM| Reminders[Due-Date Reminder Dispatcher]
    Overdue --> DB[(SQL Server)]
    HoldExpiry --> DB
    Reminders --> EmailSMS[Email / SMS Gateway]
```

---

## 13. SignalR Notification Flow
```mermaid
sequenceDiagram
    actor DeskStaff
    participant Hub as CirculationHub
    participant Worker as LMS.Worker

    DeskStaff->>Hub: Connect with JWT Bearer
    Hub->>Hub: Add to Group "branch_oxford_central"
    Worker->>Hub: Broadcast BookReturnedEvent to "branch_oxford_central"
    Hub-->>DeskStaff: Instant UI Push / Play Audio Beep
```

---

## 14. File Storage Flow
```mermaid
sequenceDiagram
    actor Member
    participant API as DigitalLibrary API
    participant Storage as IFileStorageService

    Member->>API: GET /api/v1/digital-resources/102/download
    API->>API: Verify Member Clearance
    API->>Storage: GenerateSignedDownloadUrl(resourcePath, 15 Mins)
    Storage-->>API: Signed URL with Cryptographic Hash
    API-->>Member: HTTP 302 Redirect to Signed Storage URL
```

---

## 15. Deployment Architecture
```mermaid
graph TD
    Client[Web Clients] -->|HTTPS 443| Ingress[Ingress Controller / Nginx]
    Ingress --> Static[Angular Static SPA Pods]
    Ingress --> Api[ASP.NET Core Web API Pods]
    Api --> Sql[(SQL Server AlwaysOn)]
    Api --> Redis[(Redis Cluster)]
    Worker[LMS.Worker Pods] --> Sql
```

---

## 16. End-to-End Application Request Flow
```mermaid
sequenceDiagram
    actor Client
    participant Mid as Middleware Pipeline
    participant CQRS as MediatR Pipeline
    participant Domain as Domain Aggregate
    participant DB as SQL Server

    Client->>Mid: HTTP Request
    Mid->>Mid: TenantResolution -> AuthN/AuthZ -> CorrelationId
    Mid->>CQRS: MediatR.Send()
    CQRS->>CQRS: Validation -> Logging -> Transaction
    CQRS->>Domain: Execute Invariant Methods
    Domain->>DB: EF Core SaveChangesAsync
    DB-->>Client: Standardized JSON Result
```
