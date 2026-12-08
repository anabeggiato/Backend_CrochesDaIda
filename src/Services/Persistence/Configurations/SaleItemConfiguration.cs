using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Services.Features.SaleItems.Models;

namespace Services.Persistence.Configurations;

public class SaleItemConfiguration
    : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.ToTable("Sale_Items");

        builder.HasKey(s => s.Id);

        builder
            .HasOne(s => s.Sale)
            .WithMany(sale => sale.Items)
            .HasForeignKey(s => s.SaleId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder
            .HasOne(item => item.Product)
            .WithMany(product => product.SaleItems)
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Property(s => s.Quantity)
            .IsRequired()
            .HasColumnType("integer");
        
        builder.Property(s => s.UnitPrice)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
        
        builder.Property(s => s.DiscountAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(s => s.ImportKey)
            .HasMaxLength(200);

        builder.HasIndex(s => s.ImportKey)
            .IsUnique();
        
        builder.Property(s => s.TotalAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)")
            .HasComputedColumnSql("(\"Quantity\" * \"UnitPrice\") - \"DiscountAmount\"", stored: true);
    }
}
