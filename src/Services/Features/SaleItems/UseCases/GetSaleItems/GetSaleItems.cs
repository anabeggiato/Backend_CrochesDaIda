using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.SaleItems.UseCases.GetSaleItems;

public class GetSaleItems : IEndpointDefinition
{
    public record Response(Guid Id, Guid SaleId, Guid ProductId, int Quantity, decimal UnitPrice, decimal DiscountAmount, decimal TotalAmount);
    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapGet("/api/sale-items", Handle);

    private static async Task<IResult> Handle(AppDbContext db, CancellationToken cancellationToken)
    {
        var items = await db.SaleItem.AsNoTracking()
            .OrderBy(item => item.Id)
            .Select(item => new Response(item.Id, item.SaleId, item.ProductId, item.Quantity, item.UnitPrice, item.DiscountAmount, item.TotalAmount))
            .ToListAsync(cancellationToken);
        return Results.Ok(items);
    }
}
