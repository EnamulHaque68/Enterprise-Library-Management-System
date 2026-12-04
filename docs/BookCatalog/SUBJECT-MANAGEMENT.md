# Subject Management Guide
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Domain Model: `catalog.Subjects`

Subjects provide topical indexing and standardized search terms (analogous to Library of Congress Subject Headings - LCSH).

```csharp
public class Subject : BaseTenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
```

---

## 2. Features & Operations

| Operation | Endpoint | Description |
|---|---|---|
| `List` | `GET /api/v1/subjects` | Paginated search of subjects |
| `Get` | `GET /api/v1/subjects/{id}` | Retrieve subject details |
| `Create` | `POST /api/v1/subjects` | Register new controlled subject heading |
| `Update` | `PUT /api/v1/subjects/{id}` | Update subject name or description |
| `Delete` | `DELETE /api/v1/subjects/{id}` | Soft-delete subject heading |

---

## 3. Authority Control & Uniqueness

- Subject `Code` must be unique within the tenant (`IX_Subjects_TenantId_Code`).
- Subject searches match against `Name`, `Code`, or `Description`.
