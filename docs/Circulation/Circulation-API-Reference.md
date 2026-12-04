# Circulation API Reference
## RESTful Endpoints Specification
### Enterprise Multi-Tenant Library Management System

Base Route: `/api/v1/circulation`  
Authentication: Bearer JWT Token  
Tenant Context: Required (`X-Tenant-ID` header or JWT tenant claim)

---

## 1. Summary of Endpoints

| Route | Method | Required Permission | Description |
| :--- | :---: | :--- | :--- |
| `/api/v1/circulation/issue` | `POST` | `Circulation.Issue` | Check out a book copy to an eligible patron. |
| `/api/v1/circulation/return` | `POST` | `Circulation.Return` | Check in a returned book copy and record condition inspection. |
| `/api/v1/circulation/renew` | `POST` | `Circulation.Renew` | Extend an active loan's due date. |
| `/api/v1/circulation/loans` | `GET` | `Circulation.View` | Query paginated list of all loans with flexible filters. |
| `/api/v1/circulation/loans/{id}` | `GET` | `Circulation.View` | Get loan details including renewals and return inspection. |
| `/api/v1/circulation/loans/active` | `GET` | `Circulation.View` | Retrieve paginated list of currently active loans. |
| `/api/v1/circulation/loans/overdue` | `GET` | `Circulation.View` | Retrieve paginated list of loans past their due date. |
| `/api/v1/circulation/loans/member/{memberId}` | `GET` | `Circulation.View` | Get all active and overdue loans for a specific member. |
| `/api/v1/circulation/stats` | `GET` | `Circulation.View` | Get circulation metrics (active, overdue, daily totals). |
| `/api/v1/circulation/process-overdue` | `POST` | `Circulation.Manage` | Execute batch transition for loans past due date. |

---

## 2. Endpoint Details

### 2.1 Issue Book
`POST /api/v1/circulation/issue`

#### Request Body (`IssueBookRequest`):
```json
{
  "memberId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "memberBarcodeOrNumber": "MEM-2026-00001",
  "bookCopyId": "7ca85f64-5717-4562-b3fc-2c963f66afa7",
  "copyBarcode": "BAR-001234",
  "branchId": "1ca85f64-5717-4562-b3fc-2c963f66afa1",
  "dueDateOverride": null,
  "notes": "Desk checkout"
}
```

#### Success Response (`200 OK`):
```json
{
  "id": "9aa85f64-5717-4562-b3fc-2c963f66afa9",
  "tenantId": "11111111-1111-1111-1111-111111111111",
  "memberId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "memberName": "Ada Lovelace",
  "membershipNumber": "MEM-2026-00001",
  "memberEmail": "ada@analytical.org",
  "bookCopyId": "7ca85f64-5717-4562-b3fc-2c963f66afa7",
  "copyBarcode": "BAR-001234",
  "bookTitle": "Clean Architecture",
  "branchId": "1ca85f64-5717-4562-b3fc-2c963f66afa1",
  "branchName": "Main Library",
  "issueDateUtc": "2026-11-27T08:00:00Z",
  "dueDateUtc": "2026-12-11T08:00:00Z",
  "renewalCount": 0,
  "maxRenewalsAllowed": 2,
  "status": "Active",
  "isOverdue": false,
  "overdueDays": 0,
  "issuedBy": "librarian_1"
}
```

---

### 2.2 Return Book
`POST /api/v1/circulation/return`

#### Request Body (`ReturnBookRequest`):
```json
{
  "loanId": "9aa85f64-5717-4562-b3fc-2c963f66afa9",
  "copyBarcode": "BAR-001234",
  "conditionOnReturn": "Good",
  "damageNoted": false,
  "damageFee": 0.00,
  "notes": "Returned in perfect condition"
}
```

---

### 2.3 Renew Loan
`POST /api/v1/circulation/renew`

#### Request Body (`RenewLoanRequest`):
```json
{
  "loanId": "9aa85f64-5717-4562-b3fc-2c963f66afa9",
  "copyBarcode": "BAR-001234",
  "newDueDateOverride": null,
  "notes": "Patron phoned in"
}
```

---

### 2.4 Circulation Statistics
`GET /api/v1/circulation/stats?branchId={branchId}`

#### Success Response (`200 OK`):
```json
{
  "totalActiveLoans": 42,
  "totalOverdueLoans": 3,
  "totalReturnedToday": 14,
  "totalIssuedToday": 18,
  "totalRenewedToday": 6
}
```
