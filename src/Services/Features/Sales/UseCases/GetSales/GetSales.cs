using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Features.Sales.Models;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.GetSales;

public class GetSales : IEndpointDefinition
{
    public record Response(Guid Id, Guid SalesChannelId, string SalesChannelName, DateTimeOffset SaleDate, string Status,
        decimal Subtotal, decimal DiscountAmount, decimal TotalAmount, string? Notes);
    public record PageResponse(int Page, int PageSize, int TotalCount, IReadOnlyList<Response> Items);
    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapGet("/api/sales", Handle);

    private static async Task<IResult> Handle(AppDbContext db, DateOnly? startDate, DateOnly? endDate,
        Guid? salesChannelId, SaleStatus? status, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100) return Results.BadRequest("A paginação informada é inválida.");
        if (startDate.HasValue && endDate.HasValue && startDate > endDate) return Results.BadRequest("O período informado é inválido.");

        var query = db.Sales.AsNoTracking().AsQueryable();
        if (startDate.HasValue) query = query.Where(s => s.SaleDate >= SaoPauloStart(startDate.Value));
        if (endDate.HasValue) query = query.Where(s => s.SaleDate < SaoPauloStart(endDate.Value.AddDays(1)));
        if (salesChannelId.HasValue) query = query.Where(s => s.SalesChannelId == salesChannelId.Value);
        if (status.HasValue) query = query.Where(s => s.Status == status.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(s => s.SaleDate).ThenBy(s => s.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(s => new Response(s.Id, s.SalesChannelId, s.SalesChannel.Name, s.SaleDate, s.Status.ToString(),
                s.Subtotal, s.DiscountAmount, s.TotalAmount, s.Notes))
            .ToListAsync(cancellationToken);
        return Results.Ok(new PageResponse(page, pageSize, totalCount, items));
    }

    internal static DateTimeOffset SaoPauloStart(DateOnly date)
    {
        var local = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var zone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(local, zone), TimeSpan.Zero);
    }
}
