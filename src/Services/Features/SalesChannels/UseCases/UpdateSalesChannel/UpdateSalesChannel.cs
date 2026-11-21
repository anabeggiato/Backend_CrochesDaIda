using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.SalesChannels.UseCases.UpdateSalesChannel;

public class UpdateSalesChannel : IEndpointDefinition
{
    public record Request(
        string Name,
        string? Description,
        bool IsActive
    );

    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/saleschannels/{id}", Handle);
    }

    private static async Task<IResult> Handle(
        Guid id,
        Request request,
        AppDbContext dbContext,
        CancellationToken cancellationToken
    )
    {
        var name = request.Name;
        if (string.IsNullOrWhiteSpace(name))
        {
            return Results.BadRequest("O nome do canal é obrigatório");
        }

        var salesChannel = await dbContext.SalesChannels.FindAsync(
            new object[] {id},
            cancellationToken
        );

        if (salesChannel is null)
        {
            return Results.NotFound();
        }

        salesChannel.Name = name;
        salesChannel.Description = request.Description ?? string.Empty;
        salesChannel.IsActive = request.IsActive;

        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }
}