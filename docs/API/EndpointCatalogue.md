# Comprehensive Endpoint Catalogue

This catalogue details the planned RESTful endpoints across the 25 modules of the Enterprise Multi-Tenant LMS.

---

## 1. M01: Authentication & Security (`/api/v1/auth`)
- `POST /api/v1/auth/login` — Authenticate user, issue JWT & Refresh Token.
- `POST /api/v1/auth/refresh-token` — Rotate refresh token, generate new access token.
- `POST /api/v1/auth/logout` — Revoke active refresh token / invalidate session.
- `POST /api/v1/auth/forgot-password` — Generate secure password reset token.
- `POST /api/v1/auth/reset-password` — Set new password using verified reset token.
- `GET  /api/v1/auth/me` — Retrieve active authenticated user profile, permissions, tenant, and branch.

## 2. M02: Users, Roles & Permissions (`/api/v1/users`, `/api/v1/roles`, `/api/v1/permissions`)
- `GET  /api/v1/users` — List institutional users with pagination and search.
- `POST /api/v1/users` — Create staff or patron user account.
- `GET  /api/v1/users/{id}` — Get user details and assigned roles.
- `PUT  /api/v1/users/{id}` — Update user profile.
- `PATCH /api/v1/users/{id}/status` — Activate/deactivate user account.
- `GET  /api/v1/roles` — List available tenant roles.
- `POST /api/v1/roles` — Create custom role with granular permissions.
- `GET  /api/v1/permissions` — List complete permission catalogue.

## 3. M03: Library & Branches (`/api/v1/library`, `/api/v1/branches`, `/api/v1/locations`)
- `GET  /api/v1/library/profile` — Get institution library profile, timezone, branding.
- `PUT  /api/v1/library/profile` — Update library profile.
- `GET  /api/v1/branches` — List institution branches.
- `POST /api/v1/branches` — Create new branch.
- `GET  /api/v1/locations` — Get hierarchical physical locations (floors, rooms, sections, shelves).
- `POST /api/v1/locations` — Create physical shelf location.

## 4. M04: Book Catalog (`/api/v1/books`, `/api/v1/authors`, `/api/v1/publishers`, `/api/v1/categories`)
- `GET  /api/v1/books` — Paginated catalog search with filters (title, ISBN, author, category).
- `POST /api/v1/books` — Create bibliographic book record.
- `GET  /api/v1/books/{id}` — Get bibliographic details and aggregated copy availability.
- `PUT  /api/v1/books/{id}` — Update book bibliographic information.
- `DELETE /api/v1/books/{id}` — Soft-delete / archive book.
- `GET  /api/v1/authors` — List authors.
- `POST /api/v1/authors` — Add author.
- `GET  /api/v1/categories` — List classification categories.

## 5. M05: Physical Copies & Accession (`/api/v1/book-copies`)
- `GET  /api/v1/book-copies` — List physical copies with branch/status filters.
- `POST /api/v1/book-copies` — Register new physical copy (assign Accession Number, Barcode).
- `GET  /api/v1/book-copies/by-barcode/{barcode}` — Rapid barcode lookup for desk workflow.
- `GET  /api/v1/book-copies/by-accession/{accession}` — Accession lookup.
- `PATCH /api/v1/book-copies/{id}/status` — Update copy status (Maintenance, Lost, Withdrawn).
- `POST /api/v1/book-copies/{id}/transfer` — Transfer copy to another branch.

## 6. M06: Member Management (`/api/v1/members`)
- `GET  /api/v1/members` — Paginated member list with search.
- `POST /api/v1/members` — Register new member.
- `GET  /api/v1/members/{id}` — Get member detail, active loan count, overdue fines.
- `GET  /api/v1/members/by-card/{cardCode}` — Rapid member card scan lookup.
- `PUT  /api/v1/members/{id}` — Update member details.
- `PATCH /api/v1/members/{id}/status` — Suspend or activate membership.

## 7. M07: Membership Policies (`/api/v1/membership-types`, `/api/v1/policies`)
- `GET  /api/v1/membership-types` — List configured membership tiers (Student, Faculty, etc.).
- `POST /api/v1/membership-types` — Create or update membership tier.
- `GET  /api/v1/policies/circulation` — Get borrowing policies (loan durations, limits, fine rates).
- `PUT  /api/v1/policies/circulation` — Update borrowing policies.

## 8. M08: Circulation Management (`/api/v1/circulation`)
- `POST /api/v1/circulation/issue` — Issue an available BookCopy to an eligible Member.
- `POST /api/v1/circulation/return` — Return an issued BookCopy, calculate overdue fine, inspect condition.
- `POST /api/v1/circulation/renew` — Renew an active loan.
- `GET  /api/v1/circulation/active-loans` — List active loans with due date filters.
- `GET  /api/v1/circulation/overdue` — List overdue loans.
- `GET  /api/v1/circulation/due-today` — List items due today.

