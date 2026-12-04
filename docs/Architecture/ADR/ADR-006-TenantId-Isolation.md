# ADR-006: TenantId-Based Isolation

- **Status**: Accepted
- **Requirements Affected**: NFR-006, BR-026.
- **Context**: Every tenant-owned table must guarantee that data cannot be accessed or manipulated by another tenant.
- **Problem**: Relying on manual developer-added `WHERE TenantId = ...` clauses is prone to human error and critical security vulnerabilities.
- **Decision**: Enforce automated **TenantId-based isolation** via EF Core Global Query Filters on all `BaseTenantEntity` classes and reject client-supplied TenantId inputs.
- **Alternatives Considered**: Manual Repository filtering; Row-Level Security (RLS) in SQL Server.
- **Consequences**:
  - *Positive*: Transparent, compiler-enforced query filtering; zero possibility of forgetting the tenant filter in standard LINQ queries.
  - *Risks*: `IgnoreQueryFilters()` must be strictly restricted to Super Admin background queries.
