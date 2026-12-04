-- ==============================================================================
-- ENTERPRISE MULTI-TENANT LMS — POST-MIGRATION SCHEMA INTEGRITY VERIFICATION
-- ==============================================================================
-- Run this script in SQL Server Management Studio or sqlcmd to verify that all
-- required domain schemas, tables, and constraints are provisioned correctly.

SET NOCOUNT ON;

PRINT '==============================================================================';
PRINT 'CHECKING DOMAIN SCHEMAS PROVISIONED...';
PRINT '==============================================================================';

DECLARE @ExpectedSchemas TABLE (SchemaName NVARCHAR(50));
INSERT INTO @ExpectedSchemas (SchemaName) VALUES
('audit'), ('catalog'), ('circulation'), ('communication'), ('digital'),
('events'), ('finance'), ('identity'), ('integrations'), ('inventory'),
('library'), ('members'), ('membership'), ('platform'), ('procurement'),
('reservations'), ('settings');

SELECT 
    es.SchemaName,
    CASE WHEN s.schema_id IS NOT NULL THEN 'PROVISIONED (OK)' ELSE 'MISSING (FAIL)' END AS [Status]
FROM @ExpectedSchemas es
LEFT JOIN sys.schemas s ON es.SchemaName = s.name;

PRINT '==============================================================================';
PRINT 'CHECKING CRITICAL TABLES INVENTORY...';
PRINT '==============================================================================';

SELECT 
    s.name AS [Schema],
    t.name AS [Table],
    t.create_date AS [CreatedDate]
FROM sys.tables t
INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE s.name IN (SELECT SchemaName FROM @ExpectedSchemas)
ORDER BY s.name, t.name;

PRINT '==============================================================================';
PRINT 'CHECKING MULTI-TENANT COMPOUND UNIQUE INDEXES...';
PRINT '==============================================================================';

SELECT 
    t.name AS [Table],
    i.name AS [Index],
    i.is_unique AS [IsUnique]
FROM sys.indexes i
INNER JOIN sys.tables t ON i.object_id = t.object_id
WHERE i.name LIKE '%TenantId%' OR i.name LIKE '%Barcode%' OR i.name LIKE '%MembershipNumber%';

PRINT '==============================================================================';
PRINT 'MIGRATION VERIFICATION COMPLETE.';
PRINT '==============================================================================';
