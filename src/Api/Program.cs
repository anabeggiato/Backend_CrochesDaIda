using Services.Features.Products.UseCases.CreateProduct;
using Services.Features.Products.UseCases.GetProducts;
using Services.Features.Products.UseCases.GetProduct;
using Services.Features.Products.UseCases.DeleteProduct;
using Services.Features.Products.UseCases.UpdateProduct;
using Services.Features.Products.UseCases.UpdateProductStock;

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
using Services.Features.Sales.UseCases.ImportHistoricalSales;
using Services.Features.Sales.UseCases.GetSales;
using Services.Features.Sales.UseCases.GetSale;
using Services.Features.Sales.UseCases.DeleteSale;
using Services.Features.Sales.UseCases.UpdateSale;
using Services.Features.Sales.UseCases.GetSalesSummary;

using Services.Features.SaleItems.UseCases.GetSaleItems;
using Services.Features.SaleItems.UseCases.GetSaleItem;


using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Threading.RateLimiting;
using Services.Persistence;
using Services.Features.Auth;
using Services.Features.Auth.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(
                "http://localhost:3000",
                "https://admincrochesdaida.vercel.app")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Registra o armazenamento em memória
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];
var jwtExpiresMinutes = builder.Configuration["Jwt:ExpiresMinutes"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("Configure Jwt:Key com pelo menos 32 bytes em um secret store ou variável de ambiente.");
if (string.IsNullOrWhiteSpace(jwtIssuer) || string.IsNullOrWhiteSpace(jwtAudience))
    throw new InvalidOperationException("Configure Jwt:Issuer e Jwt:Audience.");
if (jwtExpiresMinutes is not null && (!int.TryParse(jwtExpiresMinutes, out var parsedLifetime) || parsedLifetime is < 1 or > 1440))
    throw new InvalidOperationException("Jwt:ExpiresMinutes deve estar entre 1 e 1440.");

builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddSingleton<AuthTokenService>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", httpContext => RateLimitPartition.GetFixedWindowLimiter(
        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        }));
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

var app = builder.Build();

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

new AuthEndpoints().MapEndpoints(app);

// Registra os endpoints de produto
new CreateProduct().MapEndpoints(app);
new GetProducts().MapEndpoints(app);
new GetProduct().MapEndpoints(app);
new UpdateProduct().MapEndpoints(app);
new UpdateProductStock().MapEndpoints(app);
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
new ImportHistoricalSales().MapEndpoints(app);
new GetSales().MapEndpoints(app);
new GetSalesSummary().MapEndpoints(app);
new GetSale().MapEndpoints(app);
new UpdateSale().MapEndpoints(app);
new DeleteSale().MapEndpoints(app);

// Registra os endpoints dos itens de venda
new GetSaleItems().MapEndpoints(app);
new GetSaleItem().MapEndpoints(app);

app.Run();
