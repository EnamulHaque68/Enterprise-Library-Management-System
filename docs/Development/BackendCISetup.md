# Backend CI/CD Pipeline Setup
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 03 (Backend Solution Foundation)*

---

## 1. CI Pipeline Workflow (GitHub Actions)

```yaml
name: LMS Backend Foundation CI

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  build-and-test:
    runs-on: ubuntu-latest

    steps:
    - name: Checkout Code
      uses: actions/checkout@v4

    - name: Setup .NET 9 SDK
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: '9.0.x'

    - name: Restore Dependencies
      run: dotnet restore LMS.sln

    - name: Build Solution
      run: dotnet build LMS.sln --no-restore --configuration Release

    - name: Execute Tests (Unit, Architecture, Integration)
      run: dotnet test LMS.sln --no-build --configuration Release --verbosity normal --collect:"XPlat Code Coverage"
```

---

## 2. Quality Gates

1. **Zero Compiler Warnings**: All projects build cleanly.
2. **100% Passing Tests**: All Unit, Architecture, and Integration tests must pass.
3. **Architecture Boundary Enforcement**: `LMS.ArchitectureTests` acts as an automated regression guard ensuring no Clean Architecture layers are breached.
