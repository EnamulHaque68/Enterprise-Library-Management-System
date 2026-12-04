# Dependency Injection Design
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 03 (Backend Solution Foundation)*

---

## 1. DI Architecture and Service Lifetimes

The LMS backend relies entirely on ASP.NET Core's built-in `IServiceCollection` using clean extension methods per BuildingBlock.

| Service | Lifetime | Justification |
| :--- | :--- | :--- |
| `IClock` (`SystemClock`) | **Singleton** | Stateless utility providing UTC timestamps. |
| `ITenantContext` (`TenantContext`) | **Scoped** | Per-request context carrying resolved TenantId. |
| `ITenantResolver` (`HeaderTenantResolver`) | **Singleton** | Stateless resolver reading incoming request headers. |
| `ICorrelationIdAccessor` | **Scoped** | Per-request ambient storage for distributed correlation ID. |
| `IAuthorizationHandler` (`PermissionAuthorizationHandler`) | **Singleton** | Stateless permission validation logic. |
| `IOutboxStore` (`InMemoryOutboxStore`) | **Singleton** | Thread-safe in-memory store for foundation testing. |
| `IDomainEventDispatcher` (`InMemoryDomainEventDispatcher`) | **Scoped** | Dispatches domain events within the request unit of work. |
| `IDatabaseConnectionFactory` (`SqlConnectionFactory`) | **Singleton** | Creates and opens ADO.NET connections on demand. |

---

## 2. Composition Root Extension Chain

In `Program.cs`, services are registered declaratively:

```csharp
builder.Services.AddBuildingBlocksCommon();
builder.Services.AddBuildingBlocksApplication(typeof(Program).Assembly);
builder.Services.AddBuildingBlocksMultiTenancy();
builder.Services.AddBuildingBlocksAuthorization();
builder.Services.AddBuildingBlocksMessaging();
builder.Services.AddBuildingBlocksObservability();
builder.Services.AddBuildingBlocksInfrastructure(builder.Configuration);
```
