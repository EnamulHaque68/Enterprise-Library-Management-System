# Organization Authorization & RBAC Guide
## Enterprise Multi-Tenant Library Management System (Module M03)

---

## 1. Centralized Permission Registry

All organizational capabilities are governed through granular, permission-based authorization:

| Permission Name | Constant | Category | Description |
|---|---|---|---|
| `Institutions.View` | `Permissions.Institutions.View` | Institution | View institution details and lists |
| `Institutions.Create` | `Permissions.Institutions.Create` | Institution | Create new educational or municipal institutions |
| `Institutions.Update` | `Permissions.Institutions.Update` | Institution | Modify institution profiles, addresses, and status |
| `Institutions.Delete` | `Permissions.Institutions.Delete` | Institution | Soft-delete institution (when zero libraries exist) |
| `Libraries.View` | `Permissions.Libraries.View` | Library | View library profiles and listings |
| `Libraries.Create` | `Permissions.Libraries.Create` | Library | Create libraries under institutions |
| `Libraries.Update` | `Permissions.Libraries.Update` | Library | Update library metadata, types, and contacts |
| `Libraries.Delete` | `Permissions.Libraries.Delete` | Library | Soft-delete library (when zero branches exist) |
| `Branches.View` | `Permissions.Branches.View` | Branch | View branch profiles and locations |
| `Branches.Create` | `Permissions.Branches.Create` | Branch | Create branches under libraries |
| `Branches.Update` | `Permissions.Branches.Update` | Branch | Modify branch details and main branch status |
| `Branches.Delete` | `Permissions.Branches.Delete` | Branch | Soft-delete branch |
| `Branches.ManageHours` | `Permissions.Branches.ManageHours` | Branch | Manage branch operating schedules |
| `Organization.ViewHierarchy` | `Permissions.Organization.ViewHierarchy` | Organization | View full organization tree hierarchy |

---

## 2. Role-to-Permission Default Mapping

| Role | Default Seeded Permissions |
|---|---|
| **SuperAdmin** | All permissions across all categories (unrestricted) |
| **InstitutionAdmin** | `Institutions.View`, `Institutions.Update`, `Libraries.*`, `Branches.*`, `Organization.ViewHierarchy` |
| **Librarian** | `Institutions.View`, `Libraries.View`, `Branches.View`, `Branches.Update`, `Branches.ManageHours`, `Organization.ViewHierarchy` |
| **Patron / Member** | None by default (read-only branch hours via public endpoints) |

---

## 3. Controller-Level Enforcement Pattern

Controllers utilize the declarative `[HasPermission(...)]` attribute implemented in Phase 8:

```csharp
[ApiController]
[Route("api/v1/institutions")]
[Authorize]
public class InstitutionsController : ControllerBase
{
    [HttpGet]
    [HasPermission(Permissions.Institutions.View)]
    public async Task<IActionResult> GetInstitutions(...) { ... }

    [HttpPost]
    [HasPermission(Permissions.Institutions.Create)]
    public async Task<IActionResult> CreateInstitution(...) { ... }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Institutions.Delete)]
    public async Task<IActionResult> DeleteInstitution(...) { ... }
}
```

If an authenticated user lacks the required permission, ASP.NET Core Authorization generates an HTTP `403 Forbidden` RFC 7807 ProblemDetails payload.
