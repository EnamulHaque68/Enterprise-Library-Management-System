using LMS.BuildingBlocks.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books", "catalog");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Title).IsRequired().HasMaxLength(500);
        builder.Property(b => b.Subtitle).HasMaxLength(500);
        builder.Property(b => b.ISBN13).HasMaxLength(20);
        builder.Property(b => b.ISBN10).HasMaxLength(20);
        builder.Property(b => b.Language).IsRequired().HasMaxLength(50);
        builder.Property(b => b.Edition).HasMaxLength(50);
        builder.Property(b => b.CoverImageUrl).HasMaxLength(1000);
        builder.Property(b => b.ClassificationNumber).HasMaxLength(100);
        builder.Property(b => b.Status).IsRequired().HasMaxLength(50);
        builder.Property(b => b.IsActive).IsRequired();

        builder.HasIndex(b => new { b.TenantId, b.ISBN13 });
        builder.HasIndex(b => new { b.TenantId, b.ISBN10 });
        builder.HasIndex(b => b.TenantId);
        builder.HasIndex(b => b.Title);
        builder.HasIndex(b => b.PublisherId);
        builder.HasIndex(b => b.CategoryId);
        builder.HasIndex(b => b.ClassificationId);

        builder.HasOne(b => b.Publisher)
            .WithMany(p => p.Books)
            .HasForeignKey(b => b.PublisherId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(b => b.Category)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(b => b.Classification)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.ClassificationId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(b => b.BookAuthors)
            .WithOne(ba => ba.Book)
            .HasForeignKey(ba => ba.BookId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.ToTable("Authors", "catalog");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.FullName).IsRequired().HasMaxLength(256);
        builder.Property(a => a.Nationality).HasMaxLength(100);
        builder.Property(a => a.Website).HasMaxLength(256);
        builder.Property(a => a.Status).IsRequired().HasMaxLength(50);

        builder.HasIndex(a => new { a.TenantId, a.FullName });
        builder.HasIndex(a => a.TenantId);

        builder.HasMany(a => a.BookAuthors)
            .WithOne(ba => ba.Author)
            .HasForeignKey(ba => ba.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class BookAuthorConfiguration : IEntityTypeConfiguration<BookAuthor>
{
    public void Configure(EntityTypeBuilder<BookAuthor> builder)
    {
        builder.ToTable("BookAuthors", "catalog");
        builder.HasKey(ba => new { ba.BookId, ba.AuthorId });
        builder.Property(ba => ba.Role).IsRequired().HasMaxLength(50);

        builder.HasIndex(ba => ba.AuthorId);
        builder.HasIndex(ba => ba.BookId);
    }
}

public class PublisherConfiguration : IEntityTypeConfiguration<Publisher>
{
    public void Configure(EntityTypeBuilder<Publisher> builder)
    {
        builder.ToTable("Publishers", "catalog");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(256);
        builder.Property(p => p.Code).HasMaxLength(50);
        builder.Property(p => p.Address).HasMaxLength(500);
        builder.Property(p => p.City).HasMaxLength(100);
        builder.Property(p => p.Country).HasMaxLength(100);
        builder.Property(p => p.ContactEmail).HasMaxLength(256);
        builder.Property(p => p.PhoneNumber).HasMaxLength(50);
        builder.Property(p => p.Website).HasMaxLength(256);
        builder.Property(p => p.Status).IsRequired().HasMaxLength(50);

        builder.HasIndex(p => new { p.TenantId, p.Name });
        builder.HasIndex(p => p.TenantId);
    }
}

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories", "catalog");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(150);
        builder.Property(c => c.Code).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.IsActive).IsRequired();

        builder.HasIndex(c => new { c.TenantId, c.Code });
        builder.HasIndex(c => c.ParentCategoryId);
        builder.HasIndex(c => c.TenantId);

        builder.HasOne(c => c.ParentCategory)
            .WithMany(c => c.SubCategories)
            .HasForeignKey(c => c.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ClassificationConfiguration : IEntityTypeConfiguration<Classification>
{
    public void Configure(EntityTypeBuilder<Classification> builder)
    {
        builder.ToTable("Classifications", "catalog");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.System).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Code).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.IsActive).IsRequired();

        builder.HasIndex(c => new { c.TenantId, c.System, c.Code });
        builder.HasIndex(c => c.ParentClassificationId);
        builder.HasIndex(c => c.TenantId);

        builder.HasOne(c => c.ParentClassification)
            .WithMany(c => c.SubClassifications)
            .HasForeignKey(c => c.ParentClassificationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("Subjects", "catalog");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).IsRequired().HasMaxLength(150);
        builder.Property(s => s.Code).IsRequired().HasMaxLength(50);
        builder.Property(s => s.Description).HasMaxLength(500);
        builder.Property(s => s.IsActive).IsRequired();

        builder.HasIndex(s => new { s.TenantId, s.Code });
        builder.HasIndex(s => new { s.TenantId, s.Name });
        builder.HasIndex(s => s.TenantId);
    }
}
