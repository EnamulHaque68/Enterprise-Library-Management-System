# Operational & Management Reports Guide
## Enterprise Multi-Tenant Library Management System (Modules M17 & M18)

---

## 1. Executive Summary & Purpose

The **Operational & Management Reports** subsystem (Module M17) paired with the **Role-Specific Dashboards** and **Analytics Engine** (Module M18) provides enterprise-grade business intelligence, compliance reporting, and operational monitoring across all tiers of the library organization.

This guide documents the full 15-report operational catalogue, real-time KPI metrics, the analytics visualization engine, and the OWASP-compliant CSV export security architecture.

---

## 2. Standardized Reports Catalogue (15 Core Reports)

| # | Report Key | Title | Category | Primary Target Roles | Description |
| :-: | :--- | :--- | :--- | :--- | :--- |
| **01** | `daily-circulation` | Daily Circulation Summary | Circulation | Librarian, Branch Manager | Summarizes loans issued, returned, and active counts per day. |
| **02** | `issue-return` | Issue & Return Detailed Log | Circulation | Librarian, Auditor | Granular transaction audit log of all checkouts and checkins with patron barcodes. |
| **03** | `overdue-books` | Overdue Books & Aging Report | Circulation / Finance | Circulation Desk, Collections | Active overdue loans, contact information, days overdue, and accrued fine charges. |
| **04** | `active-loans` | Active Loans Roster | Circulation | Librarian, Branch Staff | Comprehensive inventory of all books currently checked out to patrons. |
| **05** | `reservations` | Hold Requests & Queue Report | Reservations | Circulation Desk, Fulfillment | Current reservation backlog, queue positions, and hold shelf pickup deadlines. |
| **06** | `available-copies` | Available Copies Report | Inventory / Catalog | Cataloger, Branch Staff | On-shelf physical inventory available for checkout across branches. |
| **07** | `lost-damaged` | Lost & Damaged Assets Report | Inventory / Finance | Inventory Manager, Auditor | Physical copies marked Lost, Damaged, or UnderRepair with acquisition values. |
| **08** | `membership-status` | Member Roster by Status | Patrons / Admin | Institution Admin, Registrar | Patron registry classified by status (Active, Suspended, Expired, Blacklisted). |
| **09** | `new-members` | New Patron Registrations | Patrons / Admin | Community Outreach, Admin | Newly registered patrons enrolled within a specified date window. |
| **10** | `event-participation` | Event Attendance & Turnout Report | Events / Outreach | Event Coordinator, Admin | Turnout analytics, registration counts, and attendance rates per event. |
| **11** | `reading-programs` | Reading Program Performance | Events / Programs | Program Coordinator, Librarian | Program enrollments, milestone progress, and goal completion rates. |
| **12** | `collection-growth` | Collection Growth & Additions | Catalog / Procurement | Chief Librarian, Cataloger | Acquisition and catalog expansion rates grouped by classification and category. |
| **13** | `financial-reconciliation` | Financial Reconciliation Report | Finance / Accounting | Financial Officer, Auditor | Daily breakdown of fine assessments, collected payments, and fee waivers. |
| **14** | `acquisition-summary` | Procurement & Purchase Order Status | Procurement / Finance | Purchasing Agent, Admin | Purchase requisition, order fulfillment, and vendor expenditure summaries. |
| **15** | `digital-usage` | Digital Resource Access & Usage | Digital Library | Digital Librarian, Admin | View, stream, and download telemetry across e-books and multimedia assets. |

---

## 3. Detailed Report Specifications

### 3.1 `daily-circulation`
- **Supported Filters**: `StartDate`, `EndDate`, `BranchId`
- **Headers**: `Date`, `IssuesCount`, `ReturnsCount`, `ActiveLoans`
- **Summary Metrics**: `Total Loans in Range`, `Total Returns in Range`
- **Business Purpose**: Daily throughput auditing and staff scheduling optimization.

### 3.2 `issue-return`
- **Supported Filters**: `StartDate`, `EndDate`, `BranchId`, `SearchTerm`, `Status`
- **Headers**: `BookTitle`, `Barcode`, `MemberName`, `MemberNumber`, `Status`, `IssuedAt`, `ReturnedAt`
- **Summary Metrics**: `Total Transactions`
- **Business Purpose**: Concrete legal audit trail of physical possession transitions.

### 3.3 `overdue-books`
- **Supported Filters**: `BranchId`, `SearchTerm`
- **Headers**: `BookTitle`, `Barcode`, `MemberName`, `Email`, `DueDate`, `DaysOverdue`, `FineAmount`
- **Summary Metrics**: `Total Overdue Items`, `Total Accrued Fines`
- **Business Purpose**: Immediate recovery workflows and collection outreach.

