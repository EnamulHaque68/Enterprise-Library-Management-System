# Member Portal API Reference

All endpoints reside under the base route: `/api/v1/member-portal`
All endpoints require HTTP header: `Authorization: Bearer <jwt-token>`

---

## 1. Dashboard & Profile Endpoints

### 1.1 `GET /api/v1/member-portal/dashboard`
Returns aggregated patron metrics and active borrowing status.
- **Response**: `200 OK` -> `MemberDashboardDto`
  - `memberId`: GUID
  - `fullName`: string
  - `email`: string
  - `membershipNumber`: string
  - `membershipTypeName`: string
  - `activeLoansCount`: int
  - `overdueLoansCount`: int
  - `activeReservationsCount`: int
  - `readyForPickupReservationsCount`: int
  - `outstandingFineBalance`: decimal
  - `unreadNotificationsCount`: int
  - `recentLoans`: LoanDto[]
  - `activeReservations`: ReservationDto[]

### 1.2 `GET /api/v1/member-portal/profile`
Returns patron personal information, membership records, and cards on file.
- **Response**: `200 OK` -> `MemberProfileDto`

### 1.3 `PUT /api/v1/member-portal/profile`
Updates permitted patron fields (phone number, mailing address).
- **Body**: `UpdateMyProfileRequest`
  - `phoneNumber`: string?
  - `address`: string?
- **Response**: `200 OK` -> `MemberProfileDto`

### 1.4 `GET /api/v1/member-portal/membership`
Returns tier rules, borrowing limits, renewal history, and status change log.
- **Response**: `200 OK` -> `MemberMembershipInfoDto`

---

## 2. Loans & Renewals Endpoints

### 2.1 `GET /api/v1/member-portal/loans/active`
Returns all active physical loans for the patron.
- **Response**: `200 OK` -> `IReadOnlyList<LoanDto>`

### 2.2 `GET /api/v1/member-portal/loans/history?pageNumber=1&pageSize=10`
Returns paginated history of returned loans.
- **Response**: `200 OK` -> `PagedList<LoanDto>`

### 2.3 `POST /api/v1/member-portal/loans/{loanId}/renew`
Requests renewal of a currently borrowed item.
- **Body**: `RenewMyLoanRequest` (optional `notes`)
- **Response**: `200 OK` -> `LoanDto` (updated with new due date)

---

## 3. Reservations Endpoints

### 3.1 `GET /api/v1/member-portal/reservations/active`
Returns active holds with queue positions and pickup readiness.
- **Response**: `200 OK` -> `IReadOnlyList<ReservationDto>`

### 3.2 `GET /api/v1/member-portal/reservations/history?pageNumber=1&pageSize=10`
Returns historical fulfilled, expired, or cancelled holds.
- **Response**: `200 OK` -> `PagedList<ReservationDto>`

### 3.3 `POST /api/v1/member-portal/reservations`
Places a new reservation on a book title.
- **Body**: `CreateMyReservationRequest` (`bookId`, `pickupBranchId?`, `notes?`)
- **Response**: `200 OK` -> `ReservationDto`

### 3.4 `POST /api/v1/member-portal/reservations/{reservationId}/cancel`
Cancels an active hold.
- **Body**: `CancelMyReservationRequest` (`reason?`)
- **Response**: `200 OK` -> `ReservationDto`

---

## 4. Fines & Payments Endpoints

### 4.1 `GET /api/v1/member-portal/fines/summary`
Returns total balance due and unpaid fine counts.
- **Response**: `200 OK` -> `MemberFinancialSummaryDto`

### 4.2 `GET /api/v1/member-portal/fines/outstanding`
Returns itemized unpaid fine charges.
- **Response**: `200 OK` -> `IReadOnlyList<FineChargeDto>`

### 4.3 `GET /api/v1/member-portal/payments/history?pageNumber=1&pageSize=10`
Returns paginated payment transactions.
- **Response**: `200 OK` -> `PagedList<PaymentDto>`

### 4.4 `GET /api/v1/member-portal/payments/{paymentId}/receipt`
Returns official printable payment receipt with line allocations.
- **Response**: `200 OK` -> `PaymentReceiptDto`

---

## 5. Notifications & Security Endpoints

### 5.1 `GET /api/v1/member-portal/notifications?pageNumber=1&pageSize=20&unreadOnly=false`
Returns paginated in-app notices.
- **Response**: `200 OK` -> `PagedList<NotificationDto>`

### 5.2 `GET /api/v1/member-portal/notifications/unread-count`
Returns unread notice count for header badge.
- **Response**: `200 OK` -> `{ count: int }`

### 5.3 `POST /api/v1/member-portal/notifications/{notificationId}/read`
Marks a notice as read.
- **Response**: `200 OK` -> `bool`

### 5.4 `POST /api/v1/member-portal/notifications/mark-all-read`
Marks all notices as read.
- **Response**: `200 OK` -> `int`

### 5.5 `GET /api/v1/member-portal/notifications/preferences`
Returns channel matrix preferences.
- **Response**: `200 OK` -> `IReadOnlyCollection<NotificationPreferenceDto>`

### 5.6 `PUT /api/v1/member-portal/notifications/preferences`
Updates channel matrix preferences.
- **Body**: `BatchUpdatePreferencesRequest`
- **Response**: `200 OK` -> `bool`

### 5.7 `POST /api/v1/member-portal/security/change-password`
Updates patron account password after validating current password.
- **Body**: `ChangePasswordRequest` (`currentPassword`, `newPassword`)
- **Response**: `200 OK` -> `bool`
