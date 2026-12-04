# REST API Standards & Design Conventions

## 1. Architectural Principles

All Web API endpoints in the LMS Modular Monolith adhere strictly to these conventions:
- **Protocol**: HTTPS / TLS 1.3 only.
- **Base URI**: `/api/v1/{module-resource}`.
- **Format**: JSON payloads formatted in `camelCase`. URL path parameters formatted in `kebab-case`.
- **Statelessness**: Zero server-side session affinity; every request contains full context via JWT Bearer tokens and resolved `ITenantContext`.
- **HTTP Methods**: Strict adherence to semantics (`GET` for read, `POST` for command/create, `PUT` for complete update, `PATCH` for partial update, `DELETE` for soft delete).
- **HTTP Status Codes**:
  - `200 OK`: Successful query or update.
  - `201 Created`: Successful creation with `Location` header.
  - `204 No Content`: Successful void action.
  - `400 Bad Request`: Validation failure or domain rule violation.
  - `401 Unauthorized`: Missing or invalid JWT.
  - `403 Forbidden`: Permission or branch scope clearance failure.
  - `404 Not Found`: Target resource missing within current tenant.
  - `409 Conflict`: Concurrency token mismatch or unique identifier collision.
  - `429 Too Many Requests`: Rate limit throttle reached.
  - `500 Internal Server Error`: Unhandled crash; logs correlation ID; hides stack trace.
