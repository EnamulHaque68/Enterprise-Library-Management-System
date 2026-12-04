# Tenant Isolation Threat Model & Attack Surface Analysis

## 1. Threat Modeling Methodology

The threat model evaluates potential tenant isolation bypass vectors against the STRIDE methodology:
- **Spoofing**: Impersonating another tenant's identity or authorization claims.
- **Tampering**: Altering `TenantId` values in entities or database queries.
- **Repudiation**: Modifying records without establishing tenant-level audit trails.
- **Information Disclosure**: Accessing or exfiltrating data belonging to other tenants.
- **Denial of Service**: Monopolizing database resources or saturating connection pools across tenants.
- **Elevation of Privilege**: Bypassing tenant query filters to gain global administrative rights.

---

## 2. Threat Vector Matrix & Defenses

| Threat ID | Attack Vector | Potential Impact | Defensive Architecture | Verification Test |
|---|---|---|---|---|
| **T-01** | Header Spoofing via `X-Tenant-Id` | Attacker presents arbitrary tenant GUID | `JwtClaimTenantResolver` takes absolute precedence over headers for authenticated requests. Unauthenticated requests are rejected on protected endpoints. | `TenantResolutionAndContextTests.CompositeTenantResolver_PrioritizesResolversCorrectly` |
| **T-02** | Direct Object Reference (BOLA / IDOR) | Attacker requests `GET /api/books/{id}` where `{id}` belongs to Tenant B | EF Core Global Query Filter intercepts the SQL query; query returns 404 Not Found. | `TenantReadIsolationTests.TenantA_CannotRead_TenantB_Records` |
| **T-03** | Entity Creation Cross-Tenant Spoofing | Attacker sends `POST /api/categories` with body `{"tenantId": "tenant-b-id"}` | `LmsDbContext.SaveChangesAsync` detects explicit `TenantId != CurrentTenantId` and throws `CrossTenantAccessException`. | `TenantWriteIsolationTests.SaveChangesAsync_ShouldThrowCrossTenantAccessException_WhenSavingEntityWithDifferentTenantId` |
| **T-04** | Record Reassignment / Mutation | Attacker attempts to mutate `TenantId` on existing entity | `ChangeTracker` detects `tenantIdProp.IsModified == true` and throws `TenantIdImmutableException`. | `TenantWriteIsolationTests.SaveChangesAsync_ShouldThrowTenantIdImmutableException_WhenTenantIdIsModified` |
| **T-05** | Unauthorized Cross-Tenant Deletion | Attacker submits deletion for an entity belonging to Tenant B | `LmsDbContext.SaveChangesAsync` validates `entry.Entity.TenantId == CurrentTenantId` on deleted entities. Throws `CrossTenantAccessException`. | `TenantWriteIsolationTests.SaveChangesAsync_ShouldThrowCrossTenantAccessException_WhenDeletingRecordOfAnotherTenant` |
| **T-06** | Suspended Tenant Access | Users of a suspended institution attempt to access services | `TenantResolutionMiddleware` intercepts request and returns HTTP 403 Forbidden with RFC 7807 ProblemDetails before database query occurs. | `TenantResolutionAndContextTests.TenantResolutionMiddleware_BlocksSuspendedTenant_With403ProblemDetails` |
| **T-07** | Cache Poisoning / Bleeding | Tenant A accesses cached patron or book records of Tenant B | `ITenantCacheKeyGenerator` namespaces all cached keys with `tenant:{tenantId}:...`. Keys are strictly isolated. | `TenantScopeAndCacheTests.TenantCacheKeyGenerator_IsolatesKeys_AcrossDifferentTenants` |
| **T-08** | Background Worker Leakage | Worker processes tasks for multiple tenants sequentially without clearing ambient context | `TenantScopeExecutor` creates independent DI scopes per tenant invocation and disposes them upon completion. | `TenantScopeAndCacheTests.TenantScopeExecutor_ExecutesInTenantScope_AndSetsTenantContext` |
