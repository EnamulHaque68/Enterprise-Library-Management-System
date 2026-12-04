# Member Self-Service Portal Integration
## Enterprise Multi-Tenant Library Management System

---

## 1. Overview & Patron Experience

The Member Self-Service Portal (`/member/digital`) provides authenticated library patrons with a unified digital library experience:
- Browse institutional e-books, past exam papers, academic journals, and audiobooks.
- One-click online reading with the embedded media viewer.
- Direct downloads for authorized materials.
- Visual badges for formats (PDF, EPUB, Audio, Video).

---

## 2. Member Access Evaluation

When an authenticated member queries `/api/v1/digital-resources/member-catalog`:
- The server retrieves resources where `Status == "Published"` and `AccessPolicy` is either `Public`, `Authenticated`, or `MemberOnly`.
- If a resource is marked `Restricted`, the patron's active `MembershipTypeId` is validated against `AllowedMembershipTypeIds`.
- Suspended or inactive members are barred from restricted content with clear notification.
