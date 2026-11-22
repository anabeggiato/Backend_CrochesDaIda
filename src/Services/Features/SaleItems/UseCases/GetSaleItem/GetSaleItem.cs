using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.SaleItems.UseCases.GetSaleItem;

public class GetSaleItem : IEndpointDefinition
{
    public record Response(Guid Id, Guid SaleId, Guid ProductId, int Quantity, decimal UnitPrice, decimal DiscountAmount, decimal TotalAmount);
    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapGet("/api/sale-items/{id}", Handle);

    private static async Task<IResult> Handle(Guid id, AppDbContext db, CancellationToken cancellationToken)
    {
        var item = await db.SaleItem.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (item is null) return Results.NotFound();
        return Results.Ok(new Response(item.Id, item.SaleId, item.ProductId, item.Quantity, item.UnitPrice, item.DiscountAmount, item.TotalAmount));
    }
}
