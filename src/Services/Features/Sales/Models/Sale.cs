using Services.Features.SalesChannels.Models;
using Services.Features.SaleItems.Models;

namespace Services.Features.Sales.Models;

public enum SaleStatus
{
    Completed = 0,
    Cancelled = 1
}

public class Sale
{
    public Guid Id { get; set; }
    public Guid SalesChannelId { get; set; }
    public DateTimeOffset SaleDate { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public string? SourceKey { get; set; }
    public SaleStatus Status { get; set; } = SaleStatus.Completed;
    public SalesChannel SalesChannel { get; set; } = null!;
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}
