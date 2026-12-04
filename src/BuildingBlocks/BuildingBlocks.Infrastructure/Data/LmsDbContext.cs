using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Domain.Entities;
using LMS.BuildingBlocks.Domain.Entities.Audit;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Communication;
using LMS.BuildingBlocks.Domain.Entities.Digital;
using LMS.BuildingBlocks.Domain.Entities.Events;
using LMS.BuildingBlocks.Domain.Entities.Finance;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Domain.Entities.Integrations;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Domain.Entities.Platform;
using LMS.BuildingBlocks.Domain.Entities.Procurement;
using LMS.BuildingBlocks.Domain.Entities.Reservations;
using LMS.BuildingBlocks.Domain.Entities.Settings;
using LMS.BuildingBlocks.MultiTenancy.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace LMS.BuildingBlocks.Infrastructure.Data;

public class LmsDbContext : DbContext
{
    private readonly ITenantContext? _tenantContext;

    public LmsDbContext(
        DbContextOptions<LmsDbContext> options,
        ITenantContext? tenantContext = null) : base(options)
    {
        _tenantContext = tenantContext;
    }

    public Guid? CurrentTenantId => _tenantContext?.TenantId;
    public bool IsBypassActive => _tenantContext?.IsBypassEnabled ?? true;

    // Platform Schema
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<JobExecutionLog> JobExecutionLogs => Set<JobExecutionLog>();

    // Identity Schema
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<UserInvitation> UserInvitations => Set<UserInvitation>();

    // Library Schema
    public DbSet<Institution> Institutions => Set<Institution>();
    public DbSet<Library> Libraries => Set<Library>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<OperatingHour> OperatingHours => Set<OperatingHour>();

    // Catalog Schema
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<BookAuthor> BookAuthors => Set<BookAuthor>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Classification> Classifications => Set<Classification>();
    public DbSet<Subject> Subjects => Set<Subject>();

    // Inventory Schema
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    public DbSet<CopyStatusHistory> CopyStatusHistories => Set<CopyStatusHistory>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();
    public DbSet<AccessionSequence> AccessionSequences => Set<AccessionSequence>();
    public DbSet<StocktakeSession> StocktakeSessions => Set<StocktakeSession>();
    public DbSet<StocktakeItem> StocktakeItems => Set<StocktakeItem>();

    // Members Schema
    public DbSet<Member> Members => Set<Member>();
    public DbSet<LibraryCard> LibraryCards => Set<LibraryCard>();
    public DbSet<MemberStatusHistory> MemberStatusHistories => Set<MemberStatusHistory>();
    public DbSet<MembershipRenewal> MembershipRenewals => Set<MembershipRenewal>();
    public DbSet<MemberSequence> MemberSequences => Set<MemberSequence>();

    // Membership Schema
    public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();
    public DbSet<BorrowingPolicy> BorrowingPolicies => Set<BorrowingPolicy>();

    // Circulation Schema
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<LoanRenewal> LoanRenewals => Set<LoanRenewal>();
    public DbSet<ReturnInspection> ReturnInspections => Set<ReturnInspection>();

    // Reservations Schema
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationHold> ReservationHolds => Set<ReservationHold>();

    // Finance Schema
    public DbSet<FineCharge> FineCharges => Set<FineCharge>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentAllocation> PaymentAllocations => Set<PaymentAllocation>();
    public DbSet<FineAdjustment> FineAdjustments => Set<FineAdjustment>();

    // Procurement Schema
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();
    public DbSet<GoodsReceiptItem> GoodsReceiptItems => Set<GoodsReceiptItem>();

    // Communication Schema
    public DbSet<NotificationRecord> NotificationRecords => Set<NotificationRecord>();
    public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();
    public DbSet<NotificationPreference> NotificationPreferences => Set<NotificationPreference>();

    // Digital Schema
    public DbSet<DigitalResource> DigitalResources => Set<DigitalResource>();
    public DbSet<DigitalAccessLog> DigitalAccessLogs => Set<DigitalAccessLog>();

    // Events Schema
    public DbSet<LibraryEvent> LibraryEvents => Set<LibraryEvent>();
    public DbSet<EventRegistration> EventRegistrations => Set<EventRegistration>();
    public DbSet<EventAttendance> EventAttendances => Set<EventAttendance>();
    public DbSet<ReadingProgram> ReadingPrograms => Set<ReadingProgram>();
    public DbSet<ReadingProgramEnrollment> ReadingProgramEnrollments => Set<ReadingProgramEnrollment>();
    public DbSet<ReadingProgressLog> ReadingProgressLogs => Set<ReadingProgressLog>();

