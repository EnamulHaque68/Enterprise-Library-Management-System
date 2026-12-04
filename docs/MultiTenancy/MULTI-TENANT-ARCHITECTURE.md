# Multi-Tenant Architecture Blueprint

## 1. Architectural Strategy & Tenancy Model

The Enterprise Library Management System (LMS) SaaS operates on a **Shared Database, Shared Schema, TenantId Partitioning** architecture (ADR-004). This model allows the platform to serve thousands of academic, public, corporate, and research institutions with maximum cost-efficiency, unified maintenance, streamlined schema migrations, and high resource elasticity while enforcing rigorous logical tenant isolation.

### Core Architectural Characteristics

- **Compute & API Host**: Unified ASP.NET Core 9 Web API serving all tenants statelessly.
- **Data Tier**: Microsoft SQL Server hosting a single relational database partitioned logically across schemas (`Platform`, `Identity`, `Catalog`, `Circulation`, `Members`, etc.).
- **Isolation Boundary**: Every tenant-scoped entity implements `BaseTenantEntity` featuring an immutable `Guid TenantId NOT NULL`.
- **Query Protection**: Global Query Filters automatically applied to all queries at the EF Core infrastructure level.
- **Write Protection**: Save-Time validation pipeline intercepting all `Added`, `Modified`, and `Deleted` states to ensure strict tenant ownership and immutability.
- **Cache Isolation**: Tenant-keyed namespacing (`tenant:{tenantId}:{key}`) preventing cross-tenant cache bleeding.
- **Event & Async Isolation**: Background scopes and outbox messages explicitly carry `TenantId` metadata.

---

## 2. Multi-Tenant Architectural Topology

```
                  ┌───────────────────────────────────────────────┐
                  │                 Clients / UI                  │
                  │ (Platform Admin, Institution Admin, OPAC...) │
                  └───────────────────────┬───────────────────────┘
                                          │ HTTP / HTTPS
                                          ▼
                  ┌───────────────────────────────────────────────┐
                  │          Reverse Proxy / Cloudflare           │
                  │   (Host Routing, Subdomains, SSL Term.)       │
                  └───────────────────────┬───────────────────────┘
                                          │
                                          ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│                           ASP.NET Core Web API Host                             │
│                                                                                 │
│   ┌─────────────────────────────────────────────────────────────────────────┐   │
│   │                     TenantResolutionMiddleware                          │   │
│   │  - Evaluates Composite Resolvers (JWT Claim -> Header -> Host Domain)   │   │
│   │  - Validates Tenant Status in ITenantStore (Rejects Suspended / 403)    │   │
│   │  - Populates Scoped ITenantContext / Injects Response X-Tenant-Id       │   │
│   └────────────────────────────────────┬────────────────────────────────────┘   │
│                                        │ Scoped Context                         │
│                                        ▼                                        │
│   ┌─────────────────────────────────────────────────────────────────────────┐   │
│   │                       LmsDbContext (EF Core 9)                          │   │
│   │  - Global Query Filters: !IsDeleted && (IsBypass || TenantId == ambient)│   │
│   │  - SaveChanges Interception: Auto-assignment, Cross-Tenant Rejection    │   │
│   │  - Immutability Guards: Reject TenantId Mutation on Modified Entities  │   │
│   └────────────────────────────────────┬────────────────────────────────────┘   │
└────────────────────────────────────────┼────────────────────────────────────────┘
                                         │ Connection Pool
                                         ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│                     Microsoft SQL Server (Shared Database)                      │
│                                                                                 │
│   ┌───────────────────────┐ ┌───────────────────────┐ ┌─────────────────────┐   │
│   │    Platform Schema    │ │    Identity Schema    │ │   Catalog Schema    │   │
│   │ (Tenants, Subscripts) │ │  (Users, Roles, Perm) │ │  (Books, Categories)│   │
│   └───────────────────────┘ └───────────────────────┘ └─────────────────────┘   │
│   ┌───────────────────────┐ ┌───────────────────────┐ ┌─────────────────────┐   │
│   │  Circulation Schema   │ │    Members Schema     │ │  Inventory Schema   │   │
│   │ (Loans, Holds, Fines) │ │  (Members, PatronCat) │ │  (Copies, Barcodes) │   │
│   └───────────────────────┘ └───────────────────────┘ └─────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────────────┘
```

---

## 3. Multi-Tenancy Invariants

1. **Zero Unauthenticated Leakage**: A request without a resolved tenant context is prohibited from seeing any tenant-partitioned record.
2. **Strict Immutability**: Once an entity is created under a tenant, its `TenantId` can NEVER be modified, transferred, or updated.
3. **No Cross-Tenant Foreign Keys**: A tenant entity cannot reference a record belonging to another tenant.
4. **Lifecycle Enforcement**: Inactive or suspended tenants are blocked at the middleware gateway with HTTP 403 Forbidden before reaching controllers or database connections.
5. **Worker Scope Parity**: Asynchronous jobs executing on background workers must run inside a synthetic tenant scope initialized through `ITenantScopeExecutor`.
