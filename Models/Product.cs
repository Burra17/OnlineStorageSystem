namespace OnlineStoreSystem.Models;

public class Product // Enkel klass för en vara/produkt
{
    public string Name { get; private set; }
    public decimal Price { get; private set; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}