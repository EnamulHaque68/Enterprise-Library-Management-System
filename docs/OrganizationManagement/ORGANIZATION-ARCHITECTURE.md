# Organization Architecture Blueprint
## Enterprise Multi-Tenant Library Management System (Module M03)

---

## 1. Executive Architecture Summary

Module M03 establishes the organizational core of the Enterprise Multi-Tenant Library Management System (LMS). Every operational entity within the system—catalog items, member records, circulation transactions, staff assignments, and acquisition orders—anchors directly or indirectly into this four-tier hierarchical foundation:

```
[ Platform SaaS Tenant ]
         │ (1:N)
         ▼
  [ Institution ] (University, School District, Municipal Library System, Corporate Org)
         │ (1:N)
         ▼
    [ Library ] (Central Library, Law Library, Science Library, Community Branch Hub)
         │ (1:N)
         ▼
     [ Branch ] (Main Campus Branch, North Annex, Mobile Library / Bookmobile)
         │ (1:N)
         ├── [ OperatingHour ] (Weekly operating schedule & exceptions)
         └── [ Location ] (Shelving zones, stacks, floors, reading rooms)
```

---

## 2. Structural Hierarchy & Invariants

### 2.1 Four-Tier Tenant Model
1. **Tenant (`tenant.Tenants`)**: Top-level SaaS billing and isolation partition. All institutions, libraries, and branches belong to exactly one Tenant via `TenantId`.
2. **Institution (`library.Institutions`)**: Academic institution, district, municipality, or corporate enterprise that owns one or more library systems.
3. **Library (`library.Libraries`)**: Distinct library entity or college library system within an institution (e.g., Central Library, Law Library, Medical Library).
4. **Branch (`library.Branches`)**: Physical or virtual service location where physical materials circulate, patrons visit, and staff operate.
5. **Operational Sub-Entities**:
   - **OperatingHour (`library.OperatingHours`)**: Day-of-week hours, open/close times, and 24/7 or holiday flags.
   - **Location (`library.Locations`)**: Fine-grained shelf, floor, stack, or room locations within a branch.

### 2.2 Core Architectural Invariants
1. **Tenant Confinement**: An institution, library, or branch cannot cross tenant boundaries under any circumstance. Cross-tenant FK relationships are forbidden by database constraints and software validation.
2. **Strict Parental Integrity**: A branch must belong to a library that belongs to the branch's institution (`Branch.InstitutionId == Branch.Library.InstitutionId`).
3. **Denormalized Hierarchy**: `Branch` maintains a direct FK to `InstitutionId` alongside `LibraryId`. This guarantees $O(1)$ tenant and institution scope validation without recursive ancestor traversal.
4. **Referential Deletion Protection**: Relational `ON DELETE RESTRICT` constraints prevent accidental cascade loss of libraries when an institution is deleted, or branches when a library is deleted.
5. **Single Main Branch Rule**: Each library must possess exactly one designated main branch (`IsMainBranch = true`). When another branch is marked main, the previous main branch is automatically demoted.

---

## 3. Layered Design & Clean Architecture Mapping

```
┌────────────────────────────────────────────────────────┐
│                      LMS.Api                           │
│  InstitutionsController, LibrariesController,          │
│  BranchesController, OrganizationController            │
└──────────────────────────┬─────────────────────────────┘
                           │ DTOs & Validation
┌──────────────────────────▼─────────────────────────────┐
│             BuildingBlocks.Contracts                  │
│  IInstitutionService, ILibraryService,                 │
│  IBranchService, IOrganizationHierarchyService         │
└──────────────────────────┬─────────────────────────────┘
                           │ Domain Logic & Rules
┌──────────────────────────▼─────────────────────────────┐
│               BuildingBlocks.Domain                    │
│  Institution, Library, Branch, OperatingHour, Location │
└──────────────────────────┬─────────────────────────────┘
                           │ Persistence & Multi-Tenancy
┌──────────────────────────▼─────────────────────────────┐
│           BuildingBlocks.Infrastructure                │
│  LmsDbContext, LibraryConfigurations, EF Core Mappings │
└────────────────────────────────────────────────────────┘
```

---

## 4. Multi-Tenant Scoping & Security Boundaries

All queries within `IInstitutionService`, `ILibraryService`, and `IBranchService` apply tenant isolation through EF Core Global Query Filters (`e.TenantId == _tenantContext.TenantId`) reinforced by explicit service-level checks:
- System administrators (SuperAdmin) can query cross-tenant trees when explicit TenantId is supplied.
- Institution Admins, Librarians, and Patrons are strictly sandboxed within their authenticated tenant context.
- Cross-tenant requests produce an immediate `Error.Forbidden("Security.CrossTenantAccess", "Access to resource in another tenant is denied.")`.
