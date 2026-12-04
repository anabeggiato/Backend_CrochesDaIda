using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.GetSale;

public class GetSale : IEndpointDefinition
{
    public record ItemResponse(Guid Id, Guid ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal DiscountAmount, decimal TotalAmount);
    public record Response(Guid Id, Guid SalesChannelId, string SalesChannelName, DateTimeOffset SaleDate, string Status,
        decimal Subtotal, decimal DiscountAmount, decimal TotalAmount, string? Notes, IReadOnlyList<ItemResponse> Items);
    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapGet("/api/sales/{id:guid}", Handle);

    private static async Task<IResult> Handle(Guid id, AppDbContext db, CancellationToken cancellationToken)
    {
        var sale = await db.Sales.AsNoTracking().Where(s => s.Id == id).Select(s => new Response(
            s.Id, s.SalesChannelId, s.SalesChannel.Name, s.SaleDate, s.Status.ToString(), s.Subtotal,
            s.DiscountAmount, s.TotalAmount, s.Notes,
            s.Items.Select(i => new ItemResponse(i.Id, i.ProductId, i.Product.Name, i.Quantity, i.UnitPrice,
                i.DiscountAmount, i.TotalAmount)).ToList())).FirstOrDefaultAsync(cancellationToken);
        return sale is null ? Results.NotFound() : Results.Ok(sale);
    }
}
