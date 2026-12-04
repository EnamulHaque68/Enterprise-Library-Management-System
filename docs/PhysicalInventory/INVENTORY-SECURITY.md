# Physical Inventory Security & Scope Isolation
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. Multi-Tenant Scope Isolation

Every database query in `LmsDbContext` inherits global query filters on `BaseTenantEntity`:
```csharp
modelBuilder.Entity<BookCopy>().HasQueryFilter(e => !e.IsDeleted && (IsBypassActive || (CurrentTenantId != null && e.TenantId == CurrentTenantId)));
```

### Protection Guarantees:
1. **Tenant Cross-Contamination**: Tenant A can never read, modify, or move physical copies belonging to Tenant B.
2. **Composite Unique Indexes**: Accession numbers and barcodes are enforced per tenant:
   - `IX_BookCopies_TenantId_AccessionNumber`
   - `IX_BookCopies_TenantId_Barcode`
3. **Foreign Key Ownership**: When creating or moving a copy, the service validates that both the referenced `catalog.Books` and target `library.Branches` belong strictly to the authenticated `TenantId`.

---

## 2. RBAC Permissions Enforcement

Endpoints are protected by `[Authorize]` and `[HasPermission]`:
- `Copies.View`, `Copies.Create`, `Copies.Edit`, `Copies.Move`, `Copies.UpdateStatus`, `Copies.UpdateCondition`, `Copies.Withdraw`, `Copies.Delete`
- `Accessions.View`, `Accessions.Create`
- `Barcodes.View`, `Barcodes.Manage`
- `Locations.View`, `Locations.Manage`
- `Stocktakes.View`, `Stocktakes.Manage`, `Stocktakes.Finalize`
- `Inventory.View`, `Inventory.Manage`
