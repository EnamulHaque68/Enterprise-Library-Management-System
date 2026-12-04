# DEPLOYMENT ARCHITECTURE
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. System Overview & Deployment Topology

The Enterprise Multi-Tenant Library Management System (LMS) is engineered as a cloud-native, modular monolith adhering to Clean Architecture principles. It supports multiple deployment topologies ranging from fully containerized micro-vms (Docker / Kubernetes / Azure Container Apps / AWS ECS) to enterprise PaaS architectures (Azure App Service + Azure SQL / AWS Elastic Beanstalk + AWS RDS).

```
+---------------------------------------------------------------------------------+
|                       EDGE LAYER / GLOBAL CDN & WAF                             |
|  - Cloudflare / Azure Front Door / AWS CloudFront                               |
|  - TLS 1.3 Termination, Automated Managed HTTPS Certificates                    |
|  - DDoS Protection, Rate Limiting & Web Application Firewall (WAF)              |
|  - Dynamic Tenant Hostname Routing (*.yourdomain.com -> LMS Frontend / API)     |
+---------------------------------------------------------------------------------+
                                       |
                +----------------------+----------------------+
                |                                             |
                v                                             v
+-------------------------------+             +-------------------------------+
|     FRONTEND STATIC HOST      |             |     BACKEND API HOST          |
|  - Azure Static Web Apps /    |             |  - ASP.NET Core 9.0 Web API   |
|    AWS S3 + CloudFront /      |             |  - Port 8080 (Alpine runtime) |
|    Nginx Container            |             |  - Stateless & Horizontally   |
|  - Angular 22+ Standalone SPA |             |    Auto-scalable (1..N nodes) |
|  - Fingerprinted JS/CSS (1y)  |             |  - Background Worker Pool     |
|  - index.html (no-cache)      |             |  - SignalR Real-Time Hub      |
+-------------------------------+             +-------------------------------+
                                                             |
                                      +----------------------+----------------------+
                                      |                                             |
                                      v                                             v
                      +-------------------------------+             +-------------------------------+
                      |   MICROSOFT SQL SERVER 2022   |             |   REDIS DISTRIBUTED CLUSTER   |
                      |  - Shared DB / Shared Schema  |             |  - Azure Managed Redis / AWS  |
                      |  - EF Core Global Filters     |             |  - Distributed Cache & L2     |
                      |  - Encrypted at Rest (TDE)    |             |  - RedLock Concurrency Guards |
                      |  - Automated Point-in-Time    |             |  - Idempotency & Rate Limit   |
                      |    Recovery (RPO <= 15 min)   |             |  - Session & Hub Backplane    |
                      +-------------------------------+             +-------------------------------+
                                      |
                                      v
                      +-------------------------------+
                      |    OBJECT / BLOB STORAGE      |
                      |  - Azure Blob / AWS S3        |
                      |  - Tenant-Partitioned Buckets |
                      |  - Private Non-Public Storage |
                      |  - Secure Token-Gated Stream  |
                      +-------------------------------+
```

---

## 2. Infrastructure Component Specifications

| Component | Technology | Recommended Production Tier | Scaling Characteristic | High Availability Model |
| :--- | :--- | :--- | :--- | :--- |
| **Backend API Host** | ASP.NET Core 9.0 / Linux | 2x vCPU, 4GB RAM minimum (e.g. Azure App Service P1v3 / AWS c6g.large) | Horizontal auto-scale based on CPU (>70%) or Request Queue Length | Multi-zone replica pool behind load balancer |
| **Frontend SPA Host** | Nginx / Azure Static Web Apps | Static Content Hosting / CDN Edge | Automatic global edge replication | Multi-region CDN point-of-presence (PoP) |
| **Relational Database** | Microsoft SQL Server 2022 | Business Critical Tier (8 vCore, 32GB RAM) or Azure SQL Hyperscale | Read-scale out replicas; Storage auto-grow | Always-On Availability Groups (99.99% SLA) |
| **Distributed Cache** | Redis 7.x (Redis Enterprise) | Standard 2-node Primary/Replica (2.5GB Cache) | Memory-bound scaling | Automated master-replica failover |
| **Object Storage** | Azure Blob / AWS S3 | Standard Hot / ZRS (Zone-Redundant Storage) | Unlimited horizontal storage capacity | 99.999999999% (11 9s) durability |
| **Background Processing**| .NET Hosted Services | In-Process Background Workers with Outbox Worker | Co-located with API nodes; locks via RedLock | Worker pool with idempotent outbox dispatcher |

---

## 3. Network Architecture & Security Zones

1. **Public Ingress Zone**:
   - Only Ports 80 (HTTP redirect to HTTPS) and 443 (HTTPS) are open to the internet.
   - All inbound web traffic must traverse the WAF and Reverse Proxy.
2. **Application Tier (Private Virtual Network / Subnet)**:
   - Backend API containers operate within a private subnet.
   - Inbound access is strictly restricted to traffic originating from the Reverse Proxy / CDN IP range.
3. **Data Tier (Isolated Storage Subnet)**:
   - SQL Server and Redis clusters are placed in private, non-routable subnets.
   - Public internet IP addresses are disabled.
   - Access is restricted via Network Security Groups (NSGs) / Security Groups to the Application Tier subnet on Port 1433 (SQL) and Port 6380 (SSL Redis).

---

## 4. Multi-Tenant Logical Separation in Production

- **Compute Level**: All tenants share the load-balanced API container pool. Tenant context is resolved dynamically on each HTTP request from `X-Tenant-ID` header, tenant-specific subdomain (`{tenant}.lms.domain.com`), or JWT token claims.
- **Data Level**: Shared database, shared schema. Multi-tenant isolation is enforced at the database query level via EF Core Global Query Filters (`e => e.TenantId == CurrentTenantId`).
- **Storage Level**: Digital resources and uploaded files are organized into tenant-scoped directory hierarchies (`/tenants/{tenantId}/resources/{resourceId}.bin`). Access requires authenticated presigned stream authorization.
- **Cache Level**: All Redis keys are prepended with tenant prefixes: `{tenantId}:catalog:{id}`.
