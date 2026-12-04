# Security Headers & Transport Security

## 1. Header Enforcement Policy

`SecurityHeadersMiddleware` injects mandatory enterprise security headers on all HTTP responses:

| Header | Configured Value | Protective Mechanism |
|---|---|---|
| **`X-Content-Type-Options`** | `nosniff` | Prevents MIME-type sniffing attacks. |
| **`X-Frame-Options`** | `DENY` | Defends against clickjacking by forbidding embedding in `<iframe>`. |
| **`X-XSS-Protection`** | `0` | Disables legacy buggy XSS filters in favor of CSP. |
| **`Referrer-Policy`** | `strict-origin-when-cross-origin` | Protects sensitive URL query parameters from leaking across external origins. |
| **`Permissions-Policy`** | `camera=(), microphone=(), geolocation=()` | Restricts browser features and hardware access. |
| **`Content-Security-Policy`** | `default-src 'self'; frame-ancestors 'none';` | Restricts script sources and prevents frame injection. |

---

## 2. Transport Layer Security (TLS)

- Production environments enforce **TLS 1.3** and HTTP Strict Transport Security (`HSTS` with `max-age=31536000; includeSubDomains; preload`).
- Local development permits non-HTTPS loopback requests while maintaining security header injection.
