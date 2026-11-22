using Services.Features.SalesChannels.Models;
using Services.Features.SaleItems.Models;

namespace Services.Features.Sales.Models;

public class Sale
{
    public Guid Id { get; set; }
    public Guid SalesChannelId { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public SalesChannel SalesChannel { get; set; } = null!;
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}