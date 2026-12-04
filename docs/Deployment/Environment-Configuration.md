# ENVIRONMENT CONFIGURATION & SECRET MANAGEMENT GUIDE
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. Layered Configuration Hierarchy

The system utilizes ASP.NET Core's layered configuration provider model:
1. `appsettings.json` (Universal non-sensitive baseline defaults).
2. `appsettings.{Environment}.json` (Environment-specific overrides, e.g. `appsettings.Development.json` or `appsettings.Production.json`).
3. Operating System Environment Variables (`DOTNET_*`, `ASPNETCORE_*`, `Database__*`).
4. Enterprise Secrets Vault (Azure Key Vault / AWS Secrets Manager / HashiCorp Vault).

---

## 2. Environment Matrix Comparison

| Configuration Key | Development | Staging | Production | Secret Vault Required |
| :--- | :--- | :--- | :--- | :---: |
| `ASPNETCORE_ENVIRONMENT` | `Development` | `Staging` | `Production` | No |
| `Database__ConnectionString` | LocalDB / Docker SQL Server | Staging Managed SQL Server | Production Highly-Available SQL Cluster | **YES (Critical)** |
| `Database__MaxRetryCount` | 3 | 5 | 5 | No |
| `Database__EnableSensitiveDataLogging` | `true` | `false` | `false` | No |
| `Jwt__Issuer` | `LMS.EnterprisePlatform` | `https://staging-api.lms.domain.com` | `https://api.yourdomain.com` | No |
| `Jwt__Audience` | `LMS.EnterprisePlatform.Client`| `https://staging.lms.domain.com` | `https://app.yourdomain.com` | No |
| `Jwt__SigningKey` | Local Dev Key (32+ chars) | Staging Vault Secret | 256-bit Cryptographic Vault Secret | **YES (Critical)** |
| `Jwt__AccessTokenExpirationMinutes` | 60 | 15 | 15 | No |
| `Jwt__RefreshTokenExpirationDays` | 7 | 7 | 7 | No |
| `Cors__AllowedOrigins` | `http://localhost:4200` | `https://staging.lms.domain.com` | `https://app.yourdomain.com`, `https://*.yourdomain.com` | No |
| `Storage__Provider` | `LocalFileSystem` | `AzureBlob` / `AWS_S3` | `AzureBlob` / `AWS_S3` | No |
| `Storage__ConnectionString` | Empty / Local path | Staging Storage Key | Production Storage Key | **YES (Critical)** |
| `Redis__Configuration` | `localhost:6379` | `staging-redis:6380,ssl=True` | `prod-redis:6380,ssl=True,password=...` | **YES (High)** |
| `Email__ApiKey` | Mock / Smtp4Dev | Sandbox SendGrid Key | Production Verified SendGrid Key | **YES (High)** |

---

## 3. Secret Management Guardrails

### 3.1 Strict Prohibition of Hardcoded Credentials
- Under no circumstances should real production connection strings, passwords, private encryption keys, or third-party API tokens be stored in Git repositories.
- The `.gitignore` file enforces exclusion of `appsettings.Production.json`, `.env`, and secret credential files.
- Developers and DevOps engineers should reference `.env.example` and `appsettings.Production.example.json` as schema templates.

### 3.2 Cloud Secrets Provider Integration (Azure Key Vault / AWS Secrets Manager)
In production, environment variables can be injected at container startup or read via the cloud configuration provider:
```bash
# Example Azure App Service Secret Reference
Database__ConnectionString="@Microsoft.KeyVault(VaultName=kv-lms-prod;SecretName=SqlConnectionString)"
Jwt__SigningKey="@Microsoft.KeyVault(VaultName=kv-lms-prod;SecretName=JwtSigningKey)"
Storage__ConnectionString="@Microsoft.KeyVault(VaultName=kv-lms-prod;SecretName=StorageConnectionString)"
```

---

## 4. Production Security Hardening Checklist

- [x] **Disable Developer Exception Page**: `ASPNETCORE_ENVIRONMENT=Production` ensures `UseDeveloperExceptionPage()` is omitted. ProblemDetails envelopes return sanitized error responses.
- [x] **HTTPS Redirection**: All HTTP requests are redirected to HTTPS (Port 443) with HSTS (`Strict-Transport-Security: max-age=31536000; includeSubDomains`).
- [x] **CORS Origin Whitelist**: Wildcards (`*`) are strictly prohibited in production CORS configurations. Only authorized frontend domains are whitelisted.
- [x] **Cookie Flags**: All session and auth cookies must declare `Secure=true; HttpOnly=true; SameSite=Strict`.
- [x] **Health Check Disclosures**: `/health/live` and `/health/ready` return simple binary status codes without leaking database names, connection strings, or server hostnames.
- [x] **Swagger Inactive**: API documentation explorer is not exposed to public traffic in production without authentication.
