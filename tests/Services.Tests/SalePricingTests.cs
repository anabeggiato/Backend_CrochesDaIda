using Xunit;
using Services.Features.Sales;

namespace Services.Tests;

public class SalePricingTests
{
    [Fact]
    public void CalculateItemTotal_AppliesQuantityAndItemDiscount()
    {
        Assert.Equal(160.00m, SalePricing.CalculateItemTotal(85.00m, 2, 10.00m));
    }

    [Fact]
    public void CalculateTotal_AppliesSaleDiscountToItemSubtotal()
    {
        Assert.Equal(250.00m, SalePricing.CalculateTotal(255.00m, 5.00m));
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(20, 1, -1)]
    [InlineData(20, 1, 21)]
    public void CalculateItemTotal_RejectsInvalidInputs(decimal price, int quantity, decimal discount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SalePricing.CalculateItemTotal(price, quantity, discount));
    }

    [Fact]
    public void CalculateTotal_RejectsDiscountGreaterThanSubtotal()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SalePricing.CalculateTotal(10.00m, 10.01m));
    }
}
