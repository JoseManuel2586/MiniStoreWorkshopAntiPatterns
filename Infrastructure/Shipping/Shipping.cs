using MiniStoreWorkshopAntiPatterns.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Shipping
{
    public class StandardShippingOption : IShippingOption
    {
        public string Name => "standard";
        public bool CanHandle(decimal totalWeightKg) => totalWeightKg >= 0;
        public decimal CostFor(decimal totalWeightKg, decimal subtotal) => totalWeightKg <= 5 ? 25 : 50;
        public void Ship(string address, decimal totalWeightKg)
            => Console.WriteLine($"[SHIP] Standard a {address} ({totalWeightKg}kg)");
    }

    public class ExpressShippingOption : IShippingOption
    {
        public string Name => "express";
        public bool CanHandle(decimal totalWeightKg) => totalWeightKg >= 0;
        public decimal CostFor(decimal totalWeightKg, decimal subtotal) => 60m;
        public void Ship(string address, decimal totalWeightKg)
            => Console.WriteLine($"[SHIP] Express a {address} ({totalWeightKg}kg)");
    }

    public class DroneShippingOption : IShippingOption
    {
        public string Name => "drone";
        public bool CanHandle(decimal totalWeightKg) => totalWeightKg <= 2m;
        public decimal CostFor(decimal totalWeightKg, decimal subtotal) => 15m;
        public void Ship(string address, decimal totalWeightKg)
            => Console.WriteLine($"[SHIP] Drone a {address} ({totalWeightKg}kg)");
    }
}
