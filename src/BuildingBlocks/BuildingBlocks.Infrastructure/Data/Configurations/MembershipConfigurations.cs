using LMS.BuildingBlocks.Domain.Entities.Membership;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class MembershipTypeConfiguration : IEntityTypeConfiguration<MembershipType>
{
    public void Configure(EntityTypeBuilder<MembershipType> builder)
    {
        builder.ToTable("MembershipTypes", "membership");
        builder.HasKey(mt => mt.Id);
        builder.Property(mt => mt.Name).IsRequired().HasMaxLength(100);
        builder.Property(mt => mt.Code).IsRequired().HasMaxLength(50);
        builder.Property(mt => mt.Description).HasMaxLength(500);
        builder.Property(mt => mt.Category).HasMaxLength(50);
        builder.Property(mt => mt.MembershipFee).HasPrecision(18, 2);
        builder.Property(mt => mt.DailyFineAmount).HasPrecision(18, 2);
        builder.Property(mt => mt.MaxFineThreshold).HasPrecision(18, 2);
        builder.Property(mt => mt.RowVersion).IsRowVersion();

        builder.HasIndex(mt => new { mt.TenantId, mt.Code }).IsUnique();
        builder.HasIndex(mt => mt.TenantId);
    }
}

public class BorrowingPolicyConfiguration : IEntityTypeConfiguration<BorrowingPolicy>
{
    public void Configure(EntityTypeBuilder<BorrowingPolicy> builder)
    {
        builder.ToTable("BorrowingPolicies", "membership");
        builder.HasKey(bp => bp.Id);
        builder.Property(bp => bp.ItemCategory).IsRequired().HasMaxLength(100);
        builder.Property(bp => bp.DailyFineRate).HasPrecision(18, 2);

        builder.HasIndex(bp => new { bp.TenantId, bp.MembershipTypeId, bp.ItemCategory }).IsUnique();
        builder.HasIndex(bp => bp.MembershipTypeId);
        builder.HasIndex(bp => bp.TenantId);
    }
}
