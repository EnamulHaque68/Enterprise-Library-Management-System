# Permission Catalogue

## 1. Overview & Naming Convention

Permissions in the Enterprise Multi-Tenant Library Management System are atomic, granular access tokens formatted according to the standard convention:

$$\text{Module}.\text{Resource}.\text{Action} \quad \text{or} \quad \text{Module}.\text{Action}$$

All system permissions are registered centrally in:
- `LMS.BuildingBlocks.Contracts.Permissions.Permissions`
- `LMS.BuildingBlocks.Authorization.Constants.Permissions`

---

## 2. Master Permission Registry

### 2.1 Identity & User Management Module (`Module = "Identity"`)

| Permission Code | Name | Description | Default Roles |
| :--- | :--- | :--- | :--- |
| `Users.View` | View Users | View user lists, search directory, and read profiles | SuperAdmin, InstitutionAdmin |
| `Users.Create` | Create Users | Create new staff and patron user accounts | SuperAdmin, InstitutionAdmin |
| `Users.Edit` | Edit Users | Modify user profile, names, and contact details | SuperAdmin, InstitutionAdmin |
| `Users.Delete` | Delete Users | Deactivate or soft-delete user accounts | SuperAdmin, InstitutionAdmin |
| `Users.ManageStatus`| Manage User Status | Activate, deactivate, or unlock user accounts | SuperAdmin, InstitutionAdmin |
| `Users.AssignRole` | Assign Roles | Grant or revoke roles from users | SuperAdmin, InstitutionAdmin |
| `Roles.View` | View Roles | View system and custom roles and assigned permissions | SuperAdmin, InstitutionAdmin |
| `Roles.Create` | Create Roles | Author custom institutional roles | SuperAdmin, InstitutionAdmin |
| `Roles.Edit` | Edit Roles | Update custom role metadata and descriptions | SuperAdmin, InstitutionAdmin |
| `Roles.Delete` | Delete Roles | Delete unused custom institutional roles | SuperAdmin, InstitutionAdmin |
| `Roles.AssignPermissions` | Assign Permissions | Modify permission mappings for custom roles | SuperAdmin, InstitutionAdmin |
| `Roles.Manage` | Manage Roles | Comprehensive role and permission governance | SuperAdmin, InstitutionAdmin |
| `Invitations.View` | View Invitations | View status of user registration invitations | SuperAdmin, InstitutionAdmin |
| `Invitations.Create`| Create Invitations | Invite new staff and patrons via secure token | SuperAdmin, InstitutionAdmin |
| `Invitations.Revoke`| Revoke Invitations | Revoke active or pending registration invitations | SuperAdmin, InstitutionAdmin |

### 2.2 Catalog Management Module (`Module = "Catalog"`)

| Permission Code | Name | Description | Default Roles |
| :--- | :--- | :--- | :--- |
| `Catalog.View` | View Catalog | Search and view titles, editions, and bibliographic details | All Roles, Public OPAC |
| `Catalog.Manage` | Manage Catalog | Create, update, and manage bibliographic records | SuperAdmin, InstitutionAdmin, Librarian |

### 2.3 Inventory Management Module (`Module = "Inventory"`)

| Permission Code | Name | Description | Default Roles |
| :--- | :--- | :--- | :--- |
| `Inventory.View` | View Inventory | View physical book copies, barcodes, and shelf statuses | SuperAdmin, InstitutionAdmin, Librarian |
| `Inventory.Manage` | Manage Inventory | Add copies, perform stocktaking, mark damaged/lost items | SuperAdmin, InstitutionAdmin, Librarian |

### 2.4 Member Management Module (`Module = "Members"`)

| Permission Code | Name | Description | Default Roles |
| :--- | :--- | :--- | :--- |
| `Members.View` | View Members | View patron library card details and circulation history | SuperAdmin, InstitutionAdmin, Librarian |
| `Members.Manage` | Manage Members | Register library patrons, issue cards, and renew memberships| SuperAdmin, InstitutionAdmin, Librarian |

### 2.5 Circulation Management Module (`Module = "Circulation"`)

| Permission Code | Name | Description | Default Roles |
| :--- | :--- | :--- | :--- |
| `Circulation.Issue` | Issue Items | Checkout books and media to library patrons | SuperAdmin, InstitutionAdmin, Librarian |
| `Circulation.Return`| Return Items | Check-in returned books and media | SuperAdmin, InstitutionAdmin, Librarian |
| `Circulation.Renew` | Renew Items | Renew existing loans for library patrons | SuperAdmin, InstitutionAdmin, Librarian |

### 2.6 Reservations Module (`Module = "Reservations"`)

| Permission Code | Name | Description | Default Roles |
| :--- | :--- | :--- | :--- |
| `Reservations.Manage`| Manage Reservations| Place holds, manage hold queues, and cancel reservations | SuperAdmin, InstitutionAdmin, Librarian, Member |

### 2.7 Finance Module (`Module = "Finance"`)

| Permission Code | Name | Description | Default Roles |
| :--- | :--- | :--- | :--- |
| `Finance.View` | View Finance | View fine charges, transactions, and payment receipts | SuperAdmin, InstitutionAdmin, Librarian |
| `Finance.Collect` | Collect Payments | Process fine payments, waivers, and issue receipts | SuperAdmin, InstitutionAdmin, Librarian |

### 2.8 Reports & Analytics Module (`Module = "Reports"`)

| Permission Code | Name | Description | Default Roles |
| :--- | :--- | :--- | :--- |
| `Reports.View` | View Reports | Access circulation, catalog, and patron analytics | SuperAdmin, InstitutionAdmin, Librarian |

### 2.9 Settings Module (`Module = "Settings"`)

| Permission Code | Name | Description | Default Roles |
| :--- | :--- | :--- | :--- |
| `Settings.Manage` | Manage Settings | Configure borrowing rules, fines, and operational hours | SuperAdmin, InstitutionAdmin |

### 2.10 System & Platform Module (`Module = "System"`)

| Permission Code | Name | Description | Default Roles |
| :--- | :--- | :--- | :--- |
| `System.Audit` | View Audit Logs | Review security, authentication, and administrative audit logs | SuperAdmin |
| `System.Settings`| Platform Settings | Configure multi-tenant subscription tiers and global options | SuperAdmin |
