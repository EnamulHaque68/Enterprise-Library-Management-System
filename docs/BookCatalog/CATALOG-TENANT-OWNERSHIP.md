# Catalog Tenant Ownership & Scope Isolation
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Multi-Tenant Architectural Model

All catalog resources operate under the shared-database, shared-schema SaaS model partitioned by `TenantId`:
- `catalog.Books`
- `catalog.Authors`
- `catalog.Publishers`
- `catalog.Categories`
- `catalog.Classifications`
- `catalog.Subjects`

```mermaid
graph TD
    Tenant1["Tenant Alpha (University)"]
    Tenant2["Tenant Beta (Public Library)"]

    T1Books["Books (Tenant Alpha)"]
    T1Authors["Authors (Tenant Alpha)"]
    T2Books["Books (Tenant Beta)"]
    T2Authors["Authors (Tenant Beta)"]

    Tenant1 --> T1Books
    Tenant1 --> T1Authors
    Tenant2 --> T2Books
    Tenant2 --> T2Authors
```

---

## 2. Multi-Tenant Query Filter Enforcement

Every catalog query automatically inherits EF Core Global Query Filters configured in `LmsDbContext`:
```csharp
modelBuilder.Entity<Book>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
modelBuilder.Entity<Author>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
modelBuilder.Entity<Publisher>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
```

### Scope Validation at Service Layer:
When creating or editing a book, assigning foreign keys (`PublisherId`, `CategoryId`, `ClassificationId`, `AuthorIds`) verifies that the referenced entities belong strictly to the authenticated `TenantId`. Any attempt to link cross-tenant entities returns an immediate `404 Not Found` or `400 BadRequest`.
