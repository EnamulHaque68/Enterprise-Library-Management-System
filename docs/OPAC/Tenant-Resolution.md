# Tenant Resolution Guide for Public OPAC
## Multi-Tenant Context Resolution & Isolation in Public Endpoints

---

## 1. Resolution Mechanics for Public Visitors

In a multi-tenant SaaS library platform, catalog items belong strictly to individual subscriber institutions (universities, colleges, municipal library systems). Even without user authentication, public visitors must be routed to the correct catalog database scope.

```mermaid
sequenceDiagram
    autonumber
    actor Visitor as Public Visitor / Browser
    participant Gateway as Reverse Proxy / Gateway
    participant Middleware as TenantResolutionMiddleware
    participant Resolver as Composite Tenant Resolvers
    participant DbContext as LmsDbContext (EF Core)
    participant Db as SQL Server

    Visitor->>Gateway: GET /api/v1/public/catalog/home<br/>(Header: X-Tenant-Id or Subdomain)
    Gateway->>Middleware: Forward Request
    Middleware->>Resolver: ResolveTenantAsync(HttpContext)
    alt Header Resolution
        Resolver->>Resolver: HeaderTenantResolver reads "X-Tenant-Id"
    else Host / Subdomain Resolution
        Resolver->>Resolver: HostTenantResolver reads "alpha.library.com"
    end
    Resolver-->>Middleware: TenantContext(TenantId, Code, Name)
    Middleware->>DbContext: Initialize Scoped LmsDbContext
    DbContext->>Db: SELECT Books WHERE TenantId = @CurrentTenantId AND IsDeleted = 0
    Db-->>DbContext: Tenant-Specific Published Catalog Data
    DbContext-->>Visitor: PublicCatalogHomeDto
```

---

## 2. Resolver Priority Hierarchy

Tenant resolution for public OPAC requests executes through the registered `ICompositeTenantResolver`:

1. **Header Resolution (`HeaderTenantResolver`)**:
   Reads `X-Tenant-Id` (GUID) or `X-Tenant-Code` (e.g., `METRO_LIB`). Angular's `tenantHeaderInterceptor` automatically attaches the configured tenant header for API requests.
2. **Subdomain / Host Resolution (`HostTenantResolver`)**:
   Extracts subdomain from incoming host (e.g., `metro.lms.domain.org` → resolves tenant code `metro`).
3. **Query Parameter Resolution (`QueryTenantResolver`)**:
   Fallback for direct catalog linking: `?tenant=metro`.
4. **Default Tenant Fallback**:
   When configured, routes unmapped requests to the default institutional tenant.

---

## 3. Cross-Tenant Protection & Query Filters

EF Core Global Query Filters enforce tenant isolation at the database engine level:
```csharp
modelBuilder.Entity<TEntity>().HasQueryFilter(e => 
    !e.IsDeleted && (IsBypassActive || (CurrentTenantId != null && e.TenantId == CurrentTenantId)));
```

### Security Guarantees:
- **Zero Cross-Tenant Leakage**: Catalog searches performed under Tenant A never return books, authors, or branches belonging to Tenant B.
- **Direct ID Access Prevention**: If a visitor attempts to load `GET /api/v1/public/catalog/books/{tenantB_bookId}` while on Tenant A's portal, EF Core query filters evaluate to false, returning `404 Not Found`.
- **Verified by Security Tests**: Validated in [PublicCatalogMultiTenancySecurityTests.cs](file:///e:/IsBD/Job_work/LibraryManagementSystems/tests/LMS.UnitTests/Catalog/PublicCatalogMultiTenancySecurityTests.cs).
