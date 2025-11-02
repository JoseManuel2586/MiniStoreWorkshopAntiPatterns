using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Application.DTOs
{
   
        public record ProductDto(string Sku, string Name, decimal Price, decimal WeightKg);
        public record CustomerDto(string Id, string Name, string Email, string Phone);
        public record OrderLineDto(string Sku, int Qty, decimal UnitPrice);
        public record OrderDto(
            string Id,
            string CustomerId,
            decimal Subtotal,
            decimal Shipping,
            decimal Total,
            bool Paid,
            string PaymentType,
            string ShippingType,
            IReadOnlyList<OrderLineDto> Lines
        );
    
}
