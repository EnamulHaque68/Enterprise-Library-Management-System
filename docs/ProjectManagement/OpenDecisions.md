# Open Architectural & Business Decisions (OD)

This document tracks all open technical and business decisions identified during Phase 1 requirements discovery. As mandated by the project governance rules, open decisions must be formally recorded and not silently resolved without stakeholder approval.

---

## Open Decisions Register

### OD-01: Tenant vs. Institution Relationship Model
- **Description**: Determine whether a single subscribing Tenant can own multiple independent Institutions, or if Tenant and Institution are strictly 1:1.
- **Current Status**: Open / Proposed Baseline 1:1.
- **Options**:
  1. *Option A (1:1)*: Each institution (e.g. "Dhaka University") is a distinct Tenant with its own database partition. (Recommended for SaaS simplicity).
  2. *Option B (1:Many)*: A school district or university system is a single Tenant managing multiple distinct institutional member bodies under one bill.
- **Recommendation**: Adopt Option A (1:1 Tenant = Institution) for the baseline, allowing multi-branch hierarchy (`Tenant -> Library -> Branches`) to represent multiple campuses.
- **Decision Owner**: Product Owner / SaaS Architect.

---

### OD-02: Self-Service Tenant Onboarding vs. Admin-Only Provisioning
- **Description**: Determine whether institutions can self-register on the SaaS portal with credit card provisioning or if all tenant provisioning is manual by Platform Super Admins.
- **Current Status**: Open / Recommended Super-Admin Provisioning.
- **Recommendation**: Platform Super Admin provisions initial institution tenant and admin credentials to ensure verification of legitimate educational/library organizations.
- **Decision Owner**: Business Stakeholder / Product Owner.

---

### OD-03: Inter-Branch Physical Copy Transfer & Float Policies
- **Description**: When a book copy borrowed from Branch A is returned at Branch B, does it permanently remain at Branch B ("floating collection") or must an in-transit transfer back to Branch A be enforced?
- **Current Status**: Open / Configurable Policy.
- **Recommendation**: Provide a configurable tenant setting: `AllowFloatingCopies (true/false)`. If false, returning at a different branch sets copy status to `InTransit` requiring staff check-in at home branch.
- **Decision Owner**: Library Operations Lead.

---

### OD-04: Payment Gateway Integration Provider Selection
- **Description**: Select default third-party online payment gateway (e.g., Stripe, SSLCommerz, bKash, PayPal) for digital fine settlements in the Member Portal.
- **Current Status**: Open / Provider-Neutral Interface Baseline.
- **Recommendation**: Design provider-neutral `IPaymentGateway` abstraction. Support Cash/Desk manual payments at launch; plug in specific commercial payment gateways per deploying country requirements.
- **Decision Owner**: Finance Lead / Product Owner.

---

### OD-05: External Email & SMS Delivery Providers
- **Description**: Select production transactional email (SendGrid, AWS SES, SMTP) and SMS gateway providers (Twilio, local SMS API).
- **Current Status**: Open / Provider-Neutral Interface Baseline.
- **Recommendation**: Implement `IEmailSender` and `ISmsSender` abstractions with standard SMTP and console mock implementations for development.
- **Decision Owner**: Technical Lead.

---

### OD-06: Digital Resource Storage Provider
- **Description**: Determine the persistent cloud storage backend for PDF research documents, thesis uploads, and book covers.
- **Current Status**: Open / Storage Abstraction Baseline.
- **Recommendation**: Implement `IFileStorageService` with `LocalFileSystemStorage` for development/on-premise and `AzureBlobStorage` / `S3Storage` for cloud deployment.
- **Decision Owner**: DevOps Lead / Cloud Architect.

---

### OD-07: Patron Data Privacy & Retention Schedules
- **Description**: Determine how long historical loan and circulation transactions are retained after loans are settled to comply with local privacy regulations (GDPR, institutional data policies).
- **Current Status**: Open / Awaiting Organization Legal Input.
- **Recommendation**: Retain full transaction history for statistical analysis, with capability to anonymize `MemberId` on closed loans older than 3 years if requested by policy.
- **Decision Owner**: Legal / Compliance Officer.

---

### OD-08: Backup Retention Schedule
- **Description**: Define the formal backup retention duration for production database snapshots.
- **Current Status**: Proposed Baseline.
- **Recommendation**: Nightly full backups retained for 30 days; monthly full backups retained for 1 year. Transaction log backups retained for 7 days.
- **Decision Owner**: DevOps / Database Administrator.

---

### OD-09: RFID Gate & Hardware Protocol Scope
- **Description**: Clarify whether hardware RFID reader protocols (SIP2, NCIP) are required in initial delivery or deferred to future extensions.
- **Current Status**: Deferred to Future Scope (as confirmed by SRS v1.0 and v2.0).
- **Recommendation**: Baseline supports barcode keyboard-wedge HID scanners. Design software adapter boundaries for future SIP2/RFID integration.
- **Decision Owner**: Product Owner.
