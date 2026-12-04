# Environment Configuration & Secret Management

## 1. Configuration Hierarchy

The application utilizes ASP.NET Core's layered configuration provider model:
1. `appsettings.json` (Base defaults)
2. `appsettings.{Environment}.json` (Environment-specific overrides)
3. Environment variables (Docker / Container overrides)
4. Azure Key Vault / AWS Secrets Manager / HashiCorp Vault (Production secrets)

---

## 2. Critical Environment Variables Matrix

| Variable | Description | Example / Production Setting | Required |
| :--- | :--- | :--- | :--- |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | `Production` / `Development` | Yes |
| `ConnectionStrings__DefaultConnection` | SQL Server connection string | `Server=sql.prod;Database=LMS_Enterprise;User Id=...;Password=...;TrustServerCertificate=False;Encrypt=True;` | Yes |
| `Redis__Configuration` | Redis cluster endpoints | `redis.prod:6379,password=...` | Yes |
| `JwtSettings__Secret` | 256-bit+ HMAC signing secret | Secured from Key Vault | Yes |
| `JwtSettings__Issuer` | Token issuer | `https://api.lms.enterprise.com` | Yes |
| `JwtSettings__Audience` | Token audience | `https://lms.enterprise.com` | Yes |
| `StorageSettings__Provider` | Digital asset storage | `AzureBlob` / `S3` / `LocalFileSystem` | Yes |
| `StorageSettings__ConnectionString`| Storage access key/connection | Secured from Key Vault | Conditional |

---

## 3. Secret Management Guardrails
- **Zero Hardcoded Secrets**: Secrets, connection strings, private encryption keys, or API tokens must never be committed to Git.
- **GitIgnore**: `.gitignore` strictly excludes `*.user`, `appsettings.Production.json`, `.env`, and secret credential files.

