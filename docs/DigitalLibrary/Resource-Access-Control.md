# Resource Access Control & Security Policies
## Enterprise Multi-Tenant Library Management System

---

## 1. Multi-Tier Access Policy Matrix

Access to digital assets is governed by four policy levels evaluated server-side on every request:

| Access Policy | Anonymous OPAC | Authenticated User | Active Library Member | Restricted Member Tier | Staff / Admin |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **Public** | ALLOWED | ALLOWED | ALLOWED | ALLOWED | ALLOWED |
| **Authenticated** | DENIED | ALLOWED | ALLOWED | ALLOWED | ALLOWED |
| **MemberOnly** | DENIED | DENIED | ALLOWED | ALLOWED | ALLOWED |
| **Restricted** | DENIED | DENIED | TIER CHECK | ALLOWED (If matched) | ALLOWED |

---

## 2. Policy Evaluation Flowchart

```mermaid
flowchart TD
    Start["Access Request (View or Download)"] --> TenantCheck{"Tenant Match?\n(resource.TenantId == CurrentTenant)"}
    
    TenantCheck -- No --> NotFound["Return 404 Not Found\n(Anti-IDOR Protection)"]
    TenantCheck -- Yes --> FileCheck{"StorageKey Exists?"}
    
    FileCheck -- No --> NoFile["Return 400 Validation Error\n(No file attached)"]
    FileCheck -- Yes --> StaffCheck{"Is Staff / Admin?"}
    
    StaffCheck -- Yes --> ExpiryCheck
    StaffCheck -- No --> PubCheck{"Status == 'Published'?"}
    
    PubCheck -- No --> NotPub["Return 403 Forbidden\n(Resource not published)"]
    PubCheck -- Yes --> ExpiryCheck{"AccessExpiryDate < Now?"}
    
    ExpiryCheck -- Yes --> Expired["Return 400 Validation\n(Log: Expired)"]
    ExpiryCheck -- No --> ActionCheck{"Action == 'Download'?"}
    
    ActionCheck -- Yes --> DownloadAllowedCheck{"IsDownloadAllowed == true?"}
    DownloadAllowedCheck -- No --> DownloadDenied["Return 403 Forbidden\n(Log: Denied - Download Disabled)"]
    DownloadAllowedCheck -- Yes --> MaxDownloadCheck{"DownloadCount < MaxLimit?"}
    MaxDownloadCheck -- No --> DownloadLimitReached["Return 400 Validation\n(Log: Max Limit Reached)"]
    MaxDownloadCheck -- Yes --> PolicyCheck
    
    ActionCheck -- No --> PolicyCheck{"Evaluate AccessPolicy"}
    
    PolicyCheck -- Public --> Stream["Increment Counter,\nAudit Log: Success,\nStream File Content"]
    PolicyCheck -- Authenticated --> CheckAuth{"IsAuthenticated?"}
    CheckAuth -- Yes --> Stream
    CheckAuth -- No --> AuthDenied["Return 403 Forbidden\n(Log: Denied - Auth Required)"]
    
    PolicyCheck -- MemberOnly --> CheckMember{"Active Member?"}
    CheckMember -- Yes --> Stream
    CheckMember -- No --> MemberDenied["Return 403 Forbidden\n(Log: Denied - Member Required)"]
    
    PolicyCheck -- Restricted --> CheckTier{"Member Tier Matches\nAllowedMembershipTypeIds?"}
    CheckTier -- Yes --> Stream
    CheckTier -- No --> TierDenied["Return 403 Forbidden\n(Log: Denied - Tier Restricted)"]
```

---

## 3. Anti-IDOR (Insecure Direct Object Reference) Protection

To prevent cross-tenant parameter tampering:
1. Every lookup in `DigitalResourcesController` matches both `Id` and `TenantId`.
2. Requests from Tenant B referencing Tenant A resource IDs return a generic `404 Not Found` without disclosing resource existence or metadata.
3. Access to non-published resources by non-staff patrons is denied with audit logging.
