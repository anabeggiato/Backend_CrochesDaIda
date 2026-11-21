using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.SalesChannels.UseCases.GetSalesChannel;

public class GetSalesChannel : IEndpointDefinition
{
    public record Response(
        Guid Id,
        string Name,
        string? Description,
        bool IsActive
    );

    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/saleschannels/{id}", Handle);
    }

    private static async Task<IResult> Handle(
        Guid Id,
        AppDbContext db, 
        CancellationToken cancellationToken
    )
    {
        var salesChannel = await db.SalesChannels
            .AsNoTracking()
            .FirstOrDefaultAsync(
                s => s.Id == Id,
                cancellationToken
            );
        
        if (salesChannel is null)
        {
            return Results.NotFound();
        }

        return Results.Ok(new Response(
            salesChannel.Id,
            salesChannel.Name,
            salesChannel.Description,
            salesChannel.IsActive
        ));
    }
}