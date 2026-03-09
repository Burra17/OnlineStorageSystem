using OnlineStoreSystem.Interfaces;

namespace OnlineStoreSystem.Models;

public class ShoppingCart
{
    private List<Product> _items = new List<Product>();
    private IPricingStrategy _pricingStrategy;

    // Vi sätter en strategi direkt när korgen skapas
    public ShoppingCart(IPricingStrategy startingStrategy)
    {
        _pricingStrategy = startingStrategy;
    }

    public void AddProduct(Product product)
    {
        _items.Add(product);
        Console.WriteLine($"+ Lade till: {product.Name} ({product.Price} kr)");
    }

    // HÄR ÄR MAGIN I STRATEGY: Vi kan byta miniräknare under tiden programmet körs!
    public void SetPricingStrategy(IPricingStrategy newStrategy)
    {
        _pricingStrategy = newStrategy;
        Console.WriteLine($"\n[System] Bytte prismodell till: {newStrategy.GetType().Name}");
    }

    public void PrintTotal()
    {
        decimal totalOriginalPrice = 0;
        foreach (var item in _items)
        {
            totalOriginalPrice += item.Price;
        }

        // Här skickar korgen iväg originalpriset till den valda strategin
        decimal finalPrice = _pricingStrategy.CalculatePrice(totalOriginalPrice);

        Console.WriteLine($"Varornas värde: {totalOriginalPrice} kr");
        Console.WriteLine($"Att betala:     {finalPrice} kr\n");
    }
}