# Email Verification Workflow

## 1. Verification Strategy

Email verification ensures that patron and staff accounts correspond to verified institutional communication channels:

- **Verification Token**: 32-byte cryptographic random hex token stored in `identity.Users.EmailVerificationToken`.
- **Expiration**: Tokens are valid for 24 hours (`EmailVerificationTokenExpiresAtUtc`).
- **Single-Use Enforcement**: Upon successful verification via `POST /api/v1/auth/verify-email`, `EmailConfirmed` is set to `true`, and the token is set to `NULL`.

---

## 2. API Endpoints

### 1. Complete Verification
- **Path**: `POST /api/v1/auth/verify-email`
- **Body**: `{ "email": "patron@stanford.edu", "token": "4a7f..." }`
- **Success Response (200 OK)**:
  ```json
  { "message": "Email address has been successfully verified." }
  ```
- **Failure Response (400 Bad Request)**:
  ```json
  {
    "type": "https://tools.ietf.org/html/rfc7807",
    "title": "Email Verification Failed",
    "status": 400,
    "detail": "The verification token is invalid or expired."
  }
  ```

### 2. Resend Verification Link
- **Path**: `POST /api/v1/auth/resend-verification`
- **Body**: `{ "email": "patron@stanford.edu", "tenantId": "..." }`
- **Behavior**: Generates a fresh token, dispatches email via `IEmailService`, and returns a generic 200 OK response.
