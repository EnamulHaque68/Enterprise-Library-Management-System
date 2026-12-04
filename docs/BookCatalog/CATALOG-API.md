# Catalog REST API Reference
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Endpoint Catalogue

### 1.1 Books (`/api/v1/books`)
- `GET /api/v1/books` — Paginated list with search and filters (`Books.View`).
- `GET /api/v1/books/{id}` — Retrieve single book details (`Books.View`).
- `POST /api/v1/books` — Create bibliographic book record (`Books.Create`).
- `PUT /api/v1/books/{id}` — Update bibliographic information (`Books.Edit`).
- `PATCH /api/v1/books/{id}/archive` — Archive book (`Books.Archive`).
- `PATCH /api/v1/books/{id}/restore` — Restore archived book (`Books.Restore`).
- `DELETE /api/v1/books/{id}` — Soft-delete book (`Books.Delete`).

### 1.2 Authors (`/api/v1/authors`)
- `GET /api/v1/authors` — Paginated authors list (`Authors.View`).
- `GET /api/v1/authors/{id}` — Single author details (`Authors.View`).
- `POST /api/v1/authors` — Register new author (`Authors.Create`).
- `PUT /api/v1/authors/{id}` — Update author profile (`Authors.Edit`).
- `DELETE /api/v1/authors/{id}` — Soft-delete author (`Authors.Delete`).

### 1.3 Publishers (`/api/v1/publishers`)
- `GET /api/v1/publishers` — Paginated publishers list (`Publishers.View`).
- `GET /api/v1/publishers/{id}` — Single publisher details (`Publishers.View`).
- `POST /api/v1/publishers` — Register new publisher (`Publishers.Create`).
- `PUT /api/v1/publishers/{id}` — Update publisher profile (`Publishers.Edit`).
- `DELETE /api/v1/publishers/{id}` — Soft-delete publisher (`Publishers.Delete`).

### 1.4 Categories (`/api/v1/categories`)
- `GET /api/v1/categories` — Hierarchical category list (`Categories.View`).
- `GET /api/v1/categories/{id}` — Single category details (`Categories.View`).
- `POST /api/v1/categories` — Create category (`Categories.Manage`).
- `PUT /api/v1/categories/{id}` — Update category (`Categories.Manage`).
- `DELETE /api/v1/categories/{id}` — Soft-delete category (`Categories.Manage`).

### 1.5 Classifications (`/api/v1/classifications`)
- `GET /api/v1/classifications` — List classification schedules (`Classifications.View`).
- `GET /api/v1/classifications/{id}` — Classification details (`Classifications.View`).
- `POST /api/v1/classifications` — Create classification (`Classifications.Manage`).
- `PUT /api/v1/classifications/{id}` — Update classification (`Classifications.Manage`).
- `DELETE /api/v1/classifications/{id}` — Soft-delete classification (`Classifications.Manage`).

### 1.6 Subjects (`/api/v1/subjects`)
- `GET /api/v1/subjects` — Controlled subject headings list (`Subjects.View`).
- `GET /api/v1/subjects/{id}` — Subject details (`Subjects.View`).
- `POST /api/v1/subjects` — Create subject heading (`Subjects.Manage`).
- `PUT /api/v1/subjects/{id}` — Update subject heading (`Subjects.Manage`).
- `DELETE /api/v1/subjects/{id}` — Soft-delete subject heading (`Subjects.Manage`).

### 1.7 Languages (`/api/v1/languages`)
- `GET /api/v1/languages` — Standard ISO language reference data list (Authorized).

---

## 2. Sample Request & Response

```http
POST /api/v1/books HTTP/1.1
Host: api.lms.enterprise.com
Authorization: Bearer <JWT>
X-Tenant-Id: 11111111-1111-1111-1111-111111111111
Content-Type: application/json

{
  "title": "Clean Architecture",
  "subtitle": "A Craftsman's Guide to Software Structure and Design",
  "isbn13": "978-0-13-449416-6",
  "edition": "1st Edition",
  "publicationYear": 2017,
  "language": "English",
  "pageCount": 432,
  "authors": [
    {
      "authorId": "a1b2c3d4-0000-0000-0000-000000000001",
      "role": "Primary",
      "orderIndex": 1
    }
  ]
}
```

Response (`201 Created`):
```json
{
  "id": "e4f3a2b1-0000-0000-0000-000000000001",
  "tenantId": "11111111-1111-1111-1111-111111111111",
  "title": "Clean Architecture",
  "isbn13": "9780134494166",
  "edition": "1st Edition",
  "publicationYear": 2017,
  "language": "English",
  "pageCount": 432,
  "status": "Active",
  "isActive": true,
  "authors": [
    {
      "authorId": "a1b2c3d4-0000-0000-0000-000000000001",
      "authorName": "Robert C. Martin",
      "role": "Primary",
      "orderIndex": 1
    }
  ],
  "createdAtUtc": "2026-11-26T10:40:00Z"
}
```
