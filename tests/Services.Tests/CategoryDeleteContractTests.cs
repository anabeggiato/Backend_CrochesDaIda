using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Services.Features.Categories.UseCases.DeleteCategory;
using Services.Features.Collections.UseCases.UpdateCollection;
using Xunit;

namespace Services.Tests;

public class CategoryDeleteContractTests
{
    [Fact]
    public void ProductsLinkedConflict_ReturnsStableConflictCodeAndMessage()
    {
        var result = DeleteCategory.ProductsLinkedConflict();

        Assert.Equal(StatusCodes.Status409Conflict, Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode);
        var response = Assert.IsType<DeleteCategory.ConflictResponse>(Assert.IsAssignableFrom<IValueHttpResult>(result).Value);
        Assert.Equal("category_in_use", response.Code);
        Assert.Contains("produtos", response.Message);
    }

    [Fact]
    public void UpdateCollection_MapsCanonicalPutRoute()
    {
        var builder = WebApplication.CreateBuilder();
        var contextType = typeof(UpdateCollection).Assembly.GetType("Services.Persistence.AppDbContext")!;
        builder.Services.AddScoped(contextType, _ => throw new InvalidOperationException("The endpoint is not invoked in this test."));
        using var app = builder.Build();

        new UpdateCollection().MapEndpoints(app);

        var endpointRouteBuilder = (IEndpointRouteBuilder)app;
        var endpoint = Assert.Single(
            endpointRouteBuilder.DataSources.SelectMany(dataSource => dataSource.Endpoints).OfType<RouteEndpoint>(),
            candidate => candidate.RoutePattern.RawText == "/api/collections/{id}");
        Assert.Contains("PUT", endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods);
    }
}
