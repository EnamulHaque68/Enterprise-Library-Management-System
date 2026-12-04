# Reservation Permission Matrix
## Module M09 — Reservation & Queue Management
### Enterprise Multi-Tenant Library Management System

---

## 1. Granular Permissions Defined

All reservation capabilities are governed by discrete permission keys defined in `LMS.BuildingBlocks.Contracts.Permissions`:

| Permission Key | Display Name | Scope / Purpose |
|---|---|---|
| `Reservations.View` | View Reservations | Allows querying reservations, hold lists, and title queues. |
| `Reservations.Create` | Place Reservation | Allows patrons and staff to place reservations in the queue. |
| `Reservations.Cancel` | Cancel Reservation | Allows cancelling active queued or held reservations. |
| `Reservations.Allocate` | Allocate Copy | Allows librarians to assign physical copies to waiting reservations. |
| `Reservations.Fulfill` | Fulfill Reservation | Allows circulation desk staff to checkout held books to patrons. |
| `Reservations.Manage` | Manage Holds & Sweeps | Allows administrative hold shelf management and expiring sweeps. |

---

## 2. Role-Based Access Control (RBAC) Mapping

Seeded automatically in `LmsDbContextSeeder.cs`:

| Permission | Platform Admin | Institution Admin | Librarian | Member (Patron) |
|---|:---:|:---:|:---:|:---:|
| `Reservations.View` | ✅ | ✅ | ✅ | ✅ (Own reservations) |
| `Reservations.Create` | ✅ | ✅ | ✅ | ✅ |
| `Reservations.Cancel` | ✅ | ✅ | ✅ | ✅ (Own reservations) |
| `Reservations.Allocate` | ✅ | ✅ | ✅ | ❌ |
| `Reservations.Fulfill` | ✅ | ✅ | ✅ | ❌ |
| `Reservations.Manage` | ✅ | ✅ | ✅ | ❌ |
