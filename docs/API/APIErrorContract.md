# API Error Contract Specification (RFC 7807)

## 1. ProblemDetails Response Specification

All API errors return a standard RFC 7807 `application/problem+json` response body. This guarantees consistent, predictable error parsing in the Angular frontend HTTP error interceptor:

```json
{
  "type": "https://errors.lms.enterprise/business-rule-violation",
  "title": "Business Rule Violation",
  "status": 400,
  "errorCode": "CIRCULATION_MEMBER_SUSPENDED",
  "detail": "Member 'M-10293' is currently suspended and cannot borrow books.",
  "instance": "/api/v1/circulation/issue",
  "correlationId": "c6238b14-0418-45ec-9df2-47515eec5648",
  "errors": {
    "memberId": ["Account is suspended due to unpaid fines exceeding threshold."]
  },
  "timestamp": "2026-11-26T11:25:00Z"
}
```

---

## 2. Standardized Error Codes Dictionary

| Error Code | HTTP Status | Meaning & Cause |
| :--- | :---: | :--- |
| `VALIDATION_FAILED` | 400 | FluentValidation rule failure on incoming command/query. |
| `CIRCULATION_COPY_NOT_AVAILABLE` | 400 | Copy is in `Issued`, `Lost`, `Damaged`, or `Maintenance` status. |
| `CIRCULATION_LOAN_LIMIT_EXCEEDED` | 400 | Member has reached maximum active borrowing quota. |
| `CIRCULATION_MEMBER_SUSPENDED` | 400 | Member account is administratively suspended or expired. |
| `CIRCULATION_RENEWAL_BLOCKED` | 400 | Active reservation waitlist exists for this title. |
| `RESOURCE_NOT_FOUND` | 404 | Entity does not exist within the active tenant partition. |
| `IDENTIFIER_CONFLICT` | 409 | Duplicate accession number, barcode, or member code within tenant. |
| `CONCURRENCY_CONFLICT` | 409 | `RowVersion` mismatch; resource was modified concurrently by another user. |
| `TENANT_SUSPENDED` | 403 | Institution tenant subscription is currently inactive or suspended. |
| `BRANCH_ACCESS_DENIED` | 403 | Staff user attempted action on an unauthorized branch facility. |
| `RATE_LIMIT_EXCEEDED` | 429 | Client exceeded allowed request threshold. |
