# Financial Permission Matrix
## Module M10 — Fines, Charges & Payments
### Enterprise Multi-Tenant Library Management System

---

## 1. Financial Permission Keys

Defined in `LMS.BuildingBlocks.Contracts.Permissions`:

| Permission Key | Display Name | Scope / Operational Capability |
|---|---|---|
| `Finance.View` | View Financial Records | Query fines, charges, payments, member balances, and receipts. |
| `Finance.Collect` | Collect Payments | Record full or partial payments across cash, card, and digital methods. |
| `Finance.Assess` | Assess Fines & Charges | Create manual charges for damage, material loss, or card replacement. |
| `Finance.Waive` | Waive & Adjust Fines | Grant authorized fine waivers or fee discounts with mandatory audit reason. |
| `Finance.Adjust` | Adjust Financial Records | Reconcile or correct historical charges and ledger adjustments. |
| `Finance.Manage` | Manage Financial Policies | Configure branch fine rates, grace periods, and financial reconciliation. |

---

## 2. Role-Based Access Control (RBAC) Mapping

Seeded automatically in `LmsDbContextSeeder.cs`:

| Permission | Platform Admin | Institution Admin | Librarian | Member (Patron) |
|---|:---:|:---:|:---:|:---:|
| `Finance.View` | ✅ | ✅ | ✅ | ✅ (Own finances) |
| `Finance.Collect` | ✅ | ✅ | ✅ | ❌ |
| `Finance.Assess` | ✅ | ✅ | ✅ | ❌ |
| `Finance.Waive` | ✅ | ✅ | ✅ | ❌ |
| `Finance.Adjust` | ✅ | ✅ | ❌ | ❌ |
| `Finance.Manage` | ✅ | ✅ | ❌ | ❌ |
