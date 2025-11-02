using MiniStoreWorkshopAntiPatterns.Application.DTOs;
using MiniStoreWorkshopAntiPatterns.Application.UseCases;
using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Presentation.Menu
{
    public class ConsoleUI
    {
        private readonly OrderService _app;

        public ConsoleUI(OrderService app) => _app = app;

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n=== MENÚ ===");
                Console.WriteLine("1) Listar productos");
                Console.WriteLine("2) Registrar cliente");
                Console.WriteLine("3) Crear pedido y pagar");
                Console.WriteLine("4) Listar pedidos");
                Console.WriteLine("0) Salir");
                Console.Write("> ");
                var op = Console.ReadLine();
                if (op == "0") break;

                switch (op)
                {
                    case "1":
                        foreach (var p in _app.ListProducts())
                            Console.WriteLine($"{p.Sku} - {p.Name} - {p.Price:C} - {p.WeightKg}kg");
                        break;

                    case "2":
                        Console.Write("Nombre: ");
                        var name = Console.ReadLine() ?? "";
                        Console.Write("Email: ");
                        var emailAddr = Console.ReadLine() ?? "";
                        Console.Write("Teléfono: ");
                        var phone = Console.ReadLine() ?? "";
                        var (vreg, c) = _app.RegisterCustomer(new RegisterCustomerRequest(name, emailAddr, phone));
                        if (!vreg.IsValid)
                        {
                            ShowErrors(vreg);
                            break;
                        }
                        Console.WriteLine($"Cliente registrado: {c!.Name} ({c.Id})");
                        break;

                    case "3":
                        Console.Write("Id Cliente: ");
                        var cid = Console.ReadLine() ?? "";
                        Console.Write("Sku Producto: ");
                        var sku = Console.ReadLine() ?? "";
                        Console.Write("Cantidad: ");
                        int.TryParse(Console.ReadLine(), out var qty);
                        Console.Write("Promo (standard/bf/vip/employee): ");
                        var promo = Console.ReadLine();
                        Console.Write("Pago (card/cash/crypto): ");
                        var payment = Console.ReadLine() ?? "cash";
                        Console.Write("Envio (standard/express/drone): ");
                        var ship = Console.ReadLine() ?? "standard";

                        var (vord, order) = _app.CreateOrderAndPay(
                            new CreateOrderRequest(cid, sku, qty, promo, payment, ship));

                        if (!vord.IsValid)
                        {
                            ShowErrors(vord);
                            break;
                        }

                        Console.WriteLine($"Pedido {order!.Id} creado. Total: {order.Total:C}");
                        break;

                    case "4":
                        foreach (var o in _app.ListOrders())
                            Console.WriteLine($"{o.Id} - C:{o.CustomerId} Sub:{o.Subtotal:C} Ship:{o.Shipping:C} Total:{o.Total:C} Paid:{o.Paid}");
                        break;

                    default:
                        Console.WriteLine("Opción inválida");
                        break;
                }
            }

            Console.WriteLine("Fin del taller.");
        }

        private static void ShowErrors(MiniStoreWorkshopAntiPatterns.Application.Validation.ValidationResult v)
        {
            Console.WriteLine("Errores de validación:");
            foreach (var e in v.Errors)
                Console.WriteLine($" - [{e.Field}] {e.Code}: {e.Message}");
        }
    }
}
