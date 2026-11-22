using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.DeleteSale;

public class DeleteSale : IEndpointDefinition
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/sales/{id}", Handle);
    }

    private static async Task<IResult> Handle(
        string id,
        AppDbContext db,
        CancellationToken cancellationToken,
        ILogger<DeleteSale> logger
    )
    {
        if (!Guid.TryParse(id, out var saleId))
        {
            return Results.BadRequest("O Id da venda é inválido.");
        }

        var sale = await db.Sales.FindAsync(
            new object[] { saleId },
            cancellationToken
        );

        if (sale is null)
        {
            return Results.NotFound("Venda não encontrada");
        }

        db.Sales.Remove(sale);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Erro ao excluir venda {saleId}.", saleId);
            return Results.Problem(
                title: "Não foi possível excluir a venda.",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }

        return Results.Ok(new {message = "Venda excluída com sucesso."});
    }
}