using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Services.Features.SalesChannels.Models;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.SalesChannels.UseCases.CreateSalesChannel;

public class CreateSalesChannel : IEndpointDefinition
{
    public record Request(
        string Name,
        string? Description,
        bool IsActive
    );

    public record Response(
        Guid Id,
        string Name
    );

    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/saleschannels", Handle);
    }

    private static async Task<IResult> Handle(
        Request request,
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Results.BadRequest(
                "O nome do canal de venda é obrigatório"
            );
        }

        var salesChannel = new SalesChannel
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            IsActive = request.IsActive
        };

        dbContext.SalesChannels.Add(salesChannel);

        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new Response(
            salesChannel.Id,
            salesChannel.Name
        );

        return Results.Created(
            $"/api/saleschannel/{salesChannel.Id}",
            response
        );
    }
}