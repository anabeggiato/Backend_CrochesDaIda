using Microsoft.EntityFrameworkCore;
using Services.Persistence;

namespace Services.Features.Inventory;

/// <summary>Atomic stock operations shared by sales and future inventory workflows.</summary>
public static class InventoryService
{
    public static async Task<bool> TryDecreaseAsync(AppDbContext db, Guid productId, int quantity, CancellationToken cancellationToken)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        var affected = await db.Products
            .Where(p => p.Id == productId && p.IsAvailable && p.StockQuantity >= quantity)
            .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.StockQuantity, p => p.StockQuantity - quantity), cancellationToken);
        return affected == 1;
    }

    public static async Task IncreaseAsync(AppDbContext db, Guid productId, int quantity, CancellationToken cancellationToken)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        await db.Products.Where(p => p.Id == productId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.StockQuantity, p => p.StockQuantity + quantity), cancellationToken);
    }
}
