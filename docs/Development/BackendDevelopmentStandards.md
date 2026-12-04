# Backend Development Standards (.NET 9 & C# 13)

## 1. C# Coding Conventions

- **Language Version**: C# 13 on .NET 9.0 LTS.
- **Nullable Reference Types**: Strictly enabled (`<Nullable>enable</Nullable>`). No unhandled null warnings permitted.
- **Entity Invariants**: Domain entities must encapsulate state. Use private/protected parameterless constructors for EF Core and public factory/invariant mutation methods (e.g. `public void Issue(Guid memberId, DateTimeOffset dueAt)`).
- **Asynchronous Code**: All I/O operations (database queries, Redis calls, HTTP dispatches) must be fully asynchronous (`async` / `await`) and accept a `CancellationToken`.
- **Dependency Injection**: Use constructor injection exclusively. Register dependencies with appropriate lifetimes (`Scoped` for DbContext and MediatR handlers; `Singleton` for cache managers and time abstractions).
- **Money & Precision**: Use `decimal` for all currency amounts. Never use `float` or `double`.
- **Date & Time**: Always use `DateTimeOffset` or UTC `DateTime`. Never call `DateTime.Now`.
