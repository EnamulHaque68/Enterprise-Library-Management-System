# API Resource Catalogue (All 25 Modules)

This catalogue summarizes the primary API resources across the 25 modules:

| Module | Resource Base Route | Primary Operations |
| :--- | :--- | :--- |
| **M01: Authentication** | `/api/v1/auth` | `login`, `refresh-token`, `logout`, `forgot-password`, `reset-password`, `me` |
| **M02: Users & Roles** | `/api/v1/users`, `/api/v1/roles`, `/api/v1/permissions` | User CRUD, role management, custom permission assignment |
| **M03: Library Structure** | `/api/v1/library`, `/api/v1/branches`, `/api/v1/locations` | Profile settings, multi-branch CRUD, shelf hierarchy, holiday calendar |
| **M04: Catalog** | `/api/v1/books`, `/api/v1/authors`, `/api/v1/categories` | Bibliographic titles, multi-author taxonomy, categories, search |
| **M05: Copies & Accession** | `/api/v1/book-copies` | Accession numbers, copy registration, status updates, barcode lookup |
| **M06: Members** | `/api/v1/members`, `/api/v1/library-cards` | Patron CRUD, barcode card lookup, borrowing standing summary |
| **M07: Policies** | `/api/v1/membership-types`, `/api/v1/policies/circulation` | Tier configurations, borrowing loan limits, fine rates, grace periods |
| **M08: Circulation** | `/api/v1/circulation` | `issue`, `return`, `renew`, `active-loans`, `overdue`, `due-today` |
| **M09: Reservations** | `/api/v1/reservations` | Place reservation, cancel, queue status, hold claiming |
| **M10: Finance** | `/api/v1/finance` | `fines`, `payments`, `adjustments`, `receipts/{receiptNumber}` |
| **M11: Inventory** | `/api/v1/inventory` | Aggregate stock summary, stocktake sessions, scan line audit, reconcile |
| **M12: Procurement** | `/api/v1/procurement` | `vendors`, `purchase-requests`, `purchase-orders`, `receive` |
| **M13: Notifications** | `/api/v1/notifications` | `inbox`, `templates`, mark-read, broadcast announcement |
| **M14: Public OPAC** | `/api/v1/opac` | Anonymous `search`, `books/{id}`, `library-info` (zero member data) |
| **M15: Member Portal** | `/api/v1/member-portal` | Patron `summary`, `loans`, self-service `renew/{id}`, `reserve/{bookId}` |
| **M16: Digital Library** | `/api/v1/digital-resources` | Resource catalogue, upload metadata, signed `view-token` |
| **M17: Reports** | `/api/v1/reports` | Circulation summary, overdue aging, financial reconciliation, export |
| **M18: Dashboards** | `/api/v1/dashboards` | `super-admin`, `institution-admin`, `librarian` daily desk tasks |
| **M19: Audit Trail** | `/api/v1/audit-logs` | Search immutable audit events by entity, actor, date range, diff |
| **M20: Settings** | `/api/v1/settings` | Localization, currency, timezone, barcode prefixes, policy versions |
| **M21: Global Search** | `/api/v1/search` | `omni` search across books, members, barcodes |
| **M22: Events** | `/api/v1/events` | Workshops, book clubs, `register`, attendance check-in |
| **M23: Advanced Ops** | `/api/v1/advanced-ops` | Inter-library loan requests (`inter-library-loan`), `seat-booking` |
| **M24: Integrations** | `/api/v1/integrations` | Hardware scanner diagnostics, SignalR `/hubs/circulation` |
| **M25: Maintenance** | `/api/v1/maintenance`, `/health` | Health checks (`/health/live`, `/health/ready`), maintenance mode toggle |
