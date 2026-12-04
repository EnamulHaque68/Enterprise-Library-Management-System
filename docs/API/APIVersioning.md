# API Versioning Policy

## 1. URL Path Versioning Convention

The LMS platform enforces **URL Path Versioning**:
- Format: `/api/v{major}/{resource}`
- Current Baseline: `/api/v1/`

### Justification:
- Explicit in HTTP logs, API documentation, and OpenAPI schemas.
- Easy to route in Nginx and reverse proxies.
- Zero ambiguity in client code (Angular environment file sets `apiUrl: 'https://api.lms.domain.com/api/v1'`).

---

## 2. Breaking vs Non-Breaking Change Rules

### Non-Breaking Changes (Same Version: `/api/v1`):
- Adding a new optional property to request payloads.
- Adding a new property to response envelopes.
- Adding a new endpoint route.

### Breaking Changes (Requires New Version: `/api/v2`):
- Renaming or removing a field from request or response contracts.
- Changing field data types or formatting (e.g. integer to string).
- Changing HTTP status codes for a defined business scenario.

*Old versions remain supported for at least 12 months with deprecation headers before retirement.*
