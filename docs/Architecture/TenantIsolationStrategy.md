# Tenant and Branch Isolation Strategy

## 1. Isolation Strategy & Threat Model

The platform enforces a **Defense-in-Depth Isolation Framework** to eliminate the risk of cross-tenant data contamination or unauthorized cross-branch transactions.

---

## 2. Server-Side Tenant Resolution Pipeline

The tenant context is resolved strictly server-side before execution reaches application logic:

```
[ Incoming HTTP Request ]
            │
            ▼
[ Step 1: Host / Header Extraction ]
   ├── A. Subdomain inspection (e.g., "oxford.lms.domain.com" -> "oxford")
   ├── B. Custom domain header inspection ("X-Tenant-Domain")
   └── C. Authenticated JWT token inspection (Claim: "tenant_id")
            │
            ▼
[ Step 2: Tenant Validation in Redis Cache ]
   ├── Query cached tenant metadata (Status: Active, ExpirationDate, Timezone)
   ├── If missing in cache: Query platform.Tenants table and populate Redis (1-hour TTL)
   └── If Status == Suspended or Expired: Short-circuit request -> HTTP 403 Forbidden
            │
            ▼
[ Step 3: Populate Scoped ITenantContext ]
   └── Injects ITenantContext into ASP.NET Core Dependency Injection container
            │
            ▼
[ Step 4: EF Core Global Query Filter Enforcement ]
   └── Appends: WHERE TenantId = @currentTenantId AND IsDeleted = 0
```

### Critical Security Rule:
**Never Trust Client-Submitted TenantId**: Under no circumstance is a client allowed to provide `tenantId` in the request body, query string, or headers as an authoritative identifier. The server derives `TenantId` exclusively from the validated host or cryptographically signed JWT bearer token.

---

## 3. Seven-Stage Operation Verification Pipeline

Every protected operational mutation (e.g., book issue, return, fine adjustment, copy status change) must pass all seven stages:

1. **Authentication**: Verify JWT token signature, expiration, and issuer.
2. **Tenant Resolution**: Resolve tenant context from validated token/host.
3. **Tenant Membership**: Confirm authenticated user belongs to the active tenant.
4. **Permission Evaluation**: Validate user role possesses the required permission (e.g. `Circulation.Issue`).
5. **Branch Scope Clearance**: If the user is a branch-restricted staff member, verify the target copy/member belongs to their authorized branch.
6. **Resource Ownership**: Verify the target entity's `TenantId` matches `CurrentTenantId`.
7. **Transactional Execution**: Execute command within an isolated atomic transaction.

---

## 4. Branch-Level Data Access Scoping

Large multi-branch institutions (e.g. university systems with Central, Medical, and Engineering branches) require branch scoping:
- **Staff User Assignments**: Staff accounts are associated with one or more branches (`identity.UserBranchAssignments`).
- **Restricted Circulation Desk**: A librarian at North Branch cannot issue or return copies assigned to South Branch unless granted a multi-branch roaming permission (`Circulation.MultiBranchOverride`).
- **Inter-Branch In-Transit Status**: Moving a copy from Branch A to Branch B requires an explicit `Transfer` command setting status to `InTransit` until checked in by the receiving branch.
