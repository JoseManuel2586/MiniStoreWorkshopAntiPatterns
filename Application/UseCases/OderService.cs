using MiniStoreWorkshopAntiPatterns.Application.DTOs;
using MiniStoreWorkshopAntiPatterns.Application.Validation;
using MiniStoreWorkshopAntiPatterns.Domain.Abstractions;
using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using MiniStoreWorkshopAntiPatterns.Domain.ValueObjects;
using MiniStoreWorkshopAntiPatterns.Infrastructure.Promotions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Application.UseCases
{


    public class OrderService
    {
        private readonly IProductRepository _products;
        private readonly ICustomerRepository _customers;
        private readonly IOrderRepository _orders;
        private readonly IEmailSender _email;
        private readonly Dictionary<string, IPaymentProcessor> _payments;
        private readonly Dictionary<string, IShippingOption> _shipping;

        public OrderService(
            IProductRepository products,
            ICustomerRepository customers,
            IOrderRepository orders,
            IEmailSender email,
            IEnumerable<IPaymentProcessor> payments,
            IEnumerable<IShippingOption> shipping)
        {
            _products = products;
            _customers = customers;
            _orders = orders;
            _email = email;
            _payments = payments.ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);
            _shipping = shipping.ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);
        }

       
        public IEnumerable<ProductDto> ListProducts()
            => _products.GetAll().Select(p => p.ToDto());

        public IEnumerable<OrderDto> ListOrders()
            => _orders.GetAll().Select(o => o.ToDto());

        
        public (ValidationResult validation, CustomerDto? customer) RegisterCustomer(RegisterCustomerRequest req)
        {
            var v = Validators.Validate(req);
            if (!v.IsValid) return (v, null);

            var c = new Customer { Id = Guid.NewGuid().ToString("N"), Name = req.Name, Email = req.Email, Phone = req.Phone };
            _customers.add(c);
            return (ValidationResult.Ok(), c.ToDto());
        }

        public (ValidationResult validation, OrderDto? order) CreateOrderAndPay(CreateOrderRequest req)
        {
            var v = Validators.Validate(req, _products, _customers);
            if (!v.IsValid) return (v, null);

            var c = _customers.GetById(req.CustomerId)!;
            var p = _products.GetBySku(req.Sku)!;

            var order = new Order
            {
                Id = Guid.NewGuid().ToString("N"),
                CustomerId = c.Id,
                PaymentType = req.PaymentType,
                ShippingType = req.ShippingType
            };

            order.Lines.Add(new OrderLine { Sku = p.Sku, Qty = req.Qty, UnitPrice = p.Price });

            
            order.Subtotal = order.Lines.Sum(l => l.UnitPrice * l.Qty);

            
            var policy = PromoFactory.Resolve(req.PromoCode);
            order.Subtotal = policy.Apply(order.Subtotal);

           
            var totalWeight = order.Lines
                .Select(l => (_products.GetBySku(l.Sku)?.Weight ?? Weight.FromKg(0)) * l.Qty)
                .Aggregate(Weight.FromKg(0), (acc, w) => acc + w)
                .Kg;

           
            if (!_shipping.TryGetValue(req.ShippingType, out var ship))
                ship = _shipping["standard"];
            if (!ship.CanHandle(totalWeight))
                return (ValidationResult.Fail(new ValidationError("ShippingType", "NotSupported", $"El envío '{ship.Name}' no soporta {totalWeight}kg.")), null);


            order.Shipping = ship.CostFor((decimal)totalWeight, order.Subtotal);

            
            if (!_payments.TryGetValue(req.PaymentType, out var pay))
                pay = _payments["cash"];

            var amount = order.Subtotal + order.Shipping;
            var result = pay.Charge(amount);
            if (!result.Success)
                return (ValidationResult.Fail(new ValidationError("PaymentType", "Declined", result.Error ?? "Pago rechazado.")), null);

            ship.Ship("Zona 10, Ciudad", (decimal)totalWeight);

            order.Total = amount;
            order.Paid = true;

            _orders.add(order);
            _email.Send(c.Email, "Pedido confirmado", $"Total: {order.Total:C}");

            return (ValidationResult.Ok(), order.ToDto());
        }
    }


}
