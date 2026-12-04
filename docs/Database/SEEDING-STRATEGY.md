# Database Seeding Strategy

## 1. Objectives

Reference data seeding ensures that newly deployed LMS database instances are pre-populated with baseline operational dictionaries, standard roles, system permissions, and category templates.

---

## 2. Idempotent Seeding Architecture

The seeder class `LmsDbContextSeeder` located in `BuildingBlocks.Infrastructure.Data.Seeding` follows strict idempotency rules:
- **No Duplicates**: Uses `AnyAsync(predicate)` checks prior to inserting records.
- **Deterministic GUIDs**: Fixed Well-Known GUIDs are assigned to core system roles and permissions (e.g. `20000000-0000-0000-0000-000000000001` for SuperAdmin) to allow deterministic reference across modules and migration scripts.
- **Multi-Tenant Compatibility**: Global templates (categories, classifications, system roles) use `TenantId = Guid.Empty` or `TenantId = null`.

---

## 3. Seeded Data Catalog

### 3.1 System Permissions (18 Core Operations)
- **Identity**: `Users.View`, `Users.Create`, `Users.Edit`, `Users.Delete`, `Roles.Manage`
- **Catalog**: `Catalog.View`, `Catalog.Manage`
- **Inventory**: `Inventory.View`, `Inventory.Manage`
- **Members**: `Members.View`, `Members.Manage`
- **Circulation**: `Circulation.Issue`, `Circulation.Return`, `Circulation.Renew`
- **Reservations**: `Reservations.Manage`
- **Finance**: `Finance.View`, `Finance.Collect`
- **Reports & Settings**: `Reports.View`, `Settings.Manage`

### 3.2 System Roles (4 Built-in Roles)
- **`SuperAdmin`**: Platform administrative role with full global system permissions.
- **`InstitutionAdmin`**: Institutional administrator managing tenant configuration and users.
- **`Librarian`**: Operational library staff running circulation, cataloging, and patron desk operations.
- **`Member`**: End-user patron with self-service discovery and borrowing capabilities.

### 3.3 Default Catalog Categories (8 Broad Classifications)
- `CS`: Computer Science & IT
- `SCI`: Natural Sciences
- `LIT`: Literature & Fiction
- `HIST`: History & Geography
- `BUS`: Business & Economics
- `MED`: Medicine & Health
- `ENG`: Engineering & Technology
- `LAW`: Law & Political Science

### 3.4 Dewey Decimal Classification (DDC) 10 Main Classes
- `000`: Computer science, information & general works
- `100`: Philosophy & psychology
- `200`: Religion
- `300`: Social sciences
- `400`: Language
- `500`: Pure Science
- `600`: Technology and applied sciences
- `700`: Arts & recreation
- `800`: Literature
- `900`: History & geography
