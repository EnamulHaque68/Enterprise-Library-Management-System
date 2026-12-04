# Member Management: REST API Reference

All endpoints adhere to JSON-over-HTTP standards, mandatory authentication (`[Authorize]`), tenant context resolution, and fine-grained permission enforcement (`[HasPermission]`).

Base URI: `/api/v1`

---

## 1. Member Endpoints (`/api/v1/members`)

| Method | Endpoint | Permission | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/members` | `Members.View` | Paginated member directory with keyword, category, status, and expired filters |
| `GET` | `/members/{id}` | `Members.View` | Full member details with cards, status history, and renewals |
| `GET` | `/members/by-number/{number}` | `Members.View` | Lookup by membership number (`MEM-2026-00001`) |
| `GET` | `/members/by-barcode/{barcode}` | `Members.View` | Lookup by patron library card barcode |
| `GET` | `/members/{id}/eligibility` | `Members.View` | Circulation standing and loan eligibility validation |
| `GET` | `/members/{id}/cards` | `LibraryCards.View` | Retrieve all issued cards for a patron |
| `GET` | `/members/{id}/renewals` | `Members.View` | Retrieve renewal history |
| `GET` | `/members/{id}/status-history` | `Members.View` | Retrieve status transition audit log |
| `POST` | `/members` | `Members.Create` | Register new member profile with optional initial card issuance |
| `PUT` | `/members/{id}` | `Members.Edit` | Update personal details and membership type |
| `PATCH` | `/members/{id}/status` | `Members.ManageStatus` | Update status (Active, Inactive, Suspended, Expired, Blacklisted) with reason |
| `POST` | `/members/{id}/link-user` | `Members.LinkUser` | Link member profile to existing identity User account |
| `DELETE` | `/members/{id}/unlink-user` | `Members.LinkUser` | Remove portal account link |
| `POST` | `/members/{id}/renew` | `Memberships.Renew` | Process membership renewal and extension |
| `DELETE` | `/members/{id}` | `Members.Delete` | Soft-delete member profile (guarded against active loans/fines) |

---

## 2. Library Card Endpoints (`/api/v1/library-cards`)

| Method | Endpoint | Permission | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/library-cards/by-barcode/{barcode}` | `LibraryCards.View` | Get card information by barcode |
| `POST` | `/library-cards` | `LibraryCards.Issue` | Issue new card (auto or custom barcode, primary toggle) |
| `PATCH` | `/library-cards/{id}/status` | `LibraryCards.ManageStatus` | Mark card as Active, Lost, Stolen, Expired, or Deactivated |

---

## 3. Membership Type Endpoints (`/api/v1/membership-types`)

| Method | Endpoint | Permission | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/membership-types` | `MembershipTypes.View` | List configured membership tiers with active member counts |
| `GET` | `/membership-types/{id}` | `MembershipTypes.View` | Get membership tier configuration details |
| `POST` | `/membership-types` | `MembershipTypes.Manage` | Create new membership type with duration and loan caps |
| `PUT` | `/membership-types/{id}` | `MembershipTypes.Manage` | Update borrowing parameters and fine rates |
| `PATCH` | `/membership-types/{id}/toggle-status` | `MembershipTypes.Manage` | Activate or deactivate membership type |
