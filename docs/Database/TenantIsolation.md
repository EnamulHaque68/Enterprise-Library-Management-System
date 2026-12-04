# Tenant Isolation & Multi-Tenancy Architecture

## 1. Overview of Multi-Tenancy Design

In the LMS SaaS platform, each customer institution (school, college, university, public library system) is an isolated **Tenant**.

The platform uses a **Shared Database + Shared Schema + TenantId Discriminator** approach, augmented with a multi-layered defense-in-depth isolation framework:

```
[ Incoming Request ]
        |
        v
[ Step 1: Tenant Resolution Middleware ]
   - Extracts Subdomain / Custom Domain / Validated Header
   - Queries Redis Cache / platform.Tenants table
   - Rejects unknown or inactive/suspended tenants (HTTP 401/403)
        |
        v
[ Step 2: Authentication & Context Binding ]
   - Validates JWT Bearer Token
   - Confirms token's `tenant_id` claim matches the resolved tenant context
   - Populates Scoped `ITenantContext` (TenantId, Identifier, Name, Timezone)
        |
        v
[ Step 3: Authorization & Scoping Pipeline ]
   - Validates permission claims (e.g., `Circulation.Issue`)
   - Validates user branch scope (e.g., `BranchId == Context.BranchId`)
        |
        v
[ Step 4: EF Core Data Access Layer ]
   - Global Query Filter automatically injects:
     `WHERE TenantId = @currentTenantId AND IsDeleted = 0`
   - Interceptors automatically stamp `entity.TenantId = @currentTenantId`
        |
        v
[ Step 5: SQL Server Database Execution ]
   - Multi-tenant composite indexes optimize execution plans
   - Zero possibility of cross-tenant record leakage
```

---

## 2. Seven-Stage Operation Verification Pipeline

For every protected operation (as mandated by Rule 7 of the Master Prompt):

1. **Authenticate the user**: Verify signature and validity of the JWT token.
2. **Resolve the tenant**: Extract tenant identifier from the request host or token; resolve active tenant entity.
3. **Verify tenant membership**: Confirm the authenticated user belongs to the active tenant.
4. **Verify permission**: Confirm the user has the required action permission (e.g., `Books.Create`).
5. **Verify branch scope**: If the operation is branch-restricted, confirm the user has clearance for that specific branch.
6. **Verify resource ownership**: Confirm the target entity's `TenantId` matches the current `TenantId`.
7. **Execute the operation**: Execute the command/query inside a safe transactional boundary.

---

## 3. EF Core Global Query Filter Implementation Pattern

```csharp
public abstract class BaseTenantEntity : BaseEntity
{
    public Guid TenantId { get; set; }
}

// In ApplicationDbContext:
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    foreach (var entityType in modelBuilder.Model.GetEntityTypes())
    {
        if (typeof(BaseTenantEntity).IsAssignableFrom(entityType.ClrType))
        {
            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var body = Expression.AndAlso(
                Expression.Equal(
                    Expression.Property(parameter, nameof(BaseTenantEntity.TenantId)),
                    Expression.Property(Expression.Constant(this), nameof(CurrentTenantId))
                ),
                Expression.Equal(
                    Expression.Property(parameter, nameof(BaseTenantEntity.IsDeleted)),
                    Expression.Constant(false)
                )
            );
            var lambda = Expression.Lambda(body, parameter);
            entityType.SetQueryFilter(lambda);
        }
    }
}
```

---

## 4. Cross-Tenant Leakage Prevention Rules

1. **Never trust a client-supplied `TenantId`**: The client payload cannot specify which `TenantId` to save to or query from. The `TenantId` is strictly injected from the server-validated `ITenantContext`.
2. **IgnoreQueryFilters Warning**: `IgnoreQueryFilters()` is strictly prohibited in business handlers and repository queries. It is permitted solely in Platform Super-Admin tenant management commands.
3. **Automated Cross-Tenant Integration Tests**: Unit and integration test suites will explicitly verify that Tenant A cannot query, update, or delete any record created by Tenant B.

