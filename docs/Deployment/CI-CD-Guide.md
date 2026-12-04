# CI/CD & AUTOMATED DEPLOYMENT GUIDE
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. CI/CD Architecture & Pipeline Overview

The automated delivery pipeline is implemented as a declarative GitHub Actions workflow at `.github/workflows/deploy.yml`. It guarantees that every code commit is built, tested against architectural rules, checked for vulnerabilities, and staged before requiring manual approval for production deployment.

```
[Developer Git Push]
         |
         v
+-------------------------------------------------------------+
| STAGE 1: Backend CI (.NET 9)                                |
|  - Restore -> Build Release -> Run 487 xUnit & Arch Tests   |
|  - Generate Published API Artifact                          |
+-------------------------------------------------------------+
         |
         +-----------------------------+
         |                             |
         v                             v
+-----------------------------+ +-----------------------------+
| STAGE 2: Frontend CI (Node) | | STAGE 3: Security Scan      |
|  - npm ci -> 180 Vitest     | |  - Static code analysis     |
|  - ng build --configuration | |  - Dependency audit (npm)   |
|  - Generate Web SPA Artifact| |  - NuGet vulnerability check|
+-----------------------------+ +-----------------------------+
         |                             |
         +--------------+--------------+
                        |
                        v
+-------------------------------------------------------------+
| STAGE 4: Staging Deployment & Automated Smoke Tests         |
|  - Automated deployment to staging cluster                  |
|  - Apply idempotent migrations to Staging SQL Server        |
|  - Verify Health Probes (/health/live, /health/ready)       |
+-------------------------------------------------------------+
                        |
                        v
+=============================================================+
| STAGE 5: MANUAL PRODUCTION APPROVAL GATE (REQUIRED)         |
|  - Review release notes, migration script, test evidence    |
|  - Authorized release manager approves deployment in GitHub |
+=============================================================+
                        |
                        v
+-------------------------------------------------------------+
| STAGE 6: Production Blue/Green Deployment                   |
|  - Apply idempotent migration script with transaction lock  |
|  - Zero-downtime rolling update of backend container pool   |
|  - Sync fingerprinted frontend assets to CDN edge           |
|  - Production health verification & telemetry check         |
+-------------------------------------------------------------+
```

---

## 2. GitHub Secrets & Variables Configuration

Configure the following secrets in repository settings (`Settings -> Secrets and variables -> Actions`):

| Secret Name | Purpose | Example Value Format |
| :--- | :--- | :--- |
| `PROD_SQL_CONNECTION_STRING` | Production SQL Server connection string | `Server=tcp:sql.prod...;Password=...` |
| `PROD_JWT_SIGNING_KEY` | 256-bit cryptographic key | High-entropy random 64-char string |
| `PROD_STORAGE_CONNECTION_STRING`| Azure Blob / AWS S3 credentials | Storage account key / IAM secret |
| `PROD_REDIS_PASSWORD` | Redis cluster authorization password | High-entropy random string |
| `PROD_SENDGRID_API_KEY` | Transactional email provider token | `SG.xxxxxxxx...` |
| `AZURE_CREDENTIALS` | Service Principal for PaaS deployment | `{"clientId": "...", "clientSecret": ...}` |

---

## 3. Rollback Protocol & Emergency Abort

1. **Automated Pipeline Rollback**:
   If Stage 6 post-deployment health probes (`/health/ready`) fail within 60 seconds of container update, the deployment engine automatically rolls back traffic to the previous healthy container revision.
2. **Manual Pipeline Rollback**:
   - Navigate to `Actions -> Enterprise LMS CI/CD Pipeline -> Run workflow`.
   - Select the previous stable commit SHA.
   - Run workflow targeting `production`.
3. **Database Rollback**:
   If an emergency database schema rollback is required, follow `docs/Deployment/Production-Migration-Guide.md` §5 using the pre-migration point-in-time backup.
