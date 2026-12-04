# Catalog Search & Filtering Strategy
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Server-Side Search Architecture

Search operates server-side via SQL Server indexes and LINQ query expression generation:
- Search parameter matches across:
  - `Title` (case-insensitive substring)
  - `Subtitle`
  - `ISBN13` and `ISBN10`
  - `Description`
  - `ClassificationNumber`
  - Assigned Author `FullName` (via `BookAuthors.Any`)

---

## 2. Filtering & Pagination Parameters

The `BookFilterRequest` DTO supports:
- `PageNumber` (default 1)
- `PageSize` (default 20, max 100)
- `Search` (free-text string)
- `PublisherId` (Guid filter)
- `CategoryId` (Guid filter)
- `ClassificationId` (Guid filter)
- `Language` (Language code / name filter)
- `PublicationYear` (int filter)
- `Status` (`Active`, `Archived`, `Draft`)
- `Isbn` (normalized ISBN search)

---

## 3. Database Indexes for High Performance

Configured in `BookConfiguration`:
- `IX_Books_TenantId_ISBN13`
- `IX_Books_TenantId_ISBN10`
- `IX_Books_TenantId`
- `IX_Books_Title`
- `IX_Books_PublisherId`
- `IX_Books_CategoryId`
- `IX_Books_ClassificationId`
