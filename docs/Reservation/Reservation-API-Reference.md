# Reservation API Reference
## Module M09 — Reservation & Queue Management
### Enterprise Multi-Tenant Library Management System

---

## Base URL
`/api/v1/reservations`

All endpoints require authentication (`Bearer <jwt>`) and an active tenant context (`X-Tenant-Id` header).

---

## Endpoints

### 1. Place a Reservation
- **Route**: `POST /api/v1/reservations`
- **Permission**: `Reservations.Create`
- **Request Body**:
  ```json
  {
    "bookId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "memberId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "memberBarcodeOrNumber": null,
    "branchId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "notes": "Patron request via circulation desk"
  }
  ```
- **Response**: `201 Created` with `ReservationDto`.

### 2. Get Paged Reservations
- **Route**: `GET /api/v1/reservations`
- **Permission**: `Reservations.View`
- **Query Parameters**:
  - `searchTerm` (string): Search patron name, membership number, or book title.
  - `bookId` (GUID): Filter by title.
  - `memberId` (GUID): Filter by patron.
  - `branchId` (GUID): Filter by pickup branch.
  - `status` (string): Queued, ReadyForPickup, Fulfilled, Cancelled, Expired.
  - `pageNumber` (int, default 1).
  - `pageSize` (int, default 10).
- **Response**: `200 OK` with `PagedList<ReservationDto>`.

### 3. Get Reservation Details
- **Route**: `GET /api/v1/reservations/{id}`
- **Permission**: `Reservations.View`
- **Response**: `200 OK` with `ReservationDetailDto` (including hold history).

### 4. Allocate Copy to Reservation
- **Route**: `POST /api/v1/reservations/{id}/allocate`
- **Permission**: `Reservations.Allocate`
- **Request Body**:
  ```json
  {
    "bookCopyId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "copyBarcode": "BAR-00123",
    "holdDurationDays": 3,
    "notes": "Staged on shelf A-12"
  }
  ```
- **Response**: `200 OK` with `ReservationDto`.

### 5. Fulfill Reservation (Checkout)
- **Route**: `POST /api/v1/reservations/{id}/fulfill`
- **Permission**: `Reservations.Fulfill`
- **Request Body**:
  ```json
  {
    "dueDateOverride": null,
    "notes": "Checked out at hold shelf"
  }
  ```
- **Response**: `200 OK` with `LoanDto`.

### 6. Cancel Reservation
- **Route**: `POST /api/v1/reservations/{id}/cancel`
- **Permission**: `Reservations.Cancel`
- **Request Body**:
  ```json
  {
    "reason": "Patron no longer requires this title"
  }
  ```
- **Response**: `200 OK` with `ReservationDto`.

### 7. Get Title Queue Summary
- **Route**: `GET /api/v1/reservations/queue/{bookId}`
- **Permission**: `Reservations.View`
- **Response**: `200 OK` with `ReservationQueueSummaryDto`.

### 8. Get Ready for Pickup Holds
- **Route**: `GET /api/v1/reservations/ready-for-pickup`
- **Permission**: `Reservations.View`
- **Query Parameters**: `branchId` (optional GUID).
- **Response**: `200 OK` with `IReadOnlyList<ReservationDto>`.

### 9. Get Reservation Statistics
- **Route**: `GET /api/v1/reservations/stats`
- **Permission**: `Reservations.View`
- **Response**: `200 OK` with `ReservationStatsDto`.

### 10. Process Expired Holds (Maintenance Sweep)
- **Route**: `POST /api/v1/reservations/process-expired`
- **Permission**: `Reservations.Manage`
- **Response**: `200 OK` with count of processed expired holds.
