using Services.Features.Sales.Models;
using Services.Features.Products.Models;

namespace Services.Features.SaleItems.Models;

public class SaleItem
{
    public Guid Id { get; set; }
    public Guid SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public string? ImportKey { get; set; }
    public decimal TotalAmount { get; private set; }
}
