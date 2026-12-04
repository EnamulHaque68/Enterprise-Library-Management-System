# Database Migration Guide (EF Core 9)

## 1. Overview

Entity Framework Core 9 Code-First migrations manage the schema evolution of the LMS SQL Server database. Migrations reside in:
`src/BuildingBlocks/BuildingBlocks.Infrastructure/Data/Migrations/`

---

## 2. CLI Migration Commands

### 2.1 Add a New Migration
When entity models or configurations change:
```powershell
dotnet dotnet-ef migrations add <MigrationName> `
    --project src/BuildingBlocks/BuildingBlocks.Infrastructure `
    --startup-project src/Host/LMS.Api `
    --output-dir Data/Migrations
```

### 2.2 Generate SQL Script (for Production Deployment)
To generate idempotent SQL deployment scripts without running the CLI against production databases:
```powershell
dotnet dotnet-ef migrations script `
    --project src/BuildingBlocks/BuildingBlocks.Infrastructure `
    --startup-project src/Host/LMS.Api `
    --idempotent `
    --output migrations.sql
```

### 2.3 Apply Migrations Locally
```powershell
dotnet dotnet-ef database update `
    --project src/BuildingBlocks/BuildingBlocks.Infrastructure `
    --startup-project src/Host/LMS.Api
```

### 2.4 Roll Back the Last Migration
```powershell
dotnet dotnet-ef migrations remove `
    --project src/BuildingBlocks/BuildingBlocks.Infrastructure `
    --startup-project src/Host/LMS.Api
```

---

## 3. Migration Best Practices

1. **Review Generated SQL**: Always inspect the generated migration code before committing to ensure index creation, schema assignments, and column types match expectations.
2. **Never Edit Past Migrations**: Once a migration is merged into `main` or applied to shared environments, never edit it. Add a compensating migration instead.
3. **Idempotent Deployments**: Production database updates must be executed using `--idempotent` generated SQL scripts executed through the CI/CD pipeline or DBA review.
