using LMS.BuildingBlocks.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class FineChargeConfiguration : IEntityTypeConfiguration<FineCharge>
{
    public void Configure(EntityTypeBuilder<FineCharge> builder)
    {
        builder.ToTable("FineCharges", "finance");
        builder.HasKey(fc => fc.Id);
        builder.Property(fc => fc.Reason).IsRequired().HasMaxLength(50);
        builder.Property(fc => fc.Status).IsRequired().HasMaxLength(50);
        builder.Property(fc => fc.Description).HasMaxLength(500);
        builder.Property(fc => fc.Notes).HasMaxLength(1000);
        builder.Property(fc => fc.Amount).HasPrecision(18, 2);
        builder.Property(fc => fc.PaidAmount).HasPrecision(18, 2);
        builder.Property(fc => fc.WaivedAmount).HasPrecision(18, 2);
        builder.Property(fc => fc.RowVersion).IsRowVersion();

        // Navigations
        builder.HasOne(fc => fc.Member)
            .WithMany()
            .HasForeignKey(fc => fc.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(fc => fc.Loan)
            .WithMany()
            .HasForeignKey(fc => fc.LoanId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(fc => fc.Allocations)
            .WithOne(pa => pa.FineCharge)
            .HasForeignKey(pa => pa.FineChargeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(fc => fc.Adjustments)
            .WithOne(fa => fa.FineCharge)
            .HasForeignKey(fa => fa.FineChargeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(fc => new { fc.TenantId, fc.MemberId, fc.Status });
        builder.HasIndex(fc => new { fc.TenantId, fc.Status });
        builder.HasIndex(fc => fc.LoanId);
        builder.HasIndex(fc => fc.ChargeDateUtc);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments", "finance");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.PaymentMethod).IsRequired().HasMaxLength(50);
        builder.Property(p => p.TransactionReference).HasMaxLength(100);
        builder.Property(p => p.ReceivedBy).HasMaxLength(100);
        builder.Property(p => p.Status).IsRequired().HasMaxLength(50);
        builder.Property(p => p.ReceiptNumber).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Notes).HasMaxLength(1000);
        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.RowVersion).IsRowVersion();

        // Navigations
        builder.HasOne(p => p.Member)
            .WithMany()
            .HasForeignKey(p => p.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Allocations)
            .WithOne(pa => pa.Payment)
            .HasForeignKey(pa => pa.PaymentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(p => new { p.TenantId, p.ReceiptNumber }).IsUnique();
        builder.HasIndex(p => new { p.TenantId, p.MemberId });
        builder.HasIndex(p => p.PaymentDateUtc);
    }
}

public class PaymentAllocationConfiguration : IEntityTypeConfiguration<PaymentAllocation>
{
    public void Configure(EntityTypeBuilder<PaymentAllocation> builder)
    {
        builder.ToTable("PaymentAllocations", "finance");
        builder.HasKey(pa => pa.Id);
        builder.Property(pa => pa.AllocatedAmount).HasPrecision(18, 2);

        builder.HasIndex(pa => new { pa.TenantId, pa.PaymentId });
        builder.HasIndex(pa => new { pa.TenantId, pa.FineChargeId });
    }
}

public class FineAdjustmentConfiguration : IEntityTypeConfiguration<FineAdjustment>
{
    public void Configure(EntityTypeBuilder<FineAdjustment> builder)
    {
        builder.ToTable("FineAdjustments", "finance");
        builder.HasKey(fa => fa.Id);
        builder.Property(fa => fa.AdjustmentType).IsRequired().HasMaxLength(50);
        builder.Property(fa => fa.Reason).IsRequired().HasMaxLength(500);
        builder.Property(fa => fa.AdjustedBy).HasMaxLength(100);
        builder.Property(fa => fa.Amount).HasPrecision(18, 2);

        builder.HasIndex(fa => new { fa.TenantId, fa.FineChargeId });
    }
}