## 9. M09: Reservations & Queue (`/api/v1/reservations`)
- `GET  /api/v1/reservations` — List active reservations by title or branch.
- `POST /api/v1/reservations` — Place a reservation for an unavailable book.
- `DELETE /api/v1/reservations/{id}` — Cancel a reservation.
- `POST /api/v1/reservations/{id}/claim` — Issue an allocated hold copy to the waiting member.

## 10. M10: Fines & Payments (`/api/v1/finance`)
- `GET  /api/v1/finance/fines` — List fine charges with status filters (Unpaid, Settled).
- `POST /api/v1/finance/payments` — Record payment against member fines and generate receipt.
- `POST /api/v1/finance/adjustments` — Waive or adjust a fine (requires reason & privileged permission).
- `GET  /api/v1/finance/receipts/{receiptNumber}` — Retrieve printable payment receipt.

## 11. M11: Inventory & Stocktake (`/api/v1/inventory`)
- `GET  /api/v1/inventory/summary` — Aggregate inventory counts by status and branch.
- `POST /api/v1/inventory/stocktake/start` — Initiate a stocktake session for a location/shelf.
- `POST /api/v1/inventory/stocktake/scan` — Record scanned barcode during stocktaking.
- `POST /api/v1/inventory/stocktake/{id}/reconcile` — Finalize stocktake and generate discrepancy report.

## 12. M12: Acquisition & Procurement (`/api/v1/procurement`)
- `GET  /api/v1/procurement/vendors` — Manage book suppliers/vendors.
- `POST /api/v1/procurement/purchase-orders` — Create purchase order.
- `POST /api/v1/procurement/purchase-orders/{id}/receive` — Receive ordered books into accession inventory.

## 13. M13: Notifications (`/api/v1/notifications`)
- `GET  /api/v1/notifications/inbox` — Authenticated user notification inbox.
- `PATCH /api/v1/notifications/{id}/read` — Mark notification as read.
- `GET  /api/v1/notifications/templates` — List message templates (Email/SMS/InApp).

## 14. M14: Public OPAC (`/api/v1/opac`)
- `GET  /api/v1/opac/search` — Public book search (no auth required, no member data returned).
- `GET  /api/v1/opac/books/{id}` — Public book details and branch availability.
- `GET  /api/v1/opac/library-info` — Library opening hours, address, and announcements.

## 15. M15: Member Portal (`/api/v1/member-portal`)
- `GET  /api/v1/member-portal/summary` — Member home: current loans, holds, fines, due dates.
- `GET  /api/v1/member-portal/loans` — Member borrowing history and active loans.
- `POST /api/v1/member-portal/renew/{loanId}` — Self-service loan renewal.
- `POST /api/v1/member-portal/reserve/{bookId}` — Self-service reservation.

## 16. M16: Digital Library (`/api/v1/digital-resources`)
- `GET  /api/v1/digital-resources` — List accessible digital items (PDFs, journals).
- `POST /api/v1/digital-resources` — Upload and register digital asset.
- `GET  /api/v1/digital-resources/{id}/view-token` — Generate time-limited secure view URL.

## 17. M17: Reports & Analytics (`/api/v1/reports`)
- `GET  /api/v1/reports/circulation-summary` — Daily/Monthly circulation metrics.
- `GET  /api/v1/reports/financial-reconciliation` — Fine assessments vs collections.
- `POST /api/v1/reports/export` — Trigger export job (CSV, Excel, PDF).

## 18. M18: Dashboards (`/api/v1/dashboards`)
- `GET  /api/v1/dashboards/super-admin` — Cross-tenant SaaS metrics.
- `GET  /api/v1/dashboards/institution-admin` — Institutional overview.
- `GET  /api/v1/dashboards/librarian` — Desk tasks: today's returns, active holds, overdue.

## 19. M19: Audit Trail (`/api/v1/audit-logs`)
- `GET  /api/v1/audit-logs` — Query immutable audit trail by entity, actor, date range, action.

## 20. M20: Settings & Policies (`/api/v1/settings`)
- `GET  /api/v1/settings` — Get institution settings (currency, timezone, formats).
- `PUT  /api/v1/settings` — Update institution settings.

## 21. M21: Global Search (`/api/v1/search`)
- `GET  /api/v1/search/omni` — Omnibox search across books, members, barcodes based on user role.

## 22. M22: Events & Programs (`/api/v1/events`)
- `GET  /api/v1/events` — List library events and programs.
- `POST /api/v1/events/{id}/register` — Register member for an event.

## 23. M23: Advanced Operations (`/api/v1/advanced-ops`)
- `POST /api/v1/advanced-ops/inter-library-loan` — Request book transfer from external partner.
- `POST /api/v1/advanced-ops/seat-booking` — Reserve study seat/room.

## 24. M24: Integrations (`/api/v1/integrations`)
- `GET  /api/v1/integrations/status` — Status of email, SMS, and barcode adapters.

## 25. M25: Maintenance & Health (`/api/v1/maintenance`, `/health`)
- `GET  /health` — Liveness & readiness probes (Database, Redis, Worker).
- `GET  /api/v1/maintenance/status` — Platform maintenance status.

