# Angular Catalog UI Architecture
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Angular 22 Implementation Overview

The frontend catalog architecture consists of standalone models and service integrations:
- **Models**: [catalog.models.ts](file:///e:/IsBD/Job_work\LibraryManagementSystems\src\app\core\models\catalog.models.ts)
- **Service**: [catalog.service.ts](file:///e:/IsBD/Job_work\LibraryManagementSystems\src\app\core\services\catalog.service.ts)
- **Specs**: [catalog.service.spec.ts](file:///e:/IsBD/Job_work\LibraryManagementSystems\src\app\core\services\catalog.service.spec.ts)

---

## 2. Service Features

1. **Reactive Typed Observables**: All methods return typed `Observable<T>` or `Observable<PagedList<T>>`.
2. **HttpParams Query Serialization**: Pagination and filters (`search`, `publisherId`, `categoryId`, `isbn`, etc.) are serialized cleanly into standard HTTP query parameters.
3. **Multi-Tenant Automatic Interception**:
   - `TenantHeaderInterceptor` automatically appends `X-Tenant-Id`.
   - `AuthInterceptor` automatically appends `Authorization: Bearer <Token>`.
   - `CorrelationIdInterceptor` automatically attaches `X-Correlation-Id`.
