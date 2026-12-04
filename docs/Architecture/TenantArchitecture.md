# Multi-Tenant SaaS Architecture

## 1. Enterprise Multi-Tenancy Vision

The LMS platform is built from the ground up as a multi-tenant Software-as-a-Service (SaaS) application. Multiple diverse educational and public library institutions operate concurrently on shared cloud infrastructure with guaranteed logical data isolation, independent institutional branding, distinct operational policies, and custom branch networks.

---

## 2. Six-Level Conceptual Hierarchy

The system enforces a clean separation of concerns across the organizational structure:

```mermaid
graph TD
    Level1[1. Platform Layer] -->|Provisions & Manages Subscriptions| Level2[2. Tenant Layer]
    Level2 -->|Represents Legal Subscriber| Level3[3. Institution Layer]
    Level3 -->|Operates| Level4[4. Library Organization]
    Level4 -->|Consists of Campuses & Facilities| Level5[5. Branch Network]
    Level5 -->|Houses Shelves & Physical Assets| Level6[6. Operational Data]
    
    Level6 --> BookCopies[Physical Copies & Barcodes]
    Level6 --> Members[Patrons & Library Cards]
    Level6 --> Loans[Circulation Loans & Fines]
    Level6 --> Reservations[Holds & Queue Entries]
```

### Responsibility Breakdown:
1. **Platform Layer**: Super Admin governance, billing tiers, global feature flags, infrastructure health monitoring.
2. **Tenant Layer**: SaaS customer boundary (`platform.Tenants`). Holds the unique subdomain identifier (e.g. `oxford`), subscription status (`Active`, `Suspended`), and primary administrative billing profile.
3. **Institution Layer**: The academic or civic organization (e.g. "Oxford University"). Enforces institutional identity, global policies, academic terms, and staff directory.
4. **Library Organization**: The library system administration entity. Defines catalog taxonomies, borrowing rules, and central acquisition.
5. **Branch Network**: The physical facility or campus (e.g., "Bodleian Library", "Radcliffe Science Library"). Owns physical floors, rooms, sections, shelves, racks, and branch-assigned staff.
6. **Operational Data**: All transactional entities (`BookCopy`, `Member`, `Loan`, `Reservation`, `FineCharge`, `AuditLog`) tied to `TenantId` and scoped to specific `BranchId` where physical presence applies.

---

## 3. Tenant Lifecycle Management

1. **Provisioning**:
   - Platform Super Admin invokes `POST /api/v1/platform/tenants` specifying institution name, subdomain slug (e.g. `greenwood-high`), admin email, and subscription tier.
   - System provisions the tenant record, initializes default roles (Institution Admin, Senior Librarian, Assistant Librarian, Member), and creates default borrowing/fine policies.
2. **Activation & Onboarding**:
   - Admin receives cryptographically signed invitation link, sets password, and enters library profile settings (timezone, currency, operating hours).
3. **Suspension**:
   - If subscription expires or policy violation occurs, Super Admin toggles status to `Suspended`.
   - Redis tenant cache invalidates immediately. Subsequent HTTP requests, SignalR handshakes, and background tasks for that tenant are immediately rejected with HTTP 403 `TENANT_SUSPENDED`.
4. **Reactivation**:
   - Instantly restores access upon Super Admin action.
5. **Offboarding & Data Archival**:
   - Scheduled export of institution data (catalog, loans, audit logs) followed by controlled soft-deletion.
