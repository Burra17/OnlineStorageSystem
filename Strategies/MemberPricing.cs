using OnlineStoreSystem.Interfaces;

namespace OnlineStoreSystem.Strategies;

public class MemberPricing : IPricingStrategy
{
    public decimal CalculatePrice(decimal originalPrice)
    {
        // Medlemmar får 10% rabatt
        return originalPrice * 0.90m;
    }
}