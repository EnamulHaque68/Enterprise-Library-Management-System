# Role Management & Scoping

## 1. Role Scopes & Hierarchy

The Enterprise LMS implements a multi-tiered role hierarchy with three defined scopes:

| Scope | Applicable Tenants | Target Roles | Functional Authority |
| :--- | :--- | :--- | :--- |
| **`Platform`** | Platform only (`TenantId == null`) | `SuperAdmin` | Global authority across all tenants, platform configuration, system diagnostics, and tenant onboarding. |
| **`Tenant`** | Institution-specific (`TenantId != null`) | `InstitutionAdmin`, Custom Roles | Full administrative authority within the institution: user onboarding, custom roles, branch settings, institution policies. |
| **`Branch`** | Branch-specific | `Librarian`, `Member`, Custom Roles | Day-to-day library operations: physical cataloging, inventory stocktake, patron loan checkout, return inspection, fine collection. |

---

## 2. Built-in System Roles

The system is seeded with 4 core immutable system roles:

```
+--------------------------------------------------------------------------+
| SuperAdmin (Scope: Platform, SystemRole: true)                          |
| - Unrestricted global bypass to all system and operational permissions.   |
+--------------------------------------------------------------------------+
                                    |
                                    v
+--------------------------------------------------------------------------+
| InstitutionAdmin (Scope: Tenant, SystemRole: true)                       |
| - Authority over all tenant operational permissions (Users, Roles, etc.)|
+--------------------------------------------------------------------------+
                                    |
                                    v
+--------------------------------------------------------------------------+
| Librarian (Scope: Branch, SystemRole: true)                              |
| - Catalog, Inventory, Circulation, Reservations, Fine Collection.        |
+--------------------------------------------------------------------------+
                                    |
                                    v
+--------------------------------------------------------------------------+
| Member (Scope: Branch, SystemRole: true)                                 |
| - Self-service OPAC catalog search, book reservations, personal loans.  |
+--------------------------------------------------------------------------+
```

---

## 3. Custom Role Management Lifecycle

Institutions can create tailored custom roles (e.g., `Cataloger`, `CirculationClerk`, `FinanceOfficer`, `Archivist`) matching their internal staffing hierarchy.

### 3.1 Role Creation
- Role name must be unique within the tenant (`Index(TenantId, Name)`).
- Scope defaults to `Tenant` or `Branch`. Non-SuperAdmin users are prohibited from creating `Platform`-scoped roles.
- Permission IDs provided during creation are verified and assigned atomically.

### 3.2 Role Modification
- System roles (`IsSystemRole == true`) **cannot be renamed** or have their scopes altered.
- Custom roles can have their name, description, active status, and permission sets updated.

### 3.3 Deletion Constraints
1. **System Role Protection**: System roles cannot be deleted. Any attempt returns `409 Conflict` (`Role.SystemRoleCannotBeDeleted`).
2. **Referential Integrity Protection**: A custom role cannot be deleted if it is currently assigned to one or more active users in `UserRoles`. Any attempt returns `409 Conflict` (`Role.InUse`).
