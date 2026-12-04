# Database Operations & Maintenance Guide

## 1. Overview

This operational guide provides DBA recommendations for managing Microsoft SQL Server in a multi-tenant enterprise deployment.

---

## 2. Backup & Disaster Recovery Strategy

| Backup Type | Schedule | Retention | Storage Tier |
| :--- | :--- | :--- | :--- |
| **Full Database Backup** | Weekly (Sunday 01:00 UTC) | 4 Weeks | Geo-Redundant Blob Storage |
| **Differential Backup** | Daily (01:00 UTC) | 7 Days | Geo-Redundant Blob Storage |
| **Transaction Log Backup** | Every 15 Minutes | 7 Days | Locally Redundant Fast Storage |

- **RPO (Recovery Point Objective)**: < 15 minutes.
- **RTO (Recovery Time Objective)**: < 2 hours.

---

## 3. Index Maintenance & Statistics

Sequential GUIDs drastically minimize page splitting, but regular maintenance ensures optimal query plan generation:

### 3.1 Statistics Update
Run nightly during low-traffic windows:
```sql
EXEC sp_updatestats;
```

### 3.2 Index Defragmentation
- **Fragmentation between 10% and 30%**: `ALTER INDEX ... REORGANIZE`
- **Fragmentation > 30%**: `ALTER INDEX ... REBUILD WITH (ONLINE = ON)`

---

## 4. Connection Pooling & Resiliency

Configured in `BuildingBlocks.Infrastructure/DependencyInjection.cs`:
- **EnableRetryOnFailure**: Max retry count = 3, max retry delay = 5 seconds.
- **Connection Timeout**: 30 seconds.
- **MultipleActiveResultSets (MARS)**: Enabled for efficient batch querying.
