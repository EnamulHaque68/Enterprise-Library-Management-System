# Authentication REST API Reference

## 1. Overview & Endpoints

All authentication endpoints are hosted under `/api/v1/auth/`:

| Method | Endpoint | Authorization | Description |
|---|---|---|---|
| `POST` | `/api/v1/auth/login` | Anonymous | Authenticates user credentials and issues JWT and Refresh Token. |
| `POST` | `/api/v1/auth/refresh` | Anonymous | Rotates refresh token and issues fresh JWT access token. |
| `POST` | `/api/v1/auth/logout` | Anonymous / Optional Auth | Revokes the specified refresh token. |
| `POST` | `/api/v1/auth/logout-all` | `[Authorize]` | Revokes all active sessions for the authenticated user. |
| `POST` | `/api/v1/auth/forgot-password` | Anonymous | Requests self-service password reset link. |
| `POST` | `/api/v1/auth/reset-password` | Anonymous | Completes password reset using cryptographic token. |
| `POST` | `/api/v1/auth/change-password` | `[Authorize]` | Changes password for authenticated user and revokes sessions. |
| `POST` | `/api/v1/auth/verify-email` | Anonymous | Confirms user email address using verification token. |
| `POST` | `/api/v1/auth/resend-verification` | Anonymous | Dispatches a fresh email verification link. |
| `GET` | `/api/v1/auth/me` | `[Authorize]` | Returns profile details and permissions of current user. |

---

## 2. Request & Response Schemas

### Login Request
```json
{
  "usernameOrEmail": "librarian@stanford.edu",
  "password": "Password123!",
  "tenantId": "90000000-0000-0000-0000-000000000001"
}
```

### Login Success Response (HTTP 200 OK)
```json
{
  "succeeded": true,
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "X4bL7q2v...",
  "expiresAtUtc": "2026-11-26T15:30:00Z",
  "user": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "tenantId": "90000000-0000-0000-0000-000000000001",
    "branchId": "80000000-0000-0000-0000-000000000001",
    "username": "librarian1",
    "email": "librarian@stanford.edu",
    "firstName": "Jane",
    "lastName": "Doe",
    "roles": ["Librarian"],
    "permissions": ["Catalog.View", "Catalog.Manage", "Circulation.Issue"]
  },
  "message": "Authentication successful."
}
```
