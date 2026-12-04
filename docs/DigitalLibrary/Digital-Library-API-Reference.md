# Digital Library API Reference
## Enterprise Multi-Tenant Library Management System

---

## Base Route: `/api/v1/digital-resources`

| Method | Endpoint | Authorization | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/` | `Permissions.Digital.View` | List digital resources with search and faceted filters. |
| `GET` | `/stats` | `Permissions.Digital.View` | Retrieve aggregate KPI metrics for collection. |
| `GET` | `/access-logs` | `Permissions.Digital.Manage` | Query paged digital access and security audit logs. |
| `GET` | `/public` | Anonymous | Open catalog query for published public resources. |
| `GET` | `/member-catalog`| Authenticated | Member portal query for accessible digital resources. |
| `GET` | `/{id}` | `Permissions.Digital.View` | Retrieve full details of a specific resource. |
| `POST` | `/` | `Permissions.Digital.Create`| Create metadata for a new digital resource (Draft). |
| `PUT` | `/{id}` | `Permissions.Digital.Edit` | Update metadata and policies of a digital resource. |
| `DELETE`| `/{id}` | `Permissions.Digital.Delete`| Delete digital resource entity and associated disk files. |
| `POST` | `/{id}/upload` | `Permissions.Digital.Upload`| Multipart file upload (`IFormFile file`, max 50MB). |
| `POST` | `/{id}/publish`| `Permissions.Digital.Publish`| Transition resource status to `Published`. |
| `POST` | `/{id}/unpublish`|`Permissions.Digital.Publish`| Return resource status to `Draft`. |
| `POST` | `/{id}/archive`| `Permissions.Digital.Manage` | Transition resource status to `Archived`. |
| `GET` | `/{id}/view` | Public / Evaluated | Stream content inline for browser reader. |
| `GET` | `/{id}/download`| Public / Evaluated | Download content attachment with original filename. |

---

## Request & Response Schemas

### Create Resource (`POST /api/v1/digital-resources`)
```json
{
  "title": "Quantum Computing Fundamentals",
  "subtitle": "Theory and Implementation",
  "authorName": "Dr. Alice Turing",
  "publisherName": "Academic Press",
  "publicationYear": 2024,
  "isbn": "978-0134685991",
  "language": "English",
  "description": "Comprehensive guide to quantum computing algorithms.",
  "resourceType": "EBook",
  "category": "Computer Science",
  "subject": "Quantum Mechanics",
  "accessPolicy": "MemberOnly",
  "isDownloadAllowed": true,
  "maxDownloadCount": 500,
  "isDrmProtected": false,
  "maxConcurrentUsers": 5
}
```

### Response (`201 Created`)
```json
{
  "id": "7b0934f8-1111-4f9e-9999-123456789abc",
  "tenantId": "d3b07384-d113-46ee-bb49-e37452d3d922",
  "title": "Quantum Computing Fundamentals",
  "status": "Draft",
  "hasUploadedFile": false,
  "viewCount": 0,
  "downloadCount": 0,
  "createdAtUtc": "2026-11-28T09:00:00Z"
}
```
