using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Features.SaleItems.Models;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.SaleItems.UseCases.CreateSaleItem;

public class CreateSaleItem : IEndpointDefinition
{
    public record Request(Guid SaleId, Guid ProductId, int Quantity, decimal UnitPrice, decimal DiscountAmount);
    public record Response(Guid Id, Guid SaleId, Guid ProductId, int Quantity, decimal UnitPrice, decimal DiscountAmount, decimal TotalAmount);

    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapPost("/api/sale-items", Handle);

    private static async Task<IResult> Handle(Request request, AppDbContext db, CancellationToken cancellationToken)
    {
        var validation = await Validate(request.SaleId, request.ProductId, request.Quantity, request.UnitPrice, request.DiscountAmount, db, cancellationToken);
        if (validation is not null) return validation;

        var item = new SaleItem
        {
            Id = Guid.NewGuid(), SaleId = request.SaleId, ProductId = request.ProductId,
            Quantity = request.Quantity, UnitPrice = request.UnitPrice, DiscountAmount = request.DiscountAmount
        };
        db.SaleItem.Add(item);
        await db.SaveChangesAsync(cancellationToken);

        var response = new Response(item.Id, item.SaleId, item.ProductId, item.Quantity, item.UnitPrice, item.DiscountAmount, item.TotalAmount);
        return Results.Created($"/api/sale-items/{item.Id}", response);
    }

    internal static async Task<IResult?> Validate(Guid saleId, Guid productId, int quantity, decimal unitPrice, decimal discountAmount, AppDbContext db, CancellationToken cancellationToken)
    {
        if (quantity <= 0) return Results.BadRequest("A quantidade deve ser maior que zero.");
        if (unitPrice < 0) return Results.BadRequest("O preço unitário não pode ser negativo.");
        if (discountAmount < 0) return Results.BadRequest("O desconto não pode ser negativo.");
        if (discountAmount > quantity * unitPrice) return Results.BadRequest("O desconto não pode ser maior que o valor do item.");
        if (!await db.Sales.AnyAsync(sale => sale.Id == saleId, cancellationToken)) return Results.BadRequest("A venda informada não existe.");
        if (!await db.Products.AnyAsync(product => product.Id == productId, cancellationToken)) return Results.BadRequest("O produto informado não existe.");
        return null;
    }
}
