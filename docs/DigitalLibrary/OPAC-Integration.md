# Public OPAC Digital Resource Integration
## Enterprise Multi-Tenant Library Management System

---

## 1. Open Access & Catalog Discovery

The Public OPAC allows prospective students, researchers, and public patrons to discover institutional open-access materials without authentication.

### Endpoint: `GET /api/v1/digital-resources/public`

```mermaid
sequenceDiagram
    actor PublicUser as Anonymous Public Visitor
    participant OpacUI as Public OPAC UI
    participant Api as DigitalResourcesController
    participant Service as DigitalLibraryService
    participant Db as SQL Server

    PublicUser->>OpacUI: Browse Public E-Resources
    OpacUI->>Api: GET /api/v1/digital-resources/public?searchTerm=Physics
    Api->>Service: GetPublicResourcesAsync(filter)
    Service->>Db: Query WHERE Status = 'Published' AND AccessPolicy = 'Public' AND (Expiry == null OR Expiry > Now)
    Db-->>Service: PagedList of DigitalResourceDto
    Service-->>Api: Result.Success(PagedList)
    Api-->>OpacUI: 200 OK (Public Items)
    OpacUI-->>PublicUser: Render Resource Cards with "Read Online" & "Download"
```

---

## 2. Strict Filter Criteria for Public Catalog

The query engine strictly enforces three mandatory constraints on public queries:
1. `Status == "Published"` (Draft and Archived items are never displayed).
2. `AccessPolicy == "Public"` (Member-only and restricted materials are hidden).
3. `AccessExpiryDateUtc == null || AccessExpiryDateUtc > DateTime.UtcNow` (Expired licenses are automatically suppressed).
