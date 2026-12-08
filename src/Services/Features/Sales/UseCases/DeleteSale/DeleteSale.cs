using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Features.Sales.Models;
using Services.Features.Inventory;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.DeleteSale;

// Kept under the existing use-case name to avoid changing endpoint registration.
public class DeleteSale : IEndpointDefinition
{
    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapPatch("/api/sales/{id:guid}/cancel", Handle);

    private static async Task<IResult> Handle(Guid id, AppDbContext db, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var updated = await db.Sales.Where(s => s.Id == id && s.Status == SaleStatus.Completed)
            .ExecuteUpdateAsync(setters => setters.SetProperty(s => s.Status, SaleStatus.Cancelled), cancellationToken);
        if (updated == 0)
        {
            var exists = await db.Sales.AnyAsync(s => s.Id == id, cancellationToken);
            return exists ? Results.Conflict("A venda já está cancelada.") : Results.NotFound("Venda não encontrada.");
        }

        var isRegularSale = await db.Sales.AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => s.SourceKey == null)
            .SingleAsync(cancellationToken);
        var items = isRegularSale
            ? await db.SaleItem.AsNoTracking().Where(i => i.SaleId == id)
                .Select(i => new { i.ProductId, i.Quantity }).ToListAsync(cancellationToken)
            : [];
        foreach (var group in items.GroupBy(i => i.ProductId))
        {
            var quantity = group.Sum(i => i.Quantity);
            await InventoryService.IncreaseAsync(db, group.Key, quantity, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return Results.NoContent();
    }
}
