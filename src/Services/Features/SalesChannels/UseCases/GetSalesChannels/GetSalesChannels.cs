using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.SalesChannels.UseCases.GetSalesChannels;

public class GetSalesChannels : IEndpointDefinition
{
    public record Response(
        Guid Id,
        string Name,
        string? Description,
        bool IsActive
    );

    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/saleschannels", Handle);
    }

    private static async Task<IResult> Handle(
        AppDbContext dbContext
    )
    {
        var salesChannels = await dbContext.SalesChannels
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new Response(
                s.Id,
                s.Name,
                s.Description,
                s.IsActive
            ))
            .ToListAsync();
        
        return Results.Ok(salesChannels);
    }
}