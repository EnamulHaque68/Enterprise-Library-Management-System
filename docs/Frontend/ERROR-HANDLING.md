# Frontend Error Handling & ProblemDetails Mapping
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 04 (Angular Frontend Foundation)*

---

## 1. RFC 7807 ProblemDetails Integration

The LMS frontend maps ASP.NET Core RFC 7807 ProblemDetails error payloads into user-facing notifications:

```typescript
export interface ProblemDetails {
  type?: string;
  title: string;
  status: number;
  detail?: string;
  instance?: string;
  correlationId?: string;
  tenantId?: string;
  errors?: ValidationErrorDetail[];
}
```

---

## 2. HTTP Status Code Handling Matrix

| HTTP Status | Interpretation | Frontend Action | User Notification |
| :--- | :--- | :--- | :--- |
| **400 Bad Request** | Validation failed | Extract property errors from `errors` array | `ToastService.error(validationSummary, 'Validation Failed')` |
| **401 Unauthorized** | Session expired | Redirect to `/unauthorized` or `/auth/login` | `ToastService.warning('Please sign in again.')` |
| **403 Forbidden** | Insufficient permissions | Block operation or navigate to `/forbidden` | `ToastService.error('Access Forbidden')` |
| **404 Not Found** | Missing resource | Display empty state or 404 banner | `ToastService.warning(problem.detail || 'Not Found')` |
| **409 Conflict** | Concurrency conflict | Prevent state overwrite | `ToastService.warning('A data conflict occurred.')` |
| **422 Unprocessable** | Domain rule violation | Display domain error description | `ToastService.error(problem.detail, 'Rule Violation')` |
| **500 Server Error** | Internal failure | Render error state with trace ID | `ToastService.error('Server error. (Ref: ' + correlationId + ')')` |
