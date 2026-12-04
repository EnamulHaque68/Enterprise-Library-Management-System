# Institution Management Guide
## Enterprise Multi-Tenant Library Management System (Module M03)

---

## 1. Overview & Purpose

An **Institution** is the highest organizational entity within a tenant in the Library Management System. It represents an enterprise customer such as a University, School District, Municipal Library Network, or Corporate Entity.

All physical libraries, branches, staff members, and students/patrons are cataloged under an Institution.

---

## 2. Domain Model Specifications

```csharp
public class Institution : AuditableEntity, IMultiTenant, ISoftDeletable
{
    public Guid TenantId { get; set; }
    public string Name { get; set; }          // Max 200 chars, required
    public string Code { get; set; }          // Max 50 chars, unique per tenant
    public string? Description { get; set; }   // Max 1000 chars
    public string? Website { get; set; }       // Max 256 chars, valid URI
    public string? Address { get; set; }       // Max 500 chars
    public string? City { get; set; }          // Max 100 chars
    public string? StateOrProvince { get; set; }// Max 100 chars
    public string? PostalCode { get; set; }    // Max 20 chars
    public string? Country { get; set; }       // Max 100 chars
    public string? ContactEmail { get; set; }   // Max 256 chars, valid email
    public string? PhoneNumber { get; set; }    // Max 50 chars
    public string? LogoUrl { get; set; }       // Max 500 chars, valid URI
    public EntityStatus Status { get; set; }   // Active, Inactive, Suspended
    public bool IsActive { get; set; }         // Synchronization flag
    public bool IsDeleted { get; set; }        // Soft-delete flag
    public DateTimeOffset? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public ICollection<Library> Libraries { get; set; }
}
```

---

## 3. Business Rules & Invariants

1. **Code Uniqueness**: The `Code` field must be unique within the tenant (case-insensitive). Two different tenants may utilize the same code (e.g., `MAIN-UNIV`), but within a single tenant it must be unique.
2. **Deletion Protection**: An institution **cannot be deleted** if it has any active libraries (`institution.Libraries.Any(l => !l.IsDeleted)`). Attempting to do so returns `Error.Conflict("Institution.HasLibraries", "Cannot delete institution with existing libraries.")`.
3. **Soft-Deletion**: Deletion sets `IsDeleted = true`, `DeletedAtUtc = DateTimeOffset.UtcNow`, and `DeletedBy = currentUserId`. Physical database rows are retained for audit and compliance.
4. **Lifecycle Synchronization**: When `Status` transitions to `Inactive` or `Suspended`, the `IsActive` boolean is updated accordingly (`Status == EntityStatus.Active`).
5. **Audit Trail**: Every creation and modification records `CreatedBy`, `CreatedAtUtc`, `LastModifiedBy`, and `LastModifiedAtUtc`.

---

## 4. API Endpoints Reference

| Method | Endpoint | Permission | Description |
|---|---|---|---|
| `GET` | `/api/v1/institutions` | `Institutions.View` | Paginated, filtered list of institutions |
| `GET` | `/api/v1/institutions/{id}` | `Institutions.View` | Retrieve single institution with counts |
| `POST` | `/api/v1/institutions` | `Institutions.Create` | Create a new institution |
| `PUT` | `/api/v1/institutions/{id}` | `Institutions.Update` | Update institution details |
| `DELETE` | `/api/v1/institutions/{id}` | `Institutions.Delete` | Soft-delete institution (checked for child libraries) |
| `PATCH` | `/api/v1/institutions/{id}/status` | `Institutions.Update` | Change status (`Active`, `Inactive`, `Suspended`) |
| `GET` | `/api/v1/institutions/{id}/libraries` | `Libraries.View` | List libraries under specified institution |

---

## 5. Sample Usage Scenario

```http
POST /api/v1/institutions HTTP/1.1
Host: api.lms.enterprise.com
Authorization: Bearer <JWT>
X-Tenant-Id: 11111111-1111-1111-1111-111111111111
Content-Type: application/json

{
  "name": "Metropolitan State University",
  "code": "MSU-MAIN",
  "description": "Primary urban university campus and library system.",
  "website": "https://www.metrostate.edu",
  "address": "100 University Boulevard",
  "city": "Metro City",
  "stateOrProvince": "NY",
  "postalCode": "10001",
  "country": "United States",
  "contactEmail": "library-admin@metrostate.edu",
  "phoneNumber": "+1-212-555-0199"
}
```

Response (`201 Created`):
```json
{
  "id": "e4f3a2b1-0000-0000-0000-000000000001",
  "tenantId": "11111111-1111-1111-1111-111111111111",
  "name": "Metropolitan State University",
  "code": "MSU-MAIN",
  "status": "Active",
  "isActive": true,
  "libraryCount": 0,
  "createdAtUtc": "2026-11-26T10:00:00Z"
}
```
