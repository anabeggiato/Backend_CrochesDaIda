using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Products.UseCases.UpdateProductStock;

public class UpdateProductStock : IEndpointDefinition
{
    public record Request(int StockQuantity);
    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapPatch("/api/products/{id:guid}/stock", Handle);

    private static async Task<IResult> Handle(Guid id, Request request, AppDbContext db, CancellationToken cancellationToken)
    {
        if (request.StockQuantity < 0) return Results.BadRequest("O estoque não pode ser negativo.");
        var updated = await db.Products.Where(p => p.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.StockQuantity, request.StockQuantity), cancellationToken);
        return updated == 0 ? Results.NotFound() : Results.NoContent();
    }
}
