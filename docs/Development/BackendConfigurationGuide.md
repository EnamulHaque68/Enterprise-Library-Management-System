# Backend Configuration Guide
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 03 (Backend Solution Foundation)*

---

## 1. Configuration Architecture

The LMS backend utilizes ASP.NET Core's hierarchical configuration system backed by strongly typed options classes bound via the Options Pattern (`IOptions<T>`, `IOptionsSnapshot<T>`).

### Configuration Sources (Load Order)
1. `appsettings.json` (Base configuration)
2. `appsettings.{Environment}.json` (Environment-specific overrides)
3. Environment Variables (Prefix-free or `LMS__` prefixed)
4. Command-Line Arguments

---

## 2. Configuration Sections

### 2.1 API Metadata (`Api`)
Defined by `LMS.Api.Options.ApiOptions`:
```json
{
  "Api": {
    "Title": "LMS Enterprise Multi-Tenant SaaS API",
    "Version": "v1",
    "Description": "ASP.NET Core Web API foundation for Enterprise Library Management System"
  }
}
```

### 2.2 Cross-Origin Resource Sharing (`Cors`)
Defined by `LMS.Api.Options.CorsOptions`:
```json
{
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:4200",
      "https://localhost:4200"
    ],
    "AllowedMethods": [
      "GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS"
    ],
    "AllowedHeaders": [
      "*"
    ],
    "AllowCredentials": true
  }
}
```

### 2.3 Database Connectivity (`Database`)
Defined by `LMS.BuildingBlocks.Infrastructure.Database.DatabaseOptions`:
```json
{
  "Database": {
    "ConnectionString": "Server=(localdb)\\mssqllocaldb;Database=LMS_Master;Trusted_Connection=True;MultipleActiveResultSets=true",
    "CommandTimeoutSeconds": 30,
    "MaxRetryCount": 3,
    "EnableSensitiveDataLogging": false
  }
}
```

### 2.4 Structured Logging (`Logging`)
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "LMS": "Debug"
    }
  }
}
```

---

## 3. Environment Overrides
- **Development** (`appsettings.Development.json`): Enables `EnableSensitiveDataLogging: true`, detailed stack traces in ProblemDetails, and debug logging.
- **Production** (`appsettings.json` / Environment Variables): Restricts CORS origins, obfuscates internal exceptions into RFC 7807 generic descriptions, and enforces strict retry policies.
