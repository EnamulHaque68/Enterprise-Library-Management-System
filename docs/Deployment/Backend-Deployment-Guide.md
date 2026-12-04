# BACKEND DEPLOYMENT GUIDE (ASP.NET CORE 9.0)
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. Prerequisites & Target Requirements

- **Runtime**: .NET 9.0 Runtime (or container runtime Docker 24+ / containerd).
- **Database Engine**: Microsoft SQL Server 2022 (Standard / Enterprise / Azure SQL Database).
- **Cache & Message Broker**: Redis 7.x (Optional, recommended for multi-node deployments).
- **Network Ingress**: Inbound Port 8080 (Container) or Port 443 (Reverse Proxy).
- **Outbound Connectivity**: Port 1433 (SQL Server), Port 6380 (Redis SSL), Port 443 (Azure Storage / SendGrid).

---

## 2. Option A: Containerized Deployment (Recommended)

### 2.1 Building the Production Docker Image
Execute the build command from the solution root:
```bash
docker build -t lms-api:latest -f src/Host/LMS.Api/Dockerfile .
```

### 2.2 Running the Container
```bash
docker run -d \
  --name lms-api-prod \
  --restart always \
  -p 8080:8080 \
  --env-file .env \
  --memory="4g" \
  --cpus="2.0" \
  lms-api:latest
```

### 2.3 Container Health Verification
```bash
# Verify container status
docker ps --filter "name=lms-api-prod"

# Verify live health probe
curl -f http://localhost:8080/health/live

# Verify readiness probe (checks DB connectivity)
curl -f http://localhost:8080/health/ready
```

---

## 3. Option B: Azure App Service / Linux PaaS Deployment

1. **Publish Release Package**:
   ```powershell
   dotnet publish src/Host/LMS.Api/LMS.Api.csproj -c Release -o ./publish/api /p:UseAppHost=false
   ```
2. **Package Artifact**:
   Compress `./publish/api` contents into `lms-api-release.zip`.
3. **Deploy via Azure CLI**:
   ```bash
   az webapp deploy \
     --resource-group rg-lms-prod \
     --name app-lms-api-prod \
     --src-path lms-api-release.zip \
     --type zip
   ```
4. **Configure App Settings**:
   Set environment variables in Azure App Service Configuration referring to Azure Key Vault secrets.

---

## 4. Option C: Bare Metal / Linux Systemd Deployment

### 4.1 Systemd Service Unit File (`/etc/systemd/system/lms-api.service`)
```ini
[Unit]
Description=Enterprise Multi-Tenant Library Management System API
After=network.target

[Service]
WorkingDirectory=/var/www/lms-api
ExecStart=/usr/bin/dotnet /var/www/lms-api/LMS.Api.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=lms-api
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false
EnvironmentFile=/etc/lms/api.env

[Install]
WantedBy=multi-user.target
```

### 4.2 Service Management Commands
```bash
sudo systemctl daemon-reload
sudo systemctl enable lms-api
sudo systemctl start lms-api
sudo systemctl status lms-api
```

---

## 5. Post-Deployment Verification & Smoke Tests

1. **Check Live Probe**:
   `GET https://api.yourdomain.com/health/live` -> Expected: `200 OK` (Live).
2. **Check Ready Probe**:
   `GET https://api.yourdomain.com/health/ready` -> Expected: `200 OK` (Healthy).
3. **Check Auth Endpoint**:
   `POST https://api.yourdomain.com/api/auth/login` with invalid credentials -> Expected: `401 Unauthorized` (structured JSON envelope, zero stack trace).
4. **Check Multi-Tenant Resolution**:
   `GET https://api.yourdomain.com/api/books` without `X-Tenant-ID` -> Expected: `400 Bad Request` ("Tenant context could not be resolved").
