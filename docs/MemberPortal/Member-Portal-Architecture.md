# Member Portal Architecture

## 1. Overview & Architectural Goals
The Member Self-Service Portal (Module M15) provides patrons of the Enterprise Multi-Tenant Library Management System with secure, authenticated, 24/7 web access to their personal library accounts. Designed in accordance with Clean Architecture, CQRS, and Domain-Driven Design (DDD), the portal allows members to manage their active loans, request book renewals, track hold waitlists, view outstanding fines, review payment history, configure notification channels, and update permitted personal contact details.

### Core Architectural Principles
1. **Zero Client Trust for Identity**: The portal never trusts a patron-supplied `memberId` or `userId` in route parameters or request bodies. Identity and authorization are strictly derived server-side from the authenticated JWT user context (`ICurrentUser.UserId`) within the tenant boundary (`ITenantContext.TenantId`).
2. **Strict Multi-Tenant Isolation**: Patrons belong to a specific tenant (institution/university/system). All database queries enforce tenant isolation via automated Global Query Filters, preventing cross-tenant information disclosure.
3. **Domain Service Reuse**: Rather than duplicating business rules across modules, the portal coordinates with existing domain services (`ICirculationService`, `IReservationService`, `IFinanceService`, `INotificationService`, `IAuthService`) to enforce institutional circulation, reservation, and fee policies consistently.
4. **Separation of Administrative and Patron Operations**: Administrative fields (such as Member ID, Status, Category, Branch, Tier limits, and Fines assessed) are strictly immutable from patron inputs. Only patron-controlled contact preferences (Phone, Address) can be edited.

---

## 2. High-Level Component Interaction

```
[ Angular 21+ Member Portal SPA ]
       │
       │ HTTP / JSON (Bearer JWT)
       ▼
[ LMS.Api : MemberPortalController ]
       │
       │ Resolves ICurrentUser & ITenantContext
       ▼
[ BuildingBlocks.Infrastructure : MemberPortalService ]
       │
       ├──► LmsDbContext (Patron Record, Cards, Renewals, Status History)
       ├──► ICirculationService (Loans, Due Dates, Renewals)
       ├──► IReservationService (Holds, Queue Positions, Cancellations)
       ├──► IFinanceService (Outstanding Fines, Payments, Receipts)
       ├──► INotificationService (In-App Alerts, Preferences Matrix)
       └──► IAuthService (Password Changes & Security Verification)
```

---

## 3. Technology Stack & Dependencies

- **Backend**: ASP.NET Core 9.0 Web API, Entity Framework Core 9.0 (SQL Server)
- **Frontend**: Angular 21+ Standalone Architecture, Reactive Forms, Signals, SCSS Design System
- **Security**: JWT Bearer Authentication, ASP.NET Core Identity Password Hasher, OWASP-compliant headers
- **Multi-Tenancy**: Automated Global Query Filters (`BaseTenantEntity`), Tenant Resolver Middleware
- **Testing**: xUnit, FluentAssertions, Vitest (Angular HTTP testing controller)

---

## 4. Architectural Boundaries & Data Flow

```mermaid
sequenceDiagram
    autonumber
    actor Patron as Member / Patron
    participant SPA as Angular Frontend (/member)
    participant API as MemberPortalController
    participant Service as MemberPortalService
    participant DB as SQL Server (LmsDbContext)
    participant Circ as ICirculationService

    Patron->>SPA: Navigate to /member/loans
    SPA->>API: GET /api/v1/member-portal/loans/active
    Note over API: Extracts UserId from JWT Claims
    API->>Service: GetActiveLoansAsync(ct)
    Service->>DB: Query Member by UserId in CurrentTenantId
    DB-->>Service: Member Entity (Jane Doe)
    Service->>Circ: GetActiveLoansByMemberAsync(Member.Id, ct)
    Circ-->>Service: IReadOnlyList<LoanDto>
    Service-->>API: Result.Success(loans)
    API-->>SPA: HTTP 200 OK [LoanDto, ...]
    SPA-->>Patron: Display active loans, due dates, renewal button
```

---

## 5. Security & Isolation Matrix

| Layer | Enforcement Mechanism | Failure Response |
| :--- | :--- | :--- |
| **Routing / HTTP** | `[Authorize]` attribute on `MemberPortalController` | 401 Unauthorized |
| **Tenant Boundary** | `TenantContext.CurrentTenantId` via query filter | 404 Not Found (Record invisible) |
| **Member Resolution** | `GetAuthenticatedMemberAsync` maps `UserId -> Member` | 404 Not Linked (`MemberPortal.NotLinked`) |
| **Record Ownership** | Explicit verification (`loan.MemberId == member.Id`) | 403 Forbidden (`Loan.AccessDenied`) |
| **Field Immutability** | DTO whitelisting (`UpdateMyProfileRequest` permits only Phone/Address) | Non-whitelisted fields ignored |
