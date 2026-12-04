using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Features.Sales.Models;
using Services.Features.Sales;
using Services.Features.SaleItems.Models;
using Services.Features.Inventory;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.CreateSale;

public class CreateSale : IEndpointDefinition
{
    public record ItemRequest(Guid ProductId, int Quantity, decimal DiscountAmount);
    public record Request(Guid SalesChannelId, DateTimeOffset SaleDate, IReadOnlyList<ItemRequest> Items, decimal DiscountAmount, string? Notes);
    public record ItemResponse(Guid Id, Guid ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal DiscountAmount, decimal TotalAmount);
    public record Response(Guid Id, Guid SalesChannelId, DateTimeOffset SaleDate, string Status, decimal Subtotal, decimal DiscountAmount, decimal TotalAmount, string? Notes, IReadOnlyList<ItemResponse> Items);

    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapPost("/api/sales", Handle);

    private static async Task<IResult> Handle(Request request, AppDbContext db, CancellationToken cancellationToken)
    {
        if (request.Items is null || request.Items.Count == 0)
            return Results.BadRequest("A venda deve possuir ao menos um item.");
        if (request.SaleDate == default)
            return Results.BadRequest("A data da venda é obrigatória.");
        if (request.Notes?.Length > 750)
            return Results.BadRequest("As observações devem ter no máximo 750 caracteres.");
        if (request.DiscountAmount < 0 || !HasCentsPrecision(request.DiscountAmount))
            return Results.BadRequest("O desconto deve ser positivo ou zero e ter no máximo duas casas decimais.");
        if (request.Items.Any(i => i.ProductId == Guid.Empty || i.Quantity <= 0 || i.DiscountAmount < 0 || !HasCentsPrecision(i.DiscountAmount)))
            return Results.BadRequest("Os produtos, quantidades e descontos informados são inválidos.");

        if (!await db.SalesChannels.AnyAsync(c => c.Id == request.SalesChannelId, cancellationToken))
            return Results.BadRequest("O canal informado não existe.");

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToArray();
        var products = await db.Products.Where(p => productIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, cancellationToken);
        if (products.Count != productIds.Length)
            return Results.BadRequest("Um ou mais produtos informados não existem.");
        if (products.Values.Any(p => !p.IsAvailable))
            return Results.Conflict("Um ou mais produtos não estão disponíveis para venda.");

        decimal subtotal = 0;
        foreach (var item in request.Items)
        {
            var product = products[item.ProductId];
            if (item.DiscountAmount > product.Price * item.Quantity)
                return Results.BadRequest("O desconto de um item não pode exceder seu valor bruto.");
            subtotal += SalePricing.CalculateItemTotal(product.Price, item.Quantity, item.DiscountAmount);
        }
        if (request.DiscountAmount > subtotal)
            return Results.BadRequest("O desconto da venda não pode exceder o subtotal dos itens.");

        var quantities = request.Items.GroupBy(i => i.ProductId).ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        foreach (var (productId, quantity) in quantities)
        {
            if (!await InventoryService.TryDecreaseAsync(db, productId, quantity, cancellationToken))
                return Results.Conflict($"Estoque insuficiente ou produto indisponível: {products[productId].Name}.");
        }

        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            SalesChannelId = request.SalesChannelId,
            SaleDate = request.SaleDate.ToUniversalTime(),
            Subtotal = subtotal,
            DiscountAmount = request.DiscountAmount,
            TotalAmount = SalePricing.CalculateTotal(subtotal, request.DiscountAmount),
            Notes = request.Notes,
            Status = SaleStatus.Completed,
            Items = request.Items.Select(i => new SaleItem
            {
                Id = Guid.NewGuid(), ProductId = i.ProductId, Quantity = i.Quantity,
            UnitPrice = products[i.ProductId].Price, DiscountAmount = i.DiscountAmount
            }).ToList()
        };
        db.Sales.Add(sale);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var response = new Response(sale.Id, sale.SalesChannelId, sale.SaleDate, sale.Status.ToString(), sale.Subtotal,
            sale.DiscountAmount, sale.TotalAmount, sale.Notes,
            sale.Items.Select(i => new ItemResponse(i.Id, i.ProductId, products[i.ProductId].Name, i.Quantity,
                i.UnitPrice, i.DiscountAmount, SalePricing.CalculateItemTotal(i.UnitPrice, i.Quantity, i.DiscountAmount))).ToList());
        return Results.Created($"/api/sales/{sale.Id}", response);
    }

    private static bool HasCentsPrecision(decimal amount) => amount == decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
}
