using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.SalesChannels.UseCases.DeleteSalesChannel;

public class DeleteSalesChannel : IEndpointDefinition
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/saleschannels/{id}", Handle);
    }

    private static async Task<IResult> Handle(
        string Id,
        AppDbContext db,
        CancellationToken cancellationToken,
        ILogger<DeleteSalesChannel> logger
    )
    {
        if (!Guid.TryParse(Id, out var salesChannelId))
        {
            return Results.BadRequest("O id do canal de venda é inválido.");
        }

        var salesChannel = await db.SalesChannels.FindAsync(
            new object[] {salesChannelId},
            cancellationToken
        );

        if (salesChannel is null)
        {
            return Results.NotFound("Canal não encontrado");
        }

        db.SalesChannels.Remove(salesChannel);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Erro ao excluir canal {salesChannelId}.", salesChannelId);
            return Results.Problem(
                title: "Não foi possível escluir o canal",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }

        return Results.Ok(new {message = "Canal excluído com sucesso."});
    }
}