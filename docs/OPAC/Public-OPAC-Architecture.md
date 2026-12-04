# Public OPAC Architecture Guide
## Online Public Access Catalog | Enterprise Multi-Tenant Library Management System

---

## 1. Architectural Overview

The **Public OPAC (Online Public Access Catalog)** serves as the open-access public discovery engine for physical and bibliographic assets within the enterprise multi-tenant Library Management System. Designed according to Clean Architecture and CQRS principles, OPAC enables patrons, researchers, and visitors to search catalog collections and check branch-level copy availability without requiring system authentication.

```mermaid
flowchart TD
    subgraph ClientLayer ["Client Layer (Angular 21+ Standalone)"]
        PublicLayout["Public Layout Shell"]
        OpacHome["OPAC Home Discovery"]
        OpacSearch["OPAC Search & Facets"]
        OpacDetail["Book Detail & Shelf Availability"]
        OpacBrowse["Author & Publisher Browse"]
        OpacSeo["OpacSeoService (OpenGraph / JSON-LD)"]
    end

    subgraph ApiLayer ["API Host Layer (ASP.NET Core 9 Web API)"]
        PublicCatalogCtrl["PublicCatalogController [AllowAnonymous]"]
        TenantMiddleware["TenantResolutionMiddleware (Header / Subdomain)"]
    end

    subgraph ServiceLayer ["Service Layer (BuildingBlocks.Infrastructure)"]
        PublicOpacService["PublicOpacService : IPublicOpacService"]
        TenantContext["ITenantContext (TenantId, IsBypass)"]
    end

    subgraph DataLayer ["Data Infrastructure (Entity Framework Core 9)"]
        LmsDbContext["LmsDbContext (Global Query Filters)"]
        CatalogDb[("Catalog Schema: Books, Authors, Publishers")]
        InventoryDb[("Inventory Schema: BookCopies, Locations")]
        LibraryDb[("Library Schema: Libraries, Branches, Hours")]
    end

    PublicLayout --> OpacHome & OpacSearch & OpacDetail & OpacBrowse
    OpacHome & OpacSearch & OpacDetail & OpacBrowse --> OpacSeo
    PublicLayout --> PublicCatalogCtrl
    PublicCatalogCtrl --> TenantMiddleware
    TenantMiddleware --> PublicOpacService
    PublicOpacService --> TenantContext
    PublicOpacService --> LmsDbContext
    LmsDbContext --> CatalogDb & InventoryDb & LibraryDb
```

---

## 2. Component Design & Architectural Boundaries

### 2.1 Separation of Public Discovery and Authenticated Services
The Public OPAC is deliberately segregated from internal library administration and member dashboards:
1. **Zero Access Token Requirement**: Endpoints under `/api/v1/public/catalog` are marked with `[AllowAnonymous]`.
2. **Read-Only Operation**: OPAC provides strictly read-only catalog discovery; no mutation of inventory, member, or loan entities is permissible through public endpoints.
3. **Data Sanitization Boundary**: Internal staff notes, procurement prices, acquisition sources, member identity records, and circulation transaction histories are excluded from all public DTO models.

### 2.2 Multi-Tenant Catalog Scoping
Every public request is resolved to a tenant context via:
- HTTP Header: `X-Tenant-Id` or `X-Tenant-Code`
- Host/Subdomain: e.g., `alpha.library.enterprise.com`
- Default Fallback: Configured tenant or global catalog view

EF Core Global Query Filters automatically ensure that queries to `Books`, `BookCopies`, `Categories`, `Authors`, and `Branches` only return records belonging to the resolved `TenantId`.

---

## 3. Physical File References
- Public OPAC Contracts: [PublicOpacDtos.cs](file:///e:/IsBD/Job_work/LibraryManagementSystems/src/BuildingBlocks/BuildingBlocks.Contracts/Catalog/PublicOpacDtos.cs)
- Public Service Interface: [IPublicOpacService.cs](file:///e:/IsBD/Job_work/LibraryManagementSystems/src/BuildingBlocks/BuildingBlocks.Contracts/Catalog/IPublicOpacService.cs)
- Public Service Implementation: [PublicOpacService.cs](file:///e:/IsBD/Job_work/LibraryManagementSystems/src/BuildingBlocks/BuildingBlocks.Infrastructure/Catalog/PublicOpacService.cs)
- Public Controller: [PublicCatalogController.cs](file:///e:/IsBD/Job_work/LibraryManagementSystems/src/Host/LMS.Api/Controllers/PublicCatalogController.cs)
- Angular Public Routes: [public-opac.routes.ts](file:///e:/IsBD/Job_work/LibraryManagementSystems/src/app/features/public-opac/public-opac.routes.ts)
- Angular Public Service: [public-opac.service.ts](file:///e:/IsBD/Job_work/LibraryManagementSystems/src/app/core/services/public-opac.service.ts)
- Angular SEO Service: [opac-seo.service.ts](file:///e:/IsBD/Job_work/LibraryManagementSystems/src/app/core/services/opac-seo.service.ts)
