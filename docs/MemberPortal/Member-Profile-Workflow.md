# Member Profile Workflow

## 1. Overview
The Member Profile feature (`/member/profile`) allows patrons to review their institutional library registration details, inspect active and historic library cards, view their digital barcode, and maintain their permitted contact details.

---

## 2. Field Mutability & Access Rules

Strict separation exists between administrative records and self-service patron fields:

| Field | Source / Ownership | Member Editable? | Reason / Constraint |
| :--- | :--- | :---: | :--- |
| `MemberId` | System GUID | **No** | Primary identity key |
| `TenantId` | Multi-Tenant Architecture | **No** | Multi-tenant boundary isolation |
| `FullName` | Institutional Record | **No** | Verified against student/faculty registry |
| `Email` | User Identity Login | **No** | Core account identifier managed via auth |
| `MembershipNumber` | Member Sequence Engine | **No** | Official institutional card number |
| `MembershipTypeName`| Membership Tier | **No** | Admin/Bursar controlled subscription |
| `Status` | Lifecycle State Machine | **No** | Managed by staff (Active, Suspended, Expired) |
| `BranchName` | Physical Library Model | **No** | Official designated home library |
| `PhoneNumber` | Patron Contact Details | **YES** | Editable for SMS & desk contact notices |
| `Address` | Patron Mailing Details | **YES** | Editable for notice delivery & inter-library loan |

---

## 3. Digital Library Card Specification

The digital library card component renders an interactive virtual card:
- Displays patron full name, membership number, tier label, expiration date, and status.
- Renders simulated and machine-readable barcodes (Code 128 compliant format) for scanning by desk barcode readers directly from smartphone screens.
- Lists all active and inactive physical library cards on file with issue dates and status indicators.

---

## 4. Profile Update Sequence

```mermaid
sequenceDiagram
    autonumber
    actor Patron as Member / Patron
    participant UI as Angular Profile Page
    participant API as MemberPortalController
    participant Service as MemberPortalService
    participant DB as SQL Server (LmsDbContext)

    Patron->>UI: Modify Phone or Address & Submit
    UI->>API: PUT /api/v1/member-portal/profile
    API->>Service: UpdateProfileAsync(request, ct)
    Service->>DB: Fetch Member by authenticated UserId
    Service->>Service: Apply PhoneNumber & Address updates only
    Service->>DB: Update Member & User entities (SaveChangesAsync)
    DB-->>Service: Persisted successfully
    Service-->>API: Result.Success(MemberProfileDto)
    API-->>UI: HTTP 200 OK (Updated Profile)
    UI-->>Patron: Show success toast notification
```
