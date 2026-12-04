# Financial API Reference
## Module M10 — Fines, Charges & Payments
### Enterprise Multi-Tenant Library Management System

---

## Base URL
`/api/v1/finance`

All endpoints require authentication (`Bearer <jwt>`) and an active tenant context (`X-Tenant-Id` header).

---

## Endpoints

### 1. Assess a Fine or Charge
- **Route**: `POST /api/v1/finance/fines`
- **Permission**: `Finance.Assess`
- **Request Body**:
  ```json
  {
    "memberId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "memberBarcodeOrNumber": null,
    "loanId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "amount": 15.00,
    "reason": "Damage",
    "description": "Torn cover page",
    "notes": "Assessed upon return"
  }
  ```
- **Response**: `201 Created` with `FineChargeDto`.

### 2. Waive / Adjust a Fine
- **Route**: `POST /api/v1/finance/fines/{id}/waive`
- **Permission**: `Finance.Waive`
- **Request Body**:
  ```json
  {
    "amount": 5.00,
    "reason": "Administrative student waiver",
    "adjustmentType": "Waiver"
  }
  ```
- **Response**: `200 OK` with `FineChargeDto`.

### 3. Record a Payment
- **Route**: `POST /api/v1/finance/payments`
- **Permission**: `Finance.Collect`
- **Request Body**:
  ```json
  {
    "memberId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "memberBarcodeOrNumber": null,
    "amount": 25.00,
    "paymentMethod": "Cash",
    "transactionReference": "POS-AUTH-9912",
    "notes": "Paid at circulation desk",
    "specificFineChargeId": null
  }
  ```
- **Response**: `201 Created` with `PaymentDto`.

### 4. Get Paged Fines
- **Route**: `GET /api/v1/finance/fines`
- **Permission**: `Finance.View`
- **Query Parameters**:
  - `searchTerm` (string): Search patron name, membership #, or title.
  - `memberId` (GUID): Filter by patron.
  - `loanId` (GUID): Filter by loan.
  - `reason` (string): Overdue, Damage, LostBook, CardReplacement, Other.
  - `status` (string): Unpaid, PartiallyPaid, Paid, Waived.
  - `unpaidOnly` (bool): If true, returns only outstanding balances.
  - `pageNumber` (int, default 1).
  - `pageSize` (int, default 10).
- **Response**: `200 OK` with `PagedList<FineChargeDto>`.

### 5. Get Fine Details
- **Route**: `GET /api/v1/finance/fines/{id}`
- **Permission**: `Finance.View`
- **Response**: `200 OK` with `FineChargeDetailDto` (includes allocations & adjustments).

### 6. Get Outstanding Fines by Member
- **Route**: `GET /api/v1/finance/fines/member/{memberId}/outstanding`
- **Permission**: `Finance.View`
- **Response**: `200 OK` with `IReadOnlyList<FineChargeDto>`.

### 7. Get Member Financial Summary
- **Route**: `GET /api/v1/finance/fines/member/{memberId}/summary`
- **Permission**: `Finance.View`
- **Response**: `200 OK` with `MemberFinancialSummaryDto`.

### 8. Calculate Overdue Fine Simulation
- **Route**: `GET /api/v1/finance/calculate-overdue/{loanId}`
- **Permission**: `Finance.View`
- **Query Parameters**: `returnDateUtc` (optional datetime).
- **Response**: `200 OK` with `FineCalculationResultDto`.

### 9. Get Paged Payments
- **Route**: `GET /api/v1/finance/payments`
- **Permission**: `Finance.View`
- **Query Parameters**: `searchTerm`, `memberId`, `paymentMethod`, `startDateUtc`, `endDateUtc`, `pageNumber`, `pageSize`.
- **Response**: `200 OK` with `PagedList<PaymentDto>`.

### 10. Get Receipt by Payment ID
- **Route**: `GET /api/v1/finance/receipts/{paymentId}`
- **Permission**: `Finance.View`
- **Response**: `200 OK` with `PaymentReceiptDto`.

### 11. Get Receipt by Number
- **Route**: `GET /api/v1/finance/receipts/number/{receiptNumber}`
- **Permission**: `Finance.View`
- **Response**: `200 OK` with `PaymentReceiptDto`.

### 12. Get Financial Statistics
- **Route**: `GET /api/v1/finance/stats`
- **Permission**: `Finance.View`
- **Response**: `200 OK` with `FinanceStatsDto`.
