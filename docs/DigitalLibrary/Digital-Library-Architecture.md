# Digital Library Architecture (Module M16)
## Enterprise Multi-Tenant Library Management System

---

## 1. Executive Summary & Architectural Overview

The Digital Library module introduces full digital asset lifecycle management alongside physical book circulation within the Enterprise Multi-Tenant Library Management System (LMS). It enables academic, public, and institutional libraries to catalog, store, protect, stream, and selectively distribute e-books, research documents, multimedia assets, and electronic manuscripts.

```mermaid
flowchart TD
    subgraph ClientLayer["Client Layer"]
        StaffUI["Staff Web App (Digital Dashboard)"]
        MemberUI["Member Self-Service Portal (E-Library)"]
        PublicOPAC["Public OPAC (Open Resources)"]
    end

    subgraph ApiGateway["API Gateway & Controllers"]
        DigController["DigitalResourcesController\n(/api/v1/digital-resources)"]
    end

    subgraph SecurityLayer["Security & Access Enforcement"]
        TenantFilter["Tenant Isolation Filter (TenantContext)"]
        AuthZ["RBAC & Policy Evaluator (Public/Auth/Member/Restricted)"]
        AntiIDOR["Anti-IDOR Ownership Verification"]
    end

    subgraph ServiceLayer["Service & Business Logic Layer"]
        DigService["IDigitalLibraryService (DigitalLibraryService)"]
        AuditLogger["Digital Access Audit Logger"]
    end

    subgraph StorageLayer["Private Storage Subsystem"]
        FileStorage["IFileStorageService (LocalFileStorageService)"]
        SafeDisk[("Tenant-Isolated Local Storage\nApp_Data/Storage/{TenantId}/digital/")]
    end

    subgraph DatabaseLayer["Relational Persistence Layer"]
        SqlDb[("SQL Server: digital.DigitalResources & digital.DigitalAccessLogs")]
    end

    StaffUI --> DigController
    MemberUI --> DigController
    PublicOPAC --> DigController

    DigController --> TenantFilter
    TenantFilter --> AuthZ
    AuthZ --> AntiIDOR
    AntiIDOR --> DigService

    DigService --> FileStorage
    DigService --> AuditLogger
    DigService --> SqlDb
    AuditLogger --> SqlDb
    FileStorage --> SafeDisk
```

---

## 2. Key Architecture Principles

1. **Strict Multi-Tenant Isolation**:
   - Database tables `digital.DigitalResources` and `digital.DigitalAccessLogs` enforce tenant partitioning via EF Core global query filters.
   - Filesystem storage separates assets into tenant-dedicated subdirectories (`App_Data/Storage/{tenantId}/digital/`).
   - Cross-tenant queries, ID lookups, views, and downloads are strictly blocked and return `404 Not Found`.

2. **Storage Decoupling via Storage Abstraction**:
   - `IFileStorageService` defines a clean interface for saving, reading, deleting, and verifying files.
   - Files are stored outside the public web root (`wwwroot`) to prevent unauthorized static file execution or unauthenticated URL guessing.
   - Storage keys use cryptographically random GUID prefixes and sanitized original names (`{tenantId}/digital/{guid}_{sanitizedName}`).

3. **Multi-Tier Access Policies**:
   - `Public`: Freely readable without authentication on public OPAC and portal.
   - `Authenticated`: Requires valid JWT user authentication claim.
   - `MemberOnly`: Requires active library member status.
   - `Restricted`: Requires specific membership tiers or staff administrative privileges.

4. **Zero-Trust File Upload Validation**:
   - Whitelist-only file extension enforcement (`.pdf`, `.epub`, `.docx`, `.txt`, `.mp3`, `.mp4`, `.jpg`, `.jpeg`, `.png`).
   - Magic number/file signature validation before writing to disk.
   - Maximum file size enforcement (50 MB).
   - SHA256 checksum computation on ingest for integrity verification and deduplication.

5. **Integrated Streaming & Auditing**:
   - Inline content streaming with HTTP range request support (`enableRangeProcessing: true`).
   - Every view, stream, download, and permission denial is logged to `digital.DigitalAccessLogs` with IP address, user agent, action, outcome, and timestamp.
