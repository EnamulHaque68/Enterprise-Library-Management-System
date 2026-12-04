using LMS.BuildingBlocks.Domain.Entities.Digital;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class DigitalResourceConfiguration : IEntityTypeConfiguration<DigitalResource>
{
    public void Configure(EntityTypeBuilder<DigitalResource> builder)
    {
        builder.ToTable("DigitalResources", "digital");
        builder.HasKey(dr => dr.Id);

        builder.Property(dr => dr.Title).IsRequired().HasMaxLength(300);
        builder.Property(dr => dr.Subtitle).HasMaxLength(300);
        builder.Property(dr => dr.AuthorName).HasMaxLength(200);
        builder.Property(dr => dr.PublisherName).HasMaxLength(200);
        builder.Property(dr => dr.Isbn).HasMaxLength(50);
        builder.Property(dr => dr.Language).HasMaxLength(50);
        builder.Property(dr => dr.Description).HasMaxLength(4000);

        builder.Property(dr => dr.ResourceType).IsRequired().HasMaxLength(50);
        builder.Property(dr => dr.Category).HasMaxLength(100);
        builder.Property(dr => dr.Subject).HasMaxLength(150);
        builder.Property(dr => dr.Keywords).HasMaxLength(500);
        builder.Property(dr => dr.CoverImageUrl).HasMaxLength(1000);

        builder.Property(dr => dr.FileFormat).IsRequired().HasMaxLength(50);
        builder.Property(dr => dr.StorageKey).IsRequired().HasMaxLength(500);
        builder.Property(dr => dr.OriginalFileName).HasMaxLength(300);
        builder.Property(dr => dr.ContentType).HasMaxLength(150);
        builder.Property(dr => dr.FileHashSha256).HasMaxLength(128);
        builder.Property(dr => dr.AccessUrl).HasMaxLength(1000);

        builder.Property(dr => dr.AccessPolicy).IsRequired().HasMaxLength(50);
        builder.Property(dr => dr.AllowedMembershipTypeIds).HasMaxLength(1000);
        builder.Property(dr => dr.Status).IsRequired().HasMaxLength(50);

        builder.Property(dr => dr.RowVersion).IsRowVersion();

        builder.HasIndex(dr => dr.BookId);
        builder.HasIndex(dr => dr.ResourceType);
        builder.HasIndex(dr => dr.Category);
        builder.HasIndex(dr => dr.Status);
        builder.HasIndex(dr => dr.AccessPolicy);
        builder.HasIndex(dr => dr.TenantId);
    }
}

public class DigitalAccessLogConfiguration : IEntityTypeConfiguration<DigitalAccessLog>
{
    public void Configure(EntityTypeBuilder<DigitalAccessLog> builder)
    {
        builder.ToTable("DigitalAccessLogs", "digital");
        builder.HasKey(dal => dal.Id);

        builder.Property(dal => dal.Action).IsRequired().HasMaxLength(50);
        builder.Property(dal => dal.Outcome).IsRequired().HasMaxLength(50);
        builder.Property(dal => dal.DenialReason).HasMaxLength(250);
        builder.Property(dal => dal.IpAddress).HasMaxLength(100);
        builder.Property(dal => dal.UserAgent).HasMaxLength(500);

        builder.HasIndex(dal => dal.DigitalResourceId);
        builder.HasIndex(dal => dal.MemberId);
        builder.HasIndex(dal => dal.UserId);
        builder.HasIndex(dal => dal.AccessTimeUtc);
        builder.HasIndex(dal => dal.Action);
        builder.HasIndex(dal => dal.Outcome);
        builder.HasIndex(dal => dal.TenantId);
    }
}