### 3.4 `active-loans`
- **Supported Filters**: `BranchId`, `SearchTerm`
- **Headers**: `BookTitle`, `Barcode`, `MemberName`, `IssuedDate`, `DueDate`, `Status`
- **Summary Metrics**: `Total Active Loans`
- **Business Purpose**: Asset tracking and physical possession verification.

### 3.5 `reservations`
- **Supported Filters**: `BranchId`, `Status`, `SearchTerm`
- **Headers**: `BookTitle`, `MemberName`, `Status`, `QueuePosition`, `HoldPlacedDate`, `HoldExpiryDate`
- **Summary Metrics**: `Pending Holds`, `Ready For Pickup`
- **Business Purpose**: Fulfillment queue velocity and hold-shelf rotation management.

### 3.6 `available-copies`
- **Supported Filters**: `BranchId`, `SearchTerm`
- **Headers**: `BookTitle`, `Barcode`, `AccessionNumber`, `Price`, `Condition`, `Status`
- **Summary Metrics**: `Total Available Copies`
- **Business Purpose**: Stock verification, inter-branch loan transfers, and weed assessment.

### 3.7 `lost-damaged`
- **Supported Filters**: `BranchId`, `Status`
- **Headers**: `BookTitle`, `Barcode`, `AccessionNumber`, `Condition`, `Status`, `AcquisitionPrice`
- **Summary Metrics**: `Total Depreciated / Lost Items`, `Total Replacement Cost Exposure`
- **Business Purpose**: Insurance assessment, write-offs, and procurement replenishment.

### 3.8 `membership-status`
- **Supported Filters**: `Status`, `SearchTerm`
- **Headers**: `MemberNumber`, `FullName`, `Email`, `Category`, `Status`, `StartDate`, `ExpiryDate`
- **Summary Metrics**: `Total Patrons in Roster`
- **Business Purpose**: Patron lifecycle tracking, renewal drives, and compliance auditing.

### 3.9 `new-members`
- **Supported Filters**: `StartDate`, `EndDate`, `SearchTerm`
- **Headers**: `MemberNumber`, `FullName`, `Email`, `Category`, `RegisteredDate`
- **Summary Metrics**: `New Registrations in Period`
- **Business Purpose**: Patron acquisition trends and onboarding program analysis.

### 3.10 `event-participation`
- **Supported Filters**: `StartDate`, `EndDate`, `BranchId`
- **Headers**: `EventTitle`, `Category`, `Date`, `MaxCapacity`, `RegisteredCount`, `AttendedCount`, `TurnoutPercentage`
- **Summary Metrics**: `Total Events Hosted`, `Average Attendance Rate`
- **Business Purpose**: Community programming ROI and venue utilization planning.

### 3.11 `reading-programs`
- **Supported Filters**: `Status`
- **Headers**: `ProgramTitle`, `GoalType`, `TargetGoal`, `EnrolledPatrons`, `CompletedPatrons`, `CompletionPercentage`
- **Summary Metrics**: `Active Programs`, `Total Program Graduates`
- **Business Purpose**: Literacy initiative measurement and participant recognition.

### 3.12 `collection-growth`
- **Supported Filters**: `StartDate`, `EndDate`
- **Headers**: `Period`, `NewTitlesAdded`, `NewCopiesAccessioned`
- **Summary Metrics**: `Net Collection Expansion`
- **Business Purpose**: Collection development reporting to institutional boards and grantors.

### 3.13 `financial-reconciliation`
- **Supported Filters**: `StartDate`, `EndDate`
- **Headers**: `Date`, `AssessedFines`, `CollectedPayments`, `WaivedFines`
- **Summary Metrics**: `Total Levied`, `Total Collected`, `Total Waived`
- **Business Purpose**: Fiscal reconciliation against bank settlement ledgers and accounting journals.

### 3.14 `acquisition-summary`
- **Supported Filters**: `Status`, `StartDate`, `EndDate`
- **Headers**: `OrderNumber`, `VendorName`, `OrderDate`, `TotalAmount`, `Status`, `ExpectedDelivery`
- **Summary Metrics**: `Total Orders in Scope`, `Total Committed Procurement Spend`
- **Business Purpose**: Vendor SLA tracking and capital expenditure reconciliation.

### 3.15 `digital-usage`
- **Supported Filters**: `StartDate`, `EndDate`
- **Headers**: `ResourceTitle`, `FileFormat`, `TotalViews`, `TotalDownloads`, `LastAccessed`
- **Summary Metrics**: `Total Digital Interactions`
- **Business Purpose**: Digital license utilization and e-book acquisition priority setting.

---

