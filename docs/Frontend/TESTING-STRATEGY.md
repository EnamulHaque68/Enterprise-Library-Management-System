# Frontend Testing Strategy & Test Execution Guide
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 04 (Angular Frontend Foundation)*

---

## 1. Testing Framework

- **Test Runner**: **Vitest 5+** with JSDOM environment (`ng test`).
- **Test Types**:
  - Component unit tests (`*.component.spec.ts`)
  - Service unit tests (`*.service.spec.ts`)
  - Interceptor tests (`*.interceptor.spec.ts`)
  - Validator tests (`*.validators.spec.ts`)
  - Route tests (`app.routes.spec.ts`)

---

## 2. Test Execution Commands

```powershell
# Run all frontend tests once (headless)
npm test -- --watch=false

# Run tests in continuous watch mode
npm test
```

---

## 3. Test Coverage Summary

- **Total Test Files**: 15 spec suites
- **Total Tests**: 36 tests
- **Pass Rate**: 100.0% (36 passed, 0 failed)
