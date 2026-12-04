# Backend Local Setup Guide
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 03 (Backend Solution Foundation)*

---

## 1. Prerequisites

- **.NET 9 SDK** (version 9.0.200 or newer)
- **PowerShell 5.1+** or **PowerShell Core (pwsh)**
- **SQL Server 2022 / LocalDB** (optional for foundation phase)
- Modern IDE: Visual Studio 2022, JetBrains Rider, or VS Code with C# Dev Kit.

---

## 2. Initial Setup

1. **Clone the Repository**:
   ```bash
   git clone <repo-url>
   cd LibraryManagementSystems
   ```

2. **Restore Dependencies**:
   ```powershell
   dotnet restore LMS.sln
   ```

3. **Build Solution**:
   ```powershell
   dotnet build LMS.sln --no-restore
   ```

4. **Run Test Suites**:
   ```powershell
   dotnet test LMS.sln --no-build -v normal
   ```

5. **Start Host API**:
   ```powershell
   dotnet run --project src/Host/LMS.Api/LMS.Api.csproj --urls "http://localhost:5000"
   ```

6. **Verify Endpoints**:
   - `http://localhost:5000/health/live`
   - `http://localhost:5000/health/ready`
   - `http://localhost:5000/api/v1/system/info`
