# ADR-005: Multi-Tenant Shared Database and Shared Schema

- **Status**: Accepted
- **Requirements Affected**: NFR-003, NFR-006, BR-026.
- **Context**: The LMS SaaS platform must host hundreds of institutions cost-effectively without requiring hundreds of isolated database instances or schemas.
- **Problem**: Database-per-tenant or schema-per-tenant models incur massive migration maintenance overhead and high hosting costs for small libraries.
- **Decision**: Adopt **Shared Database + Shared Schema with TenantId Partitioning**.
- **Alternatives Considered**: Database-per-Tenant; Schema-per-Tenant.
- **Consequences**:
  - *Positive*: Lowest cost-to-serve; single schema migration pipeline across all tenants; simplified platform-level backup and health monitoring.
  - *Risks*: Potential cross-tenant data leakage if query filters are missed. Mitigated by automated EF Core Global Query Filters and security test suites.
