# Initial Architecture Assessment

## 1. Architectural Mandates & Technology Alignment

The Enterprise Library Management System (LMS) is an enterprise-grade, multi-tenant Software-as-a-Service (SaaS) platform designed for schools, colleges, universities, public libraries, research institutions, and multi-branch systems.

### Technology Stack Fitment Analysis

| Component | Target Stack | Suitability & Design Alignment |
| :--- | :--- | :--- |
| **Backend Architecture** | Clean Architecture + Modular Monolith + CQRS | High alignment. The modular monolith provides domain cohesion and strict boundaries across 25 modules without distributed networking overhead. Clean architecture enforces decoupling of domain rules from infrastructure. |
| **Backend Framework** | ASP.NET Core Web API on .NET 9 | High alignment. .NET 9 provides native high-performance JSON serialization, built-in dependency injection, RFC 7807 problem details, and async pipeline middleware. |
| **Data Access** | Entity Framework Core 9 | High alignment. EF Core 9 natively supports Global Query Filters (critical for multi-tenancy), interceptors (for audit logging and outbox), and optimistic concurrency tokens (`RowVersion`). |
| **Frontend Framework** | Angular 21+ with TypeScript | High alignment. Standalone component architecture, reactive forms, signals, and route guards provide enterprise-grade UI consistency and performance. |
| **Database** | Microsoft SQL Server | High alignment. Enterprise ACID transactions, filtered unique indexes (single active loan constraint), and schema segregation. |
| **Caching & Messaging** | Redis & SignalR | High alignment. Redis provides multi-tenant distributed caching and idempotency locks. SignalR handles real-time desk circulation notifications. |
| **Asynchronous Worker** | Dedicated Background Worker (`LMS.Worker`) | High alignment. Polling Transactional Outbox messages for background event dispatching, overdue fine calculations, and hold expirations. |

---

## 2. Multi-Tenant Architectural Pattern

- **Deployment Model**: Multi-Tenant SaaS.
- **Data Isolation Model**: **Shared Database + Shared Schema + TenantId-based Isolation**.
- **Tenant Context Resolution Pipeline**:
  ```
  Request -> Subdomain/Header -> TenantResolutionMiddleware -> Validate Active Tenant in Redis/DB -> ITenantContext -> EF Core Global Query Filter (TenantId == CurrentTenantId)
  ```
- **Architectural Guardrails**:
  - Client-submitted `TenantId` is NEVER trusted for authorization.
  - Multi-tenant foreign keys and composite indexes start with `TenantId`.
  - Super Admin operations run through separate privileged contexts; normal tenant users cannot bypass global query filters.

---

## 3. Modular Monolith Boundary Rules

1. **25 Modules**: Each module encapsulates its domain models, CQRS commands/queries, and EF Core entity mappings.
2. **Zero Cross-Module Database Joins**: Module A cannot join directly with Module B's internal database tables.
3. **Public Contracts**: Cross-module communication occurs strictly via:
   - Synchronous public interface contracts (e.g., `IMemberStandingContract` in `BuildingBlocks.Contracts`).
   - Asynchronous domain events published via the Transactional Outbox pattern.
4. **Thin Controllers / Endpoints**: HTTP controllers/minimal API endpoints act as thin dispatchers to MediatR pipeline behaviors.
