# Organization Data Model Reference
## Enterprise Multi-Tenant Library Management System (Module M03)

---

## 1. Relational Schema Architecture

All organizational tables are isolated within the dedicated database schema `library`.

```mermaid
erDiagram
    TENANT ||--o{ INSTITUTION : "owns"
    INSTITUTION ||--o{ LIBRARY : "contains"
    LIBRARY ||--o{ BRANCH : "operates"
    INSTITUTION ||--o{ BRANCH : "denormalized anchor"
    BRANCH ||--o{ OPERATING_HOUR : "schedules"
    BRANCH ||--o{ LOCATION : "partitions"

    INSTITUTION {
        uniqueidentifier Id PK
        uniqueidentifier TenantId FK
        nvarchar_200 Name
        nvarchar_50 Code
        nvarchar_1000 Description
        nvarchar_256 Website
        nvarchar_500 Address
        nvarchar_100 City
        nvarchar_100 StateOrProvince
        nvarchar_20 PostalCode
        nvarchar_100 Country
        nvarchar_256 ContactEmail
        nvarchar_50 PhoneNumber
        nvarchar_500 LogoUrl
        int Status
        bit IsActive
        bit IsDeleted
        datetimeoffset DeletedAtUtc
        nvarchar_256 DeletedBy
        datetimeoffset CreatedAtUtc
        nvarchar_256 CreatedBy
    }

    LIBRARY {
        uniqueidentifier Id PK
        uniqueidentifier TenantId FK
        uniqueidentifier InstitutionId FK
        nvarchar_200 Name
        nvarchar_50 Code
        nvarchar_100 Type
        nvarchar_1000 Description
        nvarchar_500 Address
        nvarchar_256 Email
        nvarchar_50 PhoneNumber
        int Status
        bit IsActive
        bit IsDeleted
        datetimeoffset DeletedAtUtc
        nvarchar_256 DeletedBy
    }

    BRANCH {
        uniqueidentifier Id PK
        uniqueidentifier TenantId FK
        uniqueidentifier LibraryId FK
        uniqueidentifier InstitutionId FK
        nvarchar_200 Name
        nvarchar_50 Code
        nvarchar_500 Address
        nvarchar_100 City
        nvarchar_100 StateOrProvince
        nvarchar_20 PostalCode
        nvarchar_100 Country
        nvarchar_50 PhoneNumber
        nvarchar_256 Email
        bit IsMainBranch
        int Status
        bit IsActive
        bit IsDeleted
    }

    OPERATING_HOUR {
        uniqueidentifier Id PK
        uniqueidentifier BranchId FK
        int DayOfWeek
        time OpenTime
        time CloseTime
        bit IsClosed
        bit Is24Hours
        nvarchar_500 SpecialNotes
    }

    LOCATION {
        uniqueidentifier Id PK
        uniqueidentifier BranchId FK
        nvarchar_200 Name
        nvarchar_50 Code
        nvarchar_100 Type
        nvarchar_100 Floor
        nvarchar_100 Aisle
        nvarchar_100 Shelf
    }
```

---

## 2. Foreign Keys & Referential Actions

| Constraint Name | Source Table | Target Table | On Delete Action | Purpose |
|---|---|---|---|---|
| `FK_Libraries_Institutions` | `library.Libraries` | `library.Institutions` | `RESTRICT` | Prevents deleting an Institution when Libraries exist |
| `FK_Branches_Libraries` | `library.Branches` | `library.Libraries` | `RESTRICT` | Prevents deleting a Library when Branches exist |
| `FK_Branches_Institutions` | `library.Branches` | `library.Institutions` | `NO ACTION` | Secondary institution FK reference |
| `FK_OperatingHours_Branches` | `library.OperatingHours` | `library.Branches` | `CASCADE` | Automatically cleans hours when Branch is purged |
| `FK_Locations_Branches` | `library.Locations` | `library.Branches` | `CASCADE` | Automatically cleans locations when Branch is purged |

---

## 3. Database Indexes

1. **`IX_Institutions_TenantId_Code`**: Unique index enforcing code uniqueness per tenant:
   ```sql
   CREATE UNIQUE INDEX IX_Institutions_TenantId_Code ON library.Institutions (TenantId, Code) WHERE IsDeleted = 0;
   ```
2. **`IX_Libraries_InstitutionId_Code`**: Unique index enforcing library code uniqueness per institution:
   ```sql
   CREATE UNIQUE INDEX IX_Libraries_InstitutionId_Code ON library.Libraries (InstitutionId, Code) WHERE IsDeleted = 0;
   ```
3. **`IX_Branches_LibraryId_Code`**: Unique index enforcing branch code uniqueness per library:
   ```sql
   CREATE UNIQUE INDEX IX_Branches_LibraryId_Code ON library.Branches (LibraryId, Code) WHERE IsDeleted = 0;
   ```
4. **`IX_Branches_InstitutionId`**: Fast lookups for branch scoping by institution.
