# Circulation Permission Matrix
## Role-Based Access Control (RBAC) & Scope Authority
### Enterprise Multi-Tenant Library Management System

---

## 1. Circulation Permissions

| Permission Code | Display Name | Module | Description |
| :--- | :--- | :---: | :--- |
| `Circulation.View` | View Circulation | Circulation | Can view active, overdue, and historical loans and metrics |
| `Circulation.Issue` | Issue Items | Circulation | Can check out physical library items to eligible patrons |
| `Circulation.Return` | Return Items | Circulation | Can check in returned items and record inspection |
| `Circulation.Renew` | Renew Items | Circulation | Can renew member loans and extend due dates |
| `Circulation.Manage` | Manage Circulation | Circulation | Can run overdue sweeps and policy management |

---

## 2. Role Entitlement Matrix

| Permission | SuperAdmin | InstitutionAdmin | Librarian | Member | Public OPAC |
| :--- | :---: | :---: | :---: | :---: | :---: |
| `Circulation.View` | ✅ | ✅ | ✅ | ❌* | ❌ |
| `Circulation.Issue` | ✅ | ✅ | ✅ | ❌ | ❌ |
| `Circulation.Return` | ✅ | ✅ | ✅ | ❌ | ❌ |
| `Circulation.Renew` | ✅ | ✅ | ✅ | ❌* | ❌ |
| `Circulation.Manage` | ✅ | ✅ | ✅ | ❌ | ❌ |

*\*Note: Member self-service loan view and renewal through the public OPAC portal is implemented in Phase 19 (Public Catalog & OPAC Experience) with user-scoped isolation.*

---

## 3. Scope Boundaries & Multi-Tenancy Rules

1. **SuperAdmin**: Platform global scope; may inspect circulation records across all institutions.
2. **InstitutionAdmin**: Tenant scope; full circulation authority across all branches within their institution.
3. **Librarian**: Branch / Tenant scope; processes circulation desk transactions, returns, and renewals.
4. **Member**: Scoped exclusively to their own borrowing records.
