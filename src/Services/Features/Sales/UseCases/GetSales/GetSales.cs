using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.GetSales;

public class GetSales : IEndpointDefinition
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
        app.MapGet("/api/sales", Handle);
    }

    private static async Task<IResult> Handle(
        AppDbContext dbContext
    )
    {
        var sales = await dbContext.Sales   
            .AsNoTracking()
            .Select(sale => new Response(
                sale.Id,
                sale.SalesChannelId,
                sale.SaleDate,
                sale.Subtotal,
                sale.DiscountAmount,
                sale.TotalAmount,
                sale.Notes
            ))
            .ToListAsync();
        
        return Results.Ok(sales);
    }
}