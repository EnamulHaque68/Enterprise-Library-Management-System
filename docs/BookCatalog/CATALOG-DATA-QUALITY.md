# Catalog Data Quality & Duplicate Detection
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Multi-Vector Duplicate Detection Strategy

To prevent redundant catalog entries while permitting legitimate separate editions:

```mermaid
flowchart TD
    Req["Create / Update Book Request"]
    IsbnCheck{"ISBN Provided?"}
    CheckIsbn["Match ISBN-13 or ISBN-10 in Tenant"]
    TitleCheck["Match Normalized (Title + PubYear + PublisherId)"]
    Reject["Reject with 409 Conflict"]
    Allow["Permit Creation"]

    Req --> IsbnCheck
    IsbnCheck -->|Yes| CheckIsbn
    IsbnCheck -->|No| TitleCheck
    CheckIsbn -->|Duplicate Match| Reject
    CheckIsbn -->|Unique| TitleCheck
    TitleCheck -->|Duplicate Match| Reject
    TitleCheck -->|Unique| Allow
```

---

## 2. Concrete Detection Rules

1. **ISBN Match**:
   If `ISBN13` or `ISBN10` is supplied, any existing active book in the same tenant with that exact normalized ISBN triggers:
   `Error.Conflict("Book.Duplicate", "A book with the same ISBN already exists in this tenant.")`.
2. **Title & Publisher Composite Match**:
   When ISBN is absent, duplicate detection evaluates:
   `book.Title.ToLower() == request.Title.ToLower() && book.PublicationYear == request.PublicationYear && book.PublisherId == request.PublisherId`.
3. **Cross-Tenant Safety**:
   Separate tenants may catalog the same ISBN or title without collision.
