# Organizational Hierarchy Guide
## Enterprise Multi-Tenant Library Management System (Module M03)

---

## 1. Overview & Tree Structure

Enterprise library systems require multi-level visibility into their operational hierarchy. The **Hierarchy Service** (`IOrganizationHierarchyService`) constructs and serves unified hierarchical tree projections representing the entire organization structure down to physical branches.

```mermaid
graph TD
    Tenant["SaaS Tenant (UUID)"]
    InstA["Institution: Metropolitan State University"]
    InstB["Institution: Metro Community College"]
    
    Lib1["Library: Central Campus Library"]
    Lib2["Library: Law School Library"]
    Lib3["Library: Downtown Center Library"]
    
    Br1["Branch: Main Tower (IsMainBranch=true)"]
    Br2["Branch: Science Annex"]
    Br3["Branch: Law Reading Room (IsMainBranch=true)"]
    Br4["Branch: Downtown Learning Hub (IsMainBranch=true)"]

    Tenant --> InstA
    Tenant --> InstB
    InstA --> Lib1
    InstA --> Lib2
    InstB --> Lib3
    Lib1 --> Br1
    Lib1 --> Br2
    Lib2 --> Br3
    Lib3 --> Br4
```

---

## 2. Hierarchy DTO Schema

```csharp
public class OrganizationHierarchyDto
{
    public Guid TenantId { get; set; }
    public string TenantName { get; set; }
    public int TotalInstitutions { get; set; }
    public int TotalLibraries { get; set; }
    public int TotalBranches { get; set; }
    public List<InstitutionHierarchyNodeDto> Institutions { get; set; }
}

public class InstitutionHierarchyNodeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public string Status { get; set; }
    public bool IsActive { get; set; }
    public List<LibraryHierarchyNodeDto> Libraries { get; set; }
}

public class LibraryHierarchyNodeDto
{
    public Guid Id { get; set; }
    public Guid InstitutionId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public string? Type { get; set; }
    public string Status { get; set; }
    public bool IsActive { get; set; }
    public List<BranchHierarchyNodeDto> Branches { get; set; }
}

public class BranchHierarchyNodeDto
{
    public Guid Id { get; set; }
    public Guid LibraryId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public bool IsMainBranch { get; set; }
    public string Status { get; set; }
    public bool IsActive { get; set; }
}
```

---

## 3. High-Performance Single-Query Assembly

Rather than performing recursive N+1 database queries, `OrganizationHierarchyService` fetches the entire active organization hierarchy via an eager-loaded LINQ query projected with `AsNoTracking()`:

```csharp
var institutions = await _dbContext.Institutions
    .AsNoTracking()
    .Include(i => i.Libraries)
        .ThenInclude(l => l.Branches)
    .OrderBy(i => i.Name)
    .ToListAsync(cancellationToken);
```

### Performance Characteristics:
- **Query Complexity**: Exactly 1 database query via SQL Server JOINs / split queries.
- **Tenant Isolation**: Protected by EF Core Global Query Filter on `TenantId`.
- **Soft-Delete Filtering**: All soft-deleted nodes (`IsDeleted == true`) are filtered out automatically.

---

## 4. API Endpoint

```http
GET /api/v1/organization/hierarchy HTTP/1.1
Host: api.lms.enterprise.com
Authorization: Bearer <JWT>
X-Tenant-Id: 11111111-1111-1111-1111-111111111111
```

Response (`200 OK`):
```json
{
  "tenantId": "11111111-1111-1111-1111-111111111111",
  "tenantName": "Metropolitan State University System",
  "totalInstitutions": 1,
  "totalLibraries": 2,
  "totalBranches": 3,
  "institutions": [
    {
      "id": "e4f3a2b1-0000-0000-0000-000000000001",
      "name": "Metropolitan State University",
      "code": "MSU-MAIN",
      "status": "Active",
      "isActive": true,
      "libraries": [
        {
          "id": "a1b2c3d4-1111-1111-1111-111111111111",
          "institutionId": "e4f3a2b1-0000-0000-0000-000000000001",
          "name": "Central Campus Library",
          "code": "CCL",
          "type": "Academic",
          "status": "Active",
          "isActive": true,
          "branches": [
            {
              "id": "b1c2d3e4-0001-0000-0000-000000000001",
              "libraryId": "a1b2c3d4-1111-1111-1111-111111111111",
              "name": "Main Library Tower",
              "code": "MLT",
              "isMainBranch": true,
              "status": "Active",
              "isActive": true
            }
          ]
        }
      ]
    }
  ]
}
```
