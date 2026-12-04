# Database Naming Conventions

## 1. Principles & Standard Rules

Consistent, predictable naming ensures clarity across SQL scripts, EF Core configurations, and database migrations.

---

## 2. Object Naming Standards

| Object Type | Naming Format | Casing | Example |
| :--- | :--- | :--- | :--- |
| **Schemas** | Singular functional domain | Lowercase | `platform`, `catalog`, `circulation`, `finance` |
| **Tables** | Plural domain entity | PascalCase | `Books`, `BookCopies`, `Loans`, `FineCharges` |
| **Columns** | Meaningful attribute name | PascalCase | `Title`, `Isbn13`, `DueDateUtc`, `Amount` |
| **Primary Keys** | Surrogate GUID identifier | PascalCase (`Id`) | `Id` |
| **Foreign Keys** | Singular entity name + `Id` | PascalCase | `BookId`, `MemberId`, `BranchId` |
| **Tenant Partition** | Constant discriminator | PascalCase (`TenantId`) | `TenantId` |
| **Audit Columns** | Standard lifecycle stamps | PascalCase | `CreatedAtUtc`, `CreatedBy`, `IsDeleted` |

---

## 3. Constraint & Index Naming Conventions

| Constraint Type | Prefix Pattern | Formula | Example |
| :--- | :--- | :--- | :--- |
| **Primary Key** | `PK_` | `PK_{Table}` | `PK_Books`, `PK_BookCopies` |
| **Foreign Key** | `FK_` | `FK_{DependentTable}_{PrincipalTable}_{Column}` | `FK_BookCopies_Books_BookId` |
| **Unique Index** | `IX_` / `UQ_` | `UQ_{Table}_{Columns}` | `IX_BookCopies_TenantId_Barcode` |
| **Non-Clustered Index** | `IX_` | `IX_{Table}_{Columns}` | `IX_Loans_TenantId_DueDateUtc` |
| **Check Constraint** | `CK_` | `CK_{Table}_{Column}` | `CK_Loans_DueDateAfterLoanDate` |
| **Default Constraint** | `DF_` | `DF_{Table}_{Column}` | `DF_Members_IsDeleted` |

---

## 4. Date & Time Conventions

- **UTC Standard**: All timestamps store UTC values and include the `Utc` suffix:
  - `CreatedAtUtc`
  - `LastModifiedAtUtc`
  - `DeletedAtUtc`
  - `LoanDateUtc`
  - `DueDateUtc`
  - `ReturnDateUtc`
- **Data Type**: `datetime2` (precision 7) in SQL Server.
