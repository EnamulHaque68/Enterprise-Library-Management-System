# PRODUCTION OPERATIONAL RUNBOOK
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. Routine Operational Commands & Service Management

### 1.1 Managing Backend Containers
```bash
# Graceful stop
docker stop -t 30 lms-api-prod

# Restart container
docker restart lms-api-prod

# Live log inspection
docker logs -f --tail 50 lms-api-prod
```

### 1.2 Managing Frontend Web Server (Nginx)
```bash
# Reload Nginx configuration without downtime
docker exec lms-ui-prod nginx -s reload

# Test Nginx configuration syntax
docker exec lms-ui-prod nginx -t
```

---

## 2. Weekly & Monthly Database Maintenance Tasks

### 2.1 Index Defragmentation & Rebuild Policy
Run during Sunday off-peak maintenance window (03:00 UTC):
```sql
-- Rebuild indexes with fragmentation > 30%
DECLARE @TableName NVARCHAR(256);
DECLARE @IndexName NVARCHAR(256);
DECLARE @Sql NVARCHAR(MAX);

DECLARE IndexCursor CURSOR FOR
SELECT 
    t.name AS TableName,
    i.name AS IndexName
FROM sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'LIMITED') s
INNER JOIN sys.tables t ON s.object_id = t.object_id
INNER JOIN sys.indexes i ON s.object_id = i.object_id AND s.index_id = i.index_id
WHERE s.avg_fragmentation_in_percent > 30.0 AND i.name IS NOT NULL;

OPEN IndexCursor;
FETCH NEXT FROM IndexCursor INTO @TableName, @IndexName;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @Sql = N'ALTER INDEX [' + @IndexName + N'] ON [' + @TableName + N'] REBUILD WITH (ONLINE = ON);';
    EXEC sp_executesql @Sql;
    FETCH NEXT FROM IndexCursor INTO @TableName, @IndexName;
END;
CLOSE IndexCursor;
DEALLOCATE IndexCursor;

-- Update optimizer statistics
EXEC sp_updatestats;
```

---

## 3. SSL/TLS Certificate Lifecycle & Renewal

1. **Automated ACME / Let's Encrypt Renewal**:
   - Web reverse proxies (Nginx / Caddy / Cloudflare) are configured for automated 60-day renewal.
2. **Manual Certificate Verification**:
   ```bash
   # Check certificate expiration date
   openssl s_client -connect api.yourdomain.com:443 -servername api.yourdomain.com 2>/dev/null | openssl x509 -noout -dates
   ```
3. **Manual Renewal via Certbot**:
   ```bash
   sudo certbot renew --dry-run
   sudo systemctl reload nginx
   ```

---

## 4. Archival & Cleanup Operations

1. **Audit Log Archival**:
   - Audit logs older than 365 days are exported to compressed cold storage (WORM) and purged from active transactional tables.
2. **Temporary File Storage Cleanup**:
   - Temp upload staging directories (`/tmp/uploads`) are cleared of orphaned partial chunks older than 24 hours via scheduled cron job.

---

## 5. Scaling Procedures

### 5.1 Horizontal Scaling (Container Pool)
```bash
# Scale API service to 5 instances in Docker Compose
docker compose -f docker-compose.production.yml up -d --scale lms-api=5
```
Or in Kubernetes:
```bash
kubectl scale deployment/lms-api-deployment --replicas=5
```

### 5.2 Vertical Scaling
- Database compute: Scale vCore allocation in Azure SQL / AWS RDS management console during scheduled maintenance window.
