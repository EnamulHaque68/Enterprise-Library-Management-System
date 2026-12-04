# Authorization Boundaries & Access Control Rules

## 1. Five Mandatory Authorization Boundaries

The LMS enforces five strict authorization boundaries across all software interfaces:

```
[ Incoming Request ]
          │
          ▼
[ Boundary 1: Authentication ]      ──► Is the caller's JWT valid and signed?
          │
          ▼
[ Boundary 2: Tenant Membership ]   ──► Does the caller belong to the active Tenant?
          │
          ▼
[ Boundary 3: Permission Check ]    ──► Does the caller hold the required permission?
          │
          ▼
[ Boundary 4: Branch Scope ]        ──► Is the caller cleared for this physical branch?
          │
          ▼
[ Boundary 5: Resource Ownership ]  ──► Does the target entity belong to the caller's tenant?
```

---

## 2. Interface Security Invariants
- **Platform Super Admin**: Can manage tenants and global configurations. CANNOT view patron private reading history without explicit institutional consent.
- **Institution Admin**: Has full governance over library setup, staff, and policies within their tenant. CANNOT alter platform subscriptions or access other tenants.
- **Librarian / Staff**: Can perform circulation, cataloging, and inventory tasks within their assigned branch scope. CANNOT adjust fines without `Fines.Adjust` permission.
- **Member / Patron**: Can view only their own active loans, personal reservations, and fine balances. CANNOT view other members' borrowing history.
- **Public OPAC User**: Anonymous read-only catalog discovery. ZERO access to patron identities or desk transactions.
