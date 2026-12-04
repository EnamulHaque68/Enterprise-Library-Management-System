# Save-Time Tenant Validation Pipeline

## 1. Architectural Purpose

While Global Query Filters safeguard data *reads*, the **Save-Time Tenant Validation Pipeline** safeguards data *writes*. Implemented in `LmsDbContext.SaveChangesAsync()`, this pipeline intercepts the EF Core `ChangeTracker` before any SQL `INSERT`, `UPDATE`, or `DELETE` command reaches the database, enforcing strict multi-tenant integrity.

---

## 2. Validation Rules & Interceptions

```
                               ChangeTracker Inspection
                                          │
                  ┌───────────────────────┴───────────────────────┐
                  ▼                                               ▼
         State == Added                                  State == Modified
                  │                                               │
    Is TenantId empty (Guid.Empty)?               Did TenantId change (IsModified)?
       ├── Yes: Auto-assign CurrentTenantId               ├── Yes: Throw TenantIdImmutableException!
       └── No: Explicit TenantId set                      └── No: Proceed
                  │                                               │
    Does TenantId == CurrentTenantId?             Does Entity.TenantId == CurrentTenantId?
       ├── Yes: Validated                                 ├── Yes: Validated
       └── No: Throw CrossTenantAccessException!          └── No: Throw CrossTenantAccessException!
```

---

## 3. Exception Hierarchy

All tenancy violations inherit from `TenantIsolationException` located in `LMS.BuildingBlocks.MultiTenancy.Exceptions`:

```csharp
// Base Exception
public class TenantIsolationException : Exception { ... }

// Specific Security Exceptions
public class CrossTenantAccessException : TenantIsolationException
{
    public Guid TargetTenantId { get; }
    public Guid CurrentTenantId { get; }
    // "Cross-tenant operation rejected: target entity belongs to Tenant '...', but current context is Tenant '...'."
}

public class TenantIdImmutableException : TenantIsolationException
{
    public Guid OriginalTenantId { get; }
    public Guid AttemptedTenantId { get; }
    // "TenantId cannot be modified on an existing record. Original: '...', Attempted: '...'."
}
```

---

## 4. Deletion Interception & Soft Delete

When an entity in state `Deleted` is submitted:
1. Ownership Verification:
   ```csharp
   if (CurrentTenantId.HasValue && !IsBypassActive)
   {
       if (entry.Entity.TenantId != CurrentTenantId.Value)
       {
           throw new CrossTenantAccessException(entry.Entity.TenantId, CurrentTenantId.Value);
       }
   }
   ```
2. Soft Delete Mutation:
   Instead of executing a hard SQL `DELETE`, the pipeline mutates the state to `Modified`:
   ```csharp
   entry.State = EntityState.Modified;
   entry.Entity.IsDeleted = true;
   entry.Entity.DeletedAtUtc = DateTime.UtcNow;
   ```
