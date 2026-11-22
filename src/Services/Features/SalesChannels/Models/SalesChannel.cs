using Services.Features.Sales.Models;

namespace Services.Features.SalesChannels.Models;

public class SalesChannel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}