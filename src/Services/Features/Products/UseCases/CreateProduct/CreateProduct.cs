using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Features.Products.Models;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Products.UseCases.CreateProduct;

public class CreateProduct : IEndpointDefinition
{
    public record Request(
        string Name,
        string Description,
        float Height,
        float Width,
        float Weight,
        decimal Price,
        bool IsAvailable,
        Guid CollectionId,
        Guid CategoryId,
        int StockQuantity = 0
    );

    public record Response(
        Guid Id,
        string Name,
        float Height,
        float Width,
        float Weight,
        decimal Price,
        int StockQuantity
    );

    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/products", Handle);
    }

    private static async Task<IResult> Handle(
        Request request,
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Results.BadRequest(
                "O nome do produto é obrigatório"
            );
        }

        if(request.Price <= 0)
        {
            return Results.BadRequest(
                "O preço deve ser maior que zero"
            );
        }

        if (request.StockQuantity < 0)
            return Results.BadRequest("O estoque não pode ser negativo.");

        if (request.Height <= 0)
        {
            return Results.BadRequest("A altura do produto deve ser maior que zero");
        }

        if (request.Width <= 0)
        {
            return Results.BadRequest("A largura do produto deve ser maior que zero");
        }

        if (request.Weight <= 0)
        {
            return Results.BadRequest("O peso do produto deve ser maior que zero");
        }

        var categoryExists = await dbContext.Categories
            .AnyAsync(category => category.Id == request.CategoryId, cancellationToken);

        if (!categoryExists)
        {
            return Results.BadRequest("A categoria informada não existe");
        }

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Height = request.Height,
            Width = request.Width,
            Weight = request.Weight,
            Price = request.Price,
            IsAvailable = request.IsAvailable,
            StockQuantity = request.StockQuantity,
            CollectionId = request.CollectionId,
            CategoryId = request.CategoryId
        };

        dbContext.Products.Add(product);
        
        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new Response(
            product.Id,
            product.Name,
            product.Height,
            product.Width,
            product.Weight,
            product.Price,
            product.StockQuantity
        );

        return Results.Created(
            $"/api/products/{product.Id}",
            response
        );
    }
}
