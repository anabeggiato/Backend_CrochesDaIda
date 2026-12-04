using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Features.Sales.Models;
using Services.Features.Sales;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.UpdateSale;

public class UpdateSale : IEndpointDefinition
{
    public record Request(Guid SalesChannelId, DateTimeOffset SaleDate, decimal DiscountAmount, string? Notes);
    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapPut("/api/sales/{id:guid}", Handle);

    private static async Task<IResult> Handle(Guid id, Request request, AppDbContext db, CancellationToken cancellationToken)
    {
        if (request.SaleDate == default) return Results.BadRequest("A data da venda é obrigatória.");
        if (request.Notes?.Length > 750) return Results.BadRequest("As observações devem ter no máximo 750 caracteres.");
        if (request.DiscountAmount < 0 || request.DiscountAmount != decimal.Round(request.DiscountAmount, 2, MidpointRounding.AwayFromZero))
            return Results.BadRequest("O desconto deve ser positivo ou zero e ter no máximo duas casas decimais.");
        if (!await db.SalesChannels.AnyAsync(c => c.Id == request.SalesChannelId, cancellationToken))
            return Results.BadRequest("O canal informado não existe.");

        var sale = await db.Sales.AsNoTracking().Where(s => s.Id == id)
            .Select(s => new { ItemsSubtotal = s.Items.Sum(i => i.TotalAmount) })
            .FirstOrDefaultAsync(cancellationToken);
        if (sale is null) return Results.NotFound();
        var itemsSubtotal = sale.ItemsSubtotal;
        if (request.DiscountAmount > itemsSubtotal) return Results.BadRequest("O desconto não pode exceder o subtotal dos itens.");

        var updated = await db.Sales.Where(s => s.Id == id && s.Status == SaleStatus.Completed)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.SalesChannelId, request.SalesChannelId)
                .SetProperty(s => s.SaleDate, request.SaleDate.ToUniversalTime())
                .SetProperty(s => s.Subtotal, itemsSubtotal)
                .SetProperty(s => s.DiscountAmount, request.DiscountAmount)
                .SetProperty(s => s.TotalAmount, SalePricing.CalculateTotal(itemsSubtotal, request.DiscountAmount))
                .SetProperty(s => s.Notes, request.Notes), cancellationToken);
        if (updated == 0)
        {
            var exists = await db.Sales.AnyAsync(s => s.Id == id, cancellationToken);
            return exists ? Results.Conflict("Vendas canceladas não podem ser alteradas.") : Results.NotFound();
        }
        return Results.NoContent();
    }
}