## 4. Export Architecture & OWASP CSV Defense

### 4.1 RFC 4180 Compliance
All exports generated by `/api/v1/reports/export` strictly adhere to the RFC 4180 specification:
- Fields containing commas (`,`), quotation marks (`"`), or newlines (`\r\n`) are enclosed in double quotes.
- Internal double quotes are escaped as `""`.
- UTF-8 encoding with Byte Order Mark (BOM) ensures seamless ingestion across Microsoft Excel, Google Sheets, LibreOffice, and data pipeline ETL workers.

### 4.2 OWASP CSV Formula Injection Defense
When spreadsheets open CSV files, cells starting with formula trigger characters (`=`, `+`, `-`, `@`, `\t`, `\r`) are automatically executed by the spreadsheet software (formula injection / spreadsheet command injection).

Our `CsvHelperUtility.SanitizeForCsvFormulaInjection` automatically defends against this attack vector:
1. Detects any field starting with `= `, `+`, `-`, `@`, `\t`, or `0x09`.
2. Prefixes the value with a single quote character (`'`).
3. Ensures that spreadsheet software treats the cell as a literal text string rather than an executable command or external DDE formula (`=cmd|' /C calc'!A0`).

---

## 5. Role-Specific Dashboards Architecture

### 5.1 Platform Super Admin Dashboard (`/api/v1/dashboards/platform`)
- **Audience**: Platform Operator / DevOps / Global IT
- **Scope**: Cross-tenant aggregated metrics using EF Core `IgnoreQueryFilters()`.
- **RBAC**: Protected by `Permissions.Dashboards.Platform` or `SuperAdmin` role.
- **Key Metrics**: Total Tenants, Active/Suspended Tenant breakdown, Total Institutions, System Storage Consumption, Database Latency, Worker Health, and Recent Tenant telemetry table.

### 5.2 Institution Admin Dashboard (`/api/v1/dashboards/institution`)
- **Audience**: University Library Director / Chief Librarian / Campus IT
- **Scope**: Tenant-isolated view of all institutional assets, patron population, and circulation velocity.
- **RBAC**: Protected by `Permissions.Dashboards.Institution` or `InstitutionAdmin` role.
- **Key Metrics**: Catalog Titles, Physical Accessions, Available Copies, Active Loans, Overdue Fines, Branch Operational Breakdown table.

### 5.3 Librarian Desk Dashboard (`/api/v1/dashboards/librarian`)
- **Audience**: Frontline Circulation Staff / Desk Clerks
- **Scope**: Scoped to the librarian's assigned `BranchId`.
- **RBAC**: Protected by `Permissions.Dashboards.Branch` or `Librarian` role.
- **Key Metrics**: Today's Checkouts, Checkins, Renewals, Ready Hold Shelf Queue, Immediate Overdue Alerts, and Upcoming Library Events.

---

## 6. Comprehensive Analytics Engine

The Analytics Engine (`/api/v1/analytics/comprehensive`) aggregates library metrics into five strategic dimensions:

1. **Circulation Analytics**:
   - Monthly loan/return time series trends.
   - Categorical loan distribution.
   - Top 10 most borrowed bibliographic works.
   - Average loan duration before checkin.

2. **Catalog Analytics**:
   - Bibliographic format distribution (Hardcover, Paperback, Audiobook, eBook).
   - Language composition of physical holdings.
   - Unique titles vs physical accession ratio.
   - 6-month catalog expansion trajectory.

3. **Member Analytics**:
   - Active patron engagement ratio (`Active / Total`).
   - Patron status distribution (`Active`, `Suspended`, `Expired`).
   - Membership tier composition (`Student`, `Faculty`, `Standard`, `Corporate`).

4. **Financial Analytics**:
   - Monthly fine assessment versus realized collection comparison.
   - Fine charge reason breakdown (`Overdue`, `Damage`, `LostBook`, `ReplacementFee`).
   - Arrears aging buckets (`0-30 Days`, `31-60 Days`, `61-90 Days`, `90+ Days`).

5. **Digital & Events Analytics**:
   - E-book and digital asset download volume.
   - Event attendance turnout rates (`Attended / Registered`).
   - Category-wise event engagement.
   - Reading challenge enrollment and completion rates.

---

## 7. Multi-Tenant Data Isolation Guarantee

All queries executed by `DashboardService`, `ReportService`, and `AnalyticsService`:
1. Resolve the requesting tenant via `ITenantContext.CurrentTenantId`.
2. Automatically apply global EF Core query filters on all `BaseTenantEntity` types.
3. Verify that branch and date parameters belong exclusively to the authenticated tenant.
4. Block cross-tenant leaks with unit-test-proven isolation barriers.
