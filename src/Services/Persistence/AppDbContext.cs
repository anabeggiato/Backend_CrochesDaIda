using Microsoft.EntityFrameworkCore;
using Services.Features.Products.Models;
using Services.Features.Collections.Models;
using Services.Features.Categories.Models;
using Services.Features.SalesChannels.Models;
using Services.Features.Sales.Models;
using Services.Features.SaleItems.Models;
using Services.Features.Auth.Models;

namespace Services.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<SalesChannel> SalesChannels => Set<SalesChannel>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItem => Set<SaleItem>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly
        );
    }
}
