using LMS.BuildingBlocks.Domain.Entities.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants", "platform");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Code).IsRequired().HasMaxLength(50);
        builder.Property(t => t.AdminEmail).IsRequired().HasMaxLength(256);
        builder.Property(t => t.SubscriptionPlan).HasMaxLength(50);
        builder.Property(t => t.Status).HasMaxLength(50);
        builder.Property(t => t.CustomDomain).HasMaxLength(150);
        builder.Property(t => t.ContactPhone).HasMaxLength(50);

        builder.HasIndex(t => t.Code).IsUnique();
        builder.HasIndex(t => t.CustomDomain);
        builder.HasIndex(t => t.Status);
    }
}

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable("Subscriptions", "platform");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.PlanType).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Status).HasMaxLength(50);
        builder.Property(s => s.BillingCycle).HasMaxLength(50);
        builder.Property(s => s.Price).HasPrecision(18, 2);

        builder.HasIndex(s => s.TenantId);
        builder.HasIndex(s => s.Status);
    }
}

public class JobExecutionLogConfiguration : IEntityTypeConfiguration<JobExecutionLog>
{
    public void Configure(EntityTypeBuilder<JobExecutionLog> builder)
    {
        builder.ToTable("JobExecutionLogs", "platform");
        builder.HasKey(j => j.Id);
        builder.Property(j => j.JobName).IsRequired().HasMaxLength(200);
        builder.Property(j => j.Status).HasMaxLength(50);

        builder.HasIndex(j => j.JobName);
        builder.HasIndex(j => j.Status);
        builder.HasIndex(j => j.StartedAtUtc);
    }
}
