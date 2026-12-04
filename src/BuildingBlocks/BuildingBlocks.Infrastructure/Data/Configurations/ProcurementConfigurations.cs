using LMS.BuildingBlocks.Domain.Entities.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class VendorConfiguration : IEntityTypeConfiguration<Vendor>
{
    public void Configure(EntityTypeBuilder<Vendor> builder)
    {
        builder.ToTable("Vendors", "procurement");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Name).IsRequired().HasMaxLength(200);
        builder.Property(v => v.Code).IsRequired().HasMaxLength(50);
        builder.Property(v => v.ContactPerson).HasMaxLength(150);
        builder.Property(v => v.Email).HasMaxLength(256);
        builder.Property(v => v.Phone).HasMaxLength(50);
        builder.Property(v => v.Address).HasMaxLength(500);
        builder.Property(v => v.TaxId).HasMaxLength(50);
        builder.Property(v => v.Website).HasMaxLength(256);
        builder.Property(v => v.Notes).HasMaxLength(1000);

        builder.HasIndex(v => new { v.TenantId, v.Code }).IsUnique();
        builder.HasIndex(v => v.TenantId);

        builder.HasMany(v => v.PurchaseOrders)
            .WithOne(po => po.Vendor)
            .HasForeignKey(po => po.VendorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PurchaseRequestConfiguration : IEntityTypeConfiguration<PurchaseRequest>
{
    public void Configure(EntityTypeBuilder<PurchaseRequest> builder)
    {
        builder.ToTable("PurchaseRequests", "procurement");
        builder.HasKey(pr => pr.Id);
        builder.Property(pr => pr.Title).IsRequired().HasMaxLength(200);
        builder.Property(pr => pr.Author).HasMaxLength(200);
        builder.Property(pr => pr.Isbn).HasMaxLength(50);
        builder.Property(pr => pr.Status).IsRequired().HasMaxLength(50);
        builder.Property(pr => pr.RequestedBy).HasMaxLength(100);
        builder.Property(pr => pr.Justification).HasMaxLength(500);
        builder.Property(pr => pr.EstimatedCost).HasPrecision(18, 2);
        builder.Property(pr => pr.ReviewedBy).HasMaxLength(100);
        builder.Property(pr => pr.ReviewNotes).HasMaxLength(500);

        builder.HasIndex(pr => pr.BranchId);
        builder.HasIndex(pr => pr.Status);
        builder.HasIndex(pr => pr.TenantId);
        builder.HasIndex(pr => new { pr.TenantId, pr.Status });
    }
}

public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.ToTable("PurchaseOrders", "procurement");
        builder.HasKey(po => po.Id);
        builder.Property(po => po.OrderNumber).IsRequired().HasMaxLength(50);
        builder.Property(po => po.Status).IsRequired().HasMaxLength(50);
        builder.Property(po => po.Notes).HasMaxLength(500);
        builder.Property(po => po.TotalAmount).HasPrecision(18, 2);
        builder.Property(po => po.CreatedBy).HasMaxLength(100);
        builder.Property(po => po.ApprovedBy).HasMaxLength(100);

        builder.HasIndex(po => new { po.TenantId, po.OrderNumber }).IsUnique();
        builder.HasIndex(po => po.VendorId);
        builder.HasIndex(po => po.BranchId);
        builder.HasIndex(po => po.Status);
        builder.HasIndex(po => po.TenantId);
        builder.HasIndex(po => new { po.TenantId, po.Status });

        builder.HasMany(po => po.Items)
            .WithOne(poi => poi.PurchaseOrder)
            .HasForeignKey(poi => poi.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(po => po.GoodsReceipts)
            .WithOne(gr => gr.PurchaseOrder)
            .HasForeignKey(gr => gr.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItem>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderItem> builder)
    {
        builder.ToTable("PurchaseOrderItems", "procurement");
        builder.HasKey(poi => poi.Id);
        builder.Property(poi => poi.Title).IsRequired().HasMaxLength(300);
        builder.Property(poi => poi.Author).HasMaxLength(200);
        builder.Property(poi => poi.Isbn).HasMaxLength(50);
        builder.Property(poi => poi.UnitPrice).HasPrecision(18, 2);

        builder.HasIndex(poi => poi.PurchaseOrderId);
        builder.HasIndex(poi => poi.TenantId);

        builder.HasMany(poi => poi.GoodsReceiptItems)
            .WithOne(gri => gri.PurchaseOrderItem)
            .HasForeignKey(gri => gri.PurchaseOrderItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class GoodsReceiptConfiguration : IEntityTypeConfiguration<GoodsReceipt>
{
    public void Configure(EntityTypeBuilder<GoodsReceipt> builder)
    {
        builder.ToTable("GoodsReceipts", "procurement");
        builder.HasKey(gr => gr.Id);
        builder.Property(gr => gr.ReceiptNumber).IsRequired().HasMaxLength(50);
        builder.Property(gr => gr.ReceivedBy).HasMaxLength(100);
        builder.Property(gr => gr.Notes).HasMaxLength(500);
        builder.Property(gr => gr.InvoiceNumber).HasMaxLength(100);
        builder.Property(gr => gr.InvoiceAmount).HasPrecision(18, 2);

        builder.HasIndex(gr => new { gr.TenantId, gr.ReceiptNumber }).IsUnique();
        builder.HasIndex(gr => gr.PurchaseOrderId);
        builder.HasIndex(gr => gr.TenantId);

        builder.HasMany(gr => gr.Items)
            .WithOne(gri => gri.GoodsReceipt)
            .HasForeignKey(gri => gri.GoodsReceiptId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class GoodsReceiptItemConfiguration : IEntityTypeConfiguration<GoodsReceiptItem>
{
    public void Configure(EntityTypeBuilder<GoodsReceiptItem> builder)
    {
        builder.ToTable("GoodsReceiptItems", "procurement");
        builder.HasKey(gri => gri.Id);
        builder.Property(gri => gri.RejectionReason).HasMaxLength(500);
        builder.Property(gri => gri.UnitCost).HasPrecision(18, 2);

        builder.HasIndex(gri => gri.GoodsReceiptId);
        builder.HasIndex(gri => gri.PurchaseOrderItemId);
        builder.HasIndex(gri => gri.TenantId);
    }
}
