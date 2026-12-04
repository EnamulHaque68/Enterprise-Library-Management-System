# Multi-Tenant Requirements & Conceptual Hierarchy

## 1. Multi-Tenant SaaS Model

The Enterprise Library Management System operates as a Multi-Tenant Software-as-a-Service (SaaS) platform. Multiple independent institutions (e.g., Dhaka University, St. Joseph High School, City Public Library) share the application infrastructure and database while maintaining strict logical isolation.

---

## 2. Conceptual Hierarchy

The system establishes a clean separation between the platform management layer, institutional tenancy, physical library facilities, and operational data:

```mermaid
graph TD
    Platform[Platform SaaS Root] -->|Provisions & Manages| Tenant[Tenant / Institution]
    Tenant -->|Contains| Users[Tenant Users & Staff]
    Tenant -->|Configures| Policies[Institutional Policies & Tiers]
    Tenant -->|Owns| Catalog[Bibliographic Book Catalog]
    Tenant -->|Manages| Members[Member Profiles]
    Tenant -->|Operates| Library[Library System]
    Library -->|Consists of| Branch1[Main Branch / Campus]
    Library -->|Consists of| Branch2[Faculty / Sub-Branch]
    Branch1 -->|Has Physical Locations| Locations1[Floors, Rooms, Shelves, Racks]
    Branch2 -->|Has Physical Locations| Locations2[Floors, Rooms, Shelves, Racks]
    Locations1 -->|Holds| Copies1[Book Copies - Physical Inventory]
    Locations2 -->|Holds| Copies2[Book Copies - Physical Inventory]
    Copies1 -->|Circulates Through| Loans[Active Loans & Transactions]
    Members -->|Borrows| Loans
```

### Clarification of Hierarchy Terms
- **Platform**: The global SaaS engine managed by Platform Super Admins.
- **Tenant**: The legal customer or institution subscriber (e.g. University, School District).
- **Library**: The organizational library entity belonging to the tenant.
- **Branch**: The physical campus or facility location (e.g., Central Library, Science Faculty Library, South Campus).
- **Location**: The physical coordinate within a branch (Floor 2 -> Room B -> Section 4 -> Shelf 12 -> Rack 3).

---

## 3. Multi-Tenant Lifecycle & Operations

### 3.1 Tenant Lifecycle
1. **Provisioning**: Platform Super Admin creates tenant record (`platform.Tenants`) specifying identifier, name, admin email, subscription tier, and custom domain/subdomain.
2. **Activation**: Verification of initial institutional admin credentials, provisioning of default roles and borrowing policies.
3. **Suspension**: Immediate lockout from API and web portal if subscription lapses or policy breach occurs; all background jobs for this tenant are paused.
4. **Reactivation**: Resumes normal operations upon Super Admin action.
5. **Offboarding / Archival**: Data export and controlled soft-deletion/archival.

### 3.2 Tenant-Scoped Subsystems
Every operational entity in the database implements `BaseTenantEntity` with a `TenantId` column:
- **Tenant-Scoped Users & Roles**: Roles are scoped to the tenant. A user belonging to Tenant A cannot authenticate against Tenant B.
- **Tenant-Scoped Catalog**: Each institution owns its bibliographic records, book categories, and physical copies.
- **Tenant-Scoped Members & Cards**: Member identifiers and library cards are unique within the tenant.
- **Tenant-Scoped Transactions**: Loans, reservations, fines, and payments are strictly tenant-isolated.
- **Tenant-Scoped Background Jobs**: Background workers run scheduled tasks (overdue fines, membership expiry) partitioned by tenant timezone.
- **Tenant-Scoped Storage & Assets**: Uploaded digital assets, book covers, and report exports are stored under tenant-segregated directory paths or S3 prefixes (`/tenants/{tenantId}/assets/...`).

---

## 4. Cross-Tenant Leakage Prevention

1. **Tenant Resolution**: Handled exclusively on the server side via `TenantResolutionMiddleware`. Client input parameters specifying `tenantId` in request bodies or query strings are ignored for authorization.
2. **EF Core Global Query Filters**: Every tenant-owned entity has an automated filter: `WHERE TenantId = @currentTenantId AND IsDeleted = 0`.
3. **Composite Index Enforcement**: All primary search indexes are clustered or prefixed with `TenantId` (e.g. `(TenantId, AccessionNumber)`, `(TenantId, ISBN13)`).
4. **Automated Cross-Tenant Security Tests**: Automated integration tests in `SecurityTests` verify that an authenticated request from Tenant A returns 404 or 403 when requesting any resource belonging to Tenant B.
