# Production Deployment Guide

## 1. Target Architecture & Infrastructure

The production environment is hosted on containerized infrastructure (Docker / Kubernetes / Azure Container Apps / AWS ECS):

```
+-------------------------------------------------------------------------+
|                           CLOUDFLARE / REVERSE PROXY                    |
| - SSL/TLS Termination (HTTPS)                                           |
| - Tenant Subdomain Routing (*.lms.domain.com -> LMS.Api / Frontend)    |
| - DDoS Protection & WAF (Web Application Firewall)                      |
+-------------------------------------------------------------------------+
                                     |
+------------------------------------+------------------------------------+
|                                                                         |
v                                                                         v
+-------------------------------+         +-------------------------------+
|         NGINX CONTAINER       |         |       .NET 9 API CONTAINER    |
|  Serves Angular 21+ Web SPA   |         |        ASP.NET Core Web API   |
|  Static assets, HTML5 rewrite |         |        Port 8080 (HTTPS internal)
+-------------------------------+         +-------------------------------+
                                                         |
                                 +-----------------------+-----------------------+
                                 |                                               |
                                 v                                               v
                  +-----------------------------+                 +-----------------------------+
                  |   MICROSOFT SQL SERVER      |                 |         REDIS CLUSTER       |
                  |  Shared Multi-Tenant DB     |                 |   Distributed Cache & Locks |
                  |  Encrypted at Rest (TDE)    |                 |   Session & Idempotency     |
                  +-----------------------------+                 +-----------------------------+
```

---

## 2. Containerization Strategy

### 2.1 Backend Dockerfile (`src/Host/LMS.Api/Dockerfile`)
- Multi-stage build using `mcr.microsoft.com/dotnet/sdk:9.0` for compilation and `mcr.microsoft.com/dotnet/aspnet:9.0` for the slim runtime image.
- Non-root user execution (`USER app`).
- Health check configured against `/health`.

### 2.2 Frontend Dockerfile (`src/Frontend/lms-ui/Dockerfile`)
- Multi-stage build using `node:24-alpine` for building production Angular bundles and `nginx:alpine` for serving compressed static assets.

