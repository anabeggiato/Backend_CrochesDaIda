namespace Services.Features.Sales;

public static class SalePricing
{
    public static decimal CalculateItemTotal(decimal unitPrice, int quantity, decimal discountAmount)
    {
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (discountAmount < 0 || discountAmount > unitPrice * quantity)
            throw new ArgumentOutOfRangeException(nameof(discountAmount));
        return decimal.Round(unitPrice * quantity - discountAmount, 2, MidpointRounding.AwayFromZero);
    }

    public static decimal CalculateTotal(decimal subtotal, decimal discountAmount)
    {
        if (subtotal < 0) throw new ArgumentOutOfRangeException(nameof(subtotal));
        if (discountAmount < 0 || discountAmount > subtotal)
            throw new ArgumentOutOfRangeException(nameof(discountAmount));
        return decimal.Round(subtotal - discountAmount, 2, MidpointRounding.AwayFromZero);
    }
}
