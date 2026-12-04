# API Architecture Design & Standards

## 1. RESTful Standards & URI Conventions

All API endpoints across the 25 modules follow standardized RESTful guidelines:
- **Base URI**: `/api/v1/{module-resource}`
- **Protocol**: HTTPS / TLS 1.3 in all environments.
- **Payload Format**: `application/json` (UTF-8).
- **Casing Convention**: `camelCase` for JSON property names; `kebab-case` for route segments (e.g. `/api/v1/book-copies`).
- **HTTP Verbs**:
  - `GET`: Read resource or collection (safe, idempotent).
  - `POST`: Create resource or execute an explicit business command (e.g. `POST /api/v1/circulation/loans/issue`).
  - `PUT`: Complete idempotent resource replacement.
  - `PATCH`: Partial state update.
  - `DELETE`: Soft-delete or archive resource.

---

## 2. Response Envelopes & Error Contracts

### 2.1 Standard Single Resource Response
```json
{
  "success": true,
  "data": {
    "id": "01934f8e-7112-789a-bc01-923481230192",
    "accessionNumber": "AC-100234",
    "barcode": "BAR-883921",
    "status": "Available",
    "branchName": "Central Library"
  },
  "message": "Copy retrieved successfully.",
  "timestamp": "2026-11-26T11:20:00Z"
}
```

### 2.2 Standard Paginated Collection Response
```json
{
  "success": true,
  "data": [ ... ],
  "pagination": {
    "page": 1,
    "pageSize": 25,
    "totalCount": 1420,
    "totalPages": 57,
    "hasNextPage": true,
    "hasPreviousPage": false
  },
  "timestamp": "2026-11-26T11:20:00Z"
}
```

### 2.3 RFC 7807 ProblemDetails Error Contract
```json
{
  "type": "https://errors.lms.enterprise/business-rule-violation",
  "title": "Business Rule Violation",
  "status": 400,
  "errorCode": "CIRCULATION_BOOK_NOT_AVAILABLE",
  "detail": "BookCopy with Accession 'AC-100234' is currently in 'Issued' status and cannot be issued.",
  "instance": "/api/v1/circulation/loans/issue",
  "correlationId": "c6238b14-0418-45ec-9df2-47515eec5648",
  "errors": {
    "barcode": ["Copy is already on an active loan."]
  },
  "timestamp": "2026-11-26T11:20:00Z"
}
```

---

## 3. Idempotency & Rate Limiting

1. **Idempotency Header**: Sensitive mutation endpoints (`POST /api/v1/circulation/loans/issue`, `POST /api/v1/finance/payments`) accept an optional `Idempotency-Key` (UUIDv4). Handlers cache processed results in Redis for 120 seconds to prevent double-processing.
2. **Rate Limiting**:
   - Authentication endpoints (`/api/v1/auth/login`): 5 requests per minute per IP.
   - Public OPAC endpoints (`/api/v1/opac/*`): 100 requests per minute per IP.
   - Authenticated internal APIs: 600 requests per minute per authenticated user.
