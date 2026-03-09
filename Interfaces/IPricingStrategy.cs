namespace OnlineStoreSystem.Interfaces;

public interface IPricingStrategy
{
    // decimal är bäst att använda för pengar i C#
    decimal CalculatePrice(decimal originalPrice);
}