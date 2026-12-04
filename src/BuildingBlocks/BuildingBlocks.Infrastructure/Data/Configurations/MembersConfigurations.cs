using LMS.BuildingBlocks.Domain.Entities.Members;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members", "members");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.MembershipNumber).IsRequired().HasMaxLength(50);
        builder.Property(m => m.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(m => m.LastName).IsRequired().HasMaxLength(100);
        builder.Property(m => m.Email).IsRequired().HasMaxLength(256);
        builder.Property(m => m.PhoneNumber).HasMaxLength(50);
        builder.Property(m => m.Address).HasMaxLength(500);
        builder.Property(m => m.MemberCategory).IsRequired().HasMaxLength(50);
        builder.Property(m => m.Status).IsRequired().HasMaxLength(50);
        builder.Property(m => m.OutstandingFineBalance).HasPrecision(18, 2);
        builder.Property(m => m.Notes).HasMaxLength(1000);
        builder.Property(m => m.RowVersion).IsRowVersion();

        builder.HasIndex(m => new { m.TenantId, m.MembershipNumber }).IsUnique();
        builder.HasIndex(m => m.UserId);
        builder.HasIndex(m => m.MembershipTypeId);
        builder.HasIndex(m => m.InstitutionId);
        builder.HasIndex(m => m.BranchId);
        builder.HasIndex(m => m.Email);
        builder.HasIndex(m => m.Status);
        builder.HasIndex(m => m.TenantId);

        builder.HasOne(m => m.MembershipType)
            .WithMany(mt => mt.Members)
            .HasForeignKey(m => m.MembershipTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Institution)
            .WithMany()
            .HasForeignKey(m => m.InstitutionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Branch)
            .WithMany(b => b.Members)
            .HasForeignKey(m => m.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.User)
            .WithMany()
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(m => m.LibraryCards)
            .WithOne(lc => lc.Member)
            .HasForeignKey(lc => lc.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.StatusHistories)
            .WithOne(sh => sh.Member)
            .HasForeignKey(sh => sh.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Renewals)
            .WithOne(r => r.Member)
            .HasForeignKey(r => r.MemberId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class LibraryCardConfiguration : IEntityTypeConfiguration<LibraryCard>
{
    public void Configure(EntityTypeBuilder<LibraryCard> builder)
    {
        builder.ToTable("LibraryCards", "members");
        builder.HasKey(lc => lc.Id);
        builder.Property(lc => lc.CardNumber).IsRequired().HasMaxLength(50);
        builder.Property(lc => lc.Barcode).IsRequired().HasMaxLength(100);
        builder.Property(lc => lc.Status).IsRequired().HasMaxLength(50);
        builder.Property(lc => lc.Notes).HasMaxLength(500);

        builder.HasIndex(lc => new { lc.TenantId, lc.CardNumber }).IsUnique();
        builder.HasIndex(lc => new { lc.TenantId, lc.Barcode }).IsUnique();
        builder.HasIndex(lc => lc.MemberId);
        builder.HasIndex(lc => lc.TenantId);
    }
}

public class MemberStatusHistoryConfiguration : IEntityTypeConfiguration<MemberStatusHistory>
{
    public void Configure(EntityTypeBuilder<MemberStatusHistory> builder)
    {
        builder.ToTable("MemberStatusHistories", "members");
        builder.HasKey(msh => msh.Id);
        builder.Property(msh => msh.PreviousStatus).IsRequired().HasMaxLength(50);
        builder.Property(msh => msh.NewStatus).IsRequired().HasMaxLength(50);
        builder.Property(msh => msh.Reason).HasMaxLength(500);
        builder.Property(msh => msh.ChangedBy).HasMaxLength(256);

        builder.HasIndex(msh => msh.MemberId);
        builder.HasIndex(msh => msh.TenantId);
    }
}

public class MembershipRenewalConfiguration : IEntityTypeConfiguration<MembershipRenewal>
{
    public void Configure(EntityTypeBuilder<MembershipRenewal> builder)
    {
        builder.ToTable("MembershipRenewals", "members");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.FeePaid).HasPrecision(18, 2);
        builder.Property(r => r.PaymentReference).HasMaxLength(100);
        builder.Property(r => r.ProcessedBy).HasMaxLength(256);
        builder.Property(r => r.Notes).HasMaxLength(500);

        builder.HasIndex(r => r.MemberId);
        builder.HasIndex(r => r.MembershipTypeId);
        builder.HasIndex(r => r.TenantId);

        builder.HasOne(r => r.MembershipType)
            .WithMany()
            .HasForeignKey(r => r.MembershipTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class MemberSequenceConfiguration : IEntityTypeConfiguration<MemberSequence>
{
    public void Configure(EntityTypeBuilder<MemberSequence> builder)
    {
        builder.ToTable("MemberSequences", "members");
        builder.HasKey(ms => ms.Id);
        builder.Property(ms => ms.Prefix).IsRequired().HasMaxLength(20);
        builder.Property(ms => ms.RowVersion).IsRowVersion();

        builder.HasIndex(ms => new { ms.TenantId, ms.Prefix, ms.Year }).IsUnique();
        builder.HasIndex(ms => ms.TenantId);
    }
}
