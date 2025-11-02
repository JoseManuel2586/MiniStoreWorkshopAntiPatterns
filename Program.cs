
using MiniStoreWorkshopAntiPatterns.Application.UseCases;
using MiniStoreWorkshopAntiPatterns.Domain.ValueObjects;
using MiniStoreWorkshopAntiPatterns.Domain.Abstractions;
using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using MiniStoreWorkshopAntiPatterns.Infrastructure.Notifications;
using MiniStoreWorkshopAntiPatterns.Infrastructure.Payments;
using MiniStoreWorkshopAntiPatterns.Infrastructure.Persistence;
using MiniStoreWorkshopAntiPatterns.Infrastructure.Shipping;
using MiniStoreWorkshopAntiPatterns.Presentation.Menu;

namespace MiniStoreWorkshopAntiPatterns
{

    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MiniStore - SOLID");

            
            var products = new InMemoryProductRepository(new[]
            {
            new Product{Sku="P1",Name="Mouse",Price=100m,Weight=Weight.FromKg(0.2m)},
            new Product{Sku="P2",Name="Teclado",Price=300m,Weight=Weight.FromKg(0.8m)},
            new Product{Sku="P3",Name="Laptop",Price=6000m,Weight=Weight.FromKg(2.5m)},
        });

            var customers = new InMemoryCustomerRepository();
            var orders = new FileOrderRepository();
            var email = new ConsoleEmailSender();

            var payments = new IPaymentProcessor[]
            {
            new CardPaymentProcessor(), new CashPaymentProcessor(), new CryptoPaymentProcessor()
            };

            var shipping = new IShippingOption[]
            {
            new StandardShippingOption(), new ExpressShippingOption(), new DroneShippingOption()
            };

            var app = new OrderService(products, customers, orders, email, payments, shipping);
            var ui = new ConsoleUI(app);
            ui.Run();
        }
    }


}