    // Audit Schema
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // Settings Schema
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();

    // Integrations Schema
    public DbSet<ImportJob> ImportJobs => Set<ImportJob>();
    public DbSet<ImportRowError> ImportRowErrors => Set<ImportRowError>();
    public DbSet<ExportJob> ExportJobs => Set<ExportJob>();
    public DbSet<IntegrationConfiguration> IntegrationConfigurations => Set<IntegrationConfiguration>();
    public DbSet<IntegrationExecutionLog> IntegrationExecutionLogs => Set<IntegrationExecutionLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity type configurations in the current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LmsDbContext).Assembly);

        // Global default precision for decimals across model
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var decimalProperties = entityType.GetProperties()
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?));

            foreach (var property in decimalProperties)
            {
                if (property.GetPrecision() == null)
                {
                    property.SetPrecision(18);
                    property.SetScale(2);
                }
            }

            // Apply automated Global Query Filters
            if (typeof(BaseTenantEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(LmsDbContext)
                    .GetMethod(nameof(ConfigureTenantFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(this, new object[] { modelBuilder });
            }
            else if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(LmsDbContext)
                    .GetMethod(nameof(ConfigureSoftDeleteFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(this, new object[] { modelBuilder });
            }
        }
    }

    private void ConfigureTenantFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : BaseTenantEntity
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(e => 
            !e.IsDeleted && (IsBypassActive || (CurrentTenantId != null && e.TenantId == CurrentTenantId)));
    }

    private void ConfigureSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : BaseEntity
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(e => !e.IsDeleted);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        // 1. Save-Time Tenant Isolation Validation
        foreach (var entry in ChangeTracker.Entries<BaseTenantEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.TenantId == Guid.Empty)
                {
                    // Automatically assign TenantId from trusted tenant context if resolved
                    if (CurrentTenantId.HasValue && CurrentTenantId.Value != Guid.Empty)
                    {
                        entry.Entity.TenantId = CurrentTenantId.Value;
                    }
                    else if (!IsBypassActive)
                    {
                        throw new TenantIsolationException(
                            $"Cannot persist tenant-owned entity '{entry.Entity.GetType().Name}' without a valid TenantId or active tenant context.");
                    }
                }
                else
                {
                    // Explicit TenantId provided: must match current tenant context if context is active!
                    if (CurrentTenantId.HasValue && CurrentTenantId.Value != Guid.Empty && !IsBypassActive)
                    {
                        if (entry.Entity.TenantId != CurrentTenantId.Value)
                        {
                            throw new CrossTenantAccessException(entry.Entity.TenantId, CurrentTenantId.Value);
                        }
                    }
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                // Verify TenantId immutability
                var tenantIdProp = entry.Property(nameof(BaseTenantEntity.TenantId));
                if (tenantIdProp.IsModified)
                {
                    var originalValue = (Guid)tenantIdProp.OriginalValue!;
                    var currentValue = (Guid)tenantIdProp.CurrentValue!;
                    if (originalValue != currentValue)
                    {
                        throw new TenantIdImmutableException(originalValue, currentValue);
                    }
                }

                // Verify modification belongs to current tenant
                if (CurrentTenantId.HasValue && CurrentTenantId.Value != Guid.Empty && !IsBypassActive)
                {
                    if (entry.Entity.TenantId != CurrentTenantId.Value)
                    {
                        throw new CrossTenantAccessException(entry.Entity.TenantId, CurrentTenantId.Value);
                    }
                }
            }
            else if (entry.State == EntityState.Deleted)
            {
                // Verify deletion belongs to current tenant
                if (CurrentTenantId.HasValue && CurrentTenantId.Value != Guid.Empty && !IsBypassActive)
                {
                    if (entry.Entity.TenantId != CurrentTenantId.Value)
                    {
                        throw new CrossTenantAccessException(entry.Entity.TenantId, CurrentTenantId.Value);
                    }
                }
            }
        }

        // 2. Standard Audit and Soft Delete Tracking
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.CreatedAtUtc == default)
                {
                    entry.Entity.CreatedAtUtc = now;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.LastModifiedAtUtc = now;
            }
            else if (entry.State == EntityState.Deleted)
            {
                // Soft delete interception
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedAtUtc = now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
