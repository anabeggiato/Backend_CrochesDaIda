using Xunit;
using Services.Features.Products.Models;
using Services.Features.Products.UseCases.GetProduct;
using Services.Features.Products.UseCases.GetProducts;

namespace Services.Tests;

public class ProductReadMappingTests
{
    [Fact]
    public void ProductsListResponse_IncludesCategoryIdRequiredByUpdate()
    {
        var product = CreateProduct();

        var response = GetProducts.Map(product);

        Assert.Equal(product.CategoryId, response.CategoryId);
        Assert.Equal(product.CollectionId, response.CollectionId);
    }

    [Fact]
    public void ProductDetailResponse_IncludesCategoryIdRequiredByUpdate()
    {
        var product = CreateProduct();

        var response = GetProduct.Map(product);

        Assert.Equal(product.CategoryId, response.CategoryId);
        Assert.Equal(product.CollectionId, response.CollectionId);
    }

    private static Product CreateProduct() => new()
    {
        Id = Guid.NewGuid(),
        Name = "Bolsa de crochê",
        Description = "Produto de teste",
        Height = 12,
        Width = 8,
        Weight = 150,
        Price = 89.90m,
        IsAvailable = true,
        CollectionId = Guid.NewGuid(),
        CategoryId = Guid.NewGuid(),
        StockQuantity = 3,
    };
}
