using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.UpdateSale;

public class UpdateSale : IEndpointDefinition
{
    public record Request(
        Guid SalesChannelId,
        DateTime SaleDate,
        decimal Subtotal,
        decimal DiscountAmount,
        decimal TotalAmount,
        string? Notes
    );

    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/sales/{id}", Handle);
    }

    private static async Task<IResult> Handle(
        Guid id,
        Request request,
        AppDbContext dbContext,
        CancellationToken cancellationToken
    )
    {
        if (request.Subtotal < 0)
        {
            return Results.BadRequest("O subtotal não pode ser negativo");
        }

        if (request.DiscountAmount < 0)
        {
            return Results.BadRequest("O desconto não pode ser negativo");
        }

        if (request.DiscountAmount > request.Subtotal)
        {
            return Results.BadRequest("O desconto não pode ser maior que o subtotal");
        }

        var channelExists = await dbContext.SalesChannels
            .AnyAsync(channel => channel.Id == request.SalesChannelId, cancellationToken);

        if (!channelExists)
        {
            return Results.BadRequest("O canal informado não existe");
        }

        var sale = await dbContext.Sales.FindAsync(new object[] { id }, cancellationToken);

        if (sale is null)
        {
            return Results.NotFound();
        }

        sale.SalesChannelId = request.SalesChannelId;
        sale.SaleDate = request.SaleDate;
        sale.Subtotal = request.Subtotal;
        sale.DiscountAmount = request.DiscountAmount;
        sale.TotalAmount = request.Subtotal - request.DiscountAmount;
        sale.Notes = request.Notes;

        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }
}
