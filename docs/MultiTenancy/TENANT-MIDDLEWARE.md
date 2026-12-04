# Tenant Resolution Middleware

## 1. Pipeline Positioning & Responsibilities

`TenantResolutionMiddleware` executes early in the ASP.NET Core request pipeline, immediately after `CorrelationIdMiddleware` and before endpoint authorization and MVC routing:

```
Request Pipeline Order:
1. ExceptionHandlingMiddleware     (Global RFC 7807 error translation)
2. CorrelationIdMiddleware         (Generates & tracks X-Correlation-Id)
3. Routing Middleware              (Endpoint resolution)
4. CORS Middleware                 (Pre-flight handling)
5. TenantResolutionMiddleware      <--- [Resolves & enforces tenant isolation]
6. Authentication & Authorization  (Validates credentials & RBAC permissions)
7. Controller / Endpoint Handlers  (Business logic execution)
```

---

## 2. Middleware Execution Workflow

```mermaid
flowchart TD
    A["HTTP Request Received"] --> B{"Is Public Path?<br/>(/health, /swagger, /system/info)"}
    B -- Yes --> C["Bypass Resolution -> Next()"]
    B -- No --> D["Execute Composite Resolver"]
    D --> E{"Tenant Resolved?"}
    E -- No --> F["Allow Anonymous / Unresolved Request -> Next()"]
    E -- Yes --> G["Query ITenantStore for Tenant Info"]
    G --> H{"Tenant Exists?"}
    H -- No --> I["Return HTTP 400 Bad Request<br/>(ProblemDetails)"]
    H -- Yes --> J{"Is Tenant Active?<br/>(Check Suspended / Inactive)"}
    J -- Suspended/Inactive --> K["Return HTTP 403 Forbidden<br/>(ProblemDetails: Tenant Suspended)"]
    J -- Active --> L["Populate Scoped ITenantContext"]
    L --> M["Inject Response Header:<br/>X-Tenant-Id: {guid}"]
    M --> N["Invoke Next Middleware -> Next()"]
```

---

## 3. Public Path Exemptions

To ensure system health checks, infrastructure monitors, and API documentation are accessible without tenant identifiers, the middleware provides clean path bypasses:

- `/health/live` and `/health/ready`
- `/swagger` and OpenAPI discovery endpoints
- `/api/v1/system/info` and `/api/v1/system/status`
- `/favicon.ico`

---

## 4. Error Responses (RFC 7807)

### Suspended Tenant (HTTP 403 Forbidden)
```json
{
  "type": "https://tools.ietf.org/html/rfc7807",
  "title": "Tenant Suspended",
  "status": 403,
  "detail": "The tenant organization is currently suspended. Access is prohibited.",
  "instance": "/api/v1/catalog/books"
}
```

### Invalid Tenant Identifier (HTTP 400 Bad Request)
```json
{
  "type": "https://tools.ietf.org/html/rfc7807",
  "title": "Invalid Tenant",
  "status": 400,
  "detail": "The specified tenant identifier could not be verified.",
  "instance": "/api/v1/catalog/books"
}
```
