# Enterprise Library Management System

<p align="center">
  <strong>A Modern, Scalable and Enterprise-Grade Library Management Platform</strong>
  <br />
  Built with Clean Architecture, Modular Monolith and CQRS principles.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Backend-ASP.NET%20Core-512BD4?logo=dotnet" />
  <img src="https://img.shields.io/badge/Frontend-Angular-DD0031?logo=angular" />
  <img src="https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver" />
  <img src="https://img.shields.io/badge/Architecture-Clean%20Architecture-blue" />
  <img src="https://img.shields.io/badge/Pattern-CQRS-0F766E" />
  <img src="https://img.shields.io/badge/Platform-Multi--Tenant%20SaaS-2563EB" />
</p>

---

## Table of Contents

1. [Project Overview](#-project-overview)
2. [Project Vision](#-project-vision)
3. [Core Objectives](#-core-objectives)
4. [Technology Stack](#-technology-stack)
5. [System Architecture](#-system-architecture)
6. [Clean Architecture](#-clean-architecture)
7. [Modular System Design](#-modular-system-design)
8. [System Modules](#-system-modules)
9. [User Roles and Access](#-user-roles-and-access)
10. [Core Business Workflows](#-core-business-workflows)
11. [Multi-Tenant Architecture](#-multi-tenant-architecture)
12. [Database Architecture](#-database-architecture)
13. [Frontend Architecture](#-frontend-architecture)
14. [Security Architecture](#-security-architecture)
15. [Background Processing and Notifications](#-background-processing-and-notifications)
16. [Repository Structure](#-repository-structure)
17. [Prerequisites](#-prerequisites)
18. [Installation and Setup](#-installation-and-setup)
19. [Configuration](#-configuration)
20. [Build and Testing](#-build-and-testing)
21. [Deployment](#-deployment)
22. [Non-Functional Requirements](#-non-functional-requirements)
23. [Development Guidelines](#-development-guidelines)
24. [Implementation Verification](#-implementation-verification)
25. [Future Extensibility](#-future-extensibility)
26. [License](#-license)

---

## 📖 Project Overview

The **Enterprise Library Management System (LMS)** is designed as a comprehensive library management platform that aims to digitize and streamline the complete operational lifecycle of libraries.

The platform is designed to support different types of institutions, including:

- School Libraries
- College Libraries
- University Libraries
- Public Libraries
- Institutional Libraries
- Specialized Libraries

It provides a centralized environment for managing books, physical copies, members, librarians, circulation, reservations, inventory, procurement, financial transactions, digital resources, notifications and reporting.

The system is designed around a multi-tenant SaaS model, allowing multiple institutions to operate independently while sharing a common application platform.

The project follows:

- Clean Architecture
- Modular Monolith Architecture
- CQRS (Command Query Responsibility Segregation)
- Domain-Driven Design principles where appropriate
- RESTful API design
- Multi-Tenant SaaS Architecture

> **Important:** This README documents the intended product scope and architectural direction. Individual features must be verified against their actual implementation and automated tests before being considered complete or production-ready.

## 🎯 Project Vision

To build a reliable, maintainable and scalable library management platform that simplifies library operations through structured business workflows, secure access control, reusable modules and a consistent user experience.

### Core Objectives

- Centralize library operations.
- Automate book circulation and inventory workflows.
- Maintain accurate book and member records.
- Simplify membership and borrowing management.
- Support reservation and queue management.
- Provide transparent fine and payment tracking.
- Enable public book discovery through OPAC.
- Provide members with self-service functionality.
- Support digital resource management.
- Deliver actionable reports and analytics.
- Maintain secure tenant and branch-level data isolation.
- Provide an architecture that can evolve without unnecessary rewrites.

---

## 🛠 Technology Stack

The selected project technology baseline is:

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core Web API |
| Programming Language | C# |
| Frontend | Angular 22+ |
| Frontend Language | TypeScript |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Architecture | Clean Architecture |
| Application Structure | Modular Monolith |
| Design Pattern | CQRS |
| API Style | RESTful API |
| Solution File | LMS.sln |
| Containerization | Docker |
| Package Management | NuGet and npm |
| Frontend Testing | Vitest (verify workspace configuration) |
| Version Control | Git and GitHub |

Additional architectural capabilities may include:

- MediatR or an equivalent request-dispatching approach
- FluentValidation
- SignalR
- Redis
- Background Worker
- Transactional Outbox
- Provider-neutral email/SMS integrations
- Abstracted file storage

The exact versions and installed packages should be confirmed from the project files.

---

## 🏗 System Architecture

The system follows a Modular Monolith architecture with clearly separated business modules and Clean Architecture boundaries.

### High-Level Architecture

```mermaid
flowchart TB

    subgraph Clients["Client Applications"]
        A["Platform Admin"]
        B["Institution Admin"]
        C["Librarian"]
        D["Member Portal"]
        E["Public OPAC"]
    end

    subgraph Frontend["Frontend Layer"]
        F["Angular Application"]
        G["Core Services"]
        H["Shared Components"]
        I["Feature Modules"]
    end

    subgraph Backend["ASP.NET Core API"]
        J["API Controllers / Endpoints"]
        K["Authentication & Authorization"]
        L["Application Layer"]
        M["CQRS Commands & Queries"]
    end

    subgraph Business["Business Modules"]
        N["Catalog"]
        O["Inventory"]
        P["Members"]
        Q["Circulation"]
        R["Reservations"]
        S["Finance"]
        T["Procurement"]
        U["Notifications"]
        V["Digital Library"]
        W["Reporting"]
    end

    subgraph Infrastructure["Infrastructure Layer"]
        X["Entity Framework Core"]
        Y["SQL Server"]
        Z["Redis / Cache"]
        AA["Background Worker"]
        AB["External Integrations"]
    end

    A --> F
    B --> F
    C --> F
    D --> F
    E --> F

    F --> G
    F --> H
    F --> I

    I --> J
    J --> K
    J --> L
    L --> M

    M --> N
    M --> O
    M --> P
    M --> Q
    M --> R
    M --> S
    M --> T
    M --> U
    M --> V
    M --> W

    N --> X
    O --> X
    P --> X
    Q --> X
    R --> X
    S --> X
    T --> X

    X --> Y
    L --> Z
    U --> AA
    AA --> AB
```

### Architectural Goals

1. Separation of concerns.
2. Independent business module boundaries.
3. Low coupling between modules.
4. High cohesion within modules.
5. Dependency inversion.
6. Testable business logic.
7. Secure data access.
8. Consistent API contracts.
9. Maintainable frontend structure.
10. Future extensibility.

---

## 🧱 Clean Architecture

The backend follows four logical architectural layers.

### 1. Presentation Layer

Responsible for communication with external clients.

Responsibilities:

- REST API endpoints
- HTTP request handling
- Request and response DTOs
- Authentication and authorization integration
- API validation boundaries
- Consistent error responses

### 2. Application Layer

Responsible for application use cases and orchestration.

Responsibilities:

- CQRS Commands
- CQRS Queries
- Command and Query Handlers
- Application services
- Validation
- DTO mapping
- Interfaces and abstractions
- Transaction orchestration

### 3. Domain Layer

Contains the core business rules.

Responsibilities:

- Domain entities
- Value objects
- Business invariants
- Domain services
- Domain events
- Entity state transitions
- Business policy enforcement

The Domain Layer should not depend on database, web framework or UI implementation details.

### 4. Infrastructure Layer

Responsible for technical implementations.

Responsibilities:

- Entity Framework Core
- SQL Server persistence
- Repository implementations where appropriate
- External service adapters
- File storage
- Background processing
- Cache implementation
- Email/SMS integrations

### Dependency Direction

```mermaid
flowchart TD
    Presentation["Presentation Layer"]
    Application["Application Layer"]
    Domain["Domain Layer"]
    Infrastructure["Infrastructure Layer"]

    Presentation --> Application
    Infrastructure --> Application
    Application --> Domain
    Infrastructure --> Domain
```

**Core rule:** Dependencies should point toward the Domain and Application abstractions, not toward infrastructure implementations.

---

## 🧩 Modular System Design

The platform is organized around business capabilities rather than one large collection of unrelated classes.

Each module should maintain clear boundaries for its:

- Domain
- Application
- Infrastructure
- Presentation or API integration

Modules should communicate through explicit contracts, application interfaces or domain events where appropriate.

### Example Module Organization

```text
src/
├── BuildingBlocks/
│   ├── Common/
│   ├── Domain/
│   ├── Application/
│   ├── Infrastructure/
│   └── Contracts/
│
├── Host/
│   └── LibraryManagement.Api/
│
├── Modules/
│   ├── Identity/
│   ├── Catalog/
│   ├── Inventory/
│   ├── Members/
│   ├── Circulation/
│   ├── Reservations/
│   ├── Finance/
│   ├── Acquisition/
│   ├── Notifications/
│   ├── DigitalLibrary/
│   ├── Events/
│   ├── Search/
│   ├── Reporting/
│   ├── Audit/
│   └── Administration/
│
└── Workers/
    └── LibraryManagement.Worker/
```

This is an illustrative logical organization. Confirm the actual project directory structure before treating it as the repository's exact structure.

---

## 📚 System Modules

The Master SRS defines 25 major modules.

| ID | Module | Main Responsibilities |
|---|---|---|
| M01 | Authentication & Account Security | Login, account security and credential management |
| M02 | User, Role & Permission Management | Users, roles and permission administration |
| M03 | Library & Branch Management | Institutions, libraries and branches |
| M04 | Book Catalog Management | Books, authors, publishers and classifications |
| M05 | Physical Copy & Accession Management | Physical copies, accession numbers and barcodes |
| M06 | Member Management | Member profiles and library cards |
| M07 | Membership & Policy Management | Membership types, rules and limits |
| M08 | Circulation Management | Issue, return, renewal and loan history |
| M09 | Reservation & Queue Management | Book reservations and queue processing |
| M10 | Fines, Charges & Payments | Fine assessment, payments and receipts |
| M11 | Inventory & Stock Management | Stock movement, condition and stocktake |
| M12 | Acquisition & Procurement | Suppliers, purchase requests and receiving |
| M13 | Notifications & Communication | Notifications, templates and delivery |
| M14 | Public OPAC | Public catalog and availability search |
| M15 | Member Self-Service Portal | Member account and borrowing activities |
| M16 | Digital Library & Resources | Digital resources and access control |
| M17 | Reports & Analytics | Operational and management reports |
| M18 | Role-Specific Dashboards | Role-based dashboards |
| M19 | Audit & Activity Monitoring | Business and administrative activity tracking |
| M20 | System Settings & Policies | System configuration and policies |
| M21 | Search, Filtering & Global Search | Search, filtering and pagination |
| M22 | Events & Reading Programs | Events, registration and reading programs |
| M23 | Advanced Library Operations | Advanced library workflows |
| M24 | Integrations & Automation | External integrations and automation |
| M25 | Backup, Deployment & Maintenance | Deployment and operational maintenance |

---

## 👥 User Roles and Access

The platform is designed for multiple user groups.

| Role | Main Responsibilities |
|---|---|
| Platform Super Admin | Platform-level administration and tenant oversight |
| Institution Admin | Institution configuration and administration |
| Librarian | Daily library operations |
| Member | Personal account and library services |
| Public Visitor | Public catalog discovery |

Access must be enforced by server-side authorization and tenant/branch scope checks.

Frontend route guards and hidden UI elements are usability features, not security boundaries.

---

## 🔄 Core Business Workflows

### 1. Book Acquisition Workflow

```mermaid
flowchart TD
    A["Purchase Request"] --> B["Approval"]
    B --> C["Purchase Order"]
    C --> D["Receive Books"]
    D --> E["Catalog Record"]
    E --> F["Create Physical Copies"]
    F --> G["Assign Accession Number"]
    G --> H["Generate / Assign Barcode"]
    H --> I["Assign Branch and Shelf"]
    I --> J["Update Inventory"]
```

### 2. Book Issue Workflow

```mermaid
flowchart TD
    A["Identify Member"] --> B["Validate Membership"]
    B --> C["Check Borrowing Eligibility"]
    C --> D["Identify Physical Copy"]
    D --> E["Check Copy Availability"]
    E --> F["Apply Loan Policy"]
    F --> G["Calculate Due Date"]
    G --> H["Create Loan Transaction"]
    H --> I["Update Copy Status"]
    I --> J["Audit and Receipt"]
```

### 3. Book Return Workflow

```mermaid
flowchart TD
    A["Identify Active Loan"] --> B["Validate Copy"]
    B --> C["Calculate Overdue Charge"]
    C --> D["Record Return Condition"]
    D --> E["Close Loan"]
    E --> F["Update Copy Status"]
    F --> G{"Eligible Reservation?"}
    G -->|Yes| H["Allocate Hold"]
    G -->|No| I["Mark Available"]
    H --> J["Notify Member"]
    I --> K["Record Audit"]
    J --> K
```

### 4. Reservation Workflow

```mermaid
flowchart TD
    A["Member Requests Book"] --> B["Validate Eligibility"]
    B --> C["Create Reservation"]
    C --> D["Assign Queue Position"]
    D --> E["Copy Becomes Available"]
    E --> F["Allocate to Next Eligible Member"]
    F --> G["Set Hold Expiry"]
    G --> H["Notify Member"]
    H --> I{"Collected Before Expiry?"}
    I -->|Yes| J["Fulfill Reservation"]
    I -->|No| K["Expire Hold"]
    K --> L["Advance Queue"]
```

### 5. Fine and Payment Workflow

```mermaid
flowchart TD
    A["Fine / Charge Assessment"] --> B["Record Outstanding Balance"]
    B --> C["Member Payment"]
    C --> D["Validate Amount"]
    D --> E["Post Payment"]
    E --> F["Update Financial Balance"]
    F --> G["Generate Receipt"]
    G --> H["Audit Transaction"]
```

These diagrams describe intended business sequences. Exact policy conditions and transaction boundaries must be verified against the implementation and SRS.

---

## 🏢 Multi-Tenant Architecture

The selected SaaS architecture uses:

**Shared Database + Shared Schema + TenantId**

Each institution operates within its own tenant boundary.

### Tenant Data Flow

```mermaid
flowchart TD
    A["Incoming Request"] --> B["Authentication"]
    B --> C["Resolve Tenant Context"]
    C --> D["Validate User Tenant Access"]
    D --> E["Check Role and Permission"]
    E --> F["Apply Tenant Data Scope"]
    F --> G["Execute Business Operation"]
    G --> H["Tenant-Scoped Database"]
```

### Tenant Security Principles

- Every tenant-owned record must have appropriate tenant ownership.
- Tenant context must be resolved and validated server-side.
- Cross-tenant data access must be prevented.
- Branch-level access must be checked where applicable.
- Background jobs must preserve tenant context.
- Real-time events must not leak information between tenants.
- Tenant isolation must be covered by automated security tests.

---

## 🗄 Database Architecture

The database uses SQL Server with Entity Framework Core as the selected persistence technology.

The logical data model includes business areas such as:

- Tenant and institution
- Library and branch
- User, role and permission
- Book, edition and classification
- Author and publisher
- Physical copy and accession
- Member and membership
- Loan and circulation transaction
- Reservation and queue
- Fine, payment and receipt
- Supplier and purchase order
- Inventory and stock movement
- Digital resource
- Notification and delivery log
- Audit event
- Event and registration

### Data Integrity Expectations

- Appropriate primary and foreign keys.
- Tenant-aware relationships.
- Unique constraints for business identifiers.
- Database transactions for critical operations.
- Concurrency protection for shared resources.
- Safe and traceable migrations.
- UTC-based timestamps with timezone-aware business calculations.

The actual entity names, relationships and migration history should be taken from the implemented EF Core model.

---

## 🎨 Frontend Architecture

The frontend uses Angular and follows a feature-oriented structure.

### Recommended Logical Organization

```text
src/app/
│
├── core/
│   ├── authentication/
│   ├── authorization/
│   ├── interceptors/
│   ├── guards/
│   ├── services/
│   └── models/
│
├── shared/
│   ├── components/
│   ├── directives/
│   ├── pipes/
│   ├── utilities/
│   └── shared.module-or-standalone-components/
│
├── layout/
│   ├── admin-layout/
│   ├── librarian-layout/
│   ├── member-layout/
│   └── public-layout/
│
└── features/
    ├── dashboard/
    ├── catalog/
    ├── inventory/
    ├── members/
    ├── circulation/
    ├── reservations/
    ├── finance/
    ├── procurement/
    ├── notifications/
    ├── digital-library/
    ├── reports/
    └── settings/
```

### Frontend Design Goals

- Consistent design system.
- Responsive layouts.
- Reusable components.
- Feature-based routing.
- Lazy loading where appropriate.
- Centralized API communication.
- Consistent loading, empty, error and success states.
- Accessible forms and navigation.
- Role-aware user experience.

This structure is a recommended logical organization, not a claim about every existing frontend directory.

---

## 🔐 Security Architecture

Security is a core system requirement.

### Authentication

- Secure account authentication.
- Modern adaptive password hashing.
- Secure token lifecycle.
- Refresh-token protection where applicable.
- Account lockout and abuse protection.

### Authorization

- Role-based access control.
- Permission-based authorization.
- Tenant-level restrictions.
- Branch-level restrictions.
- Server-side ownership validation.

### Data Protection

- HTTPS in production.
- Secure secret management.
- Input validation.
- Parameterized data access.
- Safe file upload validation.
- Consistent structured error responses.
- Audit logging for critical actions.

### Audit and Monitoring

Important actions should record:

- Actor
- Action
- Entity
- Entity identifier
- Timestamp
- Correlation identifier
- Relevant safe before/after context

Application diagnostic logs and business audit records should remain separate concerns.

---

## 🔔 Background Processing and Notifications

The architecture allows long-running and scheduled tasks to be handled outside normal HTTP request processing.

Potential responsibilities include:

- Due-date reminders.
- Overdue detection.
- Reservation expiry.
- Membership expiry reminders.
- Notification delivery.
- Report generation.
- Bulk import/export processing.

### Notification Channels

- In-app notifications
- Email
- SMS
- Real-time UI updates using SignalR where implemented

Background operations should be retry-safe, observable and tenant-aware.

A Transactional Outbox can help ensure that business transactions and event delivery remain consistent.

---

## 📂 Repository Structure

The following entries are visible at the repository root:

```text
Enterprise-Library-Management-System/
│
├── .config/
├── .github/
│   └── workflows/
│
├── NuGet/
├── docker/
├── docs/
├── public/
├── src/
├── tests/
│
├── .editorconfig
├── .env.example
├── .gitignore
├── .prettierrc
├── Directory.Build.props
│
├── Dockerfile.frontend
├── docker-compose.production.yml
│
├── LMS.sln
├── angular.json
├── package.json
├── package-lock.json
├── tsconfig.app.json
├── tsconfig.json
└── tsconfig.spec.json
```

Internal folder and project names should be verified from the source tree before adding more detailed structure.

---

## ⚙ Prerequisites

Install the required development tools:

- Git
- Node.js
- npm
- .NET SDK compatible with the backend projects
- Microsoft SQL Server
- Visual Studio or Visual Studio Code
- Docker Desktop (for container-based development)

Check the project files for exact supported versions.

---

## 🚀 Installation and Setup

### 1. Clone Repository

```bash
git clone https://github.com/EnamulHaque68/Enterprise-Library-Management-System.git

cd Enterprise-Library-Management-System
```

### 2. Install Frontend Dependencies

```bash
npm install
```

