using OnlineStoreSystem.Interfaces;

namespace OnlineStoreSystem.Strategies;

public class RegularPricing : IPricingStrategy
{
    public decimal CalculatePrice(decimal originalPrice)
    {
        // Standardpris: Ingen rabatt
        return originalPrice;
    }
}