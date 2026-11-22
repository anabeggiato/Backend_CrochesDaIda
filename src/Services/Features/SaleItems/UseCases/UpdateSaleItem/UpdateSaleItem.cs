using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.SaleItems.UseCases.UpdateSaleItem;

public class UpdateSaleItem : IEndpointDefinition
{
    public record Request(Guid SaleId, Guid ProductId, int Quantity, decimal UnitPrice, decimal DiscountAmount);
    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapPut("/api/sale-items/{id}", Handle);

    private static async Task<IResult> Handle(Guid id, Request request, AppDbContext db, CancellationToken cancellationToken)
    {
        var validation = await CreateSaleItem.CreateSaleItem.Validate(request.SaleId, request.ProductId, request.Quantity, request.UnitPrice, request.DiscountAmount, db, cancellationToken);
        if (validation is not null) return validation;

        var item = await db.SaleItem.FindAsync(new object[] { id }, cancellationToken);
        if (item is null) return Results.NotFound();

        item.SaleId = request.SaleId;
        item.ProductId = request.ProductId;
        item.Quantity = request.Quantity;
        item.UnitPrice = request.UnitPrice;
        item.DiscountAmount = request.DiscountAmount;
        await db.SaveChangesAsync(cancellationToken);
        return Results.NoContent();
    }
}
