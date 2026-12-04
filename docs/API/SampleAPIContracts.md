# Representative API Contract Samples (Illustrative DTOs)

## 1. Authentication Contract Sample

### `POST /api/v1/auth/login`
```json
// Request
{
  "email": "librarian@oxford.edu",
  "password": "SecurePassword123!"
}

// Response (HTTP 200 OK)
{
  "success": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5c...",
    "refreshToken": "e4f89102-bc32-4122-99a1-893412984123",
    "expiresInMinutes": 30,
    "user": {
      "id": "01934f8e-7112-789a-bc01-923481230192",
      "fullName": "Sarah Jenkins",
      "email": "librarian@oxford.edu",
      "tenantIdentifier": "oxford",
      "branchId": "01934f8e-0000-0000-0000-000000000002",
      "permissions": ["Circulation.Issue", "Circulation.Return", "Books.View"]
    }
  }
}
```

---

## 2. Book Issue Contract Sample

### `POST /api/v1/circulation/issue`
```json
// Headers:
// Authorization: Bearer {token}
// Idempotency-Key: a192384f-b123-4567-890a-bcdef0123456

// Request
{
  "memberId": "01934f8e-8812-789a-bc01-923481230193",
  "copyBarcode": "BAR-883921"
}

// Response (HTTP 201 Created)
{
  "success": true,
  "data": {
    "loanId": "01934f8e-9912-789a-bc01-923481230194",
    "bookTitle": "Clean Architecture: A Craftsman's Guide",
    "accessionNumber": "AC-100234",
    "issuedAt": "2026-11-26T11:25:30Z",
    "dueAt": "2026-12-10T23:59:59Z",
    "receiptNumber": "LMS-LN-2026-00842"
  },
  "message": "Book issued successfully."
}
```

---

## 3. Book Return Contract Sample

### `POST /api/v1/circulation/return`
```json
// Request
{
  "copyBarcode": "BAR-883921",
  "condition": "Good",
  "damageFee": null,
  "notes": "Returned at circulation desk."
}

// Response (HTTP 200 OK)
{
  "success": true,
  "data": {
    "loanId": "01934f8e-9912-789a-bc01-923481230194",
    "returnedAt": "2026-11-26T11:30:00Z",
    "isOverdue": false,
    "fineAssessed": 0.00,
    "holdAllocated": true,
    "holdMessage": "Copy allocated to next member in reservation queue."
  },
  "message": "Book returned successfully."
}
```

---

## 4. Fine Payment Contract Sample

### `POST /api/v1/finance/payments`
```json
// Request
{
  "memberId": "01934f8e-8812-789a-bc01-923481230193",
  "amount": 10.00,
  "paymentMethod": "Cash",
  "transactionReference": "MANUAL-DESK-092"
}

// Response (HTTP 201 Created)
{
  "success": true,
  "data": {
    "paymentId": "01934f8e-aa12-789a-bc01-923481230195",
    "receiptNumber": "RCP-2026-000492",
    "amountPaid": 10.00,
    "remainingBalance": 0.00,
    "paidAt": "2026-11-26T11:35:00Z"
  },
  "message": "Payment recorded successfully."
}
```
