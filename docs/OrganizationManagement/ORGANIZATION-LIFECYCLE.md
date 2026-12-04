# Organization Lifecycle & Integrity Guide
## Enterprise Multi-Tenant Library Management System (Module M03)

---

## 1. Lifecycle State Machine

Institutions, Libraries, and Branches transition through three distinct operational states:

```mermaid
stateDiagram-v2
    [*] --> Active: Created
    Active --> Inactive: Administrative deactivation
    Inactive --> Active: Reactivated
    Active --> Suspended: Non-payment / Compliance hold
    Suspended --> Active: Reinstated
    Inactive --> Suspended: Administrative hold
    Suspended --> Inactive: Downgraded
    Active --> SoftDeleted: Soft Delete (Guard Passed)
    Inactive --> SoftDeleted: Soft Delete (Guard Passed)
    Suspended --> SoftDeleted: Soft Delete (Guard Passed)
    SoftDeleted --> [*]
```

### State Semantics:
- **`Active`**: Fully operational. Physical items circulate, API allows bookings and staff workflows.
- **`Inactive`**: Dormant or under maintenance. No new reservations allowed.
- **`Suspended`**: Immediate administrative hold (e.g. billing arrears or audit freeze). Access restricted.
- **`SoftDeleted`**: Entity marked `IsDeleted = true`. Excluded from standard queries. Retained for historical reports.

---

## 2. Deletion Guard Specifications

To preserve referential integrity and prevent data anomalies, child record guards are enforced at both the application service layer and the database constraint layer.

### Rule 1: Institution Deletion Guard
```csharp
var hasLibraries = await _dbContext.Libraries
    .AnyAsync(l => l.InstitutionId == id && !l.IsDeleted, cancellationToken);

if (hasLibraries)
{
    return Result<bool>.Failure(Error.Conflict(
        "Institution.HasLibraries",
        "Cannot delete institution with existing libraries. Delete or reassign libraries first."));
}
```

### Rule 2: Library Deletion Guard
```csharp
var hasBranches = await _dbContext.Branches
    .AnyAsync(b => b.LibraryId == id && !b.IsDeleted, cancellationToken);

if (hasBranches)
{
    return Result<bool>.Failure(Error.Conflict(
        "Library.HasBranches",
        "Cannot delete library with existing branches. Delete or reassign branches first."));
}
```

### Rule 3: Main Branch Deletion Safety
Deleting a branch that is marked `IsMainBranch = true` succeeds if no items are locked, but logs a warning so administrators can designate a replacement main branch.
