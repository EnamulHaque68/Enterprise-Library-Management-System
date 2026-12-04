# Member Management: Permission Matrix

Role-Based Access Control (RBAC) enforces granular authority over patron profiles, card issuance, membership types, and renewals.

## Granular Permission Catalogue

| Permission Code | Display Name | Category | Description |
| :--- | :--- | :--- | :--- |
| `Members.View` | View Members | Members | View member profiles, directory, eligibility, and history |
| `Members.Create` | Create Members | Members | Register new patrons into the system |
| `Members.Edit` | Edit Members | Members | Update patron contact information and assigned tier |
| `Members.Delete` | Delete Members | Members | Soft-delete patron profiles with zero active obligations |
| `Members.ManageStatus` | Manage Member Status | Members | Transition status between Active, Suspended, Inactive, etc. |
| `Members.LinkUser` | Link User Account | Members | Associate identity User account for OPAC portal login |
| `Members.Manage` | Manage Members | Members | Comprehensive administrative patron management |
| `MembershipTypes.View` | View Membership Types | Membership | View membership rules, fees, and borrowing parameters |
| `MembershipTypes.Manage` | Manage Membership Types | Membership | Create, edit, and toggle membership type configurations |
| `LibraryCards.View` | View Library Cards | Members | View patron physical cards and barcodes |
| `LibraryCards.Issue` | Issue Library Cards | Members | Issue initial or replacement patron cards |
| `LibraryCards.ManageStatus` | Manage Card Status | Members | Mark cards lost, stolen, or deactivated |
| `Memberships.Renew` | Renew Memberships | Membership | Process renewals, collect fees, and extend expirations |

---

## Role Assignment Matrix

| Permission Code | Platform SuperAdmin | Institution Admin | Librarian | Member / Patron |
| :--- | :---: | :---: | :---: | :---: |
| `Members.View` | [x] | [x] | [x] | [ ] (Self only via portal) |
| `Members.Create` | [x] | [x] | [x] | [ ] |
| `Members.Edit` | [x] | [x] | [x] | [ ] |
| `Members.Delete` | [x] | [x] | [ ] | [ ] |
| `Members.ManageStatus` | [x] | [x] | [x] | [ ] |
| `Members.LinkUser` | [x] | [x] | [x] | [ ] |
| `Members.Manage` | [x] | [x] | [x] | [ ] |
| `MembershipTypes.View` | [x] | [x] | [x] | [ ] |
| `MembershipTypes.Manage` | [x] | [x] | [ ] | [ ] |
| `LibraryCards.View` | [x] | [x] | [x] | [ ] |
| `LibraryCards.Issue` | [x] | [x] | [x] | [ ] |
| `LibraryCards.ManageStatus` | [x] | [x] | [x] | [ ] |
| `Memberships.Renew` | [x] | [x] | [x] | [ ] |
