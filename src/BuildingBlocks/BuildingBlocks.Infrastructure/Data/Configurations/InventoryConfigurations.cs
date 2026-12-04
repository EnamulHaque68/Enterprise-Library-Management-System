using LMS.BuildingBlocks.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class BookCopyConfiguration : IEntityTypeConfiguration<BookCopy>
{
    public void Configure(EntityTypeBuilder<BookCopy> builder)
    {
        builder.ToTable("BookCopies", "inventory");
        builder.HasKey(bc => bc.Id);
        builder.Property(bc => bc.AccessionNumber).IsRequired().HasMaxLength(100);
        builder.Property(bc => bc.Barcode).IsRequired().HasMaxLength(100);
        builder.Property(bc => bc.Status).IsRequired().HasMaxLength(50);
        builder.Property(bc => bc.Condition).IsRequired().HasMaxLength(50);
        builder.Property(bc => bc.Price).HasPrecision(18, 2);
        builder.Property(bc => bc.AcquisitionSource).HasMaxLength(100);
        builder.Property(bc => bc.Notes).HasMaxLength(1000);
        builder.Property(bc => bc.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(bc => bc.RowVersion).IsRowVersion();

        builder.HasIndex(bc => new { bc.TenantId, bc.Barcode }).IsUnique();
        builder.HasIndex(bc => new { bc.TenantId, bc.AccessionNumber }).IsUnique();
        builder.HasIndex(bc => bc.BookId);
        builder.HasIndex(bc => bc.BranchId);
        builder.HasIndex(bc => bc.LocationId);
        builder.HasIndex(bc => bc.Status);
        builder.HasIndex(bc => bc.TenantId);

        builder.HasOne(bc => bc.Book)
            .WithMany(b => b.Copies)
            .HasForeignKey(bc => bc.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(bc => bc.Branch)
            .WithMany(br => br.Copies)
            .HasForeignKey(bc => bc.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(bc => bc.Location)
            .WithMany(l => l.Copies)
            .HasForeignKey(bc => bc.LocationId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(bc => bc.StatusHistories)
            .WithOne(sh => sh.BookCopy)
            .HasForeignKey(sh => sh.BookCopyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(bc => bc.InventoryTransactions)
            .WithOne(it => it.BookCopy)
            .HasForeignKey(it => it.BookCopyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CopyStatusHistoryConfiguration : IEntityTypeConfiguration<CopyStatusHistory>
{
    public void Configure(EntityTypeBuilder<CopyStatusHistory> builder)
    {
        builder.ToTable("CopyStatusHistories", "inventory");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.FromStatus).IsRequired().HasMaxLength(50);
        builder.Property(c => c.ToStatus).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Reason).HasMaxLength(500);
        builder.Property(c => c.ChangedBy).HasMaxLength(256);

        builder.HasIndex(c => c.BookCopyId);
        builder.HasIndex(c => c.TenantId);

        builder.HasOne(c => c.BookCopy)
            .WithMany(bc => bc.StatusHistories)
            .HasForeignKey(c => c.BookCopyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
{
    public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
    {
        builder.ToTable("InventoryTransactions", "inventory");
        builder.HasKey(it => it.Id);
        builder.Property(it => it.TransactionType).IsRequired().HasMaxLength(50);
        builder.Property(it => it.PreviousStatus).HasMaxLength(50);
        builder.Property(it => it.NewStatus).HasMaxLength(50);
        builder.Property(it => it.PreviousCondition).HasMaxLength(50);
        builder.Property(it => it.NewCondition).HasMaxLength(50);
        builder.Property(it => it.PerformedBy).HasMaxLength(256);
        builder.Property(it => it.Reason).HasMaxLength(500);
        builder.Property(it => it.Notes).HasMaxLength(1000);

        builder.HasIndex(it => it.BookCopyId);
        builder.HasIndex(it => it.TenantId);
        builder.HasIndex(it => it.TransactionType);
        builder.HasIndex(it => it.TransactionDateUtc);

        builder.HasOne(it => it.BookCopy)
            .WithMany(bc => bc.InventoryTransactions)
            .HasForeignKey(it => it.BookCopyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(it => it.SourceBranch)
            .WithMany()
            .HasForeignKey(it => it.SourceBranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(it => it.DestinationBranch)
            .WithMany()
            .HasForeignKey(it => it.DestinationBranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(it => it.SourceLocation)
            .WithMany()
            .HasForeignKey(it => it.SourceLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(it => it.DestinationLocation)
            .WithMany()
            .HasForeignKey(it => it.DestinationLocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AccessionSequenceConfiguration : IEntityTypeConfiguration<AccessionSequence>
{
    public void Configure(EntityTypeBuilder<AccessionSequence> builder)
    {
        builder.ToTable("AccessionSequences", "inventory");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Prefix).IsRequired().HasMaxLength(20);
        builder.Property(a => a.RowVersion).IsRowVersion();

        builder.HasIndex(a => new { a.TenantId, a.Prefix, a.Year }).IsUnique();
        builder.HasIndex(a => a.TenantId);
    }
}

public class StocktakeSessionConfiguration : IEntityTypeConfiguration<StocktakeSession>
{
    public void Configure(EntityTypeBuilder<StocktakeSession> builder)
    {
        builder.ToTable("StocktakeSessions", "inventory");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Title).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Status).HasMaxLength(50);
        builder.Property(s => s.ConductedBy).HasMaxLength(256);
        builder.Property(s => s.Notes).HasMaxLength(1000);

        builder.HasIndex(s => s.BranchId);
        builder.HasIndex(s => s.TenantId);

        builder.HasOne(s => s.Branch)
            .WithMany(b => b.StocktakeSessions)
            .HasForeignKey(s => s.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Items)
            .WithOne(si => si.StocktakeSession)
            .HasForeignKey(si => si.StocktakeSessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class StocktakeItemConfiguration : IEntityTypeConfiguration<StocktakeItem>
{
    public void Configure(EntityTypeBuilder<StocktakeItem> builder)
    {
        builder.ToTable("StocktakeItems", "inventory");
        builder.HasKey(si => si.Id);
        builder.Property(si => si.DiscrepancyStatus).HasMaxLength(50);
        builder.Property(si => si.ScannedBy).HasMaxLength(256);
        builder.Property(si => si.Notes).HasMaxLength(1000);

        builder.HasIndex(si => si.StocktakeSessionId);
        builder.HasIndex(si => si.BookCopyId);
        builder.HasIndex(si => si.TenantId);

        builder.HasOne(si => si.StocktakeSession)
            .WithMany(s => s.Items)
            .HasForeignKey(si => si.StocktakeSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(si => si.BookCopy)
            .WithMany()
            .HasForeignKey(si => si.BookCopyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(si => si.ExpectedLocation)
            .WithMany()
            .HasForeignKey(si => si.ExpectedLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(si => si.FoundLocation)
            .WithMany()
            .HasForeignKey(si => si.FoundLocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
