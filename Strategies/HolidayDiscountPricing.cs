using OnlineStoreSystem.Interfaces;

namespace OnlineStoreSystem.Strategies;

public class HolidayDiscountPricing : IPricingStrategy
{
    public decimal CalculatePrice(decimal originalPrice)
    {
        // Julrea: 25% rabatt på allt!
        return originalPrice * 0.75m;
    }
}