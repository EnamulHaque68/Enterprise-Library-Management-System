using LMS.BuildingBlocks.Domain.Entities.Integrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class ImportJobConfiguration : IEntityTypeConfiguration<ImportJob>
{
    public void Configure(EntityTypeBuilder<ImportJob> builder)
    {
        builder.ToTable("ImportJobs", "integrations");
        builder.HasKey(j => j.Id);
        builder.Property(j => j.EntityType).IsRequired().HasMaxLength(50);
        builder.Property(j => j.OriginalFileName).IsRequired().HasMaxLength(255);
        builder.Property(j => j.StorageKey).IsRequired().HasMaxLength(500);
        builder.Property(j => j.FileFormat).IsRequired().HasMaxLength(20);
        builder.Property(j => j.Status).IsRequired().HasMaxLength(50);
        builder.Property(j => j.ConflictPolicy).IsRequired().HasMaxLength(50);
        builder.Property(j => j.FailureReason).HasMaxLength(1000);

        builder.HasIndex(j => new { j.TenantId, j.Status });
        builder.HasIndex(j => new { j.TenantId, j.EntityType });
        builder.HasIndex(j => new { j.TenantId, j.CreatedAtUtc });

        builder.HasMany(j => j.Errors)
            .WithOne(e => e.ImportJob)
            .HasForeignKey(e => e.ImportJobId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ImportRowErrorConfiguration : IEntityTypeConfiguration<ImportRowError>
{
    public void Configure(EntityTypeBuilder<ImportRowError> builder)
    {
        builder.ToTable("ImportRowErrors", "integrations");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.FieldName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.RawValue).HasMaxLength(500);
        builder.Property(e => e.ErrorMessage).IsRequired().HasMaxLength(1000);
        builder.Property(e => e.Severity).IsRequired().HasMaxLength(20);

        builder.HasIndex(e => new { e.TenantId, e.ImportJobId });
        builder.HasIndex(e => e.RowNumber);
    }
}

public class ExportJobConfiguration : IEntityTypeConfiguration<ExportJob>
{
    public void Configure(EntityTypeBuilder<ExportJob> builder)
    {
        builder.ToTable("ExportJobs", "integrations");
        builder.HasKey(j => j.Id);
        builder.Property(j => j.EntityType).IsRequired().HasMaxLength(50);
        builder.Property(j => j.FileFormat).IsRequired().HasMaxLength(20);
        builder.Property(j => j.Status).IsRequired().HasMaxLength(50);
        builder.Property(j => j.FileName).IsRequired().HasMaxLength(255);
        builder.Property(j => j.StorageKey).HasMaxLength(500);
        builder.Property(j => j.FailureReason).HasMaxLength(1000);

        builder.HasIndex(j => new { j.TenantId, j.Status });
        builder.HasIndex(j => new { j.TenantId, j.EntityType });
        builder.HasIndex(j => new { j.TenantId, j.ExpiresAtUtc });
    }
}

public class IntegrationConfigurationConfiguration : IEntityTypeConfiguration<IntegrationConfiguration>
{
    public void Configure(EntityTypeBuilder<IntegrationConfiguration> builder)
    {
        builder.ToTable("IntegrationConfigurations", "integrations");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.IntegrationType).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(150);
        builder.Property(c => c.ProviderName).IsRequired().HasMaxLength(100);
        builder.Property(c => c.BaseUrl).HasMaxLength(500);
        builder.Property(c => c.ApiKeyMasked).HasMaxLength(100);
        builder.Property(c => c.EncryptedSecret).HasMaxLength(1000);
        builder.Property(c => c.HealthStatus).IsRequired().HasMaxLength(50);
        builder.Property(c => c.LastExecutionStatus).HasMaxLength(50);

        builder.HasIndex(c => new { c.TenantId, c.IntegrationType });
        builder.HasIndex(c => new { c.TenantId, c.IsEnabled });

        builder.HasMany(c => c.ExecutionLogs)
            .WithOne(l => l.IntegrationConfiguration)
            .HasForeignKey(l => l.IntegrationConfigurationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class IntegrationExecutionLogConfiguration : IEntityTypeConfiguration<IntegrationExecutionLog>
{
    public void Configure(EntityTypeBuilder<IntegrationExecutionLog> builder)
    {
        builder.ToTable("IntegrationExecutionLogs", "integrations");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.IntegrationType).IsRequired().HasMaxLength(50);
        builder.Property(l => l.Action).IsRequired().HasMaxLength(100);
        builder.Property(l => l.PayloadSummary).HasMaxLength(1000);
        builder.Property(l => l.ResponseSummary).HasMaxLength(2000);
        builder.Property(l => l.ErrorMessage).HasMaxLength(2000);

        builder.HasIndex(l => new { l.TenantId, l.IntegrationConfigurationId });
        builder.HasIndex(l => new { l.TenantId, l.ExecutedAtUtc });
        builder.HasIndex(l => new { l.TenantId, l.IsSuccess });
    }
}
