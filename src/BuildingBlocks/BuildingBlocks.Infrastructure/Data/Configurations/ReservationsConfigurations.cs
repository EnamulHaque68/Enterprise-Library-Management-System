using LMS.BuildingBlocks.Domain.Entities.Reservations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations", "reservations");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Status).IsRequired().HasMaxLength(50);
        builder.Property(r => r.CancellationReason).HasMaxLength(500);
        builder.Property(r => r.CancelledBy).HasMaxLength(128);
        builder.Property(r => r.Notes).HasMaxLength(500);
        builder.Property(r => r.RowVersion).IsRowVersion();

        // Foreign Key Relationships
        builder.HasOne(r => r.Book)
            .WithMany()
            .HasForeignKey(r => r.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Member)
            .WithMany()
            .HasForeignKey(r => r.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Branch)
            .WithMany()
            .HasForeignKey(r => r.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Holds)
            .WithOne(h => h.Reservation)
            .HasForeignKey(h => h.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for performance and isolation
        builder.HasIndex(r => r.BookId);
        builder.HasIndex(r => r.MemberId);
        builder.HasIndex(r => r.BranchId);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.TenantId);
        builder.HasIndex(r => new { r.TenantId, r.BookId, r.Status });
        builder.HasIndex(r => new { r.TenantId, r.MemberId, r.Status });
        builder.HasIndex(r => new { r.TenantId, r.BookId, r.QueuePosition });
    }
}

public class ReservationHoldConfiguration : IEntityTypeConfiguration<ReservationHold>
{
    public void Configure(EntityTypeBuilder<ReservationHold> builder)
    {
        builder.ToTable("ReservationHolds", "reservations");
        builder.HasKey(rh => rh.Id);
        builder.Property(rh => rh.Status).IsRequired().HasMaxLength(50);
        builder.Property(rh => rh.AllocatedBy).HasMaxLength(128);
        builder.Property(rh => rh.Notes).HasMaxLength(500);

        builder.HasOne(rh => rh.BookCopy)
            .WithMany()
            .HasForeignKey(rh => rh.BookCopyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(rh => rh.ReservationId);
        builder.HasIndex(rh => rh.BookCopyId);
        builder.HasIndex(rh => rh.Status);
        builder.HasIndex(rh => rh.TenantId);
        builder.HasIndex(rh => new { rh.TenantId, rh.BookCopyId, rh.Status });
        builder.HasIndex(rh => new { rh.TenantId, rh.HoldExpiresAtUtc, rh.Status });
    }
}
