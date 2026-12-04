using LMS.BuildingBlocks.Domain.Entities.Communication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class NotificationRecordConfiguration : IEntityTypeConfiguration<NotificationRecord>
{
    public void Configure(EntityTypeBuilder<NotificationRecord> builder)
    {
        builder.ToTable("NotificationRecords", "communication");
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Type).IsRequired().HasMaxLength(50);
        builder.Property(n => n.Channel).IsRequired().HasMaxLength(50);
        builder.Property(n => n.Recipient).IsRequired().HasMaxLength(256);
        builder.Property(n => n.Subject).IsRequired().HasMaxLength(256);
        builder.Property(n => n.Status).IsRequired().HasMaxLength(50);
        builder.Property(n => n.ReferenceId).HasMaxLength(100);
        builder.Property(n => n.NavigationUrl).HasMaxLength(500);

        builder.HasIndex(n => n.UserId);
        builder.HasIndex(n => n.MemberId);
        builder.HasIndex(n => n.Status);
        builder.HasIndex(n => n.IsRead);
        builder.HasIndex(n => n.TenantId);
        builder.HasIndex(n => new { n.UserId, n.IsRead });
    }
}

public class NotificationTemplateConfiguration : IEntityTypeConfiguration<NotificationTemplate>
{
    public void Configure(EntityTypeBuilder<NotificationTemplate> builder)
    {
        builder.ToTable("NotificationTemplates", "communication");
        builder.HasKey(nt => nt.Id);
        builder.Property(nt => nt.TemplateCode).IsRequired().HasMaxLength(50);
        builder.Property(nt => nt.Name).IsRequired().HasMaxLength(150);
        builder.Property(nt => nt.Channel).IsRequired().HasMaxLength(50);
        builder.Property(nt => nt.SubjectTemplate).IsRequired().HasMaxLength(256);

        builder.HasIndex(nt => new { nt.TenantId, nt.TemplateCode }).IsUnique();
        builder.HasIndex(nt => nt.TenantId);
    }
}

public class NotificationPreferenceConfiguration : IEntityTypeConfiguration<NotificationPreference>
{
    public void Configure(EntityTypeBuilder<NotificationPreference> builder)
    {
        builder.ToTable("NotificationPreferences", "communication");
        builder.HasKey(np => np.Id);
        builder.Property(np => np.Category).IsRequired().HasMaxLength(50);

        builder.HasIndex(np => new { np.TenantId, np.UserId, np.Category }).IsUnique();
        builder.HasIndex(np => np.UserId);
        builder.HasIndex(np => np.TenantId);
    }
}
