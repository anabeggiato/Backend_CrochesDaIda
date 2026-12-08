using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Features.Sales.Models;
using Services.Features.SaleItems.Models;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.ImportHistoricalSales;

public sealed class ImportHistoricalSales : IEndpointDefinition
{
    public sealed record ItemRequest(Guid ProductId, int Quantity, decimal UnitPrice, string ImportKey,
        decimal DiscountAmount = 0);
    public sealed record Request(Guid SalesChannelId, DateTimeOffset SaleDate, IReadOnlyList<ItemRequest> Items,
        string SourceKey, string? Notes);

    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapPost("/api/sales/import", Handle);

    private static async Task<IResult> Handle(Request request, AppDbContext db, CancellationToken cancellationToken)
    {
        var sourceKey = request.SourceKey?.Trim();
        if (string.IsNullOrWhiteSpace(sourceKey) || sourceKey.Length > 200)
            return Results.BadRequest("A chave de origem deve ter entre 1 e 200 caracteres.");
        if (request.SaleDate == default)
            return Results.BadRequest("A data da venda é obrigatória.");
        if (request.Items is null || request.Items.Count == 0)
            return Results.BadRequest("A venda deve possuir ao menos um item.");
        if (request.Notes?.Length > 750)
            return Results.BadRequest("As observações devem ter no máximo 750 caracteres.");
        if (request.Items.Any(i => i.ProductId == Guid.Empty || i.Quantity <= 0 || i.UnitPrice <= 0 ||
                                   i.UnitPrice != decimal.Round(i.UnitPrice, 2, MidpointRounding.AwayFromZero) ||
                                   string.IsNullOrWhiteSpace(i.ImportKey) || i.ImportKey.Length > 200 ||
                                   i.DiscountAmount < 0 || i.DiscountAmount > i.UnitPrice * i.Quantity ||
                                   i.DiscountAmount != decimal.Round(i.DiscountAmount, 2, MidpointRounding.AwayFromZero)))
            return Results.BadRequest("Os produtos, quantidades e valores históricos informados são inválidos.");
        if (request.Items.Select(i => i.ImportKey).Distinct(StringComparer.Ordinal).Count() != request.Items.Count)
            return Results.BadRequest("A venda contém itens de origem repetidos.");

        if (!await db.SalesChannels.AnyAsync(c => c.Id == request.SalesChannelId, cancellationToken))
            return Results.BadRequest("O canal informado não existe.");

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToArray();
        var products = await db.Products.Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);
        if (products.Count != productIds.Length)
            return Results.BadRequest("Um ou mais produtos informados não existem.");

        var sale = await db.Sales.Include(s => s.Items)
            .SingleOrDefaultAsync(s => s.SourceKey == sourceKey, cancellationToken);
        var existingKeys = sale?.Items.Where(i => i.ImportKey != null).Select(i => i.ImportKey!).ToHashSet(StringComparer.Ordinal)
            ?? new HashSet<string>(StringComparer.Ordinal);
        var newItems = request.Items.Where(i => !existingKeys.Contains(i.ImportKey)).ToList();
        if (sale is not null && newItems.Count == 0)
            return Results.Ok(new { sale.Id, sale.TotalAmount, sale.SourceKey, addedItems = 0 });

        var subtotal = newItems.Sum(i => i.UnitPrice * i.Quantity - i.DiscountAmount);
        var saleItems = newItems.Select(i => new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = i.ProductId,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            DiscountAmount = i.DiscountAmount,
            ImportKey = i.ImportKey
        }).ToList();

        if (sale is not null)
        {
            foreach (var item in saleItems)
                sale.Items.Add(item);
            sale.Subtotal += subtotal;
            sale.TotalAmount = sale.Subtotal - sale.DiscountAmount;
            sale.Notes = request.Notes;
            await db.SaveChangesAsync(cancellationToken);
            return Results.Ok(new { sale.Id, sale.TotalAmount, sale.SourceKey, addedItems = newItems.Count });
        }

        var newSale = new Sale
        {
            Id = Guid.NewGuid(),
            SalesChannelId = request.SalesChannelId,
            SaleDate = request.SaleDate.ToUniversalTime(),
            Subtotal = subtotal,
            DiscountAmount = 0,
            TotalAmount = subtotal,
            SourceKey = sourceKey,
            Notes = request.Notes,
            Status = SaleStatus.Completed,
            Items = saleItems
        };

        db.Sales.Add(newSale);
        await db.SaveChangesAsync(cancellationToken);
        return Results.Created($"/api/sales/{newSale.Id}", new { newSale.Id, newSale.TotalAmount, newSale.SourceKey, addedItems = newItems.Count });
    }
}
