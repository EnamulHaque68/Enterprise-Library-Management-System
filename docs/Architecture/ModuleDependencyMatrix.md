# Module Dependency Matrix & Coupling Governance

## 1. Module Dependency Matrix

The following matrix documents the allowed compile-time contract dependencies across all 25 modules. Modules on the vertical axis (rows) depend on interfaces exposed by modules on the horizontal axis (columns):

```
       M01 M02 M03 M04 M05 M06 M07 M08 M09 M10 M11 M12 M13 M14 M15 M16 M17 M18 M19 M20 M21 M22 M23 M24 M25
M01     -   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   X   .   .   .   .   .   .
M02     X   -   X   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   X   .   .   .   .   .   .
M03     .   .   -   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   X   X   .   .   .   .   .
M04     .   .   .   -   .   .   .   .   .   .   .   .   .   .   .   .   .   .   X   .   .   .   .   .   .
M05     .   .   X   X   -   .   .   .   .   .   .   .   .   .   .   .   .   .   X   .   .   .   .   .   .
M06     .   .   .   .   .   -   X   .   .   .   .   .   .   .   .   .   .   .   X   .   .   .   .   .   .
M07     .   .   X   .   .   .   -   .   .   .   .   .   .   .   .   .   .   .   X   X   .   .   .   .   .
M08     .   .   X   .   X   X   X   -   X   X   .   .   X   .   .   .   .   .   X   .   .   .   .   X   .
M09     .   .   X   X   X   X   X   X   -   .   .   .   X   .   .   .   .   .   X   .   .   .   .   X   .
M10     .   .   .   .   .   X   X   X   .   -   .   .   X   .   .   .   .   .   X   X   .   .   .   .   .
M11     .   .   X   .   X   .   .   .   .   .   -   .   .   .   .   .   .   .   X   .   .   .   .   .   .
M12     .   .   X   X   X   .   .   .   .   .   .   -   .   .   .   .   .   .   X   .   .   .   .   .   .
M13     .   .   .   .   .   X   .   .   .   .   .   .   -   .   .   .   .   .   X   X   .   .   .   X   .
M14     .   .   X   X   X   .   .   .   .   .   .   .   .   -   .   .   .   .   .   .   X   .   .   .   .
M15     .   .   .   .   .   X   .   X   X   X   .   .   X   .   -   .   .   .   X   .   .   .   .   .   .
M16     .   .   .   .   .   X   .   .   .   .   .   .   .   .   .   -   .   .   X   .   .   .   .   .   .
M17     .   .   X   X   X   X   .   X   X   X   X   X   .   .   .   .   -   .   X   .   .   .   .   .   .
M18     .   .   X   .   X   X   .   X   X   X   .   .   .   .   .   .   .   -   .   .   .   .   .   .   .
M19     .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   -   .   .   .   .   .   .
M20     .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   X   -   .   .   .   .   .
M21     .   .   X   X   X   X   .   .   .   .   .   .   .   .   .   .   .   .   .   .   -   .   .   .   .
M22     .   .   X   .   .   X   .   .   .   .   .   .   X   .   .   .   .   .   X   .   .   -   .   .   .
M23     .   .   X   X   X   X   .   .   .   .   .   .   .   .   .   .   .   .   X   .   .   .   -   .   .
M24     .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   -   .
M25     .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   .   -
```
*`X` indicates permitted contract reference. `.` indicates strictly prohibited reference.*

---

## 2. Circular Dependency Prevention Rules

1. **Acyclic Dependencies Principle (ADP)**: The dependency graph between modules must be a Directed Acyclic Graph (DAG). Zero bidirectional references are allowed.
2. **Side-Effect Inversion via Outbox**: When an action in Circulation (`M08`) needs to trigger work in Reservations (`M09`), Circulation does NOT call Reservations directly. Instead, Circulation emits `BookReturnedDomainEvent`, and Reservations consumes it asynchronously.
3. **Contracts Project Separation**: All cross-module interfaces reside in `BuildingBlocks.Contracts`. A module depends on `BuildingBlocks.Contracts`, never on another module's implementation project.
4. **Automated Architecture Test**: `NetArchTest` suite verifies that no module project has a direct project reference to another module project.
