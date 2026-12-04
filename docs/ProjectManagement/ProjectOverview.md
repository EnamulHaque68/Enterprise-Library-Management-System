# Project Overview — Enterprise Multi-Tenant Library Management System (LMS)

## 1. Project Vision & Goals

The Enterprise Multi-Tenant Library Management System (LMS) is a modern, enterprise-grade Software-as-a-Service (SaaS) platform built to serve educational institutions (schools, colleges, universities), public library systems, research institutes, and multi-branch library networks.

### Primary Objectives:
- **Multi-Tenant SaaS**: Support hundreds of distinct institutions on a shared platform with strict logical database and operational isolation.
- **Full Circulation Automation**: Reliable, transactional book issues, returns, renewals, reservations, holds, and fines.
- **Strict Role-Based Access Control**: Four main user experiences: Platform Super Admin, Institution Admin, Librarian, and Member & Public OPAC.
- **Enterprise-Grade Technology Stack**: ASP.NET Core Web API on .NET 9, Clean Architecture, Modular Monolith, CQRS with MediatR, Entity Framework Core 9, Microsoft SQL Server, Angular 21+, Redis, and SignalR.
- **Physical vs Bibliographic Distinction**: Strict separation of bibliographic `Book` records and physical `BookCopy` records.
- **Traceability & Auditability**: Zero silent hard-deletions; immutable audit trails for all sensitive financial and circulation operations.

---

## 2. Supported Library Profiles

1. **School / College Libraries**: Student and teacher membership tiers, academic term tracking, guardian contact metadata, term-based loan policies.
2. **University Libraries**: Faculty, researcher, undergraduate, and postgraduate tiers; departmental faculty libraries; thesis/reference-only collections; cross-branch campus circulation.
3. **Public Library Systems**: General public memberships, community programs, open public access catalog (OPAC), multi-branch municipal systems.
4. **Research & Specialist Libraries**: Special collections, reference-only restrictions, periodicals/journals, inter-library loan workflows.

---

## 3. Core Software Interfaces

```
+-----------------------------------------------------------------------------------------------+
|                                      LMS SAAS PLATFORM                                        |
+-------------------------------+-------------------------------+-------------------------------+
| 1. Platform Super Admin       | 2. Institution Admin          | 3. Librarian Portal           |
| - Tenant provisioning         | - Branch & location hierarchy | - High-speed desk circulation |
| - Subscription tiers          | - Staff & role assignments    | - Barcode scan workflows      |
| - Platform health & metrics   | - Borrowing & fine policies   | - Inventory stocktaking       |
| - Tenant activation/suspend   | - Procurement & PO approval   | - Hold allocations & fines    |
+-------------------------------+-------------------------------+-------------------------------+
| 4. Member Self-Service Portal                                 | 5. Public OPAC Portal         |
| - Personal active loans, due dates, renewal requests          | - Public catalog discovery    |
| - Reservation queue standings & personal fine history         | - Title availability counts   |
| - Digital card display & in-app notifications                 | - Zero member data disclosure |
+---------------------------------------------------------------+-------------------------------+
```

---

## 4. Architectural Guardrails
- **Modular Monolith**: 25 cohesive modules with clean boundary encapsulation.
- **CQRS**: Commands for write operations with domain validation and optimistic concurrency; queries for optimized read projections.
- **Transactional Outbox**: Guaranteed background processing without distributed two-phase commit overhead.
- **Shared Database + Shared Schema + TenantId**: Automated EF Core global query filtering and composite indexes.
