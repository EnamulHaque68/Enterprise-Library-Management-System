# Library Management Guide
## Enterprise Multi-Tenant Library Management System (Module M03)

---

## 1. Overview & Purpose

A **Library** represents a distinct library organization or academic library entity situated under an Institution. Examples include:
- University Central Library
- Faculty of Law Library
- Health Sciences & Medical Library
- High School Campus Library
- Downtown Municipal Public Library

Libraries act as the administrative umbrella for one or more physical **Branches**.

---

## 2. Domain Model Specifications

```csharp
public class Library : AuditableEntity, IMultiTenant, ISoftDeletable
{
    public Guid TenantId { get; set; }
    public Guid InstitutionId { get; set; }    // Parent Institution FK
    public string Name { get; set; }          // Max 200 chars, required
    public string Code { get; set; }          // Max 50 chars, unique per institution
    public string? Type { get; set; }          // Academic, Public, Special, School, Corporate
    public string? Description { get; set; }   // Max 1000 chars
    public string? Address { get; set; }       // Max 500 chars
    public string? Email { get; set; }         // Max 256 chars, valid email
    public string? PhoneNumber { get; set; }   // Max 50 chars
    public EntityStatus Status { get; set; }   // Active, Inactive, Suspended
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public Institution Institution { get; set; }
    public ICollection<Branch> Branches { get; set; }
}
```

---

## 3. Business Rules & Integrity Constraints

1. **Parent Verification**: When creating or moving a library, the specified `InstitutionId` must exist in the database and belong to the active `TenantId`.
2. **Code Scope Uniqueness**: The `Code` field must be unique within its parent `InstitutionId`.
3. **Deletion Guard**: A library **cannot be deleted** if it has active child branches (`library.Branches.Any(b => !b.IsDeleted)`). The API returns `Error.Conflict("Library.HasBranches", "Cannot delete library with existing branches.")`.
4. **Relational Restrict**: The database schema enforces `ON DELETE RESTRICT` on `FK_Libraries_Institutions` to prevent orphaned branches.
5. **Cascade Filtering**: When an institution is queried, soft-deleted libraries are automatically excluded via EF Core query filters.

---

## 4. API Endpoints Reference

| Method | Endpoint | Permission | Description |
|---|---|---|---|
| `GET` | `/api/v1/libraries` | `Libraries.View` | Paginated list of libraries with institution filters |
| `GET` | `/api/v1/libraries/{id}` | `Libraries.View` | Retrieve single library details with branch count |
| `POST` | `/api/v1/libraries` | `Libraries.Create` | Create a new library under an institution |
| `PUT` | `/api/v1/libraries/{id}` | `Libraries.Update` | Update library metadata and contact details |
| `DELETE` | `/api/v1/libraries/{id}` | `Libraries.Delete` | Soft-delete library (child branch guard enforced) |
| `PATCH` | `/api/v1/libraries/{id}/status` | `Libraries.Update` | Change status (`Active`, `Inactive`, `Suspended`) |
| `GET` | `/api/v1/libraries/{id}/branches` | `Branches.View` | List all branches under this library |

---

## 5. Sample Request & Response

```http
POST /api/v1/libraries HTTP/1.1
Host: api.lms.enterprise.com
Authorization: Bearer <JWT>
X-Tenant-Id: 11111111-1111-1111-1111-111111111111
Content-Type: application/json

{
  "institutionId": "e4f3a2b1-0000-0000-0000-000000000001",
  "name": "Health Sciences Library",
  "code": "HSL-MAIN",
  "type": "Academic Medical",
  "description": "Specialized library serving medical, dental, and nursing faculties.",
  "address": "450 Medical Arts Parkway, Building C",
  "email": "medlib@metrostate.edu",
  "phoneNumber": "+1-212-555-0244"
}
```

Response (`201 Created`):
```json
{
  "id": "a1b2c3d4-1111-1111-1111-111111111111",
  "tenantId": "11111111-1111-1111-1111-111111111111",
  "institutionId": "e4f3a2b1-0000-0000-0000-000000000001",
  "institutionName": "Metropolitan State University",
  "name": "Health Sciences Library",
  "code": "HSL-MAIN",
  "type": "Academic Medical",
  "status": "Active",
  "isActive": true,
  "branchCount": 0,
  "createdAtUtc": "2026-11-26T10:05:00Z"
}
```
