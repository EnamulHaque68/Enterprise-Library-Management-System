# Entity Ownership & Module Boundary Matrix

This matrix establishes the exclusive write ownership and reading boundaries for each database entity:

| Entity Name | Schema.Table | Owner Module | Permitted Mutators | Public Read Access |
| :--- | :--- | :---: | :--- | :--- |
| **Tenant** | `platform.Tenants` | Platform Host | Super Admin Commands | All Modules (Tenant Context) |
| **OutboxMessage**| `platform.OutboxMessages` | M24 (Integrations) | Any Module via Outbox Interceptor | `LMS.Worker` Process |
| **User** | `identity.Users` | M02 (Users & Roles) | M02 Handlers | M01, M02 |
| **Role** | `identity.Roles` | M02 (Users & Roles) | M02 Handlers | M02 |
| **Branch** | `library.Branches` | M03 (Library Structure)| M03 Handlers | M02, M05, M08, M17 |
| **Location** | `library.Locations` | M03 (Library Structure)| M03 Handlers | M05, M11 |
| **Book** | `catalog.Books` | M04 (Catalog) | M04 Handlers | M05, M08, M09, M14, M17 |
| **Author** | `catalog.Authors` | M04 (Catalog) | M04 Handlers | M04, M14, M21 |
| **BookCopy** | `inventory.BookCopies` | M05 (Copies) | M05, M08 (State Changes) | M08, M09, M11, M14, M17 |
| **Member** | `members.Members` | M06 (Members) | M06 Handlers | M08, M09, M10, M15, M17 |
| **MembershipType**| `membership.MembershipTypes` | M07 (Policies) | M07 Handlers | M06, M07, M08, M10 |
| **Loan** | `circulation.Loans` | M08 (Circulation) | M08 Handlers | M08, M10, M15, M17, M18 |
| **Reservation** | `reservations.Reservations` | M09 (Reservations) | M09 Handlers | M08, M09, M15, M18 |
| **FineCharge** | `finance.FineCharges` | M10 (Finance) | M10, M08 (Overdue generation)| M10, M15, M17 |
| **Payment** | `finance.Payments` | M10 (Finance) | M10 Handlers | M10, M15, M17 |
| **PurchaseOrder**| `procurement.PurchaseOrders`| M12 (Procurement) | M12 Handlers | M12, M17 |
| **AuditLog** | `audit.AuditLogs` | M19 (Audit) | Audit Interceptor Only | M19 Handlers |
