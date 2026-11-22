using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.SaleItems.UseCases.DeleteSaleItem;

public class DeleteSaleItem : IEndpointDefinition
{
    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapDelete("/api/sale-items/{id}", Handle);

    private static async Task<IResult> Handle(Guid id, AppDbContext db, CancellationToken cancellationToken)
    {
        var item = await db.SaleItem.FindAsync(new object[] { id }, cancellationToken);
        if (item is null) return Results.NotFound("Item da venda não encontrado.");
        db.SaleItem.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return Results.Ok(new { message = "Item da venda excluído com sucesso." });
    }
}
