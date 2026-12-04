# Security Architecture & Hardening Blueprint

## 1. Enterprise Security Baseline

The LMS platform implements the OWASP Top 10 security standards across all layers:

### 1.1 Transport & Communications Security
- **Strict HTTPS / TLS 1.3**: All HTTP traffic is redirected to HTTPS with HTTP Strict Transport Security (HSTS) headers enabled:
  `Strict-Transport-Security: max-age=31536000; includeSubDomains; preload`
- **Secure Response Headers**:
  - `X-Content-Type-Options: nosniff`
  - `X-Frame-Options: DENY`
  - `Content-Security-Policy: default-src 'self'; script-src 'self'; ...`
  - `Referrer-Policy: strict-origin-when-cross-origin`

### 1.2 Data Protection & Encryption
- **Encryption at Rest**: SQL Server Transparent Data Encryption (TDE) enabled on the database volume.
- **Sensitive Field Encryption**: Passwords hashed with PBKDF2/Argon2. Payment tokens and integration secrets encrypted with AES-256-GCM.
- **Log Data Privacy**: Passwords, tokens, card numbers, and PII are redacted from structured logs via Serilog destructuring masks.

### 1.3 Injection & Tampering Defense
- **SQL Injection**: 100% eliminated by exclusive use of Entity Framework Core parameterized queries and compiled queries. Raw SQL concatenation is strictly prohibited.
- **Cross-Site Scripting (XSS)**: Angular framework automatic HTML context-aware output encoding.
- **Insecure Direct Object References (IDOR)**: Mitigated by mandatory `TenantId` global query filters and explicit server-side tenant and branch ownership assertions on every resource fetch.
