using MiniStoreWorkshopAntiPatterns.Domain.Abstractions;
using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Persistence
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products;
        public InMemoryProductRepository(IEnumerable<Product> seed) => _products = seed.ToList();
        public IEnumerable<Product> GetAll() => _products;
        public Product? GetBySku(string sku) => _products.FirstOrDefault(p => p.Sku == sku);
    }

    public class InMemoryCustomerRepository : ICustomerRepository
    {
        private readonly List<Customer> _customers = new();
        public void add(Customer c) => _customers.Add(c);
        public Customer? GetById(string id) => _customers.FirstOrDefault(x => x.Id == id);
        public IEnumerable<Customer> GetAll() => _customers;
    }

    public class FileOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();

        public void add(Order o)
        {
            _orders.Add(o);
            Directory.CreateDirectory("db");
            var line = $"{o.Id};{o.CustomerId};{o.Subtotal};{o.Shipping};{o.Total};{o.PaymentType};{o.ShippingType};{o.Paid}";
            File.AppendAllLines("db/orders.csv", new[] { line });
        }

        public IEnumerable<Order> GetAll() => _orders;
    }
}
