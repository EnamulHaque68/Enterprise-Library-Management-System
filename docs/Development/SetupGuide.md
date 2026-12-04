# Developer Setup Guide

## 1. System Requirements & Tooling

To build, run, and test the Enterprise Multi-Tenant Library Management System (LMS), ensure the following prerequisites are installed:

- **.NET SDK**: .NET 9.0+ (`dotnet --version` confirms .NET 9.0.319).
- **Node.js**: Node.js v20+ or v24+ LTS (`node -v` confirms v24.22.0).
- **Package Manager**: npm 10+ / 11+ (`npm.cmd -v` confirms 11.19.1).
- **Angular CLI**: Angular 21+ (`@angular/cli`).
- **Database**: Microsoft SQL Server 2022+ / Azure SQL / LocalDB / Docker SQL Server container.
- **Cache**: Redis 7+ (optional for local standalone, required for distributed deployment / caching).
- **Version Control**: Git (`git version` confirms 2.55+).
- **IDE**: Visual Studio 2022 (v17.12+), JetBrains Rider, or VS Code with C# Dev Kit.

---

## 2. Solution Structure Setup

The solution will follow the standardized multi-project architecture:

```
src/
  Host/
    LMS.Api/                     # Web API host & middleware pipeline
  BuildingBlocks/
    Common/                      # Result<T>, Guards, Date/Time abstractions
    Domain/                      # BaseEntity, AggregateRoot, DomainEvent
    Application/                 # CQRS interfaces, Pipeline behaviors
    Infrastructure/              # EF Core base context, interceptors
    MultiTenancy/                # Tenant context, resolution middleware
    Authorization/               # Permission requirements, branch handlers
    Messaging/                   # Event dispatcher, outbox abstractions
    Observability/               # Serilog, HealthChecks
    Contracts/                   # Cross-module shared DTOs
  Modules/
    Identity/
    Tenants/
    LibraryStructure/
    Catalog/
    Inventory/
    Members/
    Membership/
    Circulation/
    Reservations/
    Finance/
    Procurement/
    Notifications/
    OPAC/
    MemberPortal/
    DigitalLibrary/
    Reports/
    Dashboards/
    Audit/
    Settings/
    Search/
    Events/
    AdvancedOperations/
    Integrations/
    Maintenance/
  Workers/
    LMS.Worker/                  # Outbox processor & scheduled jobs

tests/
  UnitTests/
  IntegrationTests/
  ArchitectureTests/
  SecurityTests/
  EndToEndTests/
```

---

## 3. Local Development Configuration

### 3.1 Backend Configuration (`appsettings.Development.json`)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LMS_Enterprise_Dev;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
  },
  "Redis": {
    "Configuration": "localhost:6379",
    "InstanceName": "LMS_Dev_"
  },
  "JwtSettings": {
    "Secret": "ENTERPRISE_DEV_SECRET_KEY_MUST_BE_AT_LEAST_32_BYTES_LONG!",
    "Issuer": "LMS.Enterprise",
    "Audience": "LMS.Enterprise.Clients",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
```

### 3.2 Running the Application
```bash
# 1. Restore & Build Backend
dotnet build

# 2. Apply EF Core Migrations
dotnet ef database update --project src/Host/LMS.Api

# 3. Run Backend API
dotnet run --project src/Host/LMS.Api

# 4. Run Angular Frontend
cd src/Frontend/lms-ui
npm install
npm start
```

