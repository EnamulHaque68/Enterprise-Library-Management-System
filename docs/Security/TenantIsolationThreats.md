# Cross-Tenant Isolation Threats & Hardening

## 1. Attack Vectors Targeting Multi-Tenant SaaS

In a shared database multi-tenant architecture, specific threat vectors target tenant boundaries:

### 1.1 Insecure Direct Object References (IDOR)
- **Vector**: User under Tenant A replaces `bookCopyId` in a circulation URL with a GUID belonging to Tenant B: `POST /api/v1/circulation/issue` with `{ copyId: "guid-of-tenant-b" }`.
- **Mitigation**: The EF Core Global Query Filter appends `WHERE TenantId = @currentTenantId`. The query for Tenant B's copy returns `null`, causing the command handler to return HTTP 404 Not Found. Cross-tenant mutation is physically impossible.

### 1.2 Tenant-Confused Background Worker Tasks
- **Vector**: A background job (e.g. daily overdue fine calculation) processes active loans without scoping to a specific tenant context, mixing patron notifications across institutions.
- **Mitigation**: The background worker (`LMS.Worker`) explicitly fetches active tenant IDs and processes each tenant inside an independent `IServiceScope` with an explicitly initialized `ITenantContext`.

### 1.3 Shared Redis Cache Key Collision
- **Vector**: Tenant A queries a category list; Tenant B receives Tenant A's cached category list due to unpartitioned cache keys.
- **Mitigation**: Every Redis key is programmatically prefixed with `lms:{tenantId}:...`. Direct unpartitioned keys are strictly prohibited.
