# API Authorization Matrix

This matrix maps primary API endpoint operations to required permissions, roles, and scoping boundaries:

| Resource & Endpoint | HTTP | Permission Required | Default Allowed Roles | Tenant Scope | Branch Scope |
| :--- | :--- | :--- | :--- | :---: | :---: |
| `/api/v1/auth/login` | POST | None (Anonymous) | All Roles | Yes | No |
| `/api/v1/users` | GET, POST | `Users.Manage` | Institution Admin, Super Admin | Yes | No |
| `/api/v1/branches` | GET, POST | `Branches.Manage` | Institution Admin | Yes | No |
| `/api/v1/books` | GET | `Books.View` | Librarian, Admin, Staff | Yes | No |
| `/api/v1/books` | POST, PUT | `Books.Create`, `Books.Update` | Librarian, Admin | Yes | No |
| `/api/v1/book-copies` | POST | `Copies.Create` | Librarian | Yes | Yes |
| `/api/v1/members` | GET, POST | `Members.View`, `Members.Create` | Librarian, Admin | Yes | No |
| `/api/v1/circulation/issue` | POST | `Circulation.Issue` | Librarian, Assistant Librarian | Yes | Yes |
| `/api/v1/circulation/return` | POST | `Circulation.Return` | Librarian, Assistant Librarian | Yes | Yes |
| `/api/v1/circulation/renew` | POST | `Circulation.Renew` | Librarian, Member (Self) | Yes | Yes |
| `/api/v1/reservations` | POST | `Reservations.Create` | Member, Librarian | Yes | No |
| `/api/v1/finance/payments` | POST | `Fines.CollectPayment` | Librarian, Admin | Yes | No |
| `/api/v1/finance/adjustments`| POST | `Fines.Adjust` (Privileged) | Institution Admin Only | Yes | No |
| `/api/v1/procurement/orders` | POST | `Procurement.Order` | Acquisition Officer, Admin | Yes | No |
| `/api/v1/opac/*` | GET | None (Public) | Public Visitor, All | Yes (Host) | No |
| `/api/v1/member-portal/*` | GET, POST | `MemberPortal.Access` | Member (Self-Scoped Only) | Yes | No |
| `/api/v1/audit-logs` | GET | `AuditLogs.View` | Institution Admin, Super Admin | Yes | No |
| `/api/v1/settings` | PUT | `Settings.Manage` | Institution Admin | Yes | No |
| `/health/ready` | GET | None (Infrastructure) | DevOps, Load Balancer | Global | No |
