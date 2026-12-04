using LMS.BuildingBlocks.Domain.Entities.Circulation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("Loans", "circulation");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Status).IsRequired().HasMaxLength(50);
        builder.Property(l => l.IssuedBy).HasMaxLength(100);
        builder.Property(l => l.ReceivedBy).HasMaxLength(100);
        builder.Property(l => l.Notes).HasMaxLength(500);
        builder.Property(l => l.RowVersion).IsRowVersion();

        builder.HasIndex(l => l.BookCopyId);
        builder.HasIndex(l => l.MemberId);
        builder.HasIndex(l => l.BranchId);
        builder.HasIndex(l => l.Status);
        builder.HasIndex(l => l.DueDateUtc);
        builder.HasIndex(l => l.TenantId);
        builder.HasIndex(l => new { l.TenantId, l.BookCopyId, l.Status });
        builder.HasIndex(l => new { l.TenantId, l.MemberId, l.Status });
        builder.HasIndex(l => new { l.TenantId, l.Status, l.DueDateUtc });

        builder.HasOne(l => l.BookCopy)
            .WithMany()
            .HasForeignKey(l => l.BookCopyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Member)
            .WithMany()
            .HasForeignKey(l => l.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Branch)
            .WithMany()
            .HasForeignKey(l => l.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(l => l.Renewals)
            .WithOne(r => r.Loan)
            .HasForeignKey(r => r.LoanId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.ReturnInspection)
            .WithOne(ri => ri.Loan)
            .HasForeignKey<ReturnInspection>(ri => ri.LoanId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class LoanRenewalConfiguration : IEntityTypeConfiguration<LoanRenewal>
{
    public void Configure(EntityTypeBuilder<LoanRenewal> builder)
    {
        builder.ToTable("LoanRenewals", "circulation");
        builder.HasKey(lr => lr.Id);
        builder.Property(lr => lr.RenewedBy).HasMaxLength(100);
        builder.Property(lr => lr.Notes).HasMaxLength(500);

        builder.HasIndex(lr => lr.LoanId);
        builder.HasIndex(lr => lr.TenantId);
    }
}

public class ReturnInspectionConfiguration : IEntityTypeConfiguration<ReturnInspection>
{
    public void Configure(EntityTypeBuilder<ReturnInspection> builder)
    {
        builder.ToTable("ReturnInspections", "circulation");
        builder.HasKey(ri => ri.Id);
        builder.Property(ri => ri.ConditionOnReturn).IsRequired().HasMaxLength(50);
        builder.Property(ri => ri.DamageFeeCharged).HasPrecision(18, 2);
        builder.Property(ri => ri.InspectedBy).HasMaxLength(100);
        builder.Property(ri => ri.Notes).HasMaxLength(500);

        builder.HasIndex(ri => ri.LoanId);
        builder.HasIndex(ri => ri.BookCopyId);
        builder.HasIndex(ri => ri.TenantId);

        builder.HasOne(ri => ri.BookCopy)
            .WithMany()
            .HasForeignKey(ri => ri.BookCopyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
