using MiniStoreWorkshopAntiPatterns.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Domain.Entities
{

    public class Customer
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
    }
    public class Order
    {
        public string Id { get; set; } = "";
        public string CustomerId { get; set; } = "";
        public decimal Subtotal { get; set; }
        public decimal Shipping { get; set; }
        public decimal Total { get; set; }
        public string PaymentType { get; set; } = "cash";
        public string ShippingType { get; set; } = "standard";
        public bool Paid { get; set; }
        public List<OrderLine> Lines { get; } = new();
    }


    public class OrderLine
    {
        public string Sku { get; set; } = "";
        public int Qty { get; set; }
        public decimal UnitPrice { get; set; }
        
    }

   

    public class Product
    {
        public string Sku { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public Weight Weight { get; set; } = Weight.FromKg(0m);
    }

}
