# Book Catalog Architecture Blueprint
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Executive Architectural Overview

Module M04 (**Book Catalog & Classification Management**) establishes the bibliographic metadata core of the Enterprise Multi-Tenant Library Management System (LMS).

The architecture distinguishes **Bibliographic Identity** from physical inventory:
- **Bibliographic Work (`catalog.Books`)**: Master record representing intellectual work, title, authors, publisher, classification, and edition data.
- **Physical Inventory (`inventory.BookCopies`, deferred to Phase 11)**: Individual physical copies bearing barcodes, accession numbers, shelf locations, and wear conditions.

```mermaid
graph TD
    Tenant["SaaS Tenant Isolation Partition"]
    Book["Bibliographic Book Record (catalog.Books)"]
    Author["Author (catalog.Authors)"]
    Publisher["Publisher (catalog.Publishers)"]
    Category["Hierarchical Category (catalog.Categories)"]
    Classification["Classification System (catalog.Classifications)"]
    BookAuthor["Attribution Join (catalog.BookAuthors)"]

    Tenant --> Book
    Tenant --> Author
    Tenant --> Publisher
    Tenant --> Category
    Tenant --> Classification

    Book --> Publisher
    Book --> Category
    Book --> Classification
    Book --> BookAuthor
    Author --> BookAuthor
```

---

## 2. Core Architectural Principles & Invariants

1. **Tenant-Concealed Bibliographic Records**:
   All catalog entities (`Book`, `Author`, `Publisher`, `Category`, `Classification`, `Subject`) implement `IMultiTenant` and `BaseTenantEntity`. Every query is scoped by the authenticated user's `TenantId` via EF Core Global Query Filters.
2. **Referential Integrity & Parent Protection**:
   - `ON DELETE SET NULL` on `PublisherId`, `CategoryId`, and `ClassificationId` to avoid cascade deletion of entire book records when reference data is modified.
   - `ON DELETE RESTRICT` on author associations: an author cannot be deleted while associated with catalog records.
   - `ON DELETE CASCADE` on `BookAuthor` join entries when a book is deleted.
3. **No Premature Physical Coupling**:
   Catalog management owns bibliographic descriptions. It does NOT own physical barcodes, accessioning, or circulating copies.

---

## 3. CQRS & Layered Clean Architecture Mapping

```
┌─────────────────────────────────────────────────────────────────┐
│                           LMS.Api                               │
│  BooksController, AuthorsController, PublishersController,       │
│  CategoriesController, ClassificationsController,               │
│  SubjectsController, LanguagesController                        │
└───────────────────────────────┬─────────────────────────────────┘
                                │ Typed DTOs & Validation
┌───────────────────────────────▼─────────────────────────────────┐
│                  BuildingBlocks.Contracts                       │
│  IBookService, IAuthorService, IPublisherService,               │
│  ICategoryService, IClassificationService, ISubjectService,     │
│  IIsbnValidator, BookDto, CreateBookRequest, etc.               │
└───────────────────────────────┬─────────────────────────────────┘
                                │ Domain Logic
┌───────────────────────────────▼─────────────────────────────────┐
│                    BuildingBlocks.Domain                        │
│  Book, Author, Publisher, Category, Classification, Subject     │
└───────────────────────────────┬─────────────────────────────────┘
                                │ Persistence & Isolation
┌───────────────────────────────▼─────────────────────────────────┐
│                BuildingBlocks.Infrastructure                    │
│  LmsDbContext, CatalogConfigurations, BookService, etc.         │
└─────────────────────────────────────────────────────────────────┘
```
