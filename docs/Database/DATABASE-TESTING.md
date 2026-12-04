# Database Automated Testing Strategy

## 1. Testing Philosophy

Database logic and ORM configurations represent critical application infrastructure. The LMS test suite verifies:
1. **Model Integrity**: Every entity is registered in `LmsDbContext` with proper primary keys, precision, and schema mappings.
2. **Multi-Tenancy Partitioning**: Every tenant entity implements `BaseTenantEntity` with `TenantId`.
3. **Concurrency Protection**: Optimistic concurrency tokens (`RowVersion`) are mapped properly.
4. **Idempotent Seeding**: Seeding runs reliably across fresh and existing databases.
5. **Soft-Delete Interception**: `SaveChangesAsync` updates timestamps and converts `Delete` actions to soft-delete state updates.

---

## 2. Test Execution & Provider Isolation

### 2.1 Unit Testing with In-Memory Provider
- Test suite located at `tests/LMS.UnitTests/Database/`.
- Runs using `Microsoft.EntityFrameworkCore.InMemory` with isolated GUID database names per test to prevent state pollution.
- Executes in under 1 second without requiring an active external SQL Server instance.

### 2.2 Integration Testing with Testcontainers (Phase 6 / CI)
- For advanced SQL Server-specific feature testing (triggers, computed columns, full-text search, and raw SQL queries), dockerized SQL Server containers (`testcontainers-dotnet`) provide fidelity matching production environments.

---

## 3. Test Coverage Matrix

| Test Class | Test Name | Assertion Target |
| :--- | :--- | :--- |
| `ModelConfigurationTests` | `Model_ShouldContainAll16FunctionalSchemas` | Verifies all 16 domain schemas are present |
| `ModelConfigurationTests` | `AllEntities_ShouldHaveDefinedPrimaryKey` | Verifies primary keys across all entities |
| `ModelConfigurationTests` | `ConcurrencyTokens_ShouldBeConfigured...` | Verifies `IsConcurrencyToken` on `RowVersion` |
| `ModelConfigurationTests` | `MonetaryProperties_ShouldHaveStandardPrecision` | Verifies `precision: 18, scale: 2` on money |
| `ModelConfigurationTests` | `TenantEntities_ShouldImplementBaseTenantEntity` | Verifies `TenantId` property presence |
| `SeedingTests` | `SeedAsync_ShouldPopulateSystemData` | Verifies standard roles, permissions, categories |
| `SeedingTests` | `SeedAsync_ShouldBeIdempotent...` | Verifies running twice causes no duplicates/errors |
| `AuditAndSoftDeleteTests` | `SaveChangesAsync_ShouldSetCreatedAtUtc` | Verifies automatic UTC creation timestamps |
| `AuditAndSoftDeleteTests` | `SaveChangesAsync_ShouldUpdateLastModifiedAtUtc` | Verifies automatic modification timestamps |
| `AuditAndSoftDeleteTests` | `SaveChangesAsync_ShouldSoftDelete...` | Verifies soft delete flag and deleted timestamp |
