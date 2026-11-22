using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Features.Sales.Models;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.CreateSale;

public class CreateSale : IEndpointDefinition
{
    public record Request(
        Guid SalesChannelId,
        DateTime SaleDate,
        decimal Subtotal,
        decimal DiscountAmount,
        string? Notes
    );

    public record Response(
        Guid Id,
        DateTime SaleDate,
        decimal TotalAmount
    );

    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/sales", Handle);
    }

    private static async Task<IResult> Handle(
        Request request,
        AppDbContext dbContext,
        CancellationToken cancellationToken
    )
    {
        var channelExists = await dbContext.SalesChannels
            .AnyAsync(
                channel => channel.Id == request.SalesChannelId, 
                cancellationToken
            );
        
        if (!channelExists)
        {
            return Results.BadRequest("O canal informado não existe");
        }

        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            SalesChannelId = request.SalesChannelId,
            SaleDate = request.SaleDate,
            Subtotal = request.Subtotal,
            DiscountAmount = request.DiscountAmount,
            TotalAmount = request.Subtotal - request.DiscountAmount,
            Notes = request.Notes
        };

        dbContext.Sales.Add(sale);

        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new Response(
            sale.Id,
            sale.SaleDate,
            sale.TotalAmount
        );

        return Results.Created(
            $"/api/sales/{sale.Id}",
            response
        );
    }
}