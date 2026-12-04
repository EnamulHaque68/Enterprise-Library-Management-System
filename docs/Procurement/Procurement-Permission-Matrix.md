# Procurement Permission Matrix

## 1. Permission Catalogue

| Permission Code | Display Name | Module | Description |
| :--- | :--- | :--- | :--- |
| `Procurement.View` | View Procurement | Procurement | Can view vendors, purchase requests, purchase orders, and goods receipts. |
| `Procurement.Request` | Create Purchase Requests | Procurement | Can submit and edit acquisition purchase requests. |
| `Procurement.Approve` | Approve Requests & Orders | Procurement | Can review/approve purchase requests and purchase orders. |
| `Procurement.Order` | Manage Purchase Orders | Procurement | Can create, submit, issue, and cancel purchase orders to suppliers. |
| `Procurement.Receive` | Receive Shipments | Procurement | Can receive shipments and register physical copies into inventory. |
| `Procurement.Manage` | Manage Procurement | Procurement | Can configure vendor profiles and supplier records. |

---

## 2. Role-Based Access Control (RBAC) Assignment

| Role | `Procurement.View` | `Procurement.Request` | `Procurement.Approve` | `Procurement.Order` | `Procurement.Receive` | `Procurement.Manage` |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **SuperAdmin** | [x] | [x] | [x] | [x] | [x] | [x] |
| **InstitutionAdmin** | [x] | [x] | [x] | [x] | [x] | [x] |
| **Librarian / Acquisition Officer** | [x] | [x] | [x]* | [x] | [x] | [x] |
| **BranchStaff** | [x] | [x] | [ ] | [ ] | [x] | [ ] |
| **Member / Patron** | [ ] | [ ] | [ ] | [ ] | [ ] | [ ] |

*\* Note on Separation of Duties: Even with `Procurement.Approve` permission, users are cryptographically and server-side prevented from reviewing or approving their own purchase requests.*
