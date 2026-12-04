# Organization Search & Filtering Guide
## Enterprise Multi-Tenant Library Management System (Module M03)

---

## 1. Pagination Pattern

All list endpoints implement the standardized `PagedList<T>` contract:
- Request Parameters:
  - `PageNumber`: 1-based index (default: 1, minimum: 1).
  - `PageSize`: Elements per page (default: 20, maximum: 100).
- Response Metadata:
  - `Items`: List of projected DTOs.
  - `TotalCount`: Total matching records.
  - `PageNumber`: Current page.
  - `PageSize`: Elements per page.
  - `TotalPages`: `ceil(TotalCount / PageSize)`.
  - `HasPreviousPage`: `PageNumber > 1`.
  - `HasNextPage`: `PageNumber < TotalPages`.

---

## 2. Filtering & Search Matrix

### 2.1 Institution Filters
```csharp
var query = _dbContext.Institutions.AsNoTracking().Where(i => !i.IsDeleted);

if (!string.IsNullOrWhiteSpace(request.Search))
{
    var search = request.Search.Trim().ToLower();
    query = query.Where(i =>
        i.Name.ToLower().Contains(search) ||
        i.Code.ToLower().Contains(search) ||
        (i.ContactEmail != null && i.ContactEmail.ToLower().Contains(search)) ||
        (i.City != null && i.City.ToLower().Contains(search)));
}

if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<EntityStatus>(request.Status, true, out var status))
{
    query = query.Where(i => i.Status == status);
}
```

### 2.2 Library Filters
- `Search`: Matches `Name`, `Code`, `Address`, `Email`.
- `InstitutionId`: Restricts results to a single parent institution.
- `Type`: Filters by library classification (`Academic`, `Public`, `Special`, etc.).
- `Status`: Filters by `Active`, `Inactive`, or `Suspended`.

### 2.3 Branch Filters
- `Search`: Matches `Name`, `Code`, `City`, `StateOrProvince`.
- `LibraryId`: Scopes to a specific library.
- `InstitutionId`: Scopes to all branches across an entire institution.
- `IsMainBranch`: Boolean flag to retrieve only primary branches.
- `Status`: Filters by entity status.
