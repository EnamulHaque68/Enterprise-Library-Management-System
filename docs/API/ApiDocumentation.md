# API Standards & Architectural Conventions

## 1. RESTful Standards & URI Conventions

All API endpoints follow standardized RESTful guidelines:
- **Base Route**: `/api/v1/{module-resource}`
- **Protocol**: HTTPS in all environments
- **Data Format**: `application/json` (UTF-8 encoding)
- **Casing**: `camelCase` for JSON property names; `kebab-case` for route segments (e.g. `/api/v1/book-copies`).

---

## 2. Standard Response Envelope & Error Contracts

### 2.1 Success Response Envelope
All query and command results return standard payloads or structured envelopes for collections:

```json
{
  "success": true,
  "data": { ... },
  "message": "Operation completed successfully.",
  "timestamp": "2026-11-24T06:00:00Z"
}
```

### 2.2 Standard Paginated Collection Envelope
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
  "timestamp": "2026-11-24T06:00:00Z"
}
```

### 2.3 Standard Error Contract (RFC 7807 Problem Details Compatible)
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
    "copyId": ["Copy is not in Available status."]
  },
  "timestamp": "2026-11-24T06:00:00Z"
}
```

---

## 3. Standard HTTP Status Codes

| Code | Meaning | Usage |
| :--- | :--- | :--- |
| **200 OK** | Success | Query executed successfully; update completed returning updated resource. |
| **201 Created** | Created | Resource created successfully (includes `Location` header). |
| **204 No Content** | Deleted / Void | Action completed without body payload. |
| **400 Bad Request** | Business / Validation Failure | FluentValidation failed or domain rule prevented execution. |
| **401 Unauthorized** | Missing / Invalid Token | Missing Bearer token or token expired. |
| **403 Forbidden** | Insufficient Permissions | User lacks permission or branch access scope. |
| **404 Not Found** | Resource Missing | Requested entity does not exist within the current tenant. |
| **409 Conflict** | Concurrency Conflict | Entity was modified concurrently (`DbUpdateConcurrencyException`). |
| **429 Too Many Requests** | Rate Limit Exceeded | Client exceeded login or query throttle limit. |
| **500 Internal Error** | Unhandled Server Error | Monitored with correlation ID; no internal stack trace leaked. |

