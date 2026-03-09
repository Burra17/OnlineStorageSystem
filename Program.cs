using OnlineStoreSystem.Models;
using OnlineStoreSystem.Strategies;
using System.Text;

namespace OnlineStoreSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen till Webshoppen! \n");

            // 1. Skapa en ny varukorg och sätt standardpris som start-strategi
            ShoppingCart cart = new ShoppingCart(new RegularPricing());

            // 2. Kunden lägger varor i korgen
            cart.AddProduct(new Product("Ljudbok - C# för Dummies", 200));
            cart.AddProduct(new Product("Mekaniskt Tangentbord", 1000));

            // 3. Kolla vad det kostar för en vanlig kund
            Console.WriteLine("\n--- Kassan (Standardkund) ---");
            cart.PrintTotal();

            // 4. Kunden loggar plötsligt in på sitt konto! Vi byter strategi.
            cart.SetPricingStrategy(new MemberPricing());
            cart.PrintTotal();

            // 5. Plötsligt slår klockan midnatt och det blir julafton!
            cart.SetPricingStrategy(new HolidayDiscountPricing());
            cart.PrintTotal();

            Console.ReadLine();
        }
    }
}