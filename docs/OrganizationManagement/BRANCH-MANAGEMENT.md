# Branch Management Guide
## Enterprise Multi-Tenant Library Management System (Module M03)

---

## 1. Overview & Purpose

A **Branch** is the operational unit where physical collection items reside, circulation services occur (checkouts, returns, reserves), and staff workstations operate.

Every branch:
- Belongs to a parent **Library**
- Inherits the Library's parent **Institution** (denormalized on `Branch.InstitutionId` for fast index scans)
- Owns one or more **OperatingHour** entries (weekly calendar schedule)
- Owns zero or more **Location** entries (shelf sections, stacks, floors)

---

## 2. Domain Model Specifications

```csharp
public class Branch : AuditableEntity, IMultiTenant, ISoftDeletable
{
    public Guid TenantId { get; set; }
    public Guid LibraryId { get; set; }        // Parent Library FK
    public Guid InstitutionId { get; set; }    // Denormalized Parent Institution FK
    public string Name { get; set; }          // Max 200 chars
    public string Code { get; set; }          // Max 50 chars, unique per library
    public string? Address { get; set; }       // Physical street address
    public string? City { get; set; }
    public string? StateOrProvince { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public bool IsMainBranch { get; set; }     // Designates primary campus branch
    public EntityStatus Status { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public Library Library { get; set; }
    public Institution Institution { get; set; }
    public ICollection<OperatingHour> OperatingHours { get; set; }
    public ICollection<Location> Locations { get; set; }
}
```

---

## 3. Business Rules & Main Branch Invariant

### 3.1 Single Main Branch per Library
A library must have exactly **one main branch**:
- When a branch is created with `IsMainBranch = true`, any existing main branch under that library is automatically set to `IsMainBranch = false`.
- If the first branch is added to a library and `IsMainBranch` was omitted, the service automatically flags it as the main branch.
- When an existing branch is updated to `IsMainBranch = true`, sibling branches are demoted atomically within the same database transaction.

### 3.2 Operating Hours Management
Branches support day-of-week operating hours:
- Day of week (0 = Sunday to 6 = Saturday).
- `OpenTime` and `CloseTime` represented as `TimeSpan`.
- `IsClosed` boolean flag for weekly closures (e.g., closed on Sundays).
- `Is24Hours` flag for 24-hour study libraries.

---

## 4. API Endpoints Reference

| Method | Endpoint | Permission | Description |
|---|---|---|---|
| `GET` | `/api/v1/branches` | `Branches.View` | Paginated branches list with library and institution filters |
| `GET` | `/api/v1/branches/{id}` | `Branches.View` | Retrieve branch with operating hours & locations |
| `POST` | `/api/v1/branches` | `Branches.Create` | Create a branch under a library |
| `PUT` | `/api/v1/branches/{id}` | `Branches.Update` | Update branch metadata and contact info |
| `DELETE` | `/api/v1/branches/{id}` | `Branches.Delete` | Soft-delete a branch |
| `PATCH` | `/api/v1/branches/{id}/status` | `Branches.Update` | Change status (`Active`, `Inactive`, `Suspended`) |
| `PUT` | `/api/v1/branches/{id}/operating-hours` | `Branches.ManageHours` | Replace weekly operating hours |

---

## 5. Sample Operating Hours Update

```http
PUT /api/v1/branches/c3d4e5f6-2222-2222-2222-222222222222/operating-hours HTTP/1.1
Host: api.lms.enterprise.com
Authorization: Bearer <JWT>
X-Tenant-Id: 11111111-1111-1111-1111-111111111111
Content-Type: application/json

{
  "operatingHours": [
    { "dayOfWeek": 1, "openTime": "08:00:00", "closeTime": "22:00:00", "isClosed": false, "specialNotes": "Regular hours" },
    { "dayOfWeek": 2, "openTime": "08:00:00", "closeTime": "22:00:00", "isClosed": false },
    { "dayOfWeek": 3, "openTime": "08:00:00", "closeTime": "22:00:00", "isClosed": false },
    { "dayOfWeek": 4, "openTime": "08:00:00", "closeTime": "22:00:00", "isClosed": false },
    { "dayOfWeek": 5, "openTime": "08:00:00", "closeTime": "20:00:00", "isClosed": false },
    { "dayOfWeek": 6, "openTime": "10:00:00", "closeTime": "18:00:00", "isClosed": false },
    { "dayOfWeek": 0, "isClosed": true, "specialNotes": "Closed on Sundays" }
  ]
}
```
