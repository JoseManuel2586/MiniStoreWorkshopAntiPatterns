using MiniStoreWorkshopAntiPatterns.Domain.Abstractions;
using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Payments
{


    public class CardPaymentProcessor : IPaymentProcessor
    {
        public string Name => "card";
        public PaymentResult Charge(decimal amount)
        {
            Console.WriteLine($"[CARD] Pagado {amount:C}");
            return new(true);
        }
    }

    public class CashPaymentProcessor : IPaymentProcessor
    {
        public string Name => "cash";
        public PaymentResult Charge(decimal amount)
        {
            Console.WriteLine($"[CASH] Registrado {amount:C}");
            return new(true);
        }
    }

    public class CryptoPaymentProcessor : IPaymentProcessor
    {
        public string Name => "crypto";
        public PaymentResult Charge(decimal amount)
        {
            if (amount != Math.Truncate(amount))
                return new(false, "Crypto solo admite montos enteros.");
            Console.WriteLine($"[CRYPTO] Hash ok por {amount:C}");
            return new(true);
        }
    }


}
