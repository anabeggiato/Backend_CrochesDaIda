using Services.Features.Products.UseCases.CreateProduct;
using Services.Features.Products.UseCases.GetProducts;
using Services.Features.Products.UseCases.GetProduct;
using Services.Features.Products.UseCases.DeleteProduct;
using Services.Features.Products.UseCases.UpdateProduct;

using Services.Features.Collections.UseCases.CreateCollection;
using Services.Features.Collections.UseCases.GetCollections;
using Services.Features.Collections.UseCases.GetCollection;
using Services.Features.Collections.UseCases.DeleteCollection;
using Services.Features.Collections.UseCases.UpdateCollection;

using Services.Features.Categories.UseCases.CreateCategory;
using Services.Features.Categories.UseCases.GetCategories;
using Services.Features.Categories.UseCases.GetCategory;
using Services.Features.Categories.UseCases.DeleteCategory;
using Services.Features.Categories.UseCases.UpdateCategory;

using Services.Features.SalesChannels.UseCases.CreateSalesChannel;
using Services.Features.SalesChannels.UseCases.GetSalesChannels;
using Services.Features.SalesChannels.UseCases.GetSalesChannel;
using Services.Features.SalesChannels.UseCases.DeleteSalesChannel;
using Services.Features.SalesChannels.UseCases.UpdateSalesChannel;

using Services.Features.Sales.UseCases.CreateSale;
using Services.Features.Sales.UseCases.GetSales;
using Services.Features.Sales.UseCases.GetSale;
using Services.Features.Sales.UseCases.DeleteSale;
using Services.Features.Sales.UseCases.UpdateSale;

using Services.Features.SaleItems.UseCases.CreateSaleItem;
using Services.Features.SaleItems.UseCases.GetSaleItems;
using Services.Features.SaleItems.UseCases.GetSaleItem;
using Services.Features.SaleItems.UseCases.DeleteSaleItem;
using Services.Features.SaleItems.UseCases.UpdateSaleItem;


using Microsoft.EntityFrameworkCore;
using Services.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Registra o armazenamento em memória
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// Registra os endpoints de produto
new CreateProduct().MapEndpoints(app);
new GetProducts().MapEndpoints(app);
new GetProduct().MapEndpoints(app);
new UpdateProduct().MapEndpoints(app);
new DeleteProduct().MapEndpoints(app);

// Registra os endpoints de coleção
new CreateCollection().MapEndpoints(app);
new GetCollections().MapEndpoints(app);
new GetCollection().MapEndpoints(app);
new UpdateCollection().MapEndpoints(app);
new DeleteCollection().MapEndpoints(app);

// Registra os endpoints de categoria
new CreateCategory().MapEndpoints(app);
new GetCategories().MapEndpoints(app);
new GetCategory().MapEndpoints(app);
new UpdateCategory().MapEndpoints(app);
new DeleteCategory().MapEndpoints(app);

// Registra os endpoints de canal
new CreateSalesChannel().MapEndpoints(app);
new GetSalesChannels().MapEndpoints(app);
new GetSalesChannel().MapEndpoints(app);
new UpdateSalesChannel().MapEndpoints(app);
new DeleteSalesChannel().MapEndpoints(app);

// Registra os endpoints de vendas
new CreateSale().MapEndpoints(app);
new GetSales().MapEndpoints(app);
new GetSale().MapEndpoints(app);
new UpdateSale().MapEndpoints(app);
new DeleteSale().MapEndpoints(app);

// Registra os endpoints dos itens de venda
new CreateSaleItem().MapEndpoints(app);
new GetSaleItems().MapEndpoints(app);
new GetSaleItem().MapEndpoints(app);
new UpdateSaleItem().MapEndpoints(app);
new DeleteSaleItem().MapEndpoints(app);

app.Run();
