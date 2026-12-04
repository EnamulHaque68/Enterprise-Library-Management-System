# Backend Troubleshooting Guide
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 03 (Backend Solution Foundation)*

---

## 1. Common Issues and Resolutions

### Issue 1: NuGet Restore Access Denied on Windows Sandbox
- **Symptom**: `Failed to read NuGet.Config due to unauthorized access. Path: 'C:\Users\...\AppData\Roaming\NuGet\NuGet.Config'`
- **Cause**: Sandboxed process cannot access host user profile roaming directories.
- **Resolution**: Redirect environment variables to local workspace paths:
  ```powershell
  $env:DOTNET_CLI_HOME = "$pwd\.dotnet_home"
  $env:APPDATA = "$pwd\.appdata"
  $env:LOCALAPPDATA = "$pwd\.localappdata"
  ```

### Issue 2: Offline NuGet Package Resolution (NU1301)
- **Symptom**: `error NU1301: Unable to load the service index for source https://api.nuget.org/v3/index.json.`
- **Cause**: Network access is blocked or restricted.
- **Resolution**: Run `dotnet restore` with elevated network bypass or rely on the pre-cached packages located in `C:\Users\Admin\.nuget\packages\`.

### Issue 3: Missing FluentValidation Dependency Injection Extension
- **Symptom**: `error CS1061: 'IServiceCollection' does not contain a definition for 'AddValidatorsFromAssembly'`
- **Cause**: `FluentValidation` package alone does not include the Microsoft DI extensions.
- **Resolution**: Add `FluentValidation.DependencyInjectionExtensions` to `BuildingBlocks.Application.csproj`.

### Issue 4: Integration Test Host Startup Port Collision
- **Symptom**: `System.IO.IOException: Failed to bind to address http://127.0.0.1:5000: address already in use.`
- **Cause**: Another instance of the API or IIS is running.
- **Resolution**: Identify and terminate the competing process using `Get-Process` or run integration tests with `WebApplicationFactory` which uses in-memory `TestServer` without physical socket binding.
