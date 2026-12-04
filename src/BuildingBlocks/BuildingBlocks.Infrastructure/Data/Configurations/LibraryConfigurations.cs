using LMS.BuildingBlocks.Domain.Entities.Library;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class InstitutionConfiguration : IEntityTypeConfiguration<Institution>
{
    public void Configure(EntityTypeBuilder<Institution> builder)
    {
        builder.ToTable("Institutions", "library");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Name).IsRequired().HasMaxLength(200);
        builder.Property(i => i.Code).IsRequired().HasMaxLength(50);
        builder.Property(i => i.Type).HasMaxLength(50);
        builder.Property(i => i.Description).HasMaxLength(1000);
        builder.Property(i => i.Website).HasMaxLength(256);
        builder.Property(i => i.Address).HasMaxLength(500);
        builder.Property(i => i.City).HasMaxLength(100);
        builder.Property(i => i.StateOrProvince).HasMaxLength(100);
        builder.Property(i => i.PostalCode).HasMaxLength(20);
        builder.Property(i => i.Country).HasMaxLength(100);
        builder.Property(i => i.ContactEmail).HasMaxLength(256);
        builder.Property(i => i.PhoneNumber).HasMaxLength(50);
        builder.Property(i => i.LogoUrl).HasMaxLength(500);
        builder.Property(i => i.Status).IsRequired().HasMaxLength(50);
        builder.Property(i => i.IsActive).IsRequired();

        builder.HasIndex(i => new { i.TenantId, i.Code }).IsUnique();
        builder.HasIndex(i => i.TenantId);

        builder.HasMany(i => i.Libraries)
            .WithOne(l => l.Institution)
            .HasForeignKey(l => l.InstitutionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class LibraryConfiguration : IEntityTypeConfiguration<Library>
{
    public void Configure(EntityTypeBuilder<Library> builder)
    {
        builder.ToTable("Libraries", "library");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Name).IsRequired().HasMaxLength(200);
        builder.Property(l => l.Code).IsRequired().HasMaxLength(50);
        builder.Property(l => l.Type).HasMaxLength(50);
        builder.Property(l => l.Description).HasMaxLength(1000);
        builder.Property(l => l.Address).HasMaxLength(500);
        builder.Property(l => l.Email).HasMaxLength(256);
        builder.Property(l => l.PhoneNumber).HasMaxLength(50);
        builder.Property(l => l.Status).IsRequired().HasMaxLength(50);
        builder.Property(l => l.IsActive).IsRequired();

        builder.HasIndex(l => new { l.TenantId, l.InstitutionId, l.Code }).IsUnique();
        builder.HasIndex(l => l.InstitutionId);
        builder.HasIndex(l => l.TenantId);

        builder.HasMany(l => l.Branches)
            .WithOne(b => b.Library)
            .HasForeignKey(b => b.LibraryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches", "library");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Name).IsRequired().HasMaxLength(200);
        builder.Property(b => b.Code).IsRequired().HasMaxLength(50);
        builder.Property(b => b.Address).HasMaxLength(500);
        builder.Property(b => b.PhoneNumber).HasMaxLength(50);
        builder.Property(b => b.Email).HasMaxLength(256);
        builder.Property(b => b.Status).IsRequired().HasMaxLength(50);
        builder.Property(b => b.IsActive).IsRequired();

        builder.HasIndex(b => new { b.TenantId, b.LibraryId, b.Code }).IsUnique();
        builder.HasIndex(b => b.LibraryId);
        builder.HasIndex(b => b.InstitutionId);
        builder.HasIndex(b => b.TenantId);

        builder.HasOne(b => b.Institution)
            .WithMany()
            .HasForeignKey(b => b.InstitutionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(b => b.OperatingHours)
            .WithOne(o => o.Branch)
            .HasForeignKey(o => o.BranchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(b => b.Locations)
            .WithOne(l => l.Branch)
            .HasForeignKey(l => l.BranchId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("Locations", "library");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Name).IsRequired().HasMaxLength(150);
        builder.Property(l => l.Code).IsRequired().HasMaxLength(50);
        builder.Property(l => l.Floor).HasMaxLength(50);
        builder.Property(l => l.Aisle).HasMaxLength(50);
        builder.Property(l => l.Room).HasMaxLength(50);

        builder.HasIndex(l => new { l.TenantId, l.BranchId, l.Code }).IsUnique();
        builder.HasIndex(l => l.BranchId);
        builder.HasIndex(l => l.TenantId);
    }
}

public class OperatingHourConfiguration : IEntityTypeConfiguration<OperatingHour>
{
    public void Configure(EntityTypeBuilder<OperatingHour> builder)
    {
        builder.ToTable("OperatingHours", "library");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.DayOfWeek).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.SpecialNotes).HasMaxLength(250);

        builder.HasIndex(o => o.BranchId);
        builder.HasIndex(o => o.TenantId);
    }
}
