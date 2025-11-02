using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Domain.Abstractions
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product? GetBySku(string sku);
    }
    public interface ICustomerRepository
    {
        void add(Customer c);
        Customer? GetById(string id);
        IEnumerable<Customer> GetAll();
    }
    public interface IOrderRepository
    {
        void add(Order o);
        IEnumerable<Order> GetAll();
    }
    public interface IEmailSender
    {
        void Send(string to, string subject, string body);
    }
    public interface ISmsSender
    {
        void Send(string phone, string message);
    }
    public record PaymentResult(bool Success, string? Error = null);
    public interface IPaymentProcessor
    {
        string Name { get; }
        PaymentResult Charge(decimal amount);
    }
    public interface IShippingOption
    {
        string Name { get; }
        bool CanHandle(decimal totalWeightKg);
        decimal CostFor(decimal totalWeightKg, decimal subtotal);
        void Ship(string address, decimal totalWeightKg);
    }
    public interface IPromoPolicy
    {
        string Code {  get; }
        decimal Apply(decimal subtotal);
    }
}

