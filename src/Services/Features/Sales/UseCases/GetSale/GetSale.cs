using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.GetSale;

public class GetSale : IEndpointDefinition
{
    public record Response(
        Guid Id,
        Guid SalesChannelId,
        DateTime SaleDate,
        decimal Subtotal,
        decimal DiscountAmount,
        decimal TotalAmount,
        string? Notes
    );

    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/sales/{id}", Handle);
    }

    private static async Task<IResult> Handle(
        Guid id,
        AppDbContext db,
        CancellationToken cancellationToken
    )
    {
        var sale = await db.Sales
            .AsNoTracking()
            .FirstOrDefaultAsync(
                s => s.Id == id,
                cancellationToken
            );
        
        if (sale is null)
        {
            return Results.NotFound();
        }

        return Results.Ok(new Response(
            sale.Id,
            sale.SalesChannelId,
            sale.SaleDate,
            sale.Subtotal,
            sale.DiscountAmount,
            sale.TotalAmount,
            sale.Notes
        ));
    }
}