# Supplier & Vendor Domain Design

## 1. Overview
The Supplier Management sub-system within the **Enterprise Multi-Tenant Library Management System** establishes a centralized repository of commercial vendors, book publishers, distributors, and binding/repair contractors. It ensures full multi-tenant isolation, data integrity, and strict decoupling from member or staff identity stores.

---

## 2. Entity Model & Relational Schema

### Database Mapping (`procurement.Vendors`)
```sql
CREATE TABLE [procurement].[Vendors] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(200) NOT NULL,
    [Code] NVARCHAR(50) NOT NULL,
    [ContactPerson] NVARCHAR(150) NULL,
    [Email] NVARCHAR(256) NULL,
    [Phone] NVARCHAR(50) NULL,
    [Address] NVARCHAR(500) NULL,
    [TaxId] NVARCHAR(50) NULL,
    [Website] NVARCHAR(256) NULL,
    [Notes] NVARCHAR(1000) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAtUtc] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [CreatedBy] NVARCHAR(100) NULL,
    [LastModifiedAtUtc] DATETIME2 NULL,
    [LastModifiedBy] NVARCHAR(100) NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAtUtc] DATETIME2 NULL,
    [DeletedBy] NVARCHAR(100) NULL,
    CONSTRAINT [UQ_Vendors_Tenant_Code] UNIQUE ([TenantId], [Code]),
    CONSTRAINT [FK_Vendors_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [platform].[Tenants]([Id])
);

CREATE INDEX [IX_Vendors_TenantId] ON [procurement].[Vendors]([TenantId]);
CREATE INDEX [IX_Vendors_Tenant_Active] ON [procurement].[Vendors]([TenantId], [IsActive]);
```

---

## 3. Domain Invariants & Business Rules
1. **Tenant Isolation**: Every vendor is partitioned by `TenantId`. Vendors created in Tenant A are invisible and inaccessible to Tenant B.
2. **Code Uniqueness**: The vendor `Code` (e.g., `WILEY-01`, `OUP-UK`) must be unique within each tenant. Case-insensitive upper-cased normalization is enforced.
3. **Soft Deactivation**: Active purchase orders or past invoices prevent physical deletion. Vendors can be deactivated (`IsActive = false`), which prevents them from being selected for new Purchase Orders.
4. **Identity Separation**: Vendor records exist solely in the `procurement` schema and do not share identity tokens or credentials with system users or library patrons.

---

## 4. Lifecycle State Machine

```mermaid
stateDiagram-v2
    [*] --> Active: Registered (Code Unique)
    Active --> Inactive: Deactivate (Suspended/Obsolete)
    Inactive --> Active: Reactivate
    Active --> Active: Update Contact/Terms
```
