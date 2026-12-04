using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Services.Features.Sales.Models;
using Services.Features.Sales.UseCases.GetSales;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Sales.UseCases.GetSalesSummary;

public class GetSalesSummary : IEndpointDefinition
{
    public record ChannelSummary(Guid SalesChannelId, string SalesChannelName, int SaleCount, decimal DiscountAmount, decimal TotalAmount);
    public record DaySummary(DateOnly Date, int SaleCount, decimal DiscountAmount, decimal TotalAmount);
    public record Response(DateOnly? StartDate, DateOnly? EndDate, int SaleCount, decimal DiscountAmount, decimal TotalAmount,
        IReadOnlyList<ChannelSummary> ByChannel, IReadOnlyList<DaySummary> ByDay);

    public void MapEndpoints(IEndpointRouteBuilder app) => app.MapGet("/api/sales/summary", Handle);

    private static async Task<IResult> Handle(AppDbContext db, DateOnly? startDate, DateOnly? endDate, CancellationToken cancellationToken)
    {
        if (startDate.HasValue && endDate.HasValue && startDate > endDate)
            return Results.BadRequest("O período informado é inválido.");

        var query = db.Sales.AsNoTracking().Where(s => s.Status == SaleStatus.Completed);
        if (startDate.HasValue) query = query.Where(s => s.SaleDate >= Services.Features.Sales.UseCases.GetSales.GetSales.SaoPauloStart(startDate.Value));
        if (endDate.HasValue) query = query.Where(s => s.SaleDate < Services.Features.Sales.UseCases.GetSales.GetSales.SaoPauloStart(endDate.Value.AddDays(1)));
        var sales = await query.Select(s => new { s.SalesChannelId, ChannelName = s.SalesChannel.Name, s.SaleDate,
                DiscountAmount = s.DiscountAmount + s.Items.Sum(i => i.DiscountAmount), s.TotalAmount })
            .ToListAsync(cancellationToken);

        var channels = sales.GroupBy(s => new { s.SalesChannelId, s.ChannelName })
            .Select(g => new ChannelSummary(g.Key.SalesChannelId, g.Key.ChannelName, g.Count(), g.Sum(s => s.DiscountAmount), g.Sum(s => s.TotalAmount)))
            .OrderBy(x => x.SalesChannelName).ToList();
        var localZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        var days = sales.GroupBy(s => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(s.SaleDate, localZone).DateTime))
            .Select(g => new DaySummary(g.Key, g.Count(), g.Sum(s => s.DiscountAmount), g.Sum(s => s.TotalAmount)))
            .OrderBy(x => x.Date).ToList();
        return Results.Ok(new Response(startDate, endDate, sales.Count, sales.Sum(s => s.DiscountAmount), sales.Sum(s => s.TotalAmount), channels, days));
    }
}
