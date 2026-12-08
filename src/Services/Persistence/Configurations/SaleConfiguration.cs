using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Services.Features.Sales.Models;

namespace Services.Persistence.Configurations;

public class SaleConfiguration
    : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("Sales");

        builder.HasKey(s => s.Id);

        builder.HasOne(s => s.SalesChannel)
            .WithMany(channel => channel.Sales)
            .HasForeignKey(s => s.SalesChannelId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Property(s => s.SaleDate)
            .IsRequired()
            .HasColumnType("timestamp with time zone");
        
        builder.Property(s => s.Subtotal)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
        
        builder.Property(s => s.DiscountAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
        
        builder.Property(s => s.TotalAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
        
        builder.Property(s => s.Notes)
            .HasMaxLength(750);

        builder.Property(s => s.SourceKey)
            .HasMaxLength(200);

        builder.HasIndex(s => s.SourceKey)
            .IsUnique();

        builder.Property(s => s.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

    }
}
