# Deployment & Environment Topology Architecture

## 1. Multi-Environment Topology

The LMS platform is designed for containerized deployment across four environments:
1. **Development (Local)**: Visual Studio / VS Code, Docker Desktop (SQL Server container + Redis container), local file storage.
2. **Testing (CI/CD)**: GitHub Actions / Azure DevOps executing automated build, Unit tests, Architecture tests, and Testcontainers integration tests.
3. **Staging / UAT**: Production-mirrored environment for stakeholder acceptance and performance stress testing.
4. **Production**: High-availability container orchestrator (Kubernetes / Azure Container Apps / AWS ECS) behind a global CDN / Reverse Proxy.

---

## 2. Logical Production Deployment Diagram

```mermaid
graph TD
    User[Internet Clients - Staff, Patrons, Public] -->|HTTPS 443| CDN[Cloudflare / Global CDN / WAF]
    CDN -->|SSL Offload / Host Header Routing| Proxy[Nginx Ingress / Reverse Proxy]
    
    Proxy -->|Serves Static SPA Assets| WebContainer[Angular 21+ Frontend Container]
    Proxy -->|Routes /api/* & /hubs/*| ApiCluster[ASP.NET Core 9 Web API Containers]
    
    ApiCluster -->|TCP 1433 Encrypted| SqlDb[(Microsoft SQL Server AlwaysOn Cluster)]
    ApiCluster -->|TCP 6379| Redis[(Redis Distributed Cache & Locks)]
    ApiCluster -->|HTTPS| BlobStorage[(Object Storage: Azure Blob / AWS S3)]
    
    WorkerCluster[LMS.Worker Containers] -->|Polls Outbox & Runs Scheduled Jobs| SqlDb
    WorkerCluster -->|HTTPS| EmailSMS[External Email / SMS Gateways]
```

---

## 3. Containerization Specifications
- **Multi-Stage Builds**:
  - `mcr.microsoft.com/dotnet/sdk:9.0` compiles backend source code.
  - `mcr.microsoft.com/dotnet/aspnet:9.0` provides the minimal runtime container (~110MB).
  - Angular frontend compiled via `node:24-alpine` and served via `nginx:alpine` (~25MB).
- **Security Hardening**:
  - Non-root user execution (`USER app`).
  - Read-only root file systems where supported.
  - Zero secrets stored inside container images; all credentials injected via Kubernetes Secrets or Azure Key Vault at runtime.
