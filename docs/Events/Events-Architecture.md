# Module M22: Events & Reading Programs Architecture

## 1. Architectural Overview
The Events and Reading Programs module (Module M22) provides library administrators, event organizers, and library patrons with capabilities to plan, organize, publish, and track library events, workshops, book clubs, lectures, and reading challenges.

Implemented strictly following Clean Architecture and Domain-Driven Design (DDD):
- **Domain Layer (`LMS.BuildingBlocks.Domain.Entities.Events`)**: Contains rich domain entities representing events, registrations, attendance records, reading programs, member enrollments, and reading progress logs.
- **Contracts Layer (`LMS.BuildingBlocks.Contracts.Events`)**: Contains DTOs, command/query requests, filter criteria, and service interface contracts (`ILibraryEventService`, `IReadingProgramService`).
- **Infrastructure Layer (`LMS.BuildingBlocks.Infrastructure.Events`)**: Implements business workflows, multi-tenant isolation, capacity validation, waitlist auto-promotion, progress recalculation, and in-app notifications.
- **API Host Layer (`LMS.Api.Controllers`)**: Exposes RESTful endpoints via `EventsController` and `ReadingProgramsController` protected by RBAC permissions and tenant-aware filters.
- **Frontend Layer (`src/app/features/events/` and `src/app/features/member/`)**: Responsive Angular 21+ interfaces for library staff administration and patron self-service.

## 2. Multi-Tenant Partitioning
All entities inherit from `BaseTenantEntity` and are mapped to the `events` SQL Server schema:
- `events.LibraryEvents`
- `events.EventRegistrations`
- `events.EventAttendances`
- `events.ReadingPrograms`
- `events.ReadingProgramEnrollments`
- `events.ReadingProgressLogs`

Automated EF Core query filters (`WHERE TenantId = @TenantId`) ensure strict multi-tenant isolation across all queries and modifications.
